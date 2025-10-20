using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using RemoteChecker.Dtos;

namespace RemoteChecker.RemoteArea
{
    /// <summary>
    /// 偏远地区查询服务实现
    /// </summary>
    public class RemoteAreaService : IRemoteAreaService
    {
        private readonly HttpClient _httpClient;                       // HttpClient 用于发送 HTTP 请求
        private readonly ILogger<RemoteAreaService> _logger;           // ILogger 用于记录日志和调试信息

        // 发货地信息（固定的邮编、城市、国家代码）
        private static readonly (string PostalCode, string City, string CountryCode) ShipFrom =
            ("518103", "SHENZHEN", "CN");

        private readonly List<IRemoteChecker> _checkers;               // 存储所有快递 Checker 实例（DHL、FedEx、UPS）

        // 默认业务错误提示信息
        private const string BusinessErrorMessage =
            "查询结果异常，建议您核对正确的邮编/城市后再查询，谢谢。";

        // 默认接口错误提示信息
        private const string ApiErrorMessage =
            "当前请求次数过多，请稍后再试。";

        /// <summary>
        /// 构造函数，注入 HttpClient 和 ILogger
        /// </summary>
        public RemoteAreaService(HttpClient httpClient, ILogger<RemoteAreaService> logger)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient)); // 如果未注入 HttpClient，则抛出异常
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));             // 如果未注入 ILogger，则抛出异常

            // 初始化 Checker 列表
            _checkers = new List<IRemoteChecker>
        {
            new DhlChecker(_httpClient, _logger),    // DHL Checker
            new FedexChecker(_httpClient, _logger),  // FedEx Checker
            new UpsChecker(_httpClient, _logger)     // UPS Checker
        };
        }

        /// <summary>
        /// 并行调用多个快递 Checker 查询偏远地区状态
        /// 每个 Checker 完成就回调前端
        /// </summary>
        public async Task<RemoteCheckResultDto> CheckRemoteAreaAsync(
            RemoteAreaRequestDto request,                        // 请求参数 DTO（收货地址、城市、邮编等）
            Action<string, RemoteCheckResultItem>? onResult = null) // 每个 Checker 完成时的回调
        {
            ArgumentNullException.ThrowIfNull(request); // 如果请求为空，则抛出异常

            var finalResult = new RemoteCheckResultDto();       // 创建总结果对象，用于汇总三个快递的结果

            // 并行执行每个 Checker 查询
            var tasks = _checkers.Select(checker => Task.Run(async () =>
            {
               

                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(8)); // 每个 Checker 设置独立 8 秒超时

                // 调用 SafeCheckAsync 捕获异常，保证每个 Checker 不会因异常终止
                var result = await SafeCheckAsync(
                    () => checker.CheckAsync(request, cts.Token), // 调用 Checker 的 CheckAsync
                    checker.Name);                                // 传入 Checker 名称用于日志记录

                // 根据 Checker 返回的 ErrorType 使用工厂方法生成标准 RemoteCheckResultItem
                result = result.ErrorType switch
                {
                    RemoteErrorType.None => RemoteCheckResultItem.Success(result.IsRemote ?? false),                 // 无错误
                    RemoteErrorType.BusinessError => RemoteCheckResultItem.BusinessError(result.ErrorMessage ?? BusinessErrorMessage), // 业务错误
                    _ => RemoteCheckResultItem.ApiError(result.ErrorMessage ?? ApiErrorMessage)                                 // 其他错误统一处理为接口错误
                };

                // 调用回调方法，把每个 Checker 的实时结果返回前端
                onResult?.Invoke(checker.Name, result);

                

                // 更新总结果对象，使用锁保证多线程安全
                lock (finalResult)
                {
                    switch (checker.Name)
                    {
                        case "DHL":
                            finalResult.DhlRemote = result.IsRemote;    // 保存 DHL 是否偏远地区
                            finalResult.DhlError = result.ErrorMessage; // 保存 DHL 错误信息
                            break;
                        case "FedEx":
                            finalResult.FedexRemote = result.IsRemote;    // 保存 FedEx 是否偏远地区
                            finalResult.FedexError = result.ErrorMessage; // 保存 FedEx 错误信息
                            break;
                        case "UPS":
                            finalResult.UpsRemote = result.IsRemote;    // 保存 UPS 是否偏远地区
                            finalResult.UpsError = result.ErrorMessage; // 保存 UPS 错误信息
                            break;
                    }
                }
            })).ToList(); // 转为 List，以便 Task.WhenAll 可以等待

            await Task.WhenAll(tasks); // 等待所有 Checker 完成

            return finalResult;         // 返回汇总结果
        }

        /// <summary>
        /// 安全调用包装：捕获异常
        /// </summary>
        private async Task<RemoteCheckResultItem> SafeCheckAsync(
            Func<Task<RemoteCheckResultItem>> func, // 要执行的异步方法
            string checkerName)                     // Checker 名称，用于日志
        {
            try
            {
                return await func(); // 执行传入的方法
            }
            catch (HttpRequestException ex) // 捕获网络异常
            {
                _logger.LogError(ex, $"[{checkerName}] 网络异常"); // 打印日志
                return RemoteCheckResultItem.ApiError("网络异常，请稍后重试"); // 返回接口错误
            }
            catch (TaskCanceledException ex) // 捕获超时异常
            {
                _logger.LogError(ex, $"[{checkerName}] 请求超时"); // 打印日志
                return RemoteCheckResultItem.ApiError("请求超时，请稍后重试"); // 返回接口错误
            }
            catch (Exception ex) // 捕获其他未知异常
            {
                _logger.LogError(ex, $"[{checkerName}] 未知异常"); // 打印日志
                return RemoteCheckResultItem.ApiError("系统错误，请联系管理员"); // 返回接口错误
            }
        }
    

    #region --- DHL Checker ---
    private class DhlChecker : IRemoteChecker
        {
            private readonly HttpClient _httpClient; //http实例
            private readonly ILogger _logger;      //ILooger实例
            public string Name => "DHL";          //快递标识

            public DhlChecker(HttpClient httpClient, ILogger logger)
            {
                _httpClient = httpClient;
                _logger = logger;
            }

            //执行查询
            public async Task<RemoteCheckResultItem> CheckAsync(RemoteAreaRequestDto dto, CancellationToken token)
            {
                //构造请求对象
                var payload = new
                {
                    menu2Id = 18,   
                    fromCountryName = "China",
                    fromCountryCode = ShipFrom.CountryCode,  //发货国家代码
                    fromCity = ShipFrom.City,               //发货城市
                    fromZipCode = ShipFrom.PostalCode,      //发货邮编
                    toCountryName = dto.ToCountry,          //收货国家
                    toCountryCode = dto.ToCountry,          //收货国家代码 
                    toCity = dto.ToCity,                   //收货城市
                    toZipCode = dto.ToPostalCode,         //收货城市邮编
                    sendDate = DateTime.Now.ToString("yyyy-MM-dd"),
                    expressType = "WPX",
                    declaredValue = "12",
                    declaredCurrencyCode = "USD",
                    totalPiece = 1,
                    list = new[] { new { weight = "1", length = "1", width = "1", height = "1" } }
                };

                try
                {   
                    //发送Post请求到DHL的Api 
                    var resp = await _httpClient.PostAsJsonAsync(
                        "https://www.5idhl.com/api/wiplus/base/mailing/queryFreightTime",
                        payload, token);

                    //获取原始响应字串
                    var rawJson = await resp.Content.ReadAsStringAsync(token);

                    //如果返回的不是Json 或者包含403 则返回异常
                    if (!rawJson.TrimStart().StartsWith("{") || rawJson.Contains("403 Forbidden"))
                        return RemoteCheckResultItem.ApiError(ApiErrorMessage); //返回接口错误

                    //Json反序列化成DTO对象
                    var json = JsonSerializer.Deserialize<DhlResponseDto>(
                        rawJson,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    //如果Data或List为空 则说明业务异常
                    if (json?.Data?.List == null || json.Data.List.Count == 0)
                        return RemoteCheckResultItem.BusinessError(json?.Message ?? BusinessErrorMessage);

                    //判断是否为偏远地区
                    bool isRemote = json.Data.List
                        .SelectMany(l => l.Service ?? new List<DhlServiceDto>())
                        .SelectMany(s => s.Charges ?? new List<DhlChargesDto>())
                        .SelectMany(c => c.Charge ?? new List<DhlChargeDto>())
                        .Any(ch => ch.ChargeType?.Contains("偏远地区") == true);

                    return RemoteCheckResultItem.Success(isRemote);
                }
                catch (JsonException ex)
                {
                    _logger.LogError(ex, "[DHL] JSON解析异常");
                    return RemoteCheckResultItem.ApiError(ApiErrorMessage);
                }
            }
        }
        #endregion

        #region --- FedEx Checker ---
        private class FedexChecker : IRemoteChecker
        {
            private readonly HttpClient _httpClient; // 用于发送 HTTP 请求的 HttpClient 实例
            private readonly ILogger _logger;         // 日志记录实例
            public string Name => "FedEx";            //快递公司标识 FedEx

            // 注入 HttpClient 和 ILogger
            public FedexChecker(HttpClient httpClient, ILogger logger)
            {
                _httpClient = httpClient; // 保存 HttpClient 实例
                _logger = logger;         // 保存 ILogger 实例
            }

            // 实现 IRemoteChecker 接口的检查方法
           
            public async Task<RemoteCheckResultItem> CheckAsync(RemoteAreaRequestDto dto, CancellationToken token)
            {
                // 构造请求负载（Payload），符合 FedEx 接口要求
                var payload = new { type = "POD", countryCode = dto.ToCountry, zipCode = dto.ToPostalCode, city = dto.ToCity };

                try
                {
                    // 异步发送 POST 请求，将 payload 以 JSON 形式发送给 FedEx 接口
                    var resp = await _httpClient.PostAsJsonAsync(
                        "https://cnwcweb.fedex.com.cn/wechatExper/odas/rate",
                        payload,
                        token);

                    // 读取接口返回的原始 JSON 字符串
                    var rawJson = await resp.Content.ReadAsStringAsync(token);

                    // 将 JSON 字符串反序列化为 FedexResponseDto 对象
                    var json = JsonSerializer.Deserialize<FedexResponseDto>(
                        rawJson,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }); // 忽略大小写

                    // 如果反序列化结果为空，说明接口返回异常
                    if (json == null) return RemoteCheckResultItem.ApiError(ApiErrorMessage);

                    // 如果接口 Code 不为 0，说明是业务错误（如城市/邮编不正确）
                    if (json.Code != 0) return RemoteCheckResultItem.BusinessError(json.Msg ?? BusinessErrorMessage);

                    // 如果 Datas 为 null，说明接口返回异常
                    if (json.Datas == null) return RemoteCheckResultItem.ApiError(ApiErrorMessage);

                    // 根据返回的 Mark 判断是否偏远地区
                    return json.Datas.Mark switch
                    {
                        "ODA" => RemoteCheckResultItem.Success(true),                       // ODA 表示偏远地区
                        "STANDARD_AREA" => RemoteCheckResultItem.Success(false),            // 标准地区
                        "CITY_ERROR" => RemoteCheckResultItem.BusinessError(
                                           json.Datas.Data ?? BusinessErrorMessage),        // 城市错误，业务异常
                        "ZIPCODE_ERROR" => RemoteCheckResultItem.BusinessError(
                                             json.Datas.Data ?? BusinessErrorMessage),     // 邮编错误，业务异常
                        _ => RemoteCheckResultItem.ApiError(ApiErrorMessage)                // 其他情况统一返回接口错误
                    };
                }
                catch (JsonException ex)
                {
                    // 捕获 JSON 解析异常并记录日志
                    _logger.LogError(ex, "[FedEx] JSON解析异常");

                    // 返回接口错误
                    return RemoteCheckResultItem.ApiError(ApiErrorMessage);
                }
            }
        }

        #endregion


        #region --- UPS Checker ---

        // 定义 UPS Checker 类，实现 IRemoteChecker 接口
        private class UpsChecker : IRemoteChecker
        {
            private readonly HttpClient _httpClient; // HttpClient 实例，用于发送 HTTP 请求
            private readonly ILogger _logger;         // ILogger 实例，用于记录日志
            public string Name => "UPS";              // 返回该 Checker 的名称为 "UPS"

            // 构造函数，注入 HttpClient 和 ILogger
            public UpsChecker(HttpClient httpClient, ILogger logger)
            {
                _httpClient = httpClient; // 注入 HttpClient
                _logger = logger;         // 注入 ILogger
            }

            // 实现 IRemoteChecker 的 CheckAsync 方法，用于查询单个地址是否为偏远地区
            public async Task<RemoteCheckResultItem> CheckAsync(RemoteAreaRequestDto dto, CancellationToken token)
            {
                // 构造请求对象 payload，符合 UPS API 的格式
                var payload = new
                {
                    ShipFrom = new { Address = new { PostalCode = ShipFrom.PostalCode, City = ShipFrom.City, CountryCode = ShipFrom.CountryCode } }, // 发货地址
                    Shipper = new { Address = new { } }, // 发货方信息（空对象）
                    ShipTo = new { Address = new { StateProvinceCode = "", PostalCode = dto.ToPostalCode, City = dto.ToCity, CountryCode = dto.ToCountry } }, // 收货地址
                    ShipmentTotalWeight = new { UnitOfMeasurement = new { Code = "KGS", Description = "Kilograms" }, Weight = "1" }, // 总重量
                    InvoiceLineTotal = new { CurrencyCode = "RMB", MonetaryValue = "1000" }, // 发票总额
                    ShipmentServiceOptions = new { DeliveryConfirmation = new { } }, // 额外服务选项
                    Package = new[] // 包裹信息列表
                    {
                new
                {
                    PackageWeight = new { UnitOfMeasurement = new { Code = "KGS", Description = "Kilograms" }, Weight = "1" }, // 包裹重量
                    PackagingType = new { Code = "02", Description = "Customer Packaging" } // 包装类型
                }
            }
                };

                try
                {
                    // 发送 POST 请求到 UPS API，附带 payload 和取消令牌
                    var resp = await _httpClient.PostAsJsonAsync("https://api-wechat.ups-cn.com.cn/api/v1/time-and-cost", payload, token);

                    // 获取响应内容的原始 JSON 字符串
                    var rawJson = await resp.Content.ReadAsStringAsync(token);

                    // 将 JSON 反序列化成 UPS 响应 DTO 对象
                    var json = JsonSerializer.Deserialize<UpsResponseDto>(rawJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    // 如果返回对象为空，则视为接口错误
                    if (json == null) return RemoteCheckResultItem.ApiError(ApiErrorMessage);

                    // 如果返回状态码不为 200，则视为业务错误
                    if (json.Code != 200) 
                    {
                        // 解码错误消息中的Unicode转义字符
                        var errorMessage = json.Message ?? BusinessErrorMessage;
                        errorMessage = System.Text.RegularExpressions.Regex.Unescape(errorMessage);
                        return RemoteCheckResultItem.BusinessError(errorMessage);
                    }

                    // 判断响应数据中是否包含"偏远地区"费用
                    bool isRemote = json.Data?.QueryResult?.SelectMany(q => q.ItemizedChargesDisplay ?? new List<UpsItemizedChargeDto>())
                        .Any(i => i.Description?.Contains("偏远地区") == true) ?? false;

                    // 返回查询结果
                    return RemoteCheckResultItem.Success(isRemote);
                }
                catch (JsonException ex) // 捕获 JSON 解析异常
                {
                    _logger.LogError(ex, "[UPS] JSON解析异常"); // 记录日志
                    return RemoteCheckResultItem.ApiError(ApiErrorMessage); // 返回接口错误
                }
            }
        }
        #endregion

    }
}