using JwtRoleAuthApi.DTOs;

namespace JwtRoleAuthApi.Services;

public interface IUserService
{
    Task<IEnumerable<UserDto>> GetAllUsersAsync();
    Task<UserDto?> GetUserByIdAsync(string id);
    Task<(bool Success, IEnumerable<string> Errors)> UpdateUserAsync(string id, UpdateUserDto dto);
    Task<(bool Success, string Error)> DeleteUserAsync(string id);
}
