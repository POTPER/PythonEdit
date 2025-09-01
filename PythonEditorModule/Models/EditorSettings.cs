namespace PythonEditorModule.Models
{
    public class EditorSettings
    {
        public string FontFamily { get; set; } = "Consolas";
        public double FontSize { get; set; } = 14;
        public bool ShowLineNumbers { get; set; } = true;
        public bool WordWrap { get; set; } = false;
        public bool ShowWhitespace { get; set; } = false;
        public bool EnableCodeFolding { get; set; } = true;
        public string PythonPath { get; set; } = "python";
        public string WorkingDirectory { get; set; } = string.Empty;
    }
}
