using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FootBallManager.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Player> Players => Set<Player>();
        public DbSet<Team> Teams => Set<Team>();
        
        public DbSet<Position> Positions => Set<Position>();

        public DbSet<Nationality> Nationalities => Set<Nationality>();
        public DbSet<PlayerContract> PlayerContracts => Set<PlayerContract>();



    }
}
