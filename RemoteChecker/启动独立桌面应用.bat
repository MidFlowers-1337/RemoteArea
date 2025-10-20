@echo off
echo 启动独立偏远地区查询桌面应用...
echo.

cd StandaloneRemoteChecker

echo 正在构建应用程序...
dotnet build

echo.
echo 正在启动独立桌面应用程序...
dotnet run

pause