# 快递地区查询系统设计文档

## 概述

在现有的公司数据库查询页面中添加官网API查询选项，让用户可以选择使用数据库查询或官网API实时查询。保持现有页面结构基本不变，通过选项卡或切换按钮的方式提供两种查询方式。

## 架构

### 整体架构
```
┌─────────────────┐    ┌─────────────────┐    ┌─────────────────┐
│   现有页面      │────│   路由控制器    │────│   数据源选择    │
│  + 选项卡切换   │    │                 │    │                 │
└─────────────────┘    └─────────────────┘    └─────────────────┘
                                                        │
                                               ┌─────────────────┐
                                               │   公司数据库    │
                                               │       OR        │
                                               │   官网API       │
                                               │ (DHL/UPS/FedEx) │
                                               └─────────────────┘
```

### 技术栈
- **后端**: 现有公司系统 + 新增RemoteAreaService
- **前端**: 现有页面 + 选项卡切换功能
- **数据源**: 公司数据库 OR 官网API (用户选择)
- **HTTP客户端**: HttpClient (仅用于官网API调用)
- **序列化**: Newtonsoft.Json
- **日志**: Microsoft.Extensions.Logging

## 组件和接口

### 1. 新增API服务
**新增**: `Controllers/RemoteAreaApiController.cs`
- 提供官网API查询端点
- 独立于现有数据库查询逻辑
- 使用现有的RemoteAreaService
- 返回标准化的查询结果

### 2. 前端界面扩展

#### 2.1 UI设计方案

**推荐方案: 查询方式选择器**
```
┌─────────────────────────────────────────────────────┐
│ 偏远地区查询                                        │
├─────────────────────────────────────────────────────┤
│ 查询方式: ○ 数据库查询  ● 官网API查询              │
├─────────────────────────────────────────────────────┤
│ 目的地: [美国 ▼]                                   │
│ 城市:   [NEW YORK ▼]                               │
│ 邮编:   [10002        ]                            │
│                                        [查询(S)]    │
├─────────────────────────────────────────────────────┤
│ 查询结果:                                          │
│ [DHL] [UPS] [FedEx] [TNT] 状态显示区域             │
└─────────────────────────────────────────────────────┘
```

**备选方案: 选项卡切换**
```
┌─────────────────────────────────────────────────────┐
│ [数据库查询] [官网API查询]                          │
├─────────────────────────────────────────────────────┤
│ 目的地: [美国 ▼]                                   │
│ 城市:   [NEW YORK ▼]                               │
│ 邮编:   [10002        ]                            │
│                                        [查询(S)]    │
├─────────────────────────────────────────────────────┤
│ 查询结果显示区域                                    │
└─────────────────────────────────────────────────────┘
```

#### 2.2 UI组件修改
- 保持现有的国家、城市、邮编选择器
- 添加查询方式选择控件
- 根据查询方式显示不同的结果格式
- 添加查询状态指示器（仅API查询需要）

#### 2.3 JavaScript功能扩展
- 添加查询方式切换逻辑
- 实现官网API调用功能
- 保持现有数据库查询功能不变
- 统一的错误处理和用户反馈

### 4. 数据服务扩展

#### 4.1 查询路由服务
**新增**: `Services/QueryRoutingService.cs`
- 根据用户选择路由到不同数据源
- 统一查询接口和结果格式
- 处理查询参数验证
- 提供查询性能监控

#### 4.2 统一响应DTO
**新增DTO**:
- `UnifiedQueryResultDto`: 统一的查询结果格式
- `QuerySourceDto`: 查询源信息
- `QueryMetadataDto`: 查询元数据（时间、来源等）

## 数据模型

### 1. 前端数据模型

```javascript
// 统一查询请求模型
const QueryRequest = {
    toCountry: string,
    toCity: string,
    toPostalCode: string,
    querySource: string  // 'database' | 'api'
}

// 统一查询结果模型
const QueryResult = {
    success: boolean,
    source: string,      // 'database' | 'api'
    timestamp: string,
    data: {
        dhlRemote: boolean,
        fedexRemote: boolean,
        upsRemote: boolean,
        tntRemote: boolean,
        errors: object
    },
    metadata: {
        queryTime: number,
        dataFreshness: string  // 'real-time' | 'cached'
    }
}
```

### 2. 后端数据模型扩展

```csharp
// 统一查询结果DTO
public class UnifiedRemoteCheckResultDto
{
    public bool Success { get; set; }
    public string Source { get; set; }  // "database" | "api"
    public DateTime Timestamp { get; set; }
    public RemoteCheckResultDto Data { get; set; }
    public QueryMetadata Metadata { get; set; }
    public string Message { get; set; }
}

// 查询元数据DTO
public class QueryMetadata
{
    public int QueryTimeMs { get; set; }
    public string DataFreshness { get; set; }  // "real-time" | "cached"
    public string Version { get; set; }
}

// 查询源选择DTO
public class QuerySourceRequest : RemoteAreaRequestDto
{
    public string QuerySource { get; set; }  // "database" | "api"
}
```

## 错误处理

### 1. 前端错误处理
- **网络错误**: 显示连接失败提示，提供重试选项
- **验证错误**: 实时表单验证，高亮错误字段
- **API错误**: 解析后端错误信息，友好展示给用户
- **超时处理**: 长时间查询显示进度，支持取消操作

### 2. 后端错误处理
- **参数验证**: 统一的模型验证和错误返回
- **业务异常**: 快递API调用失败的优雅处理
- **系统异常**: 全局异常过滤器，记录日志并返回友好错误
- **限流保护**: 防止频繁请求，保护外部API调用

### 3. 错误响应格式
```json
{
    "success": false,
    "message": "用户友好的错误信息",
    "errors": {
        "field": "具体字段错误"
    },
    "code": "ERROR_CODE"
}
```

## 测试策略

### 1. 单元测试
- **服务层测试**: RemoteAreaService的各种场景测试
- **控制器测试**: API端点的输入输出测试
- **验证逻辑测试**: 表单验证规则测试
- **错误处理测试**: 异常情况的处理验证

### 2. 集成测试
- **API集成测试**: 完整的请求-响应流程测试
- **外部服务测试**: 模拟快递API的集成测试
- **数据流测试**: 前后端数据传输的完整性测试

### 3. 前端测试
- **UI交互测试**: 表单操作和结果显示测试
- **响应式测试**: 不同屏幕尺寸的适配测试
- **浏览器兼容性测试**: 主流浏览器的功能验证
- **性能测试**: 页面加载和查询响应时间测试

### 4. 用户验收测试
- **功能完整性**: 所有需求功能的端到端验证
- **用户体验**: 界面友好性和操作流畅性测试
- **数据准确性**: 查询结果与实际快递政策的一致性验证
- **错误恢复**: 各种错误场景下的用户体验测试

## 部署和配置

### 1. 集成到现有系统
- **服务注册**: 将RemoteAreaService注册到现有DI容器
- **新增端点**: 添加官网API查询端点，不影响现有功能
- **前端扩展**: 在现有页面添加查询方式选择器

### 2. 配置管理
```json
{
    "RemoteAreaApiSettings": {
        "EnableApiQuery": true,
        "DefaultQuerySource": "database",
        "ApiTimeout": 30,
        "MaxConcurrentRequests": 10,
        "CacheExpiration": 300
    },
    "ExternalApis": {
        "DHL": { "Enabled": true, "Timeout": 10 },
        "UPS": { "Enabled": true, "Timeout": 10 },
        "FedEx": { "Enabled": true, "Timeout": 10 },
        "TNT": { "Enabled": true, "Timeout": 10 }
    }
}
```

### 3. 现有系统兼容性
- **零影响集成**: 现有数据库查询功能完全不变
- **可选功能**: 官网API查询作为额外选项提供
- **用户选择**: 用户可以选择使用哪种查询方式
- **渐进部署**: 可以先部署后端，再更新前端界面

## 性能考虑

### 1. 前端性能
- **资源优化**: CSS/JS文件压缩和合并
- **图片优化**: 快递公司Logo的WebP格式支持
- **缓存策略**: 浏览器缓存和本地存储利用
- **懒加载**: 非关键资源的延迟加载

### 2. 后端性能
- **并发查询**: 同时调用多个快递API，减少总响应时间
- **结果缓存**: 相同查询的结果缓存，避免重复API调用
- **连接池**: HttpClient连接复用，提高网络效率
- **异步处理**: 全异步API调用，提高并发处理能力

### 3. 数据库考虑（未来扩展）
- **查询历史**: 可选的查询记录存储
- **统计分析**: 查询频率和结果统计
- **用户偏好**: 常用地址的快速选择功能