using Microsoft.EntityFrameworkCore;

namespace Server.Models
{
    public class CacheDbContext : DbContext
    {
        public DbSet<CacheItem> CacheItems { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-P2DV77A\\SQLEXPRESS;Database=CacheDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CacheItem>().HasKey(x => x.Key);
            modelBuilder.Entity<CacheItem>().Property(x => x.Key).HasMaxLength(50).IsRequired();
            modelBuilder.Entity<CacheItem>().Property(x => x.Value).HasMaxLength(500).IsRequired();
        }
    }
}
