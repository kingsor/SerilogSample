using MassTransit;
using SerilogSample.Models;

namespace SerilogSample.HostedServices;

public class PublisherService : BackgroundService
{
    readonly IBus _bus;
    readonly ILogger<PublisherService> _logger;

    public PublisherService(IBus bus, ILogger<PublisherService> logger)
    {
        _bus = bus;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("{Service} is starting.", nameof(PublisherService));

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation("{Service} is publishing a message.", nameof(PublisherService));

                await _bus.Publish(new Message { Text = $"The time is {DateTimeOffset.Now}" }, stoppingToken);

                await Task.Delay(2000, stoppingToken);
            }
        }
        catch (Exception ex)
        {
            _logger.LogInformation("{Service} is stopping. [{ErrMessage}]",
                nameof(PublisherService),
                ex.Message);
        }
    }
}
