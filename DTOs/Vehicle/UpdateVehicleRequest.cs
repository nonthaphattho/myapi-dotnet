namespace MyApi.DTOs.Vehicle;

public class UpdateVehicleRequest
{
    public string VehicleId { get; set; } = string.Empty;
    public string VehicleName { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public bool Status { get; set; }
}