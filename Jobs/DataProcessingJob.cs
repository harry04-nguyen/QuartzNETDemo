using Quartz;

namespace QuartzNETDemo.Jobs;

/// <summary>
/// A job that simulates data processing with parameters
/// </summary>
[DisallowConcurrentExecution]
public class DataProcessingJob : IJob
{
    private readonly ILogger<DataProcessingJob> _logger;

    public DataProcessingJob(ILogger<DataProcessingJob> logger)
    {
        _logger = logger;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        var jobId = context.FireInstanceId;
        _logger.LogInformation("=== DataProcessingJob Started === ID: {JobId}", jobId);

        try
        {
            // Get parameters from JobDataMap
            var dataMap = context.JobDetail.JobDataMap;
            var batchSize = dataMap.GetInt("batchSize");
            var source = dataMap.GetString("source") ?? "Unknown";

            _logger.LogInformation(
                "Processing data from source: {Source}, Batch size: {BatchSize}",
                source,
                batchSize
            );

            // Simulate processing multiple batches
            for (int i = 1; i <= 3; i++)
            {
                _logger.LogInformation("Processing batch {BatchNumber} of 3...", i);
                await Task.Delay(1000);

                // Store progress in context
                context.Result = $"Processed {i * batchSize} records";
            }

            _logger.LogInformation("=== DataProcessingJob Completed === ID: {JobId}", jobId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred in DataProcessingJob");

            // Create a JobExecutionException to tell Quartz about the exception
            var jobException = new JobExecutionException(ex)
            {
                RefireImmediately = false, // Don't retry immediately
            };
            throw jobException;
        }
    }
}
