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

        public RequestLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public Task Invoke(HttpContext httpContext)
        {
            var stopwatch = Stopwatch.StartNew();
            Console.WriteLine($"Request DateTime: {DateTime.Now}");
            Console.WriteLine($"Request: {httpContext.Request.Path}");
            Console.WriteLine($"HTTP Method: {httpContext.Request.Method}");
            return _next(httpContext);
            stopwatch.Stop();
            Console.WriteLine($"Response Status: {httpContext.Response.StatusCode}");
            Console.WriteLine($"Execution Time: {stopwatch.ElapsedMilliseconds} ms");
            
            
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
