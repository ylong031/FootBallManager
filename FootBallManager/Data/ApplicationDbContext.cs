using Microsoft.AspNetCore.Identity;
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
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<IdentityRole>().HasData(
                new IdentityRole
                {
                    /*Why we use GUIDs for IDs: Always Unique
                   GUIDs make sure every role(like "Employee" or "Admin") 
                   has a unique ID that won’t accidentally match something else.*/

                    // NormalizedName is used for case-insensitive comparisons
                    Id = "889e93dc-ddca-47f1-bd27-8c2e8cd40a1d",
                    Name = "Administrator",
                    NormalizedName = "Administrator"


                },

                new IdentityRole
                {
                    Id = "00fe64fc-5fe5-4c57-9c42-7467f072329c",
                    Name = "Manager",
                    NormalizedName = "Manager"

                },
                new IdentityRole
                {
                    Id = "6fb4f8bd-053f-49b2-913f-e8328357b4a2",
                    Name = "Player",
                    NormalizedName = "Player"
                });

            var hasher = new PasswordHasher<IdentityUser>();
            builder.Entity<IdentityUser>().HasData(
            new IdentityUser
            {
                Id = "72689a89-0739-4534-834c-23964c08d148",
                Email = "admin@gmail.com",
                NormalizedEmail = "ADMIN@GMAIL.COM",
                NormalizedUserName = "ADMIN@GMAIL.COM",
                UserName = "admin@gmail.com",
                PasswordHash = hasher.HashPassword(null, "Pokemon@123"),
                EmailConfirmed = true,
               
            }
            );

            builder.Entity<IdentityUserRole<string>>().HasData(
           new IdentityUserRole<string>
           {
               RoleId = "889e93dc-ddca-47f1-bd27-8c2e8cd40a1d", // Administrator Role
               UserId = "72689a89-0739-4534-834c-23964c08d148" // Admin User
           } //ManyToMany Relationship join table      
           );
        }
        public DbSet<Player> Players => Set<Player>();
        public DbSet<Team> Teams => Set<Team>();
        
        public DbSet<Position> Positions => Set<Position>();

        public DbSet<Nationality> Nationalities => Set<Nationality>();
        public DbSet<PlayerContract> PlayerContracts => Set<PlayerContract>();



    }
}
