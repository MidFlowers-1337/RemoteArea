namespace RemoteChecker.Dtos
{
    /// <summary>
    /// FedEx API响应DTO
    /// </summary>
    public class FedexResponseDto
    {
        public int Code { get; set; }
        public string? Msg { get; set; }
        public FedexDataDto? Datas { get; set; }
    }

    public class FedexDataDto
    {
        public string? Mark { get; set; }
        public string? Data { get; set; }
    }
}