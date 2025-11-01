# Quick Start Guide

## Getting Started in 5 Minutes

### Option 1: Run with In-Memory Storage (Fastest)

This is the default configuration - no database setup required!

1. **Run the application:**
   ```bash
   dotnet run
   ```

2. **Open your browser:**
   Navigate to `https://localhost:5001` or the URL shown in the console

3. **View the jobs:**
   - Click "View Jobs" on the home page
   - You'll see three jobs running:
     - SampleJob (every 30 seconds)
     - DataProcessingJob (every minute)
     - HealthCheckJob (every 2 minutes)

4. **Try the features:**
   - Click the ?? (play) button to trigger a job manually
   - Click the ?? (pause) button to pause a job
   - Click the ?? (refresh) button to resume a paused job

### Option 2: Run with SQL Server Persistence

For production-ready persistent job storage:

#### Step 1: Setup SQL Server Database

1. Make sure SQL Server is running on your machine

2. Update the connection string in `appsettings.json`:
   ```json
   "ConnectionStrings": {
     "QuartzConnection": "Server=localhost;Database=QuartzDB;User Id=sa;Password=YOUR_PASSWORD;TrustServerCertificate=True;"
   }
   ```

3. Run the database setup script:
   - Open SQL Server Management Studio (SSMS)
   - Connect to your SQL Server instance
   - Open the file: `Database/QuartzSetup.sql`
   - Execute the script (F5)
   - This creates the `QuartzDB` database and all necessary tables

#### Step 2: Enable SQL Server in Code

1. Open `Program.cs`

2. **Comment out** this line:
   ```csharp
   builder.Services.AddQuartzConfiguration(builder.Configuration);
   ```

3. **Uncomment** this line:
   ```csharp
   builder.Services.AddQuartzWithSqlServerPersistence(builder.Configuration);
   ```

4. Save the file

#### Step 3: Run the Application

```bash
dotnet run
```

Now your jobs and triggers are persisted in SQL Server!

## What's Happening?

### When You Run the Application:

1. **Quartz.NET Scheduler starts** automatically as a hosted service
2. **Three jobs are registered:**
   - SampleJob: Demonstrates basic job execution
   - DataProcessingJob: Shows batch processing with parameters
   - HealthCheckJob: Monitors system health

3. **Jobs execute on schedule:**
   - Check the console output to see job execution logs
   - Visit `/Jobs` to see job status in real-time

### Key Features to Explore:

? **Job Dashboard** (`/Jobs`)
   - View all scheduled jobs
   - See next and previous execution times
   - Check job status (Normal, Paused, etc.)

? **Manual Job Triggering**
   - Click the play button to run any job immediately
   - Useful for testing and debugging

? **Job Control**
   - Pause jobs temporarily
   - Resume paused jobs
   - All changes persist across restarts (when using SQL Server)

? **Scheduler Info** (`/Jobs/SchedulerInfo`)
   - See scheduler status and uptime
   - View total jobs executed
   - Monitor scheduler health

## Verify It's Working

### Check the Console Output:

You should see logs like:
```
info: QuartzNETDemo.Jobs.SampleJob[0]
      SampleJob executed at 1/31/2025 10:30:00 AM

info: QuartzNETDemo.Jobs.HealthCheckJob[0]
      >>> Health Check Job Running at 1/31/2025 10:30:00 AM
```

### Check the Jobs Page:

1. Navigate to `/Jobs`
2. You should see all three jobs listed
3. The "Next Fire Time" column shows when each job will run next
4. The "State" column should show "Normal" (green badge)

## Troubleshooting

### Jobs Not Running?

1. Check if the scheduler is started:
   - Visit `/Jobs/SchedulerInfo`
   - Status should show "Running" (green badge)

2. Check the console for errors

3. Make sure the triggers are not paused:
   - Go to `/Jobs`
   - If state is "Paused", click the refresh button to resume

### SQL Server Connection Issues?

1. Verify SQL Server is running:
   ```bash
   # Windows Services
   services.msc
   # Look for "SQL Server (MSSQLSERVER)"
   ```

2. Test the connection string:
   - Make sure the server name is correct
   - Verify username and password
   - Check that the database exists

3. Check firewall settings if using a remote SQL Server

### Still Having Issues?

- Check the full README.md for detailed documentation
- Review the application logs in the console
- Ensure all NuGet packages are restored: `dotnet restore`

## Next Steps

### Customize the Jobs:

1. **Modify existing jobs** in the `Jobs/` folder
2. **Change schedules** in `Configuration/QuartzConfiguration.cs`
3. **Add new jobs:**
   - Create a new class implementing `IJob`
   - Register it in `ConfigureJobs()` method

### Learn More:

- **Cron Expressions**: https://www.freeformatter.com/cron-expression-generator-quartz.html
- **Quartz.NET Docs**: https://www.quartz-scheduler.net/
- **Quartz.NET Tutorial**: https://www.quartz-scheduler.net/documentation/quartz-3.x/tutorial/

## Common Customizations

### Change Job Schedule:

In `Configuration/QuartzConfiguration.cs`, find the job trigger and modify:

```csharp
// Simple schedule (interval-based)
.WithSimpleSchedule(x => x
 .WithIntervalInMinutes(5)  // Change to 5 minutes
    .RepeatForever())

// Cron schedule (time-based)
.WithCronSchedule("0 0 12 * * ?")  // Every day at noon
```

### Add Job Parameters:

```csharp
q.AddJob<YourJob>(opts => opts
    .WithIdentity("YourJob", "YourGroup")
    .UsingJobData("key", "value")     // Add parameters
    .UsingJobData("count", 100));     // Add more parameters
```

### Access Parameters in Job:

```csharp
public async Task Execute(IJobExecutionContext context)
{
    var dataMap = context.JobDetail.JobDataMap;
    var key = dataMap.GetString("key");
    var count = dataMap.GetInt("count");
    
    // Use the parameters...
}
```

---

**?? You're all set! Your Quartz.NET background job scheduler is now running.**

Happy scheduling! ??
