using Microsoft.EntityFrameworkCore;
using Mission_10_APIWebApp.Models;

namespace Mission_10_APIWebApp.Data;

public class BowlingLeagueContext : DbContext
{
    public BowlingLeagueContext(DbContextOptions<BowlingLeagueContext> options) : base(options) { }

    public DbSet<Bowler> Bowlers { get; set; }
    public DbSet<Team> Teams { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Bowler>().HasKey(b => b.BowlerID);
        modelBuilder.Entity<Team>().HasKey(t => t.TeamID);

        modelBuilder.Entity<Bowler>()
            .HasOne(b => b.Team)
            .WithMany(t => t.Bowlers)
            .HasForeignKey(b => b.TeamID);
    }
}
