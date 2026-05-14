using JwtRoleAuthApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtRoleAuthApi.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = UserRoles.Admin)]
[Produces("application/json")]
public class AdminController : ControllerBase
{
    private readonly ILogger<AdminController> _logger;
    public AdminController(ILogger<AdminController> logger) => _logger = logger;

    [HttpGet("dashboard")]
    public IActionResult GetDashboard()
    {
        _logger.LogInformation("Admin dashboard accessed.");
        return Ok(ApiResponse<object>.Ok(new
        {
            message = "Welcome to the Admin dashboard.",
            serverTime = DateTime.UtcNow,
            accessLevel = "Admin"
        }));
    }

    [HttpGet("health")]
    public IActionResult Health()
    {
        return Ok(ApiResponse<object>.Ok(new
        {
            status = "Healthy",
            uptime = Environment.TickCount64,
            machine = Environment.MachineName
        }));
    }
}

[ApiController]
[Route("api/manager")]
[Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Manager}")]
[Produces("application/json")]
public class ManagerController : ControllerBase
{
    private readonly ILogger<ManagerController> _logger;
    public ManagerController(ILogger<ManagerController> logger) => _logger = logger;

    [HttpGet("report")]
    public IActionResult GetReport()
    {
        _logger.LogInformation("Manager report accessed.");
        return Ok(ApiResponse<object>.Ok(new
        {
            message = "Manager report — visible to Admin and Manager roles.",
            reportDate = DateTime.UtcNow
        }));
    }
}

[ApiController]
[Route("api/user")]
[Authorize]
[Produces("application/json")]
public class UserController : ControllerBase
{
    private readonly ILogger<UserController> _logger;
    public UserController(ILogger<UserController> logger) => _logger = logger;

    [HttpGet("profile")]
    public IActionResult GetProfile()
    {
        _logger.LogInformation("Profile endpoint accessed.");
        return Ok(ApiResponse<object>.Ok(new
        {
            message = "Welcome! This endpoint is available to all authenticated users.",
            user = User.Identity?.Name,
            roles = User.Claims
                               .Where(c => c.Type == System.Security.Claims.ClaimTypes.Role)
                               .Select(c => c.Value)
        }));
    }

    [HttpGet("public")]
    [AllowAnonymous]
    public IActionResult Public() =>
        Ok(ApiResponse<object>.Ok(new { message = "This is a public endpoint — no token needed." }));
}
