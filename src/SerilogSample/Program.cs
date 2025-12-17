
using MassTransit;
using Serilog;
using Serilog.Core;
using Serilog.Debugging;
using SerilogSample.HostedServices;

namespace SerilogSample
{
    public class Program
    {
        public static void Main(string[] args)
        {
            //Environment.SetEnvironmentVariable("BASE_DIRECTORY", Environment.GetEnvironmentVariable("HOME") ?? AppContext.BaseDirectory);
            Environment.SetEnvironmentVariable("BASE_DIRECTORY", AppContext.BaseDirectory);

            var builder = WebApplication.CreateBuilder(args);

            builder.Host.UseSerilog((hostingContext, services, loggerConfiguration) =>
            {
                loggerConfiguration
                    .ReadFrom.Configuration(hostingContext.Configuration)
                    .ReadFrom.Services(services);

                SelfLog.Enable(message =>
                {
                    Console.Error.WriteLine($"Serilog SelfLog: {message}");
                });
            });

            // Add services to the container.
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddSingleton<ILogEventEnricher, HttpContextEnricher>();

            builder.Services.AddHostedService<SampleHostedService>();
            builder.Services.AddHostedService<WorkerService>();
            builder.Services.AddHostedService<TimerHostedService>();

            builder.Services.AddMassTransit(x =>
            {
                x.AddConsumer<MessageConsumer>();

                x.UsingRabbitMq((context, cfg) =>
                {
                    cfg.ConfigureEndpoints(context);
                });
            });

            builder.Services.AddHostedService<PublisherService>();

            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.

            app.UseHttpsRedirection();

            app.MapOpenApi();

            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/openapi/v1.json", app.Environment.ApplicationName);
            });

            app.UseRouting();

            //app.UseAuthentication();
            // Dopo la user authentication viene valorizzato HttpContext.User.Identity

            app.UseSerilogRequestLogging(options => 
            {
                options.IncludeQueryInRequestPath = true;
            });

            //app.UseAuthorization();
            // Dopo la user authorization se l'utente non è autorizzato viene ritornato 403 Forbidden

            app.MapGet("/api/ping", (ILogger<Program> logger) =>
            {
                
                logger.LogInformation("Ping request starting ...");

                try
                {
                    DivideByZero();
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, ex.Message);
                }
                
                logger.LogWarning("Ping executed with warnings.");

                logger.LogInformation("Ping request completed at {Time}", DateTime.UtcNow);

                return TypedResults.Ok("Pong");
            });

            app.Run();
        }

        internal static void DivideByZero()
        {
            var zero = 0;
            var result = 5 / zero;
        }
    }
}
