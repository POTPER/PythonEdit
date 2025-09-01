using System;
using System.IO;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using AvaloniaEdit;
using AvaloniaEdit.Highlighting;
using PythonEditorModule.Models;
using PythonEditorModule.Services;

namespace PythonEditorModule.Controls
{
    public class EditablePythonEditor : UserControl
    {
        private readonly EditorSettings _settings;
        private readonly PythonExecutor _pythonExecutor;
        private TextEditor _codeEditor = null!;
        private TextBlock _statusText = null!;
        private TextBlock _outputText = null!;
        private TextBlock _errorText = null!;
        private string? _currentFilePath;
        private bool _isModified;

        public EditablePythonEditor()
        {
            _settings = new EditorSettings();
            _pythonExecutor = new PythonExecutor(_settings);
            
            InitializeUI();
            
            // 确保在UI完全加载后初始化编辑器
            this.Loaded += (s, e) =>
            {
                InitializeEditor();
                // 延迟设置焦点，确保编辑器可以接收输入
                Avalonia.Threading.Dispatcher.UIThread.Post(() =>
                {
                    _codeEditor.Focus();
                    _codeEditor.TextArea.Focus();
                }, Avalonia.Threading.DispatcherPriority.Loaded);
            };
        }

        private void InitializeUI()
        {
            var mainGrid = new Grid();
            mainGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto)); // 工具栏
            mainGrid.RowDefinitions.Add(new RowDefinition(GridLength.Star)); // 编辑器
            mainGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto)); // 状态栏
            mainGrid.RowDefinitions.Add(new RowDefinition(new GridLength(200))); // 输出

            // 工具栏
            var toolbar = CreateToolbar();
            Grid.SetRow(toolbar, 0);
            mainGrid.Children.Add(toolbar);

            // 代码编辑器 - 专注于可编辑性
            _codeEditor = new TextEditor
            {
                FontFamily = new FontFamily("Consolas"),
                FontSize = 14,
                ShowLineNumbers = true,
                Background = Brushes.White,
                Foreground = Brushes.Black,
                Margin = new Thickness(5),
                // 明确设置为可编辑
                IsReadOnly = false,
                IsEnabled = true,
                Focusable = true,
                IsTabStop = true,
                // 设置文本换行
                WordWrap = false,
                // 设置滚动条
                VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto
            };

            var editorBorder = new Border
            {
                BorderBrush = Brushes.DarkGray,
                BorderThickness = new Thickness(2),
                Child = _codeEditor,
                Background = Brushes.White
            };

            Grid.SetRow(editorBorder, 1);
            mainGrid.Children.Add(editorBorder);

            // 状态栏
            _statusText = new TextBlock
            {
                Text = "Python编辑器就绪 - 点击编辑器开始输入代码",
                Background = Brushes.LightGray,
                Padding = new Thickness(5),
                FontWeight = FontWeight.Bold
            };

            Grid.SetRow(_statusText, 2);
            mainGrid.Children.Add(_statusText);

            // 输出面板
            var outputPanel = CreateOutputPanel();
            Grid.SetRow(outputPanel, 3);
            mainGrid.Children.Add(outputPanel);

            Content = mainGrid;
        }

        private StackPanel CreateToolbar()
        {
            var toolbar = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Background = Brushes.LightBlue,
                Spacing = 10,
                Margin = new Thickness(5),
                Height = 40
            };

            var runButton = new Button 
            { 
                Content = "▶ 运行代码", 
                Background = Brushes.Green, 
                Foreground = Brushes.White,
                Padding = new Thickness(15, 8),
                FontSize = 14,
                FontWeight = FontWeight.Bold
            };
            runButton.Click += RunButton_Click;

            var clearButton = new Button 
            { 
                Content = "🗑 清空代码", 
                Padding = new Thickness(15, 8),
                FontSize = 14
            };
            clearButton.Click += (s, e) => {
                _codeEditor.Text = "";
                _codeEditor.Focus();
            };

            var focusButton = new Button 
            { 
                Content = "🎯 聚焦编辑器", 
                Padding = new Thickness(15, 8),
                FontSize = 14
            };
            focusButton.Click += (s, e) => {
                _codeEditor.Focus();
                _codeEditor.TextArea.Focus();
                _statusText.Text = "编辑器已聚焦 - 现在可以输入代码";
            };

            toolbar.Children.Add(runButton);
            toolbar.Children.Add(clearButton);
            toolbar.Children.Add(focusButton);

            return toolbar;
        }

        private TabControl CreateOutputPanel()
        {
            var tabControl = new TabControl { Margin = new Thickness(5) };

            // 输出标签页
            var outputTab = new TabItem { Header = "输出结果" };
            _outputText = new TextBlock
            {
                FontFamily = new FontFamily("Consolas"),
                FontSize = 12,
                Margin = new Thickness(5),
                TextWrapping = TextWrapping.Wrap,
                Background = Brushes.Black,
                Foreground = Brushes.LimeGreen,
                Padding = new Thickness(10)
            };
            outputTab.Content = new ScrollViewer { Content = _outputText };

            // 错误标签页
            var errorTab = new TabItem { Header = "错误信息" };
            _errorText = new TextBlock
            {
                FontFamily = new FontFamily("Consolas"),
                FontSize = 12,
                Margin = new Thickness(5),
                Foreground = Brushes.Red,
                TextWrapping = TextWrapping.Wrap,
                Padding = new Thickness(10)
            };
            errorTab.Content = new ScrollViewer { Content = _errorText };

            tabControl.Items.Add(outputTab);
            tabControl.Items.Add(errorTab);

            return tabControl;
        }

        private void InitializeEditor()
        {
            // 设置测试代码
            _codeEditor.Text = @"# 可编辑的Python代码编辑器测试
# 请尝试编辑这些代码，测试编辑功能

print(""欢迎使用Python编辑器！"")
print(""请尝试编辑这段代码"")

# 测试基本功能
name = input(""请输入您的姓名: "")
print(f""你好, {name}!"")

# 测试数学运算
a = 10
b = 20
result = a + b
print(f""{a} + {b} = {result}"")

# 测试循环
print(""数字1到5:"")
for i in range(1, 6):
    print(f""数字: {i}"")

print(""编辑器测试完成！"")
";

            // 尝试设置语法高亮
            try
            {
                _codeEditor.SyntaxHighlighting = HighlightingManager.Instance.GetDefinition("Python");
                _statusText.Text = "Python语法高亮已启用 - 编辑器就绪";
            }
            catch (Exception ex)
            {
                _statusText.Text = $"语法高亮设置失败: {ex.Message} - 但编辑器仍可使用";
            }

            // 设置事件处理
            _codeEditor.TextChanged += (s, e) =>
            {
                _isModified = true;
                _statusText.Text = "代码已修改 - 可以继续编辑或点击运行";
            };

            // 添加键盘事件
            _codeEditor.KeyDown += (s, e) =>
            {
                if (e.Key == Key.F5)
                {
                    RunButton_Click(null, null);
                    e.Handled = true;
                }
            };

            // 添加鼠标点击事件
            _codeEditor.PointerPressed += (s, e) =>
            {
                _statusText.Text = "编辑器已激活 - 可以输入代码";
            };

            // 确保编辑器获得焦点
            _codeEditor.Focus();
        }

        private async void RunButton_Click(object? sender, RoutedEventArgs? e)
        {
            _statusText.Text = "正在执行Python代码...";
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
                    _statusText.Text = value ? "编辑器为只读模式" : "编辑器为可编辑模式";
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
