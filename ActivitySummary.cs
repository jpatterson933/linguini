namespace LinguiniTracker;

public class ActivitySummary
{
    public required string Period { get; set; }
    public required Dictionary<ActivityType, int> ActivityCounts { get; set; }
    public int TotalActivities { get; set; }
}
