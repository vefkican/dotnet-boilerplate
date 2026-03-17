using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace boilerplate.API.Extensions;

public static class RateLimitExtensions
{
    public static IServiceCollection AddRateLimiting(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            // 429 dönünce ne göster
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            // Global policy — tüm endpoint'lere uygulanır
            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
            {
                var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

                return RateLimitPartition.GetFixedWindowLimiter(ip, _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 100,           // 100 istek
                    Window = TimeSpan.FromSeconds(60), // 60 saniyede
                    QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                    QueueLimit = 0               // Kuyruğa alma, direkt reddet
                });
            });

            // Auth policy — login/register için daha sıkı
            options.AddFixedWindowLimiter("auth", opt =>
            {
                opt.PermitLimit = 10;
                opt.Window = TimeSpan.FromSeconds(60);
                opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                opt.QueueLimit = 0;
            });
        });

        return services;
    }
}