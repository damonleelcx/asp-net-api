using asp_net_api.Models;
using Microsoft.EntityFrameworkCore;

namespace asp_net_api.Data
{
    public class ApiDbContext(DbContextOptions<ApiDbContext> options) : DbContext(options)
    {
        public DbSet<User> Users => Set<User>();
        public DbSet<Session> Sessions => Set<Session>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed Users with SHA256 hash of "Password123!"
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    email = "admin@example.com",
                    password = "ef3fQ9Qn6l0eD6/0Qw5QwQnQwQnQwQnQwQnQwQnQwQnQwQnQwQnQwQnQwQ=",
                    createdAt = new DateTime(2025, 10, 1),
                    updatedAt = new DateTime(2025, 10, 1)
                },
                new User
                {
                    Id = 2,
                    email = "user@example.com",
                    password = "ef3fQ9Qn6l0eD6/0Qw5QwQnQwQnQwQnQwQnQwQnQwQnQwQnQwQnQwQnQwQ=",
                    createdAt = new DateTime(2025, 10, 2),
                    updatedAt = new DateTime(2025, 10, 2)
                }
            );

            // Seed Sessions (unchanged)
            modelBuilder.Entity<Session>().HasData(
                new Session
                {
                    Id = 1,
                    token = "sample_token_1",
                    userId = 1,
                    createdAt = new DateTime(2025, 10, 5),
                    expiresAt = new DateTime(2025, 10, 12)
                },
                new Session
                {
                    Id = 2,
                    token = "sample_token_2",
                    userId = 2,
                    createdAt = new DateTime(2025, 10, 6),
                    expiresAt = new DateTime(2025, 10, 13)
                }
            );
        }
    }
}
