using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using JwtRoleAuthApi.DTOs;
using JwtRoleAuthApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace JwtRoleAuthApi.Services;

public class JwtService : IJwtService
{
    private readonly IConfiguration _config;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<JwtService> _logger;

    public JwtService(
        IConfiguration config,
        UserManager<ApplicationUser> userManager,
        ILogger<JwtService> logger)
    {
        _config = config;
        _userManager = userManager;
        _logger = logger;
    }

    public async Task<AuthResponseDto> GenerateTokenAsync(ApplicationUser user)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub,   user.Id),
            new(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            new(JwtRegisteredClaimNames.Jti,   Guid.NewGuid().ToString()),
            new(ClaimTypes.Name,               user.UserName ?? string.Empty),
            new(ClaimTypes.NameIdentifier,     user.Id),
            new("firstName",                   user.FirstName),
            new("lastName",                    user.LastName)
        };

        var roles = await _userManager.GetRolesAsync(user);
        foreach (var role in roles)
            claims.Add(new Claim(ClaimTypes.Role, role));

        _logger.LogDebug(
            "Generating JWT for user {UserId} with roles [{Roles}].",
            user.Id, string.Join(", ", roles));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expiry = DateTime.UtcNow.AddMinutes(
                          double.Parse(_config["Jwt:ExpiryInMinutes"] ?? "60"));

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: expiry,
            signingCredentials: creds);

        return new AuthResponseDto
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            Expiry = expiry,
            UserId = user.Id,
            Email = user.Email ?? string.Empty,
            Roles = roles
        };
    }
}
