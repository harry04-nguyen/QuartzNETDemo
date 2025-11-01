using Quartz;
using QuartzNETDemo.Jobs;

namespace QuartzNETDemo.Configuration;

/// <summary>
/// Configures Quartz.NET jobs and triggers
/// </summary>
public static class QuartzConfiguration
{
    /// <summary>
    /// Configure Quartz services with in-memory storage
    /// </summary>
    public static void AddQuartzConfiguration(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.AddQuartz(q =>
        {
            // Use a unique scheduler ID
            q.SchedulerId = "AUTO";
            q.SchedulerName = "QuartzNETDemoScheduler";

            // Use in-memory store for development
            q.UseSimpleTypeLoader();
            q.UseInMemoryStore();
            q.UseDefaultThreadPool(tp =>
            {
                tp.MaxConcurrency = 10;
            });

            q.UseMicrosoftDependencyInjectionJobFactory();

            // Configure jobs and triggers
            ConfigureJobs(q);
        });

        // Add Quartz hosted service
        services.AddQuartzHostedService(options =>
        {
            // Wait for jobs to complete before shutting down
            options.WaitForJobsToComplete = true;
        });
    }

    /// <summary>
    /// Configure Quartz services with SQL Server persistence enabled
    /// </summary>
    public static void AddQuartzWithSqlServerPersistence(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        var connectionString = configuration.GetConnectionString("QuartzConnection");

        services.AddQuartz(q =>
        {
            q.SchedulerId = "AUTO";
            q.SchedulerName = "QuartzNETDemoScheduler";

            // Configure SQL Server persistence
            q.UsePersistentStore(store =>
            {
                store.UseProperties = true;
                store.UseJsonSerializer();
                store.UseSqlServer(connectionString!);
            });

            q.UseDefaultThreadPool(tp =>
            {
                tp.MaxConcurrency = 10;
            });

            q.UseMicrosoftDependencyInjectionJobFactory();

            // Configure jobs and triggers
            ConfigureJobs(q);
        });

        services.AddQuartzHostedService(options =>
        {
            options.WaitForJobsToComplete = true;
        });
    }

    private static void ConfigureJobs(IServiceCollectionQuartzConfigurator q)
    {
        // Job 1: SampleJob - runs every 30 seconds
        var sampleJobKey = new JobKey("SampleJob", "DemoGroup");
        q.AddJob<SampleJob>(opts =>
            opts.WithIdentity(sampleJobKey)
                .WithDescription("A sample job that runs every 30 seconds")
                .UsingJobData("message", "Hello from SampleJob!")
        );

        q.AddTrigger(opts =>
            opts.ForJob(sampleJobKey)
                .WithIdentity("SampleJobTrigger", "DemoGroup")
                .WithDescription("Trigger for SampleJob")
                .WithSimpleSchedule(x => x.WithIntervalInSeconds(30).RepeatForever())
                .StartNow()
        );

        // Job 2: DataProcessingJob - runs every 1 minute
        var dataJobKey = new JobKey("DataProcessingJob", "ProcessingGroup");
        q.AddJob<DataProcessingJob>(opts =>
            opts.WithIdentity(dataJobKey)
                .WithDescription("Data processing job")
                .StoreDurably()
                .UsingJobData("batchSize", 100)
                .UsingJobData("source", "Database")
        );

        q.AddTrigger(opts =>
            opts.ForJob(dataJobKey)
                .WithIdentity("DataProcessingTrigger", "ProcessingGroup")
                .WithCronSchedule("0 * * * * ?") // Every minute
                .WithDescription("Runs data processing every minute")
        );

        // Job 3: HealthCheckJob - runs every 2 minutes
        var healthJobKey = new JobKey("HealthCheckJob", "MaintenanceGroup");
        q.AddJob<HealthCheckJob>(opts =>
            opts.WithIdentity(healthJobKey)
                .WithDescription("System health check job")
                .StoreDurably()
        );

        q.AddTrigger(opts =>
            opts.ForJob(healthJobKey)
                .WithIdentity("HealthCheckTrigger", "MaintenanceGroup")
                .WithCronSchedule("0 0/2 * * * ?") // Every 2 minutes
                .WithDescription("Health check every 2 minutes")
        );
    }
}
