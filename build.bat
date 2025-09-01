@echo off
echo 正在构建Python编辑器项目...

echo.
echo 1. 清理项目...
dotnet clean

echo.
echo 2. 还原NuGet包...
dotnet restore

echo.
echo 3. 构建解决方案...
dotnet build --configuration Release

echo.
echo 4. 构建演示应用...
dotnet build PythonEditorDemo --configuration Release

echo.
echo 构建完成！
echo.
echo 运行演示应用：
echo dotnet run --project PythonEditorDemo
echo.
pause
