using Microsoft.EntityFrameworkCore;
using MyApi.Data;
using MyApi.DTOs.Auth;
using MyApi.Helpers;

namespace MyApi.Services;

public class AuthService
{
    private readonly AppDbContext _context;
    private readonly JwtService _jwtService;

    public AuthService(AppDbContext context, JwtService jwtService)
    {
        _context = context;
        _jwtService = jwtService;
    }

    public async Task<LoginResponse?> Login(LoginRequest request)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(x =>
                x.Username == request.Username &&
                x.ActiveStatus &&
                !x.IsDelete);

        if (user == null)
            return null;

        // DB เก็บ password แบบ hash (BCrypt)
        bool isPasswordValid = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);

        if (!isPasswordValid)
            return null;

        return new LoginResponse
        {
            UserId = user.UserId,
            OfficerName = user.OfficerName,
            Role = user.Role,
            Token = _jwtService.GenerateToken(user)
        };
    }
}