using JwtRoleAuthApi.Middleware;

namespace JwtRoleAuthApi.Extensions;

public static class MiddlewareExtensions
{
    public static IApplicationBuilder UseGlobalExceptionHandler(this IApplicationBuilder app)
        => app.UseMiddleware<ExceptionHandlingMiddleware>();

    public static IApplicationBuilder UseRequestLogging(this IApplicationBuilder app)
        => app.UseMiddleware<RequestLoggingMiddleware>();

    public static IApplicationBuilder UseUserContextLogging(this IApplicationBuilder app)
        => app.UseMiddleware<UserContextLoggingMiddleware>();
}
