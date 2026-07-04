using Microsoft.AspNetCore.Mvc;
using MyApi.DTOs.Auth;
using MyApi.Services;

namespace MyApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        try
        {
            var result = await _authService.Login(request);

            if (result == null)
            {
                var notFoundResponse = new ApiErrorResponse
                {
                    StatusCode = 404,
                    ServerTime = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"),
                    Message = "ไม่พบผู้ใช้งาน"
                };

                return NotFound(notFoundResponse);
            }

            var successResponse = new ApiSuccessResponse<LoginResponse>
            {
                StatusCode = 200,
                ServerTime = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"),
                Response = result
            };

            return Ok(successResponse);
        }
        catch (Exception ex)
        {
            var errorResponse = new ApiErrorResponse
            {
                StatusCode = 500,
                ServerTime = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"),
                Message = ex.Message
            };

            return StatusCode(500, errorResponse);
        }
    }
}