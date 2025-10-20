using System.ComponentModel.DataAnnotations;

namespace RemoteChecker.Dtos
{
    /// <summary>
    /// 偏远地区查询请求DTO
    /// </summary>
    public class RemoteAreaRequestDto
    {
        /// <summary>
        /// 收货国家
        /// </summary>
        [Required(ErrorMessage = "收货国家不能为空")]
        public string ToCountry { get; set; } = string.Empty;

        /// <summary>
        /// 收货城市
        /// </summary>
        [Required(ErrorMessage = "收货城市不能为空")]
        public string ToCity { get; set; } = string.Empty;

        /// <summary>
        /// 收货邮编
        /// </summary>
        [Required(ErrorMessage = "收货邮编不能为空")]
        public string ToPostalCode { get; set; } = string.Empty;
    }
}