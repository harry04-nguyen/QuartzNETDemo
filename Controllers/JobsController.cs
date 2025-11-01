using Microsoft.AspNetCore.Mvc;
using Quartz;
using Quartz.Impl.Matchers;

namespace QuartzNETDemo.Controllers;

/// <summary>
/// Controller for managing Quartz.NET jobs
/// </summary>
public class JobsController : Controller
{
    private readonly ISchedulerFactory _schedulerFactory;
    private readonly ILogger<JobsController> _logger;

    public JobsController(ISchedulerFactory schedulerFactory, ILogger<JobsController> logger)
    {
        _schedulerFactory = schedulerFactory;
        _logger = logger;
    }

    /// <summary>
    /// Display all jobs and their status
    /// </summary>
    public async Task<IActionResult> Index()
    {
        var scheduler = await _schedulerFactory.GetScheduler();
        var jobGroups = await scheduler.GetJobGroupNames();
        var jobDetails = new List<JobInfo>();

        foreach (var group in jobGroups)
        {
            var jobKeys = await scheduler.GetJobKeys(GroupMatcher<JobKey>.GroupEquals(group));

            foreach (var jobKey in jobKeys)
            {
                var detail = await scheduler.GetJobDetail(jobKey);
                var triggers = await scheduler.GetTriggersOfJob(jobKey);

                foreach (var trigger in triggers)
                {
                    var triggerState = await scheduler.GetTriggerState(trigger.Key);
                    var nextFireTime = trigger.GetNextFireTimeUtc();
                    var previousFireTime = trigger.GetPreviousFireTimeUtc();

                    jobDetails.Add(
                        new JobInfo
                        {
                            JobName = jobKey.Name,
                            JobGroup = jobKey.Group,
                            Description = detail?.Description ?? "No description",
                            TriggerName = trigger.Key.Name,
                            TriggerState = triggerState.ToString(),
                            NextFireTime = nextFireTime?.LocalDateTime,
                            PreviousFireTime = previousFireTime?.LocalDateTime,
                        }
                    );
                }
            }
        }

        return View(jobDetails);
    }

    /// <summary>
    /// Trigger a job manually
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> TriggerJob(string jobName, string jobGroup)
    {
        try
        {
            var scheduler = await _schedulerFactory.GetScheduler();
            var jobKey = new JobKey(jobName, jobGroup);

            await scheduler.TriggerJob(jobKey);

            _logger.LogInformation(
                "Manually triggered job: {JobName} in group {JobGroup}",
                jobName,
                jobGroup
            );
            TempData["Success"] = $"Job '{jobName}' triggered successfully!";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error triggering job: {JobName}", jobName);
            TempData["Error"] = $"Error triggering job: {ex.Message}";
        }

        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Pause a job
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> PauseJob(string jobName, string jobGroup)
    {
        try
        {
            var scheduler = await _schedulerFactory.GetScheduler();
            var jobKey = new JobKey(jobName, jobGroup);

            await scheduler.PauseJob(jobKey);

            _logger.LogInformation("Paused job: {JobName} in group {JobGroup}", jobName, jobGroup);
            TempData["Success"] = $"Job '{jobName}' paused successfully!";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error pausing job: {JobName}", jobName);
            TempData["Error"] = $"Error pausing job: {ex.Message}";
        }

        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Resume a paused job
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> ResumeJob(string jobName, string jobGroup)
    {
        try
        {
            var scheduler = await _schedulerFactory.GetScheduler();
            var jobKey = new JobKey(jobName, jobGroup);

            await scheduler.ResumeJob(jobKey);

            _logger.LogInformation("Resumed job: {JobName} in group {JobGroup}", jobName, jobGroup);
            TempData["Success"] = $"Job '{jobName}' resumed successfully!";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error resuming job: {JobName}", jobName);
            TempData["Error"] = $"Error resuming job: {ex.Message}";
        }

        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Get scheduler information
    /// </summary>
    public async Task<IActionResult> SchedulerInfo()
    {
        var scheduler = await _schedulerFactory.GetScheduler();
        var metadata = await scheduler.GetMetaData();

        var info = new SchedulerInfo
        {
            SchedulerName = metadata.SchedulerName,
            SchedulerInstanceId = metadata.SchedulerInstanceId,
            SchedulerType = metadata.SchedulerType.Name,
            IsStarted = metadata.Started,
            IsShutdown = metadata.Shutdown,
            JobsExecuted = metadata.NumberOfJobsExecuted,
            RunningSince = metadata.RunningSince?.LocalDateTime,
        };

        return View(info);
    }
}

public class JobInfo
{
    public string JobName { get; set; } = string.Empty;
    public string JobGroup { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string TriggerName { get; set; } = string.Empty;
    public string TriggerState { get; set; } = string.Empty;
    public DateTime? NextFireTime { get; set; }
    public DateTime? PreviousFireTime { get; set; }
}

public class SchedulerInfo
{
    public string SchedulerName { get; set; } = string.Empty;
    public string SchedulerInstanceId { get; set; } = string.Empty;
    public string SchedulerType { get; set; } = string.Empty;
    public bool IsStarted { get; set; }
    public bool IsShutdown { get; set; }
    public int JobsExecuted { get; set; }
    public DateTime? RunningSince { get; set; }
}
