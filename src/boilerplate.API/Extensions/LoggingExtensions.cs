using Serilog;
using Serilog.Events;

namespace boilerplate.API.Extensions;

public static class LoggingExtensions
{
    public static WebApplicationBuilder AddSerilogLogging(this WebApplicationBuilder builder)
    {
        var seqUrl = builder.Configuration["Seq:ServerUrl"] ?? "http://localhost:5341";

        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(builder.Configuration) // appsettings'ten MinimumLevel okur
            .Enrich.FromLogContext()                        // request bilgilerini logla ekler
            .Enrich.WithMachineName()                      // hangi sunucudan geldiği
            .Enrich.WithEnvironmentName()                  // Development / Production
            .WriteTo.Console(
                outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
            .WriteTo.Seq(seqUrl)
            .CreateLogger();

        builder.Host.UseSerilog();

        return builder;
    }
}