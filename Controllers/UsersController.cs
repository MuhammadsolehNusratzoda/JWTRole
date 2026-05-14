using JwtRoleAuthApi.DTOs;
using JwtRoleAuthApi.Models;
using JwtRoleAuthApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtRoleAuthApi.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Roles = UserRoles.Admin)]
[Produces("application/json")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ILogger<UsersController> _logger;

    public UsersController(IUserService userService, ILogger<UsersController> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<UserDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        _logger.LogInformation("Admin requested user list.");
        var users = await _userService.GetAllUsersAsync();
        return Ok(ApiResponse<IEnumerable<UserDto>>.Ok(users));
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(string id)
    {
        var user = await _userService.GetUserByIdAsync(id);
        if (user is null)
        {
            _logger.LogWarning("User {UserId} not found.", id);
            return NotFound(ApiResponse.Fail($"User '{id}' not found."));
        }
        return Ok(ApiResponse<UserDto>.Ok(user));
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateUserDto dto)
    {
        _logger.LogInformation("Admin updating user {UserId}.", id);
        var (success, errors) = await _userService.UpdateUserAsync(id, dto);

        if (!success)
        {
            if (errors.Contains("User not found."))
                return NotFound(ApiResponse.Fail("User not found."));
            return BadRequest(ApiResponse.Fail("Update failed.", errors));
        }

        return Ok(ApiResponse.Ok("User updated successfully."));
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(string id)
    {
        _logger.LogInformation("Admin deleting user {UserId}.", id);
        var (success, error) = await _userService.DeleteUserAsync(id);

        if (!success)
        {
            if (error == "User not found.") return NotFound(ApiResponse.Fail(error));
            return BadRequest(ApiResponse.Fail(error));
        }

        return Ok(ApiResponse.Ok("User deleted."));
    }
}
