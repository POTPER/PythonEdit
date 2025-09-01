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
using AvaloniaEdit.CodeCompletion;
using AvaloniaEdit.Highlighting;
using PythonEditorModule.Models;
using PythonEditorModule.Services;

namespace PythonEditorModule.Controls
{
    public class PythonEditorControl : UserControl
    {
        private readonly EditorSettings _settings;
        private readonly PythonExecutor _pythonExecutor;
        // private readonly PythonCompletionProvider _completionProvider;
        private string? _currentFilePath;
        private bool _isModified;
        private CompletionWindow? _completionWindow;

        // UI控件
        private TextEditor _codeEditor = null!;
        private TextBlock _statusText = null!;
        private TextBlock _positionText = null!;
        private TextBlock _outputText = null!;
        private TextBlock _errorText = null!;

        public PythonEditorControl()
        {
            _settings = new EditorSettings();
            _pythonExecutor = new PythonExecutor(_settings);
            // _completionProvider = new PythonCompletionProvider();

            InitializeUI();
            InitializeEditor();
            SetupEventHandlers();

            // 添加调试信息
            this.AttachedToVisualTree += (s, e) =>
            {
                System.Diagnostics.Debug.WriteLine($"PythonEditorControl Loaded. IsEnabled: {_codeEditor.IsEnabled}, IsReadOnly: {_codeEditor.IsReadOnly}, Focusable: {_codeEditor.Focusable}");
                _codeEditor.Focus();
            };
        }

        private void InitializeUI()
        {
            var mainGrid = new Grid();
            mainGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            mainGrid.RowDefinitions.Add(new RowDefinition(GridLength.Star));
            mainGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            mainGrid.RowDefinitions.Add(new RowDefinition(new GridLength(200)));

            // 工具栏
            var toolbar = CreateToolbar();
            Grid.SetRow(toolbar, 0);
            mainGrid.Children.Add(toolbar);

            // 代码编辑器 - 简化配置，专注于编辑功能
            _codeEditor = new TextEditor
            {
                FontFamily = new FontFamily("Consolas"),
                FontSize = 14,
                ShowLineNumbers = true,
                WordWrap = false,
                Background = Brushes.White,
                Foreground = Brushes.Black,
                IsReadOnly = false,
                IsEnabled = true,
                Focusable = true,

                IsTabStop = true,
                VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto,
                Margin = new Thickness(2)
            };

            var editorBorder = new Border
            {
                BorderBrush = Brushes.Gray,
                BorderThickness = new Thickness(1),
                Margin = new Thickness(5),
                Child = _codeEditor
            };
            Grid.SetRow(editorBorder, 1);
            mainGrid.Children.Add(editorBorder);

            // 状态栏
            var statusBar = CreateStatusBar();
            Grid.SetRow(statusBar, 2);
            mainGrid.Children.Add(statusBar);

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
                Margin = new Thickness(5),
                Spacing = 5
            };

            toolbar.Children.Add(CreateButton("新建", NewButton_Click));
            toolbar.Children.Add(CreateButton("打开", OpenButton_Click));
            toolbar.Children.Add(CreateButton("保存", SaveButton_Click));
            toolbar.Children.Add(CreateButton("另存为", SaveAsButton_Click));
            toolbar.Children.Add(new Separator());

            var runButton = CreateButton("▶ 运行", RunButton_Click);
            runButton.Background = Brushes.Green;
            runButton.Foreground = Brushes.White;
            toolbar.Children.Add(runButton);

            toolbar.Children.Add(new Separator());
            toolbar.Children.Add(CreateButton("查找", FindButton_Click));
            toolbar.Children.Add(CreateButton("替换", ReplaceButton_Click));

            return toolbar;
        }

        private Button CreateButton(string content, EventHandler<RoutedEventArgs> clickHandler)
        {
            var button = new Button { Content = content };
            button.Click += clickHandler;
            return button;
        }

        private Border CreateStatusBar()
        {
            var statusGrid = new Grid();

            _statusText = new TextBlock
            {
                Text = "就绪",
                Margin = new Thickness(5, 0),
                VerticalAlignment = VerticalAlignment.Center
            };

            _positionText = new TextBlock
            {
                Text = "行: 1, 列: 1",
                Margin = new Thickness(5, 0),
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Right
            };

            statusGrid.Children.Add(_statusText);
            statusGrid.Children.Add(_positionText);

            return new Border
            {
                Background = Brushes.LightGray,
                Height = 25,
                Child = statusGrid
            };
        }

        private Grid CreateOutputPanel()
        {
            var outputGrid = new Grid();
            outputGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            outputGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));

            // 输出面板
            var outputPanel = CreateOutputSection("输出", Brushes.LightBlue, out _outputText);
            Grid.SetColumn(outputPanel, 0);
            outputGrid.Children.Add(outputPanel);

            // 错误面板
            var errorPanel = CreateOutputSection("错误", Brushes.LightCoral, out _errorText);
            Grid.SetColumn(errorPanel, 1);
            outputGrid.Children.Add(errorPanel);

            return outputGrid;
        }

        private Border CreateOutputSection(string title, IBrush headerBrush, out TextBlock textBlock)
        {
            var grid = new Grid();
            grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            grid.RowDefinitions.Add(new RowDefinition(GridLength.Star));

            var header = new TextBlock
            {
                Text = title,
                Background = headerBrush,
                Padding = new Thickness(5)
            };
            Grid.SetRow(header, 0);
            grid.Children.Add(header);

            textBlock = new TextBlock
            {
                FontFamily = new FontFamily("Consolas"),
                FontSize = 12,
                Margin = new Thickness(5),
                TextWrapping = TextWrapping.Wrap,
                Foreground = title == "错误" ? Brushes.Red : Brushes.Black
            };

            var scrollViewer = new ScrollViewer { Content = textBlock };
            Grid.SetRow(scrollViewer, 1);
            grid.Children.Add(scrollViewer);

            return new Border
            {
                BorderBrush = Brushes.Gray,
                BorderThickness = new Thickness(1),
                Margin = new Thickness(5, 0, 5, 5),
                Child = grid
            };
        }

        private void InitializeEditor()
        {
            // 先设置基本属性
            _codeEditor.IsReadOnly = false;
            _codeEditor.IsEnabled = true;
            _codeEditor.Focusable = true;

            // 配置Python语法高亮
            try
            {
                _codeEditor.SyntaxHighlighting = HighlightingManager.Instance.GetDefinition("Python");
            }
            catch
            {
                // 如果语法高亮失败，继续使用基本编辑器
            }

            // 应用设置
            _codeEditor.FontFamily = new FontFamily(_settings.FontFamily);
            _codeEditor.FontSize = _settings.FontSize;
            _codeEditor.ShowLineNumbers = _settings.ShowLineNumbers;
            _codeEditor.WordWrap = _settings.WordWrap;

            // 设置默认代码
            _codeEditor.Text = "# Python代码编辑器 - 测试编辑功能\n# 请尝试在这里输入代码\n\nprint(\"Hello, Python!\")\n\n# 如果您能看到光标并且可以编辑，说明修复成功！\n";

            // 延迟设置焦点
            Avalonia.Threading.Dispatcher.UIThread.Post(() =>
            {
                _codeEditor.Focus();
                _codeEditor.CaretOffset = _codeEditor.Text.Length;
            }, Avalonia.Threading.DispatcherPriority.Loaded);
        }

        private void SetupEventHandlers()
        {
            // 简化事件处理，先确保基本编辑功能正常
            _codeEditor.TextChanged += (s, e) =>
            {
                _isModified = true;
                UpdateStatus();
            };

            _codeEditor.TextArea.Caret.PositionChanged += (s, e) =>
            {
                UpdateCaretPosition();
            };

            // 暂时注释掉自动补全事件，专注于基本编辑功能
            // _codeEditor.TextArea.KeyDown += OnTextAreaKeyDown;
            // _codeEditor.TextArea.TextEntering += OnTextAreaTextEntering;
            // _codeEditor.TextArea.TextEntered += OnTextAreaTextEntered;
        }

        private void UpdateStatus()
        {
            var status = _isModified ? "已修改" : "就绪";
            if (!string.IsNullOrEmpty(_currentFilePath))
            {
                status += $" - {Path.GetFileName(_currentFilePath)}";
            }
            _statusText.Text = status;
        }

        private void UpdateCaretPosition()
        {
            var line = _codeEditor.TextArea.Caret.Line;
            var column = _codeEditor.TextArea.Caret.Column;
            _positionText.Text = $"行: {line}, 列: {column}";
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

        /*
        private void OnTextAreaKeyDown(object? sender, KeyEventArgs e)
        {
            // 自动补全功能暂时禁用
        }

        private void OnTextAreaTextEntering(object? sender, TextInputEventArgs e)
        {
            // 自动补全功能暂时禁用
        }

        private void OnTextAreaTextEntered(object? sender, TextInputEventArgs e)
        {
            // 自动补全功能暂时禁用
        }
        */

        /*
        private void ShowCompletionWindow()
        {
            // 自动补全功能暂时禁用
        }
        */

        // 事件处理器
        private void NewButton_Click(object? sender, RoutedEventArgs e)
        {
            if (_isModified)
            {
                // 这里应该显示保存确认对话框，简化处理
            }
            
            _codeEditor.Text = "";
            _currentFilePath = null;
            _isModified = false;
            UpdateStatus();
        }

        private async void OpenButton_Click(object? sender, RoutedEventArgs e)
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
                UpdateStatus();
            }
        }

        private async void SaveButton_Click(object? sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_currentFilePath))
            {
                await SaveAsAsync();
            }
            else
            {
                await SaveCurrentFileAsync();
            }
        }

        private async void SaveAsButton_Click(object? sender, RoutedEventArgs e)
        {
            await SaveAsAsync();
        }

        private async Task SaveAsAsync()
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
                await File.WriteAllTextAsync(filePath, _codeEditor.Text);
                _currentFilePath = filePath;
                _isModified = false;
                UpdateStatus();
            }
        }

        private async Task SaveCurrentFileAsync()
        {
            if (!string.IsNullOrEmpty(_currentFilePath))
            {
                await File.WriteAllTextAsync(_currentFilePath, _codeEditor.Text);
                _isModified = false;
                UpdateStatus();
            }
        }

        private async void RunButton_Click(object? sender, RoutedEventArgs e)
        {
            _statusText.Text = "正在执行...";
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

        private void FindButton_Click(object? sender, RoutedEventArgs e)
        {
            // 简化的查找功能 - 在实际项目中应该实现查找对话框
            _codeEditor.TextArea.Focus();
        }

        private void ReplaceButton_Click(object? sender, RoutedEventArgs e)
        {
            // 简化的替换功能 - 在实际项目中应该实现替换对话框
            _codeEditor.TextArea.Focus();
        }

        // 公共属性和方法供外部使用
        public string Code
        {
            get => _codeEditor.Text;
            set => _codeEditor.Text = value;
        }

        public bool IsReadOnly
        {
            get => _codeEditor.IsReadOnly;
            set => _codeEditor.IsReadOnly = value;
        }

        public EditorSettings Settings => _settings;

        public event EventHandler<string>? CodeChanged;
        public event EventHandler<ExecutionResult>? ExecutionCompleted;
        public event EventHandler<string>? ErrorOccurred;

        public async Task<ExecutionResult> ExecuteCodeAsync()
        {
            return await _pythonExecutor.ExecuteCodeAsync(_codeEditor.Text);
        }
    }
}
