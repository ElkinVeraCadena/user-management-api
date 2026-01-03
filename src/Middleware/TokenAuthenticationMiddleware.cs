using System.Net;

namespace UserManagementApi.Middleware
{
    public class TokenAuthenticationMiddleware
    {
        private readonly RequestDelegate _next;
        private const string AUTH_HEADER = "Authorization";
        private const string BEARER_PREFIX = "Bearer ";
        private const string VALID_TOKEN = "mysecrettoken"; // For demo purposes only

        public TokenAuthenticationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (context.Request.Path.StartsWithSegments("/health") ||
                context.Request.Path.StartsWithSegments("/swagger"))
            {
                await _next(context);
                return;
            }

            if (!context.Request.Headers.TryGetValue(AUTH_HEADER, out var authHeader) ||
                !authHeader.ToString().StartsWith(BEARER_PREFIX) ||
                authHeader.ToString().Substring(BEARER_PREFIX.Length) != VALID_TOKEN)
            {
                context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                await context.Response.WriteAsync("{ \"error\": \"Unauthorized\" }");
                return;
            }

            await _next(context);
        }
    }

    public static class TokenAuthenticationMiddlewareExtensions
    {
        public static IApplicationBuilder UseTokenAuthentication(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<TokenAuthenticationMiddleware>();
        }
    }
}
