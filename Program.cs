using Microsoft.OpenApi.Models;
using UserManagementApi.Middleware;
using UserManagementApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Register controllers and the in-memory user store.
builder.Services.AddControllers();
builder.Services.AddSingleton<IUserService, InMemoryUserService>();

// OpenAPI + Swagger UI for exploring and testing the API.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "User Management API",
        Version = "v1",
        Description = "RESTful user management API with validation and custom middleware."
    });

    // Describe the X-Api-Key header so Swagger UI's "Authorize" button can
    // send it on protected /api requests.
    const string apiKeyScheme = "ApiKey";
    options.AddSecurityDefinition(apiKeyScheme, new OpenApiSecurityScheme
    {
        Name = "X-Api-Key",
        Type = SecuritySchemeType.ApiKey,
        In = ParameterLocation.Header,
        Description = "API key required for /api routes. Default: secret-api-key"
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = apiKeyScheme
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "User Management API v1");
    });
}

// --- Custom middleware pipeline ---
// Logging runs first so it captures every request.
app.UseMiddleware<RequestLoggingMiddleware>();
// API key authentication guards the /api routes.
app.UseMiddleware<ApiKeyAuthMiddleware>();

// Simple public health check.
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapControllers();

app.Run();
