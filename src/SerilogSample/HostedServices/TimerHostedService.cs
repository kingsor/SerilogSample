namespace SerilogSample.HostedServices;

public sealed class TimerHostedService : IHostedService, IAsyncDisposable
{
    // https://learn.microsoft.com/en-us/aspnet/core/fundamentals/host/hosted-services?view=aspnetcore-8.0&tabs=visual-studio#timed-background-tasks
    // sample about a timed backgroung service

    private readonly Task _completedTask = Task.CompletedTask;
    private int _executionCount = 0;
    private Timer? _timer;
    private readonly ILogger<TimerHostedService> _logger;

    public TimerHostedService(ILogger<TimerHostedService> logger)
    {
        _logger = logger;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("{Service} is running.", nameof(TimerHostedService));
        _timer = new Timer(DoWork, null, TimeSpan.Zero, TimeSpan.FromSeconds(5));

        return _completedTask;
    }

    private void DoWork(object? state)
    {
        int count = Interlocked.Increment(ref _executionCount);

        _logger.LogInformation(
            "{Service} is working, execution count: {Count:#,0}",
            nameof(TimerHostedService),
            count);
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "{Service} is stopping.", nameof(TimerHostedService));

        _timer?.Change(Timeout.Infinite, 0);

        return _completedTask;
    }

    public async ValueTask DisposeAsync()
    {
        _logger.LogInformation(
            "{Service} is disposing.", nameof(TimerHostedService));

        if (_timer is IAsyncDisposable timer)
        {
            _logger.LogInformation(
                "{Service} is disposing the timer.", nameof(TimerHostedService));

            await timer.DisposeAsync();
        }

        _timer = null;
    }
}
