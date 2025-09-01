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
    public class VSCodeStylePythonEditor : UserControl
    {
        private readonly EditorSettings _settings;
        private readonly PythonExecutor _pythonExecutor;
        private TextBox _codeEditor = null!;
        private TextBlock _statusText = null!;
        private TextBox _outputText = null!;
        private TextBox _errorText = null!;
        private TextBox _lineNumberText = null!;

        // VSCode 颜色主题
        private static readonly IBrush VSCodeDarkBackground = new SolidColorBrush(Color.FromRgb(30, 30, 30));
        private static readonly IBrush VSCodeSidebarBackground = new SolidColorBrush(Color.FromRgb(37, 37, 38));
        private static readonly IBrush VSCodeEditorBackground = new SolidColorBrush(Color.FromRgb(30, 30, 30));
        private static readonly IBrush VSCodeTextColor = new SolidColorBrush(Color.FromRgb(212, 212, 212));
        private static readonly IBrush VSCodeAccentBlue = new SolidColorBrush(Color.FromRgb(0, 122, 204));
        private static readonly IBrush VSCodeStatusBarBackground = new SolidColorBrush(Color.FromRgb(0, 122, 204));
        private static readonly IBrush VSCodeTabBackground = new SolidColorBrush(Color.FromRgb(45, 45, 45));
        private static readonly IBrush VSCodeBorderColor = new SolidColorBrush(Color.FromRgb(60, 60, 60));
        private static readonly IBrush VSCodeGreenButton = new SolidColorBrush(Color.FromRgb(22, 160, 133));
        private static readonly IBrush VSCodeOrangeButton = new SolidColorBrush(Color.FromRgb(230, 126, 34));

        public VSCodeStylePythonEditor()
        {
            _settings = new EditorSettings();
            _pythonExecutor = new PythonExecutor(_settings);
            
            InitializeUI();
        }

        private void InitializeUI()
        {
            // 主容器 - VSCode 深色背景
            Background = VSCodeDarkBackground;

            var mainGrid = new Grid();
            mainGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto)); // 标题栏
            mainGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto)); // 工具栏
            mainGrid.RowDefinitions.Add(new RowDefinition(GridLength.Star)); // 编辑器区域
            mainGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto)); // 状态栏
            mainGrid.RowDefinitions.Add(new RowDefinition(new GridLength(200))); // 终端面板

            // VSCode 风格标题栏
            var titleBar = CreateVSCodeTitleBar();
            Grid.SetRow(titleBar, 0);
            mainGrid.Children.Add(titleBar);

            // VSCode 风格工具栏
            var toolbar = CreateVSCodeToolbar();
            Grid.SetRow(toolbar, 1);
            mainGrid.Children.Add(toolbar);

            // VSCode 风格编辑器区域
            var editorArea = CreateVSCodeEditorArea();
            Grid.SetRow(editorArea, 2);
            mainGrid.Children.Add(editorArea);

            // VSCode 风格状态栏
            var statusBar = CreateVSCodeStatusBar();
            Grid.SetRow(statusBar, 3);
            mainGrid.Children.Add(statusBar);

            // VSCode 风格终端面板
            var terminalPanel = CreateVSCodeTerminalPanel();
            Grid.SetRow(terminalPanel, 4);
            mainGrid.Children.Add(terminalPanel);

            Content = mainGrid;

            // 设置事件处理
            SetupEventHandlers();
        }

        private Border CreateVSCodeTitleBar()
        {
            var titleBar = new Border
            {
                Background = VSCodeSidebarBackground,
                Height = 35,
                BorderBrush = VSCodeBorderColor,
                BorderThickness = new Thickness(0, 0, 0, 1)
            };

            var titleGrid = new Grid();
            titleGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
            titleGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            titleGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));

            // VSCode 图标和标题
            var titleStack = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(10, 0)
            };

            var icon = new TextBlock
            {
                Text = "🐍",
                FontSize = 16,
                Foreground = VSCodeAccentBlue,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 8, 0)
            };

            var title = new TextBlock
            {
                Text = "Python Editor - VSCode Style",
                FontSize = 13,
                Foreground = VSCodeTextColor,
                VerticalAlignment = VerticalAlignment.Center,
                FontWeight = FontWeight.Normal
            };

            titleStack.Children.Add(icon);
            titleStack.Children.Add(title);

            // 窗口控制按钮（装饰性）
            var windowControls = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 10, 0)
            };

            var minimizeBtn = CreateWindowControlButton("−");
            var maximizeBtn = CreateWindowControlButton("□");
            var closeBtn = CreateWindowControlButton("×");

            windowControls.Children.Add(minimizeBtn);
            windowControls.Children.Add(maximizeBtn);
            windowControls.Children.Add(closeBtn);

            Grid.SetColumn(titleStack, 0);
            Grid.SetColumn(windowControls, 2);
            titleGrid.Children.Add(titleStack);
            titleGrid.Children.Add(windowControls);

            titleBar.Child = titleGrid;
            return titleBar;
        }

        private Button CreateWindowControlButton(string symbol)
        {
            return new Button
            {
                Content = symbol,
                Width = 45,
                Height = 30,
                Background = Brushes.Transparent,
                Foreground = VSCodeTextColor,
                BorderThickness = new Thickness(0),
                FontSize = 14,
                HorizontalContentAlignment = HorizontalAlignment.Center,
                VerticalContentAlignment = VerticalAlignment.Center
            };
        }

        private Border CreateVSCodeToolbar()
        {
            var toolbar = new Border
            {
                Background = VSCodeTabBackground,
                Height = 40,
                BorderBrush = VSCodeBorderColor,
                BorderThickness = new Thickness(0, 0, 0, 1)
            };

            var toolbarStack = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(15, 0)
            };

            // 运行按钮 - VSCode 绿色
            var runButton = new Button
            {
                Content = "▶ Run",
                Background = VSCodeGreenButton,
                Foreground = Brushes.White,
                BorderThickness = new Thickness(0),
                Padding = new Thickness(15, 8),
                Margin = new Thickness(0, 0, 10, 0),
                FontSize = 13,
                FontWeight = FontWeight.Medium,
                CornerRadius = new CornerRadius(3)
            };
            runButton.Click += RunButton_Click;

            // 清空按钮
            var clearButton = new Button
            {
                Content = "🗑 Clear",
                Background = VSCodeOrangeButton,
                Foreground = Brushes.White,
                BorderThickness = new Thickness(0),
                Padding = new Thickness(15, 8),
                Margin = new Thickness(0, 0, 10, 0),
                FontSize = 13,
                CornerRadius = new CornerRadius(3)
            };
            clearButton.Click += (s, e) => {
                _codeEditor.Text = "";
                _codeEditor.Focus();
                UpdateLineNumbers();
            };

            // 格式化按钮
            var formatButton = new Button
            {
                Content = "✨ Format",
                Background = VSCodeAccentBlue,
                Foreground = Brushes.White,
                BorderThickness = new Thickness(0),
                Padding = new Thickness(15, 8),
                FontSize = 13,
                CornerRadius = new CornerRadius(3)
            };

            toolbarStack.Children.Add(runButton);
            toolbarStack.Children.Add(clearButton);
            toolbarStack.Children.Add(formatButton);

            toolbar.Child = toolbarStack;
            return toolbar;
        }

        private Grid CreateVSCodeEditorArea()
        {
            var editorGrid = new Grid();
            editorGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto)); // 行号
            editorGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star)); // 编辑器

            // 行号区域
            var lineNumberBorder = new Border
            {
                Background = VSCodeSidebarBackground,
                BorderBrush = VSCodeBorderColor,
                BorderThickness = new Thickness(0, 0, 1, 0),
                Width = 60
            };

            _lineNumberText = new TextBox
            {
                Background = VSCodeSidebarBackground,
                Foreground = new SolidColorBrush(Color.FromRgb(133, 133, 133)),
                FontFamily = new FontFamily("Consolas"),
                FontSize = 14,
                IsReadOnly = true,
                BorderThickness = new Thickness(0),
                Padding = new Thickness(10, 10, 5, 10),
                TextAlignment = TextAlignment.Right,
                VerticalAlignment = VerticalAlignment.Stretch,
                Text = "1\n2\n3\n4\n5\n6\n7\n8\n9\n10\n11\n12\n13\n14\n15\n16\n17\n18\n19\n20"
            };

            lineNumberBorder.Child = _lineNumberText;

            // 代码编辑器 - VSCode 风格
            _codeEditor = new TextBox
            {
                FontFamily = new FontFamily("Consolas"),
                FontSize = 14,
                Background = VSCodeEditorBackground,
                Foreground = VSCodeTextColor,
                BorderThickness = new Thickness(0),
                Padding = new Thickness(15, 10),
                AcceptsReturn = true,
                AcceptsTab = true,
                TextWrapping = TextWrapping.NoWrap,
                VerticalAlignment = VerticalAlignment.Stretch,
                Text = @"# VSCode Style Python Editor
# Welcome to the modern Python development environment
# Press F5 to run your code

import os
import sys
from datetime import datetime

def main():
    print(""🐍 Welcome to VSCode Style Python Editor!"")
    print(f""📅 Current time: {datetime.now()}"")
    print(f""🔧 Python version: {sys.version}"")
    print(f""📁 Working directory: {os.getcwd()}"")
    
    # Demo functionality
    numbers = [1, 2, 3, 4, 5]
    result = sum(numbers)
    print(f""📊 Numbers: {numbers}"")
    print(f""➕ Sum: {result}"")
    
    # Loop demonstration
    print(""⏰ Countdown:"")
    for i in range(5, 0, -1):
        print(f""  {i}..."")
    print(""🚀 Launch!"")

if __name__ == ""__main__"":
    main()
"
            };

            var editorScrollViewer = new ScrollViewer
            {
                Content = _codeEditor,
                VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto
            };

            Grid.SetColumn(lineNumberBorder, 0);
            Grid.SetColumn(editorScrollViewer, 1);
            editorGrid.Children.Add(lineNumberBorder);
            editorGrid.Children.Add(editorScrollViewer);

            return editorGrid;
        }

        private Border CreateVSCodeStatusBar()
        {
            var statusBar = new Border
            {
                Background = VSCodeStatusBarBackground,
                Height = 25
            };

            var statusGrid = new Grid();
            statusGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            statusGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));

            _statusText = new TextBlock
            {
                Text = "🚀 VSCode Style Python Editor Ready",
                Foreground = Brushes.White,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(15, 0),
                FontSize = 12
            };

            var statusInfo = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 15, 0)
            };

            var pythonInfo = new TextBlock
            {
                Text = "🐍 Python",
                Foreground = Brushes.White,
                FontSize = 12,
                Margin = new Thickness(0, 0, 15, 0)
            };

            var lineInfo = new TextBlock
            {
                Text = "Ln 1, Col 1",
                Foreground = Brushes.White,
                FontSize = 12
            };

            statusInfo.Children.Add(pythonInfo);
            statusInfo.Children.Add(lineInfo);

            Grid.SetColumn(_statusText, 0);
            Grid.SetColumn(statusInfo, 1);
            statusGrid.Children.Add(_statusText);
            statusGrid.Children.Add(statusInfo);

            statusBar.Child = statusGrid;
            return statusBar;
        }

        private Border CreateVSCodeTerminalPanel()
        {
            var terminalPanel = new Border
            {
                Background = VSCodeDarkBackground,
                BorderBrush = VSCodeBorderColor,
                BorderThickness = new Thickness(0, 1, 0, 0)
            };

            var terminalGrid = new Grid();
            terminalGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto)); // 标签栏
            terminalGrid.RowDefinitions.Add(new RowDefinition(GridLength.Star)); // 内容

            // 终端标签栏
            var tabBar = new Border
            {
                Background = VSCodeTabBackground,
                Height = 35,
                BorderBrush = VSCodeBorderColor,
                BorderThickness = new Thickness(0, 0, 0, 1)
            };

            var tabStack = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(15, 0)
            };

            var outputTab = CreateTerminalTab("📤 OUTPUT", true);
            var problemsTab = CreateTerminalTab("❌ PROBLEMS", false);
            var terminalTab = CreateTerminalTab("💻 TERMINAL", false);

            tabStack.Children.Add(outputTab);
            tabStack.Children.Add(problemsTab);
            tabStack.Children.Add(terminalTab);

            tabBar.Child = tabStack;

            // 终端内容区域
            var contentGrid = new Grid();
            contentGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            contentGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));

            // 输出面板
            var outputBorder = new Border
            {
                Background = VSCodeEditorBackground,
                BorderBrush = VSCodeBorderColor,
                BorderThickness = new Thickness(0, 0, 1, 0),
                Margin = new Thickness(0, 0, 1, 0)
            };

            var outputScrollViewer = new ScrollViewer();
            _outputText = new TextBox
            {
                Background = VSCodeEditorBackground,
                Foreground = new SolidColorBrush(Color.FromRgb(156, 220, 254)),
                FontFamily = new FontFamily("Consolas"),
                FontSize = 12,
                IsReadOnly = true,
                BorderThickness = new Thickness(0),
                Padding = new Thickness(15),
                TextWrapping = TextWrapping.Wrap,
                Text = "Waiting for code execution...\nPress F5 or click Run to execute Python code."
            };
            outputScrollViewer.Content = _outputText;
            outputBorder.Child = outputScrollViewer;

            // 错误面板
            var errorBorder = new Border
            {
                Background = VSCodeEditorBackground
            };

            var errorScrollViewer = new ScrollViewer();
            _errorText = new TextBox
            {
                Background = VSCodeEditorBackground,
                Foreground = new SolidColorBrush(Color.FromRgb(244, 71, 71)),
                FontFamily = new FontFamily("Consolas"),
                FontSize = 12,
                IsReadOnly = true,
                BorderThickness = new Thickness(0),
                Padding = new Thickness(15),
                TextWrapping = TextWrapping.Wrap,
                Text = "No errors"
            };
            errorScrollViewer.Content = _errorText;
            errorBorder.Child = errorScrollViewer;

            Grid.SetColumn(outputBorder, 0);
            Grid.SetColumn(errorBorder, 1);
            contentGrid.Children.Add(outputBorder);
            contentGrid.Children.Add(errorBorder);

            Grid.SetRow(tabBar, 0);
            Grid.SetRow(contentGrid, 1);
            terminalGrid.Children.Add(tabBar);
            terminalGrid.Children.Add(contentGrid);

            terminalPanel.Child = terminalGrid;
            return terminalPanel;
        }

        private Button CreateTerminalTab(string text, bool isActive)
        {
            return new Button
            {
                Content = text,
                Background = isActive ? VSCodeAccentBlue : Brushes.Transparent,
                Foreground = isActive ? Brushes.White : VSCodeTextColor,
                BorderThickness = new Thickness(0),
                Padding = new Thickness(15, 8),
                Margin = new Thickness(0, 0, 5, 0),
                FontSize = 11,
                FontWeight = isActive ? FontWeight.Medium : FontWeight.Normal
            };
        }

        private void SetupEventHandlers()
        {
            // 文本变化事件
            _codeEditor.TextChanged += (s, e) =>
            {
                _statusText.Text = "📝 Code modified - Ready to run";
                UpdateLineNumbers();
            };

            // 获得焦点事件
            _codeEditor.GotFocus += (s, e) =>
            {
                _statusText.Text = "✏️ Editor focused - Start coding";
            };

            // 键盘事件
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
                UpdateLineNumbers();
                _statusText.Text = "🚀 VSCode Style Python Editor Ready";
            };
        }

        private void UpdateLineNumbers()
        {
            if (_codeEditor?.Text == null) return;

            var lines = _codeEditor.Text.Split('\n');
            var lineNumbers = "";
            for (int i = 1; i <= Math.Max(lines.Length, 20); i++)
            {
                lineNumbers += i.ToString() + (i < Math.Max(lines.Length, 20) ? "\n" : "");
            }
            _lineNumberText.Text = lineNumbers;
        }

        private async void RunButton_Click(object? sender, RoutedEventArgs? e)
        {
            _statusText.Text = "⚡ Executing Python code...";
            _outputText.Text = "🔄 Running...\n";
            _errorText.Text = "";

            try
            {
                var result = await _pythonExecutor.ExecuteCodeAsync(_codeEditor.Text);

                if (result.HasOutput)
                {
                    _outputText.Text = $"✅ Execution completed:\n\n{result.Output}";
                }
                else
                {
                    _outputText.Text = "✅ Code executed successfully with no output.";
                }

                if (result.HasError)
                {
                    _errorText.Text = $"❌ Error occurred:\n\n{result.Error}";
                }
                else
                {
                    _errorText.Text = "✅ No errors";
                }

                var statusMessage = result.Success
                    ? $"✅ Execution completed ({result.ExecutionTime.TotalMilliseconds:F0}ms)"
                    : $"❌ Execution failed (Exit code: {result.ExitCode})";

                _statusText.Text = statusMessage;
            }
            catch (Exception ex)
            {
                _errorText.Text = $"❌ Execution error:\n\n{ex.Message}";
                _statusText.Text = "❌ Execution failed";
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
                    UpdateLineNumbers();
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
                    _statusText.Text = value ? "🔒 Editor is read-only" : "✏️ Editor is editable";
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
