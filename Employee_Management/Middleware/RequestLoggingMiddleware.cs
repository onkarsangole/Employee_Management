using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using System.Diagnostics;
using System.Threading.Tasks;

namespace Employee_Management.Middleware
{
    // You may need to install the Microsoft.AspNetCore.Http.Abstractions package into your project
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            var correlationId = Guid.NewGuid().ToString();
            httpContext.Items["CorrelationId"] = correlationId;
            httpContext.Response.Headers.Append("X-Correlation-ID", correlationId);
            var stopwatch = Stopwatch.StartNew();

            _logger.LogInformation("Incoming Request | CorrelationId: {CorrelationId} | Method: {Method} | Path: {Path}",
                correlationId,
                httpContext.Request.Method,
                httpContext.Request.Path);

            await _next(httpContext);

            stopwatch.Stop();

            _logger.LogInformation("Outgoing Response | CorrelationId: {CorrelationId} | StatusCode: {StatusCode} | Time: {ElapsedMilliseconds} ms",
                correlationId,
                httpContext.Response.StatusCode,
                stopwatch.ElapsedMilliseconds);
        }
    }

    // Extension method used to add the middleware to the HTTP request pipeline.
    public static class RequestLoggingMiddlewareExtensions
    {
        public static IApplicationBuilder UseRequestLoggingMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<RequestLoggingMiddleware>();
        }
    }
}
