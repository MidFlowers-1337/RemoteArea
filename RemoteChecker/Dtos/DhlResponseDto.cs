using System.Collections.Generic;

namespace RemoteChecker.Dtos
{
    /// <summary>
    /// DHL API响应DTO
    /// </summary>
    public class DhlResponseDto
    {
        public DhlDataDto? Data { get; set; }
        public string? Message { get; set; }
    }

    public class DhlDataDto
    {
        public List<DhlListItemDto>? List { get; set; }
    }

    public class DhlListItemDto
    {
        public List<DhlServiceDto>? Service { get; set; }
    }

    public class DhlServiceDto
    {
        public List<DhlChargesDto>? Charges { get; set; }
    }

    public class DhlChargesDto
    {
        public List<DhlChargeDto>? Charge { get; set; }
    }

    public class DhlChargeDto
    {
        public string? ChargeType { get; set; }
    }
}