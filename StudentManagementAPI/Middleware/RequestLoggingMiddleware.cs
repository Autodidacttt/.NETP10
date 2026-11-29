using System.Diagnostics;

namespace StudentManagementAPI.Middleware
{
    // Custom middleware: logs every request with status code and time taken
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(RequestDelegate next,
            ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var watch = Stopwatch.StartNew();

            _logger.LogInformation("--> {Method} {Path}{Query}",
                context.Request.Method,
                context.Request.Path,
                context.Request.QueryString);

            // add timing header just before the response is sent
            context.Response.OnStarting(() =>
            {
                context.Response.Headers["X-Response-Time-ms"] =
                    watch.ElapsedMilliseconds.ToString();
                return Task.CompletedTask;
            });

            await _next(context);   // pass request to next middleware

            watch.Stop();

            _logger.LogInformation("<-- {Method} {Path} responded {StatusCode} in {Time} ms",
                context.Request.Method,
                context.Request.Path,
                context.Response.StatusCode,
                watch.ElapsedMilliseconds);
        }
    }
}
