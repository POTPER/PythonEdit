using System;

namespace PythonEditorModule.Models
{
    public class ExecutionResult
    {
        public bool Success { get; set; }
        public string Output { get; set; } = string.Empty;
        public string Error { get; set; } = string.Empty;
        public TimeSpan ExecutionTime { get; set; }
        public int ExitCode { get; set; }
        
        public bool HasOutput => !string.IsNullOrEmpty(Output);
        public bool HasError => !string.IsNullOrEmpty(Error);
    }
}
