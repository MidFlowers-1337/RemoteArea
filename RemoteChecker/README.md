# 偏远地区查询工具 (Remote Area Checker)

一个用于查询DHL、FedEx、UPS快递公司偏远地区状态的工具，支持Web API和WPF桌面应用程序两种使用方式。

## 功能特性

- 🚚 **多快递公司支持**：同时查询DHL、FedEx、UPS三家快递公司
- 🌐 **双模式运行**：支持Web API和桌面应用程序
- ⚡ **并行查询**：三家快递公司并行查询，提高效率
- 🎯 **实时反馈**：查询结果实时显示
- 🛡️ **错误处理**：完善的异常处理和超时机制
- 📱 **友好界面**：直观的WPF桌面界面

## 项目结构

```
RemoteChecker/
├── Controllers/           # Web API控制器
├── Dtos/                 # 数据传输对象
├── RemoteArea/           # 核心业务逻辑
├── StandaloneRemoteChecker/  # WPF桌面应用程序
├── Properties/           # 项目配置
└── Program.cs           # Web API入口点
```

## 快速开始

### 方式一：桌面应用程序（推荐）

1. 运行桌面应用程序
```bash
dotnet run --project StandaloneRemoteChecker
```

或者直接双击 `启动独立桌面应用.bat` 文件

> 💡 **推荐使用**：桌面应用程序提供友好的图形界面，无需启动Web服务。

### 方式二：Web API服务

如果需要集成到其他系统或提供HTTP接口：

1. 启动Web API服务
```bash
dotnet run
```

或者双击 `启动Web API.bat` 文件

2. 服务将在以下地址启动：
   - HTTP: http://localhost:5000
   - HTTPS: https://localhost:5001

## 使用说明

### 桌面应用程序使用

1. 启动应用程序后，在界面中输入：
   - 收货国家
   - 收货城市  
   - 收货邮编

2. 点击"查询"按钮

3. 等待查询结果，系统会实时显示每个快递公司的查询状态

### 可选：Web API使用

如果你需要Web API服务（比如集成到其他系统），可以运行：

```bash
dotnet run
```

然后访问API端点：
```bash
curl -X POST "http://localhost:5000/api/RemoteArea/check" \
     -H "Content-Type: application/json" \
     -d '{
       "toCountry": "US",
       "toCity": "New York", 
       "toPostalCode": "10001"
     }'
```

## 技术栈

- **.NET 6.0** - Web API框架
- **.NET 8.0** - WPF桌面应用程序
- **WPF** - 桌面应用程序界面
- **HttpClient** - HTTP请求处理
- **Newtonsoft.Json** - JSON序列化
- **Microsoft.Extensions.Logging** - 日志记录

## 支持的快递公司

| 快递公司 | API状态 | 查询内容 |
|---------|---------|----------|
| DHL | ✅ 支持 | 偏远地区附加费查询 |
| FedEx | ✅ 支持 | ODA(偏远地区配送)查询 |
| UPS | ✅ 支持 | 偏远地区附加费查询 |

## 开发环境要求

- .NET 6.0 SDK 或更高版本
- .NET 8.0 SDK（用于WPF应用程序）
- Visual Studio 2022 或 VS Code（可选）

## 贡献

欢迎提交Issue和Pull Request来改进这个项目！

## 许可证

本项目采用MIT许可证 - 查看 [LICENSE](LICENSE) 文件了解详情

## 更新日志

### v0.1.0 (2025-10-20)
- ✨ 初始版本发布
- ✅ 支持DHL、FedEx、UPS三家快递公司查询
- ✅ 提供Web API和WPF桌面应用程序
- ✅ 实现并行查询和实时结果反馈