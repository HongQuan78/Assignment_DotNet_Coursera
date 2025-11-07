using System.Diagnostics;

namespace Assignment_Coursera.Middlewares
{
    public class LoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<LoggingMiddleware> _logger;

        public LoggingMiddleware(RequestDelegate next, ILogger<LoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();

            // Log thông tin request
            _logger.LogInformation("Incoming Request: {method} {url}",
                context.Request.Method,
                context.Request.Path);

            await _next(context); // gọi middleware tiếp theo

            stopwatch.Stop();

            // Log thông tin response
            _logger.LogInformation("Outgoing Response: {statusCode} - Thời gian xử lý: {elapsed} ms",
                context.Response.StatusCode,
                stopwatch.ElapsedMilliseconds);
        }
    }

    // Extension method để dễ dàng đăng ký middleware
    public static class LoggingMiddlewareExtensions
    {
        public static IApplicationBuilder UseRequestLogging(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<LoggingMiddleware>();
        }
    }
}
