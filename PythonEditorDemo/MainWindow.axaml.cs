using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using PythonEditorModule.Controls;

namespace PythonEditorDemo
{
    public class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeUI();
        }

        private void InitializeUI()
        {
            Title = "Python代码编辑器演示";
            Width = 1200;
            Height = 800;
            MinWidth = 800;
            MinHeight = 600;

            var mainGrid = new Grid();
            mainGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            mainGrid.RowDefinitions.Add(new RowDefinition(GridLength.Star));

            // 标题栏
            var headerBorder = new Border
            {
                Background = Brushes.DarkBlue,
                Padding = new Thickness(10)
            };

            var headerPanel = new StackPanel();

            var titleText = new TextBlock
            {
                Text = "Python代码编辑器演示",
                FontSize = 18,
                FontWeight = FontWeight.Bold,
                Foreground = Brushes.White
            };

            var subtitleText = new TextBlock
            {
                Text = "这是一个完整的Python代码编辑器模组演示，可以直接嵌入到您的Avalonia项目中",
                FontSize = 12,
                Foreground = Brushes.LightGray
            };

            headerPanel.Children.Add(titleText);
            headerPanel.Children.Add(subtitleText);
            headerBorder.Child = headerPanel;

            Grid.SetRow(headerBorder, 0);
            mainGrid.Children.Add(headerBorder);

            // Python编辑器 - 使用VSCode风格版本
            var pythonEditor = new VSCodeStylePythonEditor();

            Grid.SetRow(pythonEditor, 1);
            mainGrid.Children.Add(pythonEditor);

            Content = mainGrid;
        }
    }
}
