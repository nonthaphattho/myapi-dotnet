namespace MyApi.DTOs.Auth;

public class ApiSuccessResponse<T>
{
    public int StatusCode { get; set; }
    public string ServerTime { get; set; } = string.Empty;
    public T? Response { get; set; }
}