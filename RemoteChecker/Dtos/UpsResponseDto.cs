using System.Collections.Generic;

namespace RemoteChecker.Dtos
{
    /// <summary>
    /// UPS API响应DTO
    /// </summary>
    public class UpsResponseDto
    {
        public int Code { get; set; }
        public string? Message { get; set; }
        public UpsDataDto? Data { get; set; }
    }

    public class UpsDataDto
    {
        public List<UpsQueryResultDto>? QueryResult { get; set; }
    }

    public class UpsQueryResultDto
    {
        public List<UpsItemizedChargeDto>? ItemizedChargesDisplay { get; set; }
    }

    public class UpsItemizedChargeDto
    {
        public string? Description { get; set; }
    }
}