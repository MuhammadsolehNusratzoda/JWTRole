using System.Diagnostics;

namespace JwtRoleAuthApi.Middleware;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;
    private readonly bool _logRequestBody;

    public RequestLoggingMiddleware(
        RequestDelegate next,
        ILogger<RequestLoggingMiddleware> logger,
        IWebHostEnvironment env)
    {
        _next = next;
        _logger = logger;

        _logRequestBody = env.IsDevelopment() && false;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var sw = Stopwatch.StartNew();
        var method = context.Request.Method;
        var path = context.Request.Path;
        var query = context.Request.QueryString;
        var traceId = context.TraceIdentifier;
        var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        _logger.LogInformation(
            "➡  [{TraceId}] {Method} {Path}{Query} from {IP}",
            traceId, method, path, query, ip);

        try
        {
            await _next(context);
        }
        finally
        {
            sw.Stop();
            var statusCode = context.Response.StatusCode;
            var level = statusCode >= 500 ? LogLevel.Error
                           : statusCode >= 400 ? LogLevel.Warning
                           : LogLevel.Information;

            _logger.Log(level,
                "⬅  [{TraceId}] {Method} {Path} → {StatusCode} in {ElapsedMs}ms",
                traceId, method, path, statusCode, sw.ElapsedMilliseconds);
        }
    }
}
