using Microsoft.EntityFrameworkCore;

namespace CorporateRPG.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // DbSets will be added here as we create entities
    // Example:
    // public DbSet<GameSession> GameSessions => Set<GameSession>();
    // public DbSet<Scenario> Scenarios => Set<Scenario>();
    // public DbSet<TeamDecision> TeamDecisions => Set<TeamDecision>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure entity relationships and constraints here
    }
}
