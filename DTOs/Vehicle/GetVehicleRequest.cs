namespace MyApi.DTOs.Vehicle;

public class GetVehicleRequest
{
    public string? Criteria { get; set; }     // name
    public string? Keyword { get; set; }      // toyota
    public string? SortBy { get; set; }       // name / brand
    public string? Sort { get; set; }         // asc / desc
    public bool? Status { get; set; }         // null / true / false
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}