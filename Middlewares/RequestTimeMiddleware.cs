using System.Diagnostics;

namespace HRsystem.Middlewares
{
    public class RequestTimeMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestTimeMiddleware> _logger;

        public RequestTimeMiddleware(RequestDelegate next, ILogger<RequestTimeMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // BEFORE the controller
            var timer = Stopwatch.StartNew();

            await _next(context);   // go to the next step

            // AFTER the controller
            timer.Stop();
            _logger.LogInformation("{Method} {Path} -> {Status} in {Time} ms",
                context.Request.Method,
                context.Request.Path,
                context.Response.StatusCode,
                timer.ElapsedMilliseconds);
        }
    }
}