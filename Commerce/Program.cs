using Commerce.Middleware;
using Commerce.Modules.Orders.Hubs;
using Commerce.Modules.Orders.Services;
using Commerce.Security.JWT;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Threading.RateLimiting;

namespace Commerce
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var platformSection = builder.Configuration.GetSection("Platform");
            var edition = platformSection["Edition"] ?? "Elite";
            var enableRateLimiting = platformSection.GetValue("EnableRateLimiting", true);
            var fixedWindowPermitLimit = platformSection.GetValue("RateLimit:PermitLimit", 120);
            var fixedWindowSeconds = platformSection.GetValue("RateLimit:WindowSeconds", 60);

            // Logging
            builder.Logging.ClearProviders();
            builder.Logging.AddConsole();

            // Controllers / API docs
            builder.Services.AddControllers();
            builder.Services.AddOpenApi();

            // Services
            builder.Services.AddScoped<OrderService>();
            builder.Services.AddScoped<CustomerService>();
            builder.Services.AddScoped<InventoryService>();
            builder.Services.AddScoped<JwtService>();

            // SignalR
            builder.Services.AddSignalR();

            // Health checks
            builder.Services.AddHealthChecks();

            // Response compression
            builder.Services.AddResponseCompression();

            // Redis
            builder.Services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = "localhost:6379";
            });

            if (enableRateLimiting)
            {
                builder.Services.AddRateLimiter(options =>
                {
                    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
                    options.AddFixedWindowLimiter("elite-fixed-window", limiterOptions =>
                    {
                        limiterOptions.PermitLimit = fixedWindowPermitLimit;
                        limiterOptions.Window = TimeSpan.FromSeconds(fixedWindowSeconds);
                        limiterOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                        limiterOptions.QueueLimit = 0;
                    });
                });
            }

            // JWT
            var jwtConfig = builder.Configuration.GetSection("Jwt");
            var key = Encoding.UTF8.GetBytes(jwtConfig["Key"] ?? string.Empty);

            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.RequireHttpsMetadata = true;
                    options.SaveToken = true;

                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ClockSkew = TimeSpan.Zero,

                        ValidIssuer = jwtConfig["Issuer"],
                        ValidAudience = jwtConfig["Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(key)
                    };

                    options.Events = new JwtBearerEvents
                    {
                        OnMessageReceived = context =>
                        {
                            var accessToken = context.Request.Query["access_token"];
                            var path = context.HttpContext.Request.Path;

                            if (!string.IsNullOrEmpty(accessToken) &&
                                path.StartsWithSegments("/ordersHub"))
                            {
                                context.Token = accessToken;
                            }

                            return Task.CompletedTask;
                        }
                    };
                });

            builder.Services.AddAuthorization();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseMiddleware<ErrorMiddleware>();

            app.UseHttpsRedirection();
            app.UseResponseCompression();

            if (enableRateLimiting)
            {
                app.UseRateLimiter();
            }

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapGet("/api/platform", () => Results.Ok(new
            {
                Edition = edition,
                RateLimiting = enableRateLimiting,
                TimestampUtc = DateTime.UtcNow
            }));

            app.MapHealthChecks("/health");
            app.MapHub<OrderHub>("/ordersHub");
            app.MapControllers();

            app.Run();
        }
    }
}
