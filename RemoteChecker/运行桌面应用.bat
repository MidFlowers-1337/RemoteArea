@echo off
echo 正在启动偏远地区查询桌面应用程序...
echo.

echo 1. 检查.NET环境...
dotnet --version
if errorlevel 1 (
    echo 错误：未找到.NET SDK，请先安装.NET 8.0 SDK
    echo 下载地址：https://dotnet.microsoft.com/download
    pause
    exit /b 1
)

echo.
echo 2. 构建主项目...
dotnet build RemoteChecker.csproj --verbosity quiet
if errorlevel 1 (
    echo 构建主项目失败！
    pause
    exit /b 1
)

echo.
echo 3. 构建桌面应用程序...
dotnet build StandaloneRemoteChecker --verbosity quiet
if errorlevel 1 (
    echo 构建桌面应用程序失败！
    pause
    exit /b 1
)

echo.
echo 4. 启动桌面应用程序...
echo 正在启动偏远地区查询工具...
echo.

dotnet run --project StandaloneRemoteChecker

echo.
echo 应用程序已退出。
pause