# Quartz.NET Demo - Background Job Scheduling with SQL Server Persistence

This is a complete demonstration of Quartz.NET integration in an ASP.NET Core 8 MVC application with SQL Server persistence support.

## Features

- ? **Job Scheduling**: Schedule jobs to run at specific times or intervals
- ? **SQL Server Persistence**: Store job and trigger information in SQL Server
- ? **Job Management UI**: Web interface to view, trigger, pause, and resume jobs
- ? **Multiple Job Types**: Sample jobs demonstrating different scheduling patterns
- ? **Dependency Injection**: Fully integrated with ASP.NET Core DI container

## Configured Jobs

### 1. SampleJob
- **Schedule**: Every 30 seconds
- **Purpose**: Demonstrates basic Quartz.NET functionality
- **Features**: JobDataMap usage, logging execution details

### 2. DataProcessingJob
- **Schedule**: Every minute (Cron: `0 * * * * ?`)
- **Purpose**: Simulates batch data processing
- **Features**: 
  - Prevents concurrent execution with `[DisallowConcurrentExecution]`
  - Processes data in batches
  - Error handling with JobExecutionException

### 3. HealthCheckJob
- **Schedule**: Every 2 minutes (Cron: `0 0/2 * * * ?`)
- **Purpose**: Performs system health checks
- **Features**: Reports memory usage and system uptime

## Prerequisites

- .NET 8 SDK
- SQL Server (Express, Developer, or Standard edition)
- Visual Studio 2022 or VS Code

## Setup Instructions

### Step 1: Configure Database

1. **Update Connection String** in `appsettings.json`:
   ```json
   "ConnectionStrings": {
     "QuartzConnection": "Server=YOUR_SERVER;Database=QuartzDB;User Id=YOUR_USER;Password=YOUR_PASSWORD;TrustServerCertificate=True;"
 }
   ```

2. **Run SQL Setup Script**:
   - Open SQL Server Management Studio (SSMS)
   - Execute the script: `Database/QuartzSetup.sql`
   - This creates the `QuartzDB` database and all required Quartz.NET tables

### Step 2: Choose Storage Mode

By default, the application uses **in-memory storage** for quick testing.

#### To Enable SQL Server Persistence:

1. Open `Program.cs`
2. Comment out the in-memory line:
   ```csharp
   // builder.Services.AddQuartzConfiguration(builder.Configuration);
   ```
3. Uncomment the SQL Server persistence line:
   ```csharp
   builder.Services.AddQuartzWithSqlServerPersistence(builder.Configuration);
   ```

### Step 3: Run the Application

```bash
dotnet restore
dotnet build
dotnet run
```

The application will start on `https://localhost:5001` (or the configured port).

## Using the Application

### Home Page
- Overview of the Quartz.NET demo
- Quick links to job management

### Jobs Management (`/Jobs`)
- View all configured jobs
- See job status, next fire time, and previous fire time
- **Actions**:
  - **Trigger Now**: Manually execute a job immediately
  - **Pause**: Temporarily pause a job
  - **Resume**: Resume a paused job

### Scheduler Information (`/Jobs/SchedulerInfo`)
- View scheduler details
- Check scheduler status
- See total jobs executed
- View uptime information

## Project Structure

```
QuartzNETDemo/
??? Configuration/
?   ??? QuartzConfiguration.cs      # Quartz.NET setup and job configuration
??? Controllers/
?   ??? HomeController.cs  # Home page controller
?   ??? JobsController.cs           # Job management controller
??? Jobs/
?   ??? SampleJob.cs      # Basic demo job
?   ??? DataProcessingJob.cs        # Batch processing job
?   ??? HealthCheckJob.cs   # Health check job
??? Views/
???? Home/
?   ?   ??? Index.cshtml            # Home page
?   ??? Jobs/
?       ??? Index.cshtml  # Job list view
?       ??? SchedulerInfo.cshtml    # Scheduler info view
??? Database/
?   ??? QuartzSetup.sql            # SQL Server setup script
??? appsettings.json# Configuration
??? Program.cs      # Application entry point
??? README.md     # This file
```

## NuGet Packages

- **Quartz** (3.15.1): Core Quartz.NET library
- **Quartz.Extensions.Hosting** (3.15.1): ASP.NET Core integration
- **Quartz.Serialization.Json** (3.15.1): JSON serialization for job data
- **Microsoft.Data.SqlClient** (6.1.2): SQL Server connectivity

## Configuration Options

### appsettings.json

```json
{
  "ConnectionStrings": {
    "QuartzConnection": "YOUR_CONNECTION_STRING"
  },
  "Logging": {
    "LogLevel": {
      "Quartz": "Information"  // Set to Debug for detailed logs
    }
  }
}
```

### Quartz Configuration in QuartzConfiguration.cs

```csharp
// In-Memory (Default - for development)
q.UseInMemoryStore();

// SQL Server Persistence (for production)
q.UsePersistentStore(store =>
{
    store.UseProperties = true;
    store.UseJsonSerializer();
    store.UseSqlServer(connectionString);
});
```

## Cron Expression Examples

- `0 * * * * ?` - Every minute
- `0 0/2 * * * ?` - Every 2 minutes
- `0 0 * * * ?` - Every hour
- `0 0 0 * * ?` - Every day at midnight
- `0 0 12 * * MON-FRI` - Every weekday at noon

## Troubleshooting

### Jobs Not Executing

1. Check the Output/Debug console for Quartz logs
2. Verify the scheduler is started (check Scheduler Info page)
3. Ensure trigger state is "Normal" (not "Paused")

### SQL Server Connection Issues

1. Verify connection string in `appsettings.json`
2. Ensure SQL Server is running
3. Check that QuartzDB database exists
4. Verify user has appropriate permissions

### Build Errors

1. Restore NuGet packages: `dotnet restore`
2. Clean and rebuild: `dotnet clean && dotnet build`

## Additional Resources

- [Quartz.NET Documentation](https://www.quartz-scheduler.net/documentation/)
- [Quartz.NET GitHub](https://github.com/quartznet/quartznet)
- [Cron Expression Generator](https://www.freeformatter.com/cron-expression-generator-quartz.html)

## License

This is a demo project for learning purposes.

## Author

Created as a demonstration of Quartz.NET with ASP.NET Core 8 and SQL Server persistence.
