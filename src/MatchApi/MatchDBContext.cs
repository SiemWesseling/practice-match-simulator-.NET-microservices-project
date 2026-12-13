using Microsoft.EntityFrameworkCore;

namespace MatchApi;

public class MatchDbContext(DbContextOptions<MatchDbContext> Options) : DbContext(Options)
{
    public DbSet<Match> Matches => Set<Match>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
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