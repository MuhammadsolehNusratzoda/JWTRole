using JwtRoleAuthApi.DTOs;
using JwtRoleAuthApi.Models;

namespace JwtRoleAuthApi.Services;

public interface IJwtService
{
    Task<AuthResponseDto> GenerateTokenAsync(ApplicationUser user);
}
