using Quartz;

namespace QuartzNETDemo.Jobs;

/// <summary>
/// A job that runs on a schedule and logs system information
/// </summary>
public class HealthCheckJob : IJob
{
    private readonly ILogger<HealthCheckJob> _logger;

    public HealthCheckJob(ILogger<HealthCheckJob> logger)
    {
        _logger = logger;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        _logger.LogInformation(">>> Health Check Job Running at {Time}", DateTime.Now);

        // Get previous and next fire times
        var previousFireTime = context.PreviousFireTimeUtc?.LocalDateTime;
        var nextFireTime = context.NextFireTimeUtc?.LocalDateTime;

        _logger.LogInformation(
            "Previous Fire Time: {PreviousTime}",
            previousFireTime?.ToString() ?? "N/A"
        );
        _logger.LogInformation("Next Fire Time: {NextTime}", nextFireTime?.ToString() ?? "N/A");

        // Simulate health check operations
        var memoryUsed = GC.GetTotalMemory(false) / 1024 / 1024;
        _logger.LogInformation("Memory Usage: {Memory} MB", memoryUsed);

        await Task.CompletedTask;

        _logger.LogInformation("<<< Health Check Job Completed");
    }
}
