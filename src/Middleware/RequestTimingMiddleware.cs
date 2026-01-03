using System.Diagnostics;

namespace UserManagementApi.Middleware
{
    public class RequestTimingMiddleware
    {
        private readonly RequestDelegate _next;

        public RequestTimingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();
            context.Response.OnStarting(() => {
                stopwatch.Stop();
                var elapsedMs = stopwatch.ElapsedMilliseconds;
                context.Response.Headers["X-Elapsed-Milliseconds"] = elapsedMs.ToString();
                return Task.CompletedTask;
            });
            await _next(context);
        }
    }

    public static class RequestTimingMiddlewareExtensions
    {
        public static IApplicationBuilder UseRequestTiming(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<RequestTimingMiddleware>();
        }
    }
}
