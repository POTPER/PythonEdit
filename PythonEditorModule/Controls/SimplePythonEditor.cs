using System;
using System.IO;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using AvaloniaEdit;
using AvaloniaEdit.Highlighting;
using PythonEditorModule.Models;
using PythonEditorModule.Services;

namespace PythonEditorModule.Controls
{
    public class SimplePythonEditor : UserControl
    {
        private readonly EditorSettings _settings;
        private readonly PythonExecutor _pythonExecutor;
        private readonly SimpleCompletionProvider _completionProvider;
        private TextEditor _codeEditor = null!;
        private TextBlock _statusText = null!;
        private TextBlock _outputText = null!;
        private TextBlock _errorText = null!;
        private string? _currentFilePath;
        private bool _isModified;

        public SimplePythonEditor()
        {
            _settings = new EditorSettings();
            _pythonExecutor = new PythonExecutor(_settings);
            _completionProvider = new SimpleCompletionProvider();

            InitializeUI();

            // 延迟初始化编辑器
            this.AttachedToVisualTree += (s, e) =>
            {
                InitializeEditor();
                _codeEditor.Focus();
            };
        }

        private void InitializeUI()
        {
            var mainGrid = new Grid();
            mainGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto)); // 工具栏
            mainGrid.RowDefinitions.Add(new RowDefinition(GridLength.Star));  // 编辑器
            mainGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));  // 状态栏
            mainGrid.RowDefinitions.Add(new RowDefinition(new GridLength(150))); // 输出

            // 工具栏
            var toolbar = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Margin = new Thickness(5),
                Spacing = 5
            };

            var runButton = new Button
            {
                Content = "▶ 运行",
                Background = Brushes.Green,
                Foreground = Brushes.White,
                Padding = new Thickness(10, 5)
            };
            runButton.Click += RunButton_Click;

            var clearButton = new Button
            {
                Content = "清空",
                Padding = new Thickness(10, 5)
            };
            clearButton.Click += (s, e) => _codeEditor.Text = "";

            toolbar.Children.Add(runButton);
            toolbar.Children.Add(clearButton);

            Grid.SetRow(toolbar, 0);
            mainGrid.Children.Add(toolbar);

            // 代码编辑器 - 使用最简单的配置
            _codeEditor = new TextEditor
            {
                FontFamily = new FontFamily("Consolas"),
                FontSize = 14,
                ShowLineNumbers = true,
                Background = Brushes.White,
                Foreground = Brushes.Black,
                Margin = new Thickness(5)
            };

            Grid.SetRow(_codeEditor, 1);
            mainGrid.Children.Add(_codeEditor);

            // 状态栏
            _statusText = new TextBlock
            {
                Text = "就绪 - 请在上方编辑器中输入Python代码",
                Background = Brushes.LightGray,
                Padding = new Thickness(5)
            };

            Grid.SetRow(_statusText, 2);
            mainGrid.Children.Add(_statusText);

            // 输出面板
            var outputGrid = new Grid();
            outputGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            outputGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));

            // 输出
            var outputPanel = new Border
            {
                BorderBrush = Brushes.Gray,
                BorderThickness = new Thickness(1),
                Margin = new Thickness(5, 0, 2.5, 5)
            };

            var outputStack = new StackPanel();
            outputStack.Children.Add(new TextBlock { Text = "输出", Background = Brushes.LightBlue, Padding = new Thickness(5) });
            
            _outputText = new TextBlock
            {
                FontFamily = new FontFamily("Consolas"),
                FontSize = 12,
                Margin = new Thickness(5),
                TextWrapping = TextWrapping.Wrap
            };
            
            var outputScroll = new ScrollViewer { Content = _outputText };
            outputStack.Children.Add(outputScroll);
            outputPanel.Child = outputStack;

            Grid.SetColumn(outputPanel, 0);
            outputGrid.Children.Add(outputPanel);

            // 错误
            var errorPanel = new Border
            {
                BorderBrush = Brushes.Gray,
                BorderThickness = new Thickness(1),
                Margin = new Thickness(2.5, 0, 5, 5)
            };

            var errorStack = new StackPanel();
            errorStack.Children.Add(new TextBlock { Text = "错误", Background = Brushes.LightCoral, Padding = new Thickness(5) });
            
            _errorText = new TextBlock
            {
                FontFamily = new FontFamily("Consolas"),
                FontSize = 12,
                Margin = new Thickness(5),
                Foreground = Brushes.Red,
                TextWrapping = TextWrapping.Wrap
            };
            
            var errorScroll = new ScrollViewer { Content = _errorText };
            errorStack.Children.Add(errorScroll);
            errorPanel.Child = errorStack;

            Grid.SetColumn(errorPanel, 1);
            outputGrid.Children.Add(errorPanel);

            Grid.SetRow(outputGrid, 3);
            mainGrid.Children.Add(outputGrid);

            Content = mainGrid;
        }

        private void InitializeEditor()
        {
            // 设置默认代码
            _codeEditor.Text = "# 简化版Python编辑器 - 支持自动补全\n# 使用说明：\n# - Ctrl+Space: 显示代码补全\n# - Tab: 展开代码片段 (如: if + Tab, for + Tab)\n\nprint(\"Hello, Python!\")\nprint(\"编辑器已就绪，可以开始编程了！\")\n\n# 测试自动补全功能\n# 输入 'pr' 然后按 Ctrl+Space\n# 输入 'if' 然后按 Tab\n\n# 测试数学运算\nresult = 2 + 3 * 4\nprint(f\"2 + 3 * 4 = {result}\")\n";

            // 尝试设置语法高亮
            try
            {
                _codeEditor.SyntaxHighlighting = HighlightingManager.Instance.GetDefinition("Python");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"语法高亮设置失败: {ex.Message}");
            }

            // 设置自动补全
            _completionProvider.SetupCompletion(_codeEditor);

            // 设置事件处理
            _codeEditor.TextChanged += (s, e) =>
            {
                _isModified = true;
                _statusText.Text = "代码已修改 - 点击运行按钮执行 | Ctrl+Space: 补全, Tab: 代码片段";
            };
        }

        private async void RunButton_Click(object? sender, RoutedEventArgs e)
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
    }
}
