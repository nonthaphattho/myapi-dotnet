using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyApi.Models;

[Table("tb_vbs_vehicles")]
public class Vehicle
{
    [Key]
    [Column("vehicle_id")]
    public string VehicleId { get; set; } = string.Empty;

    [Column("vehicle_name")]
    public string? VehicleName { get; set; }

    [Column("vehicle_brand")]
    public string? VehicleBrand { get; set; }

    [Column("vehicle_status")]
    public string? VehicleStatus { get; set; }

    [Column("active_status")]
    public bool ActiveStatus { get; set; }

    [Column("is_delete")]
    public bool IsDelete { get; set; }

    [Column("created_by")]
    public string? CreatedBy { get; set; }

    [Column("created_date")]
    public DateTime CreatedDate { get; set; }

    [Column("updated_by")]
    public string? UpdatedBy { get; set; }

    [Column("updated_date")]
    public DateTime? UpdatedDate { get; set; }
}