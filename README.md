# Python代码编辑器模组

一个完整的Python代码编辑器组件，可以轻松嵌入到任何Avalonia UI项目中。

## 功能特性

- ✅ **完整的代码编辑器**：基于AvaloniaEdit，支持语法高亮、行号显示
- ✅ **Python代码执行**：直接运行Python代码，显示输出和错误信息
- ✅ **文件操作**：新建、打开、保存Python文件
- ✅ **查找替换**：支持代码查找和替换功能
- ✅ **状态显示**：实时显示光标位置和文件状态
- ✅ **模组化设计**：可以作为UserControl直接嵌入到现有项目

## 项目结构

```
PythonEditor/
├── PythonEditorModule/          # 核心模组（可重用）
│   ├── Controls/
│   │   ├── PythonEditorControl.axaml
│   │   └── PythonEditorControl.axaml.cs
│   ├── Models/
│   │   ├── ExecutionResult.cs
│   │   └── EditorSettings.cs
│   ├── Services/
│   │   └── PythonExecutor.cs
│   └── PythonEditorModule.csproj
├── PythonEditorDemo/            # 演示应用
│   ├── MainWindow.axaml
│   ├── MainWindow.axaml.cs
│   ├── App.axaml
│   ├── App.axaml.cs
│   ├── Program.cs
│   └── PythonEditorDemo.csproj
└── PythonEditor.sln
```

## 快速开始

### 1. 运行演示应用

```bash
# 克隆或下载项目
cd PythonEditor

# 构建并运行演示应用
dotnet build
dotnet run --project PythonEditorDemo
```

### 2. 集成到您的项目

#### 方法一：项目引用（推荐）

1. 将 `PythonEditorModule` 文件夹复制到您的解决方案中
2. 在您的项目文件中添加引用：

```xml
<ItemGroup>
  <ProjectReference Include="..\PythonEditorModule\PythonEditorModule.csproj" />
</ItemGroup>
```

#### 方法二：直接复制源码

将 `PythonEditorModule` 中的所有文件复制到您的项目中。

### 3. 在XAML中使用

```xml
<Window xmlns="https://github.com/avaloniaui"
        xmlns:controls="clr-namespace:PythonEditorModule.Controls;assembly=PythonEditorModule">
    
    <Grid>
        <!-- 直接嵌入Python编辑器 -->
        <controls:PythonEditorControl x:Name="PythonEditor"/>
    </Grid>
    
</Window>
```

### 4. 在代码中使用

```csharp
// 获取或设置代码内容
string code = PythonEditor.Code;
PythonEditor.Code = "print('Hello, World!')";

// 执行代码
var result = await PythonEditor.ExecuteCodeAsync();
if (result.Success)
{
    Console.WriteLine($"输出: {result.Output}");
}
else
{
    Console.WriteLine($"错误: {result.Error}");
}

// 监听事件
PythonEditor.CodeChanged += (sender, code) => {
    Console.WriteLine("代码已修改");
};
```

## API 参考

### PythonEditorControl 属性

| 属性 | 类型 | 描述 |
|------|------|------|
| `Code` | `string` | 获取或设置编辑器中的代码内容 |
| `IsReadOnly` | `bool` | 获取或设置编辑器是否为只读模式 |
| `Settings` | `EditorSettings` | 获取编辑器配置对象 |

### PythonEditorControl 方法

| 方法 | 返回类型 | 描述 |
|------|----------|------|
| `ExecuteCodeAsync()` | `Task<ExecutionResult>` | 异步执行当前代码 |

### PythonEditorControl 事件

| 事件 | 参数类型 | 描述 |
|------|----------|------|
| `CodeChanged` | `string` | 代码内容发生变化时触发 |
| `ExecutionCompleted` | `ExecutionResult` | 代码执行完成时触发 |
| `ErrorOccurred` | `string` | 发生错误时触发 |

### EditorSettings 配置

```csharp
var settings = PythonEditor.Settings;
settings.FontFamily = "Consolas";
settings.FontSize = 14;
settings.ShowLineNumbers = true;
settings.PythonPath = "python";  // Python解释器路径
```

## 系统要求

- .NET 6.0 或更高版本
- Windows x64（已测试）
- 系统已安装Python（可通过命令行访问）

## 依赖包

- Avalonia 11.0.10
- AvaloniaEdit 11.0.6

## 许可证

MIT License - 可自由使用和修改

## 贡献

欢迎提交Issue和Pull Request来改进这个项目。
