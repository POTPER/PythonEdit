using System;
using System.IO;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Controls.Shapes;
using IOPath = System.IO.Path;
using AvaloniaEdit;
using AvaloniaEdit.Highlighting;
using PythonEditorModule.Models;
using PythonEditorModule.Services;

namespace PythonEditorModule.Controls
{
    public class WorkingPythonEditor : UserControl
    {
        private readonly EditorSettings _settings;
        private readonly PythonExecutor _pythonExecutor;
        private TextEditor _codeEditor = null!;
        private TextBlock _statusText = null!;
        private TextBlock _outputText = null!;
        private TextBlock _errorText = null!;
        private string? _currentFilePath;
        private bool _isModified;

        public WorkingPythonEditor()
        {
            _settings = new EditorSettings();
            _pythonExecutor = new PythonExecutor(_settings);
            
            InitializeUI();
            
            this.AttachedToVisualTree += (s, e) =>
            {
                InitializeEditor();
                _codeEditor.Focus();
            };
        }

        private void InitializeUI()
        {
            var mainGrid = new Grid();
            mainGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto)); // 菜单栏
            mainGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto)); // 工具栏
            mainGrid.RowDefinitions.Add(new RowDefinition(GridLength.Star)); // 编辑器
            mainGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto)); // 状态栏
            mainGrid.RowDefinitions.Add(new RowDefinition(new GridLength(200))); // 输出

            // 菜单栏
            var menuBar = CreateMenuBar();
            Grid.SetRow(menuBar, 0);
            mainGrid.Children.Add(menuBar);

            // 工具栏
            var toolbar = CreateToolbar();
            Grid.SetRow(toolbar, 1);
            mainGrid.Children.Add(toolbar);

            // 代码编辑器
            _codeEditor = new TextEditor
            {
                FontFamily = new FontFamily("Consolas"),
                FontSize = 14,
                ShowLineNumbers = true,
                Background = Brushes.White,
                Foreground = Brushes.Black,
                Margin = new Thickness(5)
            };

            var editorBorder = new Border
            {
                BorderBrush = Brushes.Gray,
                BorderThickness = new Thickness(1),
                Child = _codeEditor
            };

            Grid.SetRow(editorBorder, 2);
            mainGrid.Children.Add(editorBorder);

            // 状态栏
            _statusText = new TextBlock
            {
                Text = "完整Python编辑器就绪",
                Background = Brushes.LightGray,
                Padding = new Thickness(5)
            };

            Grid.SetRow(_statusText, 3);
            mainGrid.Children.Add(_statusText);

            // 输出面板
            var outputPanel = CreateOutputPanel();
            Grid.SetRow(outputPanel, 4);
            mainGrid.Children.Add(outputPanel);

            Content = mainGrid;
        }

        private StackPanel CreateMenuBar()
        {
            var menuBar = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Background = Brushes.LightGray,
                Spacing = 10,
                Margin = new Thickness(5)
            };

            // 文件菜单
            var fileMenu = new Button { Content = "文件", Padding = new Thickness(10, 5) };
            fileMenu.Click += (s, e) => ShowFileMenu();

            // 编辑菜单
            var editMenu = new Button { Content = "编辑", Padding = new Thickness(10, 5) };
            editMenu.Click += (s, e) => ShowEditMenu();

            // 运行菜单
            var runMenu = new Button { Content = "运行", Padding = new Thickness(10, 5) };
            runMenu.Click += (s, e) => ShowRunMenu();

            menuBar.Children.Add(fileMenu);
            menuBar.Children.Add(editMenu);
            menuBar.Children.Add(runMenu);

            return menuBar;
        }

        private StackPanel CreateToolbar()
        {
            var toolbar = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Background = Brushes.LightBlue,
                Spacing = 5,
                Margin = new Thickness(5)
            };

            var newButton = new Button { Content = "📄 新建", Padding = new Thickness(8, 4) };
            newButton.Click += NewButton_Click;

            var openButton = new Button { Content = "📁 打开", Padding = new Thickness(8, 4) };
            openButton.Click += OpenButton_Click;

            var saveButton = new Button { Content = "💾 保存", Padding = new Thickness(8, 4) };
            saveButton.Click += SaveButton_Click;

            var runButton = new Button 
            { 
                Content = "▶ 运行", 
                Background = Brushes.Green, 
                Foreground = Brushes.White,
                Padding = new Thickness(10, 5)
            };
            runButton.Click += RunButton_Click;

            var clearButton = new Button { Content = "🗑 清空", Padding = new Thickness(8, 4) };
            clearButton.Click += (s, e) => _codeEditor.Text = "";

            toolbar.Children.Add(newButton);
            toolbar.Children.Add(openButton);
            toolbar.Children.Add(saveButton);
            toolbar.Children.Add(new Rectangle { Width = 1, Height = 20, Fill = Brushes.Gray });
            toolbar.Children.Add(runButton);
            toolbar.Children.Add(clearButton);

            return toolbar;
        }

        private TabControl CreateOutputPanel()
        {
            var tabControl = new TabControl { Margin = new Thickness(5) };

            // 输出标签页
            var outputTab = new TabItem { Header = "输出" };
            _outputText = new TextBlock
            {
                FontFamily = new FontFamily("Consolas"),
                FontSize = 12,
                Margin = new Thickness(5),
                TextWrapping = TextWrapping.Wrap,
                Background = Brushes.Black,
                Foreground = Brushes.White
            };
            outputTab.Content = new ScrollViewer { Content = _outputText };

            // 错误标签页
            var errorTab = new TabItem { Header = "错误" };
            _errorText = new TextBlock
            {
                FontFamily = new FontFamily("Consolas"),
                FontSize = 12,
                Margin = new Thickness(5),
                Foreground = Brushes.Red,
                TextWrapping = TextWrapping.Wrap
            };
            errorTab.Content = new ScrollViewer { Content = _errorText };

            tabControl.Items.Add(outputTab);
            tabControl.Items.Add(errorTab);

            return tabControl;
        }

        private void InitializeEditor()
        {
            // 设置默认代码
            _codeEditor.Text = @"# 完整的Python代码编辑器
# 功能特性：
# - 完整的菜单和工具栏
# - 文件管理（新建、打开、保存）
# - 代码执行和输出显示
# - 语法高亮和行号显示

import os
import sys
from datetime import datetime

def main():
    print(""欢迎使用完整的Python编辑器！"")
    print(f""当前时间: {datetime.now()}"")
    print(f""Python版本: {sys.version}"")
    print(f""当前目录: {os.getcwd()}"")
    
    # 测试功能
    numbers = [1, 2, 3, 4, 5]
    result = sum(numbers)
    print(f""数字列表: {numbers}"")
    print(f""总和: {result}"")
    
    # 测试循环
    print(""\n倒计时:"")
    for i in range(5, 0, -1):
        print(f""{i}..."")
    print(""完成！"")

if __name__ == ""__main__"":
    main()
";

            // 尝试设置语法高亮
            try
            {
                _codeEditor.SyntaxHighlighting = HighlightingManager.Instance.GetDefinition("Python");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"语法高亮设置失败: {ex.Message}");
            }

            // 设置事件处理
            _codeEditor.TextChanged += (s, e) =>
            {
                _isModified = true;
                _statusText.Text = "代码已修改 - 点击运行按钮执行";
            };

            // 添加键盘快捷键
            _codeEditor.KeyDown += (s, e) =>
            {
                if (e.Key == Key.F5)
                {
                    RunButton_Click(null, null);
                    e.Handled = true;
                }
                else if (e.Key == Key.S && e.KeyModifiers == KeyModifiers.Control)
                {
                    SaveButton_Click(null, null);
                    e.Handled = true;
                }
                else if (e.Key == Key.O && e.KeyModifiers == KeyModifiers.Control)
                {
                    OpenButton_Click(null, null);
                    e.Handled = true;
                }
                else if (e.Key == Key.N && e.KeyModifiers == KeyModifiers.Control)
                {
                    NewButton_Click(null, null);
                    e.Handled = true;
                }
            };
        }

        // 菜单事件处理
        private void ShowFileMenu()
        {
            _statusText.Text = "文件菜单：新建(Ctrl+N), 打开(Ctrl+O), 保存(Ctrl+S)";
        }

        private void ShowEditMenu()
        {
            _statusText.Text = "编辑菜单：撤销(Ctrl+Z), 重做(Ctrl+Y), 复制(Ctrl+C), 粘贴(Ctrl+V)";
        }

        private void ShowRunMenu()
        {
            _statusText.Text = "运行菜单：运行代码(F5), 清空输出";
        }

        // 工具栏事件处理
        private void NewButton_Click(object? sender, RoutedEventArgs? e)
        {
            if (_isModified)
            {
                // 简化处理，实际项目中应该显示保存确认对话框
            }
            
            _codeEditor.Text = "# 新的Python文件\n\nprint(\"Hello, World!\")\n";
            _currentFilePath = null;
            _isModified = false;
            _statusText.Text = "新文件已创建";
        }

        private async void OpenButton_Click(object? sender, RoutedEventArgs? e)
        {
            try
            {
                var dialog = new OpenFileDialog
                {
                    Title = "打开Python文件",
                    AllowMultiple = false,
                    Filters = new System.Collections.Generic.List<FileDialogFilter>
                    {
                        new FileDialogFilter
                        {
                            Name = "Python文件",
                            Extensions = new System.Collections.Generic.List<string> { "py", "pyw" }
                        },
                        new FileDialogFilter
                        {
                            Name = "所有文件",
                            Extensions = new System.Collections.Generic.List<string> { "*" }
                        }
                    }
                };

                var window = GetParentWindow();
                if (window == null) return;

                var files = await dialog.ShowAsync(window);
                if (files != null && files.Length > 0)
                {
                    var filePath = files[0];
                    var content = await File.ReadAllTextAsync(filePath);
                    _codeEditor.Text = content;
                    _currentFilePath = filePath;
                    _isModified = false;
                    _statusText.Text = $"已打开文件: {IOPath.GetFileName(filePath)}";
                }
            }
            catch (Exception ex)
            {
                _statusText.Text = $"打开文件失败: {ex.Message}";
            }
        }

        private async void SaveButton_Click(object? sender, RoutedEventArgs? e)
        {
            try
            {
                if (string.IsNullOrEmpty(_currentFilePath))
                {
                    var dialog = new SaveFileDialog
                    {
                        Title = "保存Python文件",
                        DefaultExtension = "py",
                        Filters = new System.Collections.Generic.List<FileDialogFilter>
                        {
                            new FileDialogFilter
                            {
                                Name = "Python文件",
                                Extensions = new System.Collections.Generic.List<string> { "py" }
                            }
                        }
                    };

                    var window = GetParentWindow();
                    if (window == null) return;

                    var filePath = await dialog.ShowAsync(window);
                    if (!string.IsNullOrEmpty(filePath))
                    {
                        _currentFilePath = filePath;
                    }
                    else
                    {
                        return;
                    }
                }

                await File.WriteAllTextAsync(_currentFilePath, _codeEditor.Text);
                _isModified = false;
                _statusText.Text = $"文件已保存: {IOPath.GetFileName(_currentFilePath)}";
            }
            catch (Exception ex)
            {
                _statusText.Text = $"保存文件失败: {ex.Message}";
            }
        }

        private async void RunButton_Click(object? sender, RoutedEventArgs? e)
        {
            _statusText.Text = "正在执行Python代码...";
            _outputText.Text = "";
            _errorText.Text = "";

            try
            {
                var result = await _pythonExecutor.ExecuteCodeAsync(_codeEditor.Text);
                
                if (result.HasOutput)
                {
                    _outputText.Text = result.Output;
                }
                
                if (result.HasError)
                {
                    _errorText.Text = result.Error;
                }

                var statusMessage = result.Success 
                    ? $"执行完成 ({result.ExecutionTime.TotalMilliseconds:F0}ms)"
                    : $"执行失败 (退出代码: {result.ExitCode})";
                
                _statusText.Text = statusMessage;
            }
            catch (Exception ex)
            {
                _errorText.Text = $"执行错误: {ex.Message}";
                _statusText.Text = "执行失败";
            }
        }

        private Window? GetParentWindow()
        {
            var parent = this.Parent;
            while (parent != null)
            {
                if (parent is Window window)
                    return window;
                parent = parent.Parent;
            }
            return null;
        }

        // 公共属性
        public string Code
        {
            get => _codeEditor?.Text ?? "";
            set { if (_codeEditor != null) _codeEditor.Text = value; }
        }

        public bool IsReadOnly
        {
            get => _codeEditor?.IsReadOnly ?? false;
            set { if (_codeEditor != null) _codeEditor.IsReadOnly = value; }
        }

        public EditorSettings Settings => _settings;

        public async Task<ExecutionResult> ExecuteCodeAsync()
        {
            return await _pythonExecutor.ExecuteCodeAsync(_codeEditor.Text);
        }
    }
}
