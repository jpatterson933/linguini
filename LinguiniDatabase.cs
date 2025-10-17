using Microsoft.EntityFrameworkCore;

namespace LinguiniTracker;

public class LinguiniDatabase : DbContext
{
    public LinguiniDatabase(DbContextOptions<LinguiniDatabase> options) : base(options)
    {
    }

    public DbSet<Activity> Activities { get; set; }
}
