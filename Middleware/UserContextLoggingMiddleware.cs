using System.Security.Claims;

namespace JwtRoleAuthApi.Middleware;

public class UserContextLoggingMiddleware
{
    private readonly RequestDelegate _next;

    public UserContextLoggingMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context, ILogger<UserContextLoggingMiddleware> logger)
    {
        if (context.User.Identity?.IsAuthenticated == true)
        {
            var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "unknown";
            var email = context.User.FindFirstValue(ClaimTypes.Email)
                      ?? context.User.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Email)
                      ?? "unknown";
            var roles = context.User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();

            using (logger.BeginScope(new Dictionary<string, object>
            {
                ["UserId"] = userId,
                ["Email"] = email,
                ["Roles"] = string.Join(",", roles)
            }))
            {
                await _next(context);
            }
        }
        else
        {
            await _next(context);
        }
    }
}
