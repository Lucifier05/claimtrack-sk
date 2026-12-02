using Microsoft.EntityFrameworkCore;

namespace ClaimTrack.Claims;

public class ClaimsDb(DbContextOptions<ClaimsDb> options) : DbContext(options)
{
    public DbSet<Claim> Claims => Set<Claim>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Claim>().Property(c => c.Status).HasConversion<string>();
        model.Entity<StatusChange>().Property(s => s.From).HasConversion<string>();
        model.Entity<StatusChange>().Property(s => s.To).HasConversion<string>();
    }
}