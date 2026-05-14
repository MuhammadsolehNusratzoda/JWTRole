using System.Security.Claims;
using JwtRoleAuthApi.DTOs;
using JwtRoleAuthApi.Models;
using JwtRoleAuthApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace JwtRoleAuthApi.Controllers;

[ApiController]
[Route("api/auth")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IJwtService _jwtService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        UserManager<ApplicationUser> userManager,
        IJwtService jwtService,
        ILogger<AuthController> logger)
    {
        _userManager = userManager;
        _jwtService = jwtService;
        _logger = logger;
    }

    [HttpPost("register")]
    [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        _logger.LogInformation("Registration attempt for {Email}.", dto.Email);

        // Validate role
        var role = string.IsNullOrWhiteSpace(dto.Role) ? UserRoles.User : dto.Role;
        if (!UserRoles.All.Contains(role))
        {
            _logger.LogWarning("Invalid role '{Role}' supplied during registration.", role);
            return BadRequest(ApiResponse.Fail($"Invalid role '{role}'."));
        }

        var user = new ApplicationUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(e => e.Description);
            _logger.LogWarning("Registration failed for {Email}: {Errors}", dto.Email, errors);
            return BadRequest(ApiResponse.Fail("Registration failed.", errors));
        }

        await _userManager.AddToRoleAsync(user, role);
        _logger.LogInformation("User {Email} registered with role '{Role}'.", dto.Email, role);

        var tokenDto = await _jwtService.GenerateTokenAsync(user);
        return CreatedAtAction(nameof(Register), ApiResponse<AuthResponseDto>.Ok(tokenDto, "Registration successful."));
    }

    [HttpPost("login")]
    [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        _logger.LogInformation("Login attempt for {Email}.", dto.Email);

        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user is null || !await _userManager.CheckPasswordAsync(user, dto.Password))
        {
            _logger.LogWarning("Login failed for {Email} — invalid credentials.", dto.Email);
            return Unauthorized(ApiResponse.Fail("Invalid email or password."));
        }

        if (!user.IsActive)
        {
            _logger.LogWarning("Login blocked for inactive user {Email}.", dto.Email);
            return Unauthorized(ApiResponse.Fail("Account is disabled."));
        }

        // Stamp last login timestamp
        user.LastLoginAt = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);

        var tokenDto = await _jwtService.GenerateTokenAsync(user);
        _logger.LogInformation("User {Email} logged in successfully.", dto.Email);

        return Ok(ApiResponse<AuthResponseDto>.Ok(tokenDto));
    }

    [Authorize]
    [HttpPost("change-password")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        _logger.LogInformation("Password change requested by user {UserId}.", userId);

        var user = await _userManager.FindByIdAsync(userId!);
        if (user is null) return Unauthorized(ApiResponse.Fail("User not found."));

        var result = await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(e => e.Description);
            _logger.LogWarning("Password change failed for user {UserId}: {Errors}", userId, errors);
            return BadRequest(ApiResponse.Fail("Password change failed.", errors));
        }

        _logger.LogInformation("Password changed successfully for user {UserId}.", userId);
        return Ok(ApiResponse.Ok("Password changed successfully."));
    }

    [Authorize]
    [HttpGet("me")]
    [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Me()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var user = await _userManager.FindByIdAsync(userId!);
        if (user is null) return Unauthorized(ApiResponse.Fail("User not found."));

        var roles = await _userManager.GetRolesAsync(user);
        var dto = new UserDto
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
        return Ok(ApiResponse<UserDto>.Ok(dto));
    }
}
