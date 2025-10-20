namespace RemoteChecker.Dtos
{
    /// <summary>
    /// 单个快递公司查询结果项
    /// </summary>
    public class RemoteCheckResultItem
    {
        /// <summary>
        /// 是否为偏远地区
        /// </summary>
        public bool? IsRemote { get; set; }

        /// <summary>
        /// 错误信息
        /// </summary>
        public string? ErrorMessage { get; set; }

        /// <summary>
        /// 错误类型
        /// </summary>
        public RemoteErrorType ErrorType { get; set; }

        /// <summary>
        /// 创建成功结果
        /// </summary>
        public static RemoteCheckResultItem Success(bool isRemote)
        {
            return new RemoteCheckResultItem
            {
                IsRemote = isRemote,
                ErrorType = RemoteErrorType.None
            };
        }

        /// <summary>
        /// 创建业务错误结果
        /// </summary>
        public static RemoteCheckResultItem BusinessError(string errorMessage)
        {
            return new RemoteCheckResultItem
            {
                ErrorMessage = errorMessage,
                ErrorType = RemoteErrorType.BusinessError
            };
        }

        /// <summary>
        /// 创建接口错误结果
        /// </summary>
        public static RemoteCheckResultItem ApiError(string errorMessage)
        {
            return new RemoteCheckResultItem
            {
                ErrorMessage = errorMessage,
                ErrorType = RemoteErrorType.ApiError
            };
        }
    }

    /// <summary>
    /// 错误类型枚举
    /// </summary>
    public enum RemoteErrorType
    {
        /// <summary>
        /// 无错误
        /// </summary>
        None,

        /// <summary>
        /// 业务错误（如邮编城市不正确）
        /// </summary>
        BusinessError,

        /// <summary>
        /// 接口错误（如网络异常、超时等）
        /// </summary>
        ApiError
    }
}