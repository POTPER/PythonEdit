using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using PythonEditorModule.Models;
using PythonEditorModule.Services;

namespace PythonEditorModule.Controls
{
    public class BasicEditablePythonEditor : UserControl
    {
        private readonly EditorSettings _settings;
        private readonly PythonExecutor _pythonExecutor;
        private TextBox _codeEditor = null!;
        private TextBlock _statusText = null!;
        private TextBlock _outputText = null!;
        private TextBlock _errorText = null!;

        public BasicEditablePythonEditor()
        {
            _settings = new EditorSettings();
            _pythonExecutor = new PythonExecutor(_settings);
            
            InitializeUI();
        }

        private void InitializeUI()
        {
            var mainGrid = new Grid();
            mainGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto)); // 标题
            mainGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto)); // 工具栏
            mainGrid.RowDefinitions.Add(new RowDefinition(GridLength.Star)); // 编辑器
            mainGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto)); // 状态栏
            mainGrid.RowDefinitions.Add(new RowDefinition(new GridLength(150))); // 输出

            // 标题
            var title = new TextBlock
            {
                Text = "🐍 基础Python代码编辑器 - 测试编辑功能",
                FontSize = 16,
                FontWeight = FontWeight.Bold,
                Background = Brushes.DarkBlue,
                Foreground = Brushes.White,
                Padding = new Thickness(10),
                TextAlignment = TextAlignment.Center
            };
            Grid.SetRow(title, 0);
            mainGrid.Children.Add(title);

            // 工具栏
            var toolbar = CreateToolbar();
            Grid.SetRow(toolbar, 1);
            mainGrid.Children.Add(toolbar);

            // 代码编辑器 - 使用TextBox确保可编辑
            _codeEditor = new TextBox
            {
                FontFamily = new FontFamily("Consolas"),
                FontSize = 14,
                Background = Brushes.White,
                Foreground = Brushes.DarkBlue,  // 改为深蓝色，确保可见
                Margin = new Thickness(10),
                Padding = new Thickness(10),
                AcceptsReturn = true,
                AcceptsTab = true,
                TextWrapping = TextWrapping.NoWrap,
                MinHeight = 300,
                BorderBrush = Brushes.Blue,
                BorderThickness = new Thickness(2),
                Text = @"# 基础Python编辑器测试
# 这是一个TextBox，应该可以正常编辑
# 请尝试修改这些文字

print(""Hello, Python!"")
print(""请尝试编辑这段代码"")

# 测试基本功能
name = ""World""
print(f""Hello, {name}!"")

# 测试数学运算
a = 10
b = 20
result = a + b
print(f""{a} + {b} = {result}"")

# 如果您能看到光标并且可以编辑文本，说明基础编辑功能正常！
print(""编辑测试完成！"")"
            };

            var scrollViewer = new ScrollViewer
            {
                Content = _codeEditor,
                VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto
            };

            var editorBorder = new Border
            {
                BorderBrush = Brushes.DarkGreen,
                BorderThickness = new Thickness(3),
                Child = scrollViewer,
                Background = Brushes.LightCyan  // 浅青色背景，更容易看到文字
            };

            Grid.SetRow(editorBorder, 2);
            mainGrid.Children.Add(editorBorder);

            // 状态栏
            _statusText = new TextBlock
            {
                Text = "✅ 可编辑Python编辑器就绪 - 代码现在应该可见了！",
                Background = Brushes.LightGreen,
                Padding = new Thickness(10),
                FontWeight = FontWeight.Bold,
                FontSize = 14
            };

            Grid.SetRow(_statusText, 3);
            mainGrid.Children.Add(_statusText);

            // 输出面板
            var outputPanel = CreateOutputPanel();
            Grid.SetRow(outputPanel, 4);
            mainGrid.Children.Add(outputPanel);

            Content = mainGrid;

            // 设置事件处理
            _codeEditor.TextChanged += (s, e) =>
            {
                _statusText.Text = "✏️ 代码已修改 - 编辑功能正常工作！";
            };

            _codeEditor.GotFocus += (s, e) =>
            {
                _statusText.Text = "🎯 编辑器已获得焦点 - 可以输入代码";
            };

            _codeEditor.KeyDown += (s, e) =>
            {
                if (e.Key == Key.F5)
                {
                    RunButton_Click(null, null);
                    e.Handled = true;
                }
            };

            // 自动设置焦点
            this.Loaded += (s, e) =>
            {
                _codeEditor.Focus();
                _statusText.Text = "🚀 编辑器已加载 - 请点击文本框开始编辑";
            };
        }

        private StackPanel CreateToolbar()
        {
            var toolbar = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Background = Brushes.LightBlue,
                Spacing = 10,
                Margin = new Thickness(10),
                Height = 50
            };

            var runButton = new Button 
            { 
                Content = "▶ 运行Python代码", 
                Background = Brushes.Green, 
                Foreground = Brushes.White,
                Padding = new Thickness(20, 10),
                FontSize = 14,
                FontWeight = FontWeight.Bold
            };
            runButton.Click += RunButton_Click;

            var clearButton = new Button 
            { 
                Content = "🗑 清空代码", 
                Padding = new Thickness(20, 10),
                FontSize = 14
            };
            clearButton.Click += (s, e) => {
                _codeEditor.Text = "";
                _codeEditor.Focus();
                _statusText.Text = "📝 代码已清空 - 可以输入新代码";
            };

            var testButton = new Button 
            { 
                Content = "🧪 测试编辑", 
                Padding = new Thickness(20, 10),
                FontSize = 14
            };
            testButton.Click += (s, e) => {
                _codeEditor.Text = "# 测试编辑功能\nprint('编辑测试')\n";
                _codeEditor.Focus();
                _statusText.Text = "🔧 已插入测试代码 - 请尝试编辑";
            };

            toolbar.Children.Add(runButton);
            toolbar.Children.Add(clearButton);
            toolbar.Children.Add(testButton);

            return toolbar;
        }

        private Grid CreateOutputPanel()
        {
            var outputGrid = new Grid();
            outputGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            outputGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));

            // 输出面板
            var outputBorder = new Border
            {
                BorderBrush = Brushes.Gray,
                BorderThickness = new Thickness(1),
                Margin = new Thickness(10, 0, 5, 10)
            };

            var outputStack = new StackPanel();
            outputStack.Children.Add(new TextBlock 
            { 
                Text = "📤 输出结果", 
                Background = Brushes.LightBlue, 
                Padding = new Thickness(5),
                FontWeight = FontWeight.Bold
            });
            
            _outputText = new TextBlock
            {
                FontFamily = new FontFamily("Consolas"),
                FontSize = 12,
                Margin = new Thickness(5),
                TextWrapping = TextWrapping.Wrap,
                Background = Brushes.Black,
                Foreground = Brushes.LimeGreen,
                Padding = new Thickness(5),
                Text = "等待代码执行..."
            };
            
            var outputScroll = new ScrollViewer { Content = _outputText };
            outputStack.Children.Add(outputScroll);
            outputBorder.Child = outputStack;

            Grid.SetColumn(outputBorder, 0);
            outputGrid.Children.Add(outputBorder);

            // 错误面板
            var errorBorder = new Border
            {
                BorderBrush = Brushes.Gray,
                BorderThickness = new Thickness(1),
                Margin = new Thickness(5, 0, 10, 10)
            };

            var errorStack = new StackPanel();
            errorStack.Children.Add(new TextBlock 
            { 
                Text = "❌ 错误信息", 
                Background = Brushes.LightCoral, 
                Padding = new Thickness(5),
                FontWeight = FontWeight.Bold
            });
            
            _errorText = new TextBlock
            {
                FontFamily = new FontFamily("Consolas"),
                FontSize = 12,
                Margin = new Thickness(5),
                Foreground = Brushes.Red,
                TextWrapping = TextWrapping.Wrap,
                Padding = new Thickness(5),
                Text = "无错误"
            };
            
            var errorScroll = new ScrollViewer { Content = _errorText };
            errorStack.Children.Add(errorScroll);
            errorBorder.Child = errorStack;

            Grid.SetColumn(errorBorder, 1);
            outputGrid.Children.Add(errorBorder);

            return outputGrid;
        }

        private async void RunButton_Click(object? sender, RoutedEventArgs? e)
        {
            _statusText.Text = "⚡ 正在执行Python代码...";
            _outputText.Text = "执行中...";
            _errorText.Text = "";

            try
            {
                var result = await _pythonExecutor.ExecuteCodeAsync(_codeEditor.Text);
                
                if (result.HasOutput)
                {
                    _outputText.Text = result.Output;
                }
                else
                {
                    _outputText.Text = "代码执行完成，无输出内容";
                }
                
                if (result.HasError)
                {
                    _errorText.Text = result.Error;
                }
                else
                {
                    _errorText.Text = "无错误";
                }

                var statusMessage = result.Success 
                    ? $"✅ 执行成功 ({result.ExecutionTime.TotalMilliseconds:F0}ms)"
                    : $"❌ 执行失败 (退出代码: {result.ExitCode})";
                
                _statusText.Text = statusMessage;
            }
            catch (Exception ex)
            {
                _errorText.Text = $"执行错误: {ex.Message}";
                _statusText.Text = "❌ 执行失败";
            }
        }

        // 公共属性
        public string Code
        {
            get => _codeEditor?.Text ?? "";
            set 
            { 
                if (_codeEditor != null) 
                {
                    _codeEditor.Text = value;
                    _codeEditor.Focus();
                }
            }
        }

        public bool IsReadOnly
        {
            get => _codeEditor?.IsReadOnly ?? false;
            set 
            { 
                if (_codeEditor != null) 
                {
                    _codeEditor.IsReadOnly = value;
                    _statusText.Text = value ? "🔒 编辑器为只读模式" : "✏️ 编辑器为可编辑模式";
                }
            }
        }

        public EditorSettings Settings => _settings;

        public async Task<ExecutionResult> ExecuteCodeAsync()
        {
            return await _pythonExecutor.ExecuteCodeAsync(_codeEditor.Text);
        }
    }
}
