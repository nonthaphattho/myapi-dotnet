namespace MyApi.DTOs.Auth;

public class ApiErrorResponse
{
    public int StatusCode { get; set; }
    public string ServerTime { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}