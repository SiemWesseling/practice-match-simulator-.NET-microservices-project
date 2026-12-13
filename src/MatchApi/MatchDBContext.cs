using Microsoft.EntityFrameworkCore;

namespace MatchApi;

public class MatchDbContext(DBContextOptions<MatchDbContext> Options) : DBContext(Options)
{
    public DbSet<Match> Matches => Set<Match>();

    protected override void onModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Match>(entity =>
        {
            entity.Property(m => m.HomeTeam).HasMaxLength(100);
            entity.Property(m => m.AwayTeam).HasMaxLength(100);
            entity.Property(m => m.Status).HasConversion<string>().HasMaxLength(20);
            entity.Property(m => m.CreatedAt);
        });
    }
}