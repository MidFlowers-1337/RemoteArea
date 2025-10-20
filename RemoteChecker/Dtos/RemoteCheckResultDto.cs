namespace RemoteChecker.Dtos
{
    /// <summary>
    /// 偏远地区查询结果DTO
    /// </summary>
    public class RemoteCheckResultDto
    {
        /// <summary>
        /// DHL是否为偏远地区
        /// </summary>
        public bool? DhlRemote { get; set; }

        /// <summary>
        /// DHL错误信息
        /// </summary>
        public string? DhlError { get; set; }

        /// <summary>
        /// FedEx是否为偏远地区
        /// </summary>
        public bool? FedexRemote { get; set; }

        /// <summary>
        /// FedEx错误信息
        /// </summary>
        public string? FedexError { get; set; }

        /// <summary>
        /// UPS是否为偏远地区
        /// </summary>
        public bool? UpsRemote { get; set; }

        /// <summary>
        /// UPS错误信息
        /// </summary>
        public string? UpsError { get; set; }
    }
}