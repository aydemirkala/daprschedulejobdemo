using Dapr.Jobs;
using Dapr.Jobs.Extensions;
using Dapr.Jobs.Models;
using System.Text;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(5000);
});

// Register Dapr Jobs client
builder.Services.AddDaprJobsClient();

var app = builder.Build();

// Health check endpoint
app.MapGet("/", () => "Dapr Job API Demo is running!");

// Endpoint to schedule a new job
app.MapPost("/schedule-job", async (DaprJobsClient jobsClient, ILogger<Program> logger) =>
{
    var jobName = "my-simple-job";
    
    // Create job payload
    var jobData = new
    {
        task = "simple-task",
        metadata = new
        {
            description = "This is a simple recurring job demo"
        }
    };
    
    var serializedJobData = JsonSerializer.SerializeToUtf8Bytes(jobData);

    try
    {
        // Schedule the job using DaprJobSchedule.FromDuration
        await jobsClient.ScheduleJobAsync(
            jobName, 
            DaprJobSchedule.FromDuration(TimeSpan.FromMinutes(2)), // Run every 2 minutes
            serializedJobData, 
            repeats: 10  // Run 10 times
        );
        
        logger.LogInformation("Job '{jobName}' scheduled successfully", jobName);
        return Results.Ok($"Job '{jobName}' scheduled successfully");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Failed to schedule job");
        return Results.Problem($"Failed to schedule job: {ex.Message}");
    }
});

// Endpoint to delete a job
app.MapDelete("/delete-job/{jobName}", async (string jobName, DaprJobsClient jobsClient, ILogger<Program> logger) =>
{
    try
    {
#pragma warning disable CS0618 // DeleteJobAsync is in alpha stage
        await jobsClient.DeleteJobAsync(jobName);
#pragma warning restore CS0618
        logger.LogInformation("Job '{jobName}' deleted successfully", jobName);
        return Results.Ok($"Job '{jobName}' deleted successfully");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Failed to delete job");
        return Results.Problem($"Failed to delete job: {ex.Message}");
    }
});

// Map Dapr job handler endpoint - This handles the actual job execution
app.MapDaprScheduledJobHandler(async (string jobName, ReadOnlyMemory<byte> jobPayload, ILogger<Program> logger, CancellationToken cancellationToken) =>
{
    logger.LogInformation("========================================");
    logger.LogInformation("Job '{jobName}' started at {time}", jobName, DateTime.UtcNow);

    // Parse payload if any
    if (jobPayload.Length > 0)
    {
        var payloadString = Encoding.UTF8.GetString(jobPayload.Span);
        logger.LogInformation("Job payload: {payload}", payloadString);
    }

    // Handle different jobs
    if (jobName == "my-simple-job")
    {
        logger.LogInformation("Executing my-simple-job...");
        
        // Simulate some work
        await Task.Delay(TimeSpan.FromSeconds(3), cancellationToken);
        
        logger.LogInformation("My-simple-job completed successfully!");
    }
    else
    {
        logger.LogInformation("Unknown job: {jobName}", jobName);
    }

    logger.LogInformation("Job '{jobName}' finished at {time}", jobName, DateTime.UtcNow);
    logger.LogInformation("========================================");
});

app.Run();

