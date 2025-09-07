// Program.cs
using HealthApi.Data;
using HealthApi.Services;
using HealthApi.Settings;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Polly;
using Polly.Extensions.Http;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Configuration & settings
builder.Services.Configure<ModelServiceSettings>(builder.Configuration.GetSection("ModelService"));
builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("App"));

// Logging
builder.Services.AddLogging();

// Add controllers & MVC
builder.Services.AddControllers();

// HttpClient for model service with Polly policies (retry + circuit breaker)
builder.Services.AddHttpClient<IModelClient, ModelClient>()
    .AddPolicyHandler(GetRetryPolicy())
    .AddPolicyHandler(GetCircuitBreakerPolicy());

// JSON repository (thread-safe file-based DB)
builder.Services.AddSingleton<IJsonRepository, JsonRepository>();

// Prediction service
builder.Services.AddScoped<IPredictionService, PredictionService>();

// Simple in-memory rate limiter (example)
builder.Services.AddSingleton<IRateLimiter, InMemoryRateLimiter>();

// Authentication: JWT Bearer
var jwtKey = builder.Configuration["App:JwtSecret"];
var key = Encoding.ASCII.GetBytes(jwtKey ?? "CHANGE_THIS_SECRET");
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = true;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = false,
        ValidateAudience = false,
        ClockSkew = TimeSpan.FromMinutes(2)
    };
});

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("ApiCors", policy => policy
        .WithOrigins("https://app.myfrontend.example") // replace with your front-end allowed origin(s)
        .AllowAnyHeader()
        .AllowAnyMethod());
});

var app = builder.Build();

// Middleware
app.UseHttpsRedirection();
app.UseRouting();
app.UseCors("ApiCors");

app.UseAuthentication();
app.UseAuthorization();

// Rate limit middleware (very simple)
app.Use(async (context, next) =>
{
    var limiter = context.RequestServices.GetRequiredService<IRateLimiter>();
    var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
    if (!limiter.Allowed(ip))
    {
        context.Response.StatusCode = 429;
        await context.Response.WriteAsJsonAsync(new { error = "Too many requests" });
        return;
    }
    await next();
});

app.MapControllers();

app.Run();

// Polly policies
static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
{
    return HttpPolicyExtensions
        .HandleTransientHttpError()
        .OrResult(msg => (int)msg.StatusCode >= 500)
        .WaitAndRetryAsync(new[] { TimeSpan.FromMilliseconds(200), TimeSpan.FromMilliseconds(500), TimeSpan.FromSeconds(1) });
}

static IAsyncPolicy<HttpResponseMessage> GetCircuitBreakerPolicy()
{
    return HttpPolicyExtensions
        .HandleTransientHttpError()
        .CircuitBreakerAsync(3, TimeSpan.FromSeconds(10));
}
