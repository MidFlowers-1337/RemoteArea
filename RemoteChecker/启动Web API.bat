@echo off
echo 启动偏远地区查询Web API服务...
echo.

echo 正在构建Web API项目...
dotnet build RemoteChecker.csproj

echo.
echo 正在启动Web API服务...
echo 服务将在以下地址启动：
echo - HTTP: http://localhost:5000
echo - HTTPS: https://localhost:5001
echo.
echo API端点：
echo - POST /api/RemoteArea/check - 查询偏远地区
echo - GET /api/RemoteArea/health - 健康检查
echo.
echo 按 Ctrl+C 停止服务
echo.

dotnet run --project RemoteChecker.csproj

pause