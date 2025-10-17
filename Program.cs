using System.Text.Json.Serialization;
using LinguiniTracker;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<LinguiniDatabase>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("LinguiniDatabase")
        ?? "Data Source=linguini.db"));

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

await EnsureDatabaseIsCreated(app);

app.UseCors();
app.UseDefaultFiles();
app.UseStaticFiles();

MapActivityEndpoints(app);
MapSummaryEndpoints(app);

app.Run();

async Task EnsureDatabaseIsCreated(WebApplication application)
{
    using var scope = application.Services.CreateScope();
    var database = scope.ServiceProvider.GetRequiredService<LinguiniDatabase>();
    await database.Database.EnsureCreatedAsync();
}

void MapActivityEndpoints(WebApplication application)
{
    application.MapPost("/activities/batch", async (List<ActivityType> activityTypes, LinguiniDatabase database) =>
    {
        var timestamp = DateTime.UtcNow;
        var activities = activityTypes.Select(type => new Activity
        {
            Type = type,
            Timestamp = timestamp
        }).ToList();

        database.Activities.AddRange(activities);
        await database.SaveChangesAsync();
        return Results.Ok(new { count = activities.Count, activities });
    });

    application.MapPost("/activities", async (Activity activity, LinguiniDatabase database) =>
    {
        activity.Timestamp = DateTime.UtcNow;
        database.Activities.Add(activity);
        await database.SaveChangesAsync();
        return Results.Created($"/activities/{activity.Id}", activity);
    });

    application.MapGet("/activities", async (LinguiniDatabase database) =>
    {
        var activities = await database.Activities
            .OrderByDescending(a => a.Timestamp)
            .ToListAsync();
        return Results.Ok(activities);
    });

    application.MapGet("/activities/{id}", async (int id, LinguiniDatabase database) =>
    {
        var activity = await database.Activities.FindAsync(id);
        return activity is null ? Results.NotFound() : Results.Ok(activity);
    });
}

void MapSummaryEndpoints(WebApplication application)
{
    application.MapGet("/summary/weekly", async (LinguiniDatabase database) =>
    {
        var oneWeekAgo = DateTime.UtcNow.AddDays(-7);
        var summary = await BuildSummaryForPeriod(database, oneWeekAgo, "Last 7 Days");
        return Results.Ok(summary);
    });

    application.MapGet("/summary/monthly", async (LinguiniDatabase database) =>
    {
        var oneMonthAgo = DateTime.UtcNow.AddMonths(-1);
        var summary = await BuildSummaryForPeriod(database, oneMonthAgo, "Last 30 Days");
        return Results.Ok(summary);
    });
}

async Task<ActivitySummary> BuildSummaryForPeriod(LinguiniDatabase database, DateTime startDate, string periodName)
{
    var activitiesInPeriod = await database.Activities
        .Where(a => a.Timestamp >= startDate)
        .ToListAsync();

    var activityCounts = activitiesInPeriod
        .GroupBy(a => a.Type)
        .ToDictionary(g => g.Key, g => g.Count());

    var allActivityTypes = Enum.GetValues<ActivityType>();
    foreach (var activityType in allActivityTypes)
    {
        if (!activityCounts.ContainsKey(activityType))
        {
            activityCounts[activityType] = 0;
        }
    }

    return new ActivitySummary
    {
        Period = periodName,
        ActivityCounts = activityCounts,
        TotalActivities = activitiesInPeriod.Count
    };
}
