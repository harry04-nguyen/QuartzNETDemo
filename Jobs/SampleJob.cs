using Quartz;

namespace QuartzNETDemo.Jobs;

/// <summary>
/// A simple job that demonstrates basic Quartz.NET functionality
/// </summary>
public class SampleJob : IJob
{
    private readonly ILogger<SampleJob> _logger;

    public SampleJob(ILogger<SampleJob> logger)
    {
        _logger = logger;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        var jobKey = context.JobDetail.Key;
        var triggerKey = context.Trigger.Key;

        _logger.LogInformation("SampleJob executed at {Time}", DateTime.Now);
        _logger.LogInformation("Job: {JobKey}, Trigger: {TriggerKey}", jobKey, triggerKey);

        // Get job data from JobDataMap
        var dataMap = context.JobDetail.JobDataMap;
        if (dataMap.ContainsKey("message"))
        {
            var message = dataMap.GetString("message");
            _logger.LogInformation("Job Data Message: {Message}", message);
        }

        // Simulate some work
        await Task.Delay(2000);

        _logger.LogInformation("SampleJob completed at {Time}", DateTime.Now);
    }
}
