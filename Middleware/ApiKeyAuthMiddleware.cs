namespace UserManagementApi.Middleware;

// Authentication middleware: requires a valid API key on the "X-Api-Key"
// header for any request under "/api". Other paths (health, OpenAPI) are
// left open so the app is easy to explore.
public class ApiKeyAuthMiddleware
{
    private const string ApiKeyHeader = "X-Api-Key";
    private readonly RequestDelegate _next;
    private readonly string _expectedApiKey;

    public ApiKeyAuthMiddleware(RequestDelegate next, IConfiguration configuration)
    {
        _next = next;
        // Configurable via appsettings.json / environment; falls back to a
        // development default so the project runs out of the box.
        _expectedApiKey = configuration["ApiKey"] ?? "secret-api-key";
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Only protect the API routes.
        if (!context.Request.Path.StartsWithSegments("/api"))
        {
            await _next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue(ApiKeyHeader, out var providedKey))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { error = "Unauthorized: missing API key." });
            return;
        }

        if (!string.Equals(providedKey, _expectedApiKey, StringComparison.Ordinal))
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            await context.Response.WriteAsJsonAsync(new { error = "Forbidden: invalid API key." });
            return;
        }

        await _next(context);
    }
}
