using Microsoft.EntityFrameworkCore;

namespace ApiTaskApp.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options): base(options)
        {
        }

        public DbSet<Models.Task> Tasks { get; set; }

    }
}
