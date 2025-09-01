using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Input;
using AvaloniaEdit;
using AvaloniaEdit.Document;

namespace PythonEditorModule.Services
{
    public class SimpleCompletionProvider
    {
        private static readonly string[] PythonKeywords = {
            "and", "as", "assert", "break", "class", "continue", "def", "del", "elif", "else",
            "except", "finally", "for", "from", "global", "if", "import", "in", "is",
            "lambda", "not", "or", "pass", "print", "raise", "return", "try", "while", "with",
            "yield", "True", "False", "None", "async", "await", "nonlocal"
        };

        private static readonly string[] PythonBuiltins = {
            "abs", "all", "any", "bin", "bool", "chr", "dict", "dir", "enumerate",
            "eval", "filter", "float", "format", "getattr", "globals", "hasattr", "hash",
            "help", "hex", "id", "input", "int", "isinstance", "iter", "len", "list",
            "locals", "map", "max", "min", "next", "object", "oct", "open", "ord",
            "pow", "print", "range", "repr", "reversed", "round", "set", "setattr",
            "slice", "sorted", "str", "sum", "super", "tuple", "type", "vars", "zip"
        };

        private static readonly Dictionary<string, string> CodeSnippets = new()
        {
            ["if"] = "if condition:\n    pass",
            ["for"] = "for item in iterable:\n    pass",
            ["while"] = "while condition:\n    pass",
            ["def"] = "def function_name():\n    pass",
            ["class"] = "class ClassName:\n    pass",
            ["try"] = "try:\n    pass\nexcept Exception as e:\n    pass",
            ["with"] = "with open('file.txt') as f:\n    pass",
            ["main"] = "if __name__ == '__main__':\n    pass"
        };

        public void SetupCompletion(TextEditor editor)
        {
            editor.TextArea.KeyDown += (sender, e) =>
            {
                // Ctrl+Space 触发补全
                if (e.Key == Key.Space && e.KeyModifiers == KeyModifiers.Control)
                {
                    ShowSimpleCompletion(editor);
                    e.Handled = true;
                }
                // Tab 键自动补全常用代码片段
                else if (e.Key == Key.Tab)
                {
                    if (TryExpandSnippet(editor))
                    {
                        e.Handled = true;
                    }
                }
            };
        }

        private void ShowSimpleCompletion(TextEditor editor)
        {
            var currentWord = GetCurrentWord(editor);
            if (string.IsNullOrEmpty(currentWord))
                return;

            var suggestions = new List<string>();

            // 添加匹配的关键字
            suggestions.AddRange(PythonKeywords.Where(k => 
                k.StartsWith(currentWord, StringComparison.OrdinalIgnoreCase)));

            // 添加匹配的内置函数
            suggestions.AddRange(PythonBuiltins.Where(b => 
                b.StartsWith(currentWord, StringComparison.OrdinalIgnoreCase)));

            if (suggestions.Count > 0)
            {
                // 简单的补全：替换当前单词为第一个建议
                var bestMatch = suggestions.OrderBy(s => s.Length).First();
                ReplaceCurrentWord(editor, bestMatch);
            }
        }

        private bool TryExpandSnippet(TextEditor editor)
        {
            var currentWord = GetCurrentWord(editor);
            if (CodeSnippets.TryGetValue(currentWord, out var snippet))
            {
                ReplaceCurrentWord(editor, snippet);
                return true;
            }
            return false;
        }

        private string GetCurrentWord(TextEditor editor)
        {
            var offset = editor.CaretOffset;
            var text = editor.Text;
            
            if (offset <= 0 || offset > text.Length)
                return string.Empty;

            var start = offset - 1;
            while (start >= 0 && (char.IsLetterOrDigit(text[start]) || text[start] == '_'))
            {
                start--;
            }
            start++;

            var end = offset;
            while (end < text.Length && (char.IsLetterOrDigit(text[end]) || text[end] == '_'))
            {
                end++;
            }

            if (start >= end)
                return string.Empty;

            return text.Substring(start, end - start);
        }

        private void ReplaceCurrentWord(TextEditor editor, string replacement)
        {
            var offset = editor.CaretOffset;
            var text = editor.Text;
            
            if (offset <= 0 || offset > text.Length)
                return;

            var start = offset - 1;
            while (start >= 0 && (char.IsLetterOrDigit(text[start]) || text[start] == '_'))
            {
                start--;
            }
            start++;

            var end = offset;
            while (end < text.Length && (char.IsLetterOrDigit(text[end]) || text[end] == '_'))
            {
                end++;
            }

            if (start < end)
            {
                editor.Document.Replace(start, end - start, replacement);
                
                // 如果是多行代码片段，设置光标到合适位置
                if (replacement.Contains('\n'))
                {
                    var lines = replacement.Split('\n');
                    if (lines.Length > 1)
                    {
                        // 将光标移动到第一行的末尾
                        editor.CaretOffset = start + lines[0].Length;
                    }
                }
            }
        }
    }
}
