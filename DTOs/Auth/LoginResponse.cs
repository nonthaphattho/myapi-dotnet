namespace MyApi.DTOs.Auth;

public class LoginResponse
{
    public string UserId { get; set; } = string.Empty;
    public string OfficerName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
}