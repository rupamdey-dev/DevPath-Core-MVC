using DevPath.Models;
using Microsoft.EntityFrameworkCore;

namespace DevPath.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // These represent your tables
        public DbSet<Roadmap> Roadmaps { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // You can add Seed Data or Fluent API configurations here later if needed
        }
    }
}