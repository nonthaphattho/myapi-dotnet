namespace MyApi.DTOs.Vehicle;

public class VehicleListItemDto
{
    public string VehicleId { get; set; } = string.Empty;
    public string VehicleName { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string CreateDate { get; set; } = string.Empty;
    public string CreateBy { get; set; } = string.Empty;
    public string UpdateDate { get; set; } = "-";
    public string UpdateBy { get; set; } = "-";
}