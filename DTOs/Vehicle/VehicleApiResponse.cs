namespace MyApi.DTOs.Vehicle;

public class VehicleApiResponse
{
    public int StatusCode { get; set; }
    public string ServerTime { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}