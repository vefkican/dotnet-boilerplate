using boilerplate.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
namespace boilerplate.API.Extensions;

public static class DatabaseExtensions
{
    public static IServiceCollection AddDatabase(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly("boilerplate.Infrastructure")));

        return services;
    }
}