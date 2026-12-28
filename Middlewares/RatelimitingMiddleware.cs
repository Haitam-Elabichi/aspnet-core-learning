using System.Diagnostics;

namespace HRsystem.Middlewares
{
    public class RatelimitingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RatelimitingMiddleware> _logger;

        private static int _counter = 0;
        private static DateTime _lastRequestDate = DateTime.Now;

        public RatelimitingMiddleware(RequestDelegate next, ILogger<RatelimitingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            _counter++;

            if (DateTime.Now.Subtract(_lastRequestDate).TotalSeconds > 10)
            {
                _counter = 1;
                _lastRequestDate = DateTime.Now;

                await _next(context);
            }
            else
            {
                if (_counter > 5)
                {
                    _lastRequestDate = DateTime.Now;

                    context.Response.StatusCode = 429;

                    await context.Response.WriteAsync("Rate limit exceeded.");
                }
                else
                {
                    _lastRequestDate = DateTime.Now;

                    await _next(context);
                }
            }
        }
    }
}