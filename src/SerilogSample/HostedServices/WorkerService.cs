namespace SerilogSample.HostedServices;

public class WorkerService : BackgroundService
{
    private readonly ILogger<WorkerService> _logger;

    public WorkerService(ILogger<WorkerService> logger)
    {
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                if (_logger.IsEnabled(LogLevel.Information))
                {
                    _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
                }

                await Task.Delay(3000, stoppingToken);
            }
        }
        catch (Exception ex)
        {
            _logger.LogInformation("{Service} is stopping. [{ErrMessage}]",
                nameof(WorkerService),
                ex.Message);
        }
    }
}