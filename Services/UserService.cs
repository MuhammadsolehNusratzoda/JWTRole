using JwtRoleAuthApi.DTOs;
using JwtRoleAuthApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace JwtRoleAuthApi.Services;

public class UserService : IUserService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly ILogger<UserService> _logger;

    public UserService(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        ILogger<UserService> logger)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _logger = logger;
    }

    private async Task<UserDto> MapToDtoAsync(ApplicationUser user)
    {
        var roles = await _userManager.GetRolesAsync(user);
        return new UserDto
        {
            Id = user.Id,
            Email = user.Email ?? string.Empty,
            FirstName = user.FirstName,
            LastName = user.LastName,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt,
            LastLoginAt = user.LastLoginAt,
            Roles = roles
        };
    }

    public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
    {
        _logger.LogInformation("Fetching all users.");
        var users = await _userManager.Users.ToListAsync();
        var dtos = new List<UserDto>();
        foreach (var u in users)
            dtos.Add(await MapToDtoAsync(u));
        return dtos;
    }

    public async Task<UserDto?> GetUserByIdAsync(string id)
    {
        _logger.LogInformation("Fetching user {UserId}.", id);
        var user = await _userManager.FindByIdAsync(id);
        return user is null ? null : await MapToDtoAsync(user);
    }

    public async Task<(bool Success, IEnumerable<string> Errors)> UpdateUserAsync(
        string id, UpdateUserDto dto)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null)
            return (false, new[] { "User not found." });

        if (dto.Email is not null) user.Email = dto.Email;
        if (dto.FirstName is not null) user.FirstName = dto.FirstName;
        if (dto.LastName is not null) user.LastName = dto.LastName;
        if (dto.IsActive is not null) user.IsActive = dto.IsActive.Value;

        var updateResult = await _userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            var errors = updateResult.Errors.Select(e => e.Description);
            _logger.LogWarning("Update failed for user {UserId}: {Errors}", id, errors);
            return (false, errors);
        }

        // Update roles if supplied
        if (dto.Roles is not null)
        {
            var validRoles = dto.Roles.Where(r => UserRoles.All.Contains(r)).ToList();
            var currentRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, currentRoles);
            await _userManager.AddToRolesAsync(user, validRoles);
            _logger.LogInformation(
                "Roles updated for user {UserId}: [{Roles}]", id, string.Join(", ", validRoles));
        }

        _logger.LogInformation("User {UserId} updated successfully.", id);
        return (true, Enumerable.Empty<string>());
    }

    public async Task<(bool Success, string Error)> DeleteUserAsync(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null)
            return (false, "User not found.");

        var result = await _userManager.DeleteAsync(user);
        if (!result.Succeeded)
        {
            var msg = string.Join("; ", result.Errors.Select(e => e.Description));
            _logger.LogWarning("Delete failed for user {UserId}: {Errors}", id, msg);
            return (false, msg);
        }

        _logger.LogInformation("User {UserId} deleted.", id);
        return (true, string.Empty);
    }
}
