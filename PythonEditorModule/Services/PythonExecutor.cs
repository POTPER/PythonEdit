using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using PythonEditorModule.Models;

namespace PythonEditorModule.Services
{
    public class PythonExecutor
    {
        private readonly EditorSettings _settings;

        public PythonExecutor(EditorSettings settings)
        {
            _settings = settings;
        }

        public async Task<ExecutionResult> ExecuteCodeAsync(string code)
        {
            var result = new ExecutionResult();
            var stopwatch = Stopwatch.StartNew();

            try
            {
                // 创建临时Python文件
                var tempFile = Path.GetTempFileName();
                var pythonFile = Path.ChangeExtension(tempFile, ".py");
                
                await File.WriteAllTextAsync(pythonFile, code, Encoding.UTF8);

                // 配置进程启动信息
                var startInfo = new ProcessStartInfo
                {
                    FileName = _settings.PythonPath,
                    Arguments = $"\"{pythonFile}\"",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true,
                    WorkingDirectory = string.IsNullOrEmpty(_settings.WorkingDirectory) 
                        ? Path.GetDirectoryName(pythonFile) 
                        : _settings.WorkingDirectory
                };

                // 启动Python进程
                using var process = new Process { StartInfo = startInfo };
                
                var outputBuilder = new StringBuilder();
                var errorBuilder = new StringBuilder();

                process.OutputDataReceived += (sender, e) =>
                {
                    if (e.Data != null)
                        outputBuilder.AppendLine(e.Data);
                };

                process.ErrorDataReceived += (sender, e) =>
                {
                    if (e.Data != null)
                        errorBuilder.AppendLine(e.Data);
                };

                process.Start();
                process.BeginOutputReadLine();
                process.BeginErrorReadLine();

                await process.WaitForExitAsync();
                stopwatch.Stop();

                result.Output = outputBuilder.ToString().Trim();
                result.Error = errorBuilder.ToString().Trim();
                result.ExitCode = process.ExitCode;
                result.Success = process.ExitCode == 0;
                result.ExecutionTime = stopwatch.Elapsed;

                // 清理临时文件
                try
                {
                    File.Delete(pythonFile);
                    File.Delete(tempFile);
                }
                catch
                {
                    // 忽略清理错误
                }
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                result.Success = false;
                result.Error = ex.Message;
                result.ExecutionTime = stopwatch.Elapsed;
            }

            return result;
        }

        public async Task<bool> CheckPythonAvailabilityAsync()
        {
            try
            {
                var startInfo = new ProcessStartInfo
                {
                    FileName = _settings.PythonPath,
                    Arguments = "--version",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };

                using var process = new Process { StartInfo = startInfo };
                process.Start();
                await process.WaitForExitAsync();
                
                return process.ExitCode == 0;
            }
            catch
            {
                return false;
            }
        }
    }
}
