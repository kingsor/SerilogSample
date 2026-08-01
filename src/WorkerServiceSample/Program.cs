using MassTransit;
using Serilog;
using WorkerServiceSample.HostedServices;

namespace WorkerServiceSample;

public static class Program
{
    public static void Main(string[] args)
    {
        Environment.SetEnvironmentVariable("BASE_DIRECTORY", AppContext.BaseDirectory);

        var builder = Host.CreateApplicationBuilder(args);

        //Clear Providers 
        builder.Logging.ClearProviders();

        //Read appsettings.json
        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(builder.Configuration)
            .CreateLogger();
        
        // add the provider
        builder.Logging.AddSerilog();

        builder.Services.AddHostedService<WorkerService>();

        builder.Services.AddMassTransit(x =>
        {
            x.AddConsumer<MessageConsumer>();

            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.ConfigureEndpoints(context);
            });
        });

        var host = builder.Build();
        host.Run();
    }
}