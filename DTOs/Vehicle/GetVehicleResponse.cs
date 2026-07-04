namespace MyApi.DTOs.Vehicle;

public class GetVehicleResponse
{
    public int StatusCode { get; set; }
    public string ServerTime { get; set; } = string.Empty;
    public List<VehicleListItemDto> Response { get; set; } = new();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalItem { get; set; }
}