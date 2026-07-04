namespace MyApi.DTOs.Vehicle;

public class CreateVehicleRequest
{
    public string VehicleName { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;

    // ต้องใช้ bool? เพื่อเช็กได้ว่าผู้ใช้ส่ง field นี้มาหรือไม่
    public bool? Status { get; set; }
}