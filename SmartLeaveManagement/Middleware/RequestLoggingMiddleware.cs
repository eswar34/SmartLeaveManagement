using System.Diagnostics;

namespace SmartLeaveManagement.Middleware
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(
            RequestDelegate next,
            ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();
            var requestId = Guid.NewGuid().ToString("N")[..8].ToUpper();

            // Log Request Coming In
            _logger.LogInformation(
                "[{RequestId}] --> {Method} {Path} | User: {User}",
                requestId,
                context.Request.Method,
                context.Request.Path,
                context.User.Identity?.Name ?? "Anonymous"
            );

            await _next(context);

            stopwatch.Stop();

            // Log Response Going Out
            _logger.LogInformation(
                "[{RequestId}] <-- {StatusCode} | Time: {Duration}ms",
                requestId,
                context.Response.StatusCode,
                stopwatch.ElapsedMilliseconds
            );
        }
    }
}
    