using Demo05.Models;
using Microsoft.EntityFrameworkCore;

namespace Demo05.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Recomendation> Recomendations { get; set; } = null!;
        public DbSet<Product> Products { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasPostgresExtension("vector");

            modelBuilder.Entity<Product>(entity =>
            {
                entity.ToTable("products");
                entity.HasKey(e => e.Id);

                entity.Property(x => x.Id).HasColumnName("id").UseIdentityAlwaysColumn();
                entity.Property(x => x.Title).HasColumnName("title");
                entity.Property(x => x.Category).HasColumnName("category");
                entity.Property(x => x.Summary).HasColumnName("summary");
                entity.Property(x => x.Description).HasColumnName("description");
            });

            modelBuilder.Entity<Recomendation>(entity =>
            {
                entity.ToTable("recomendations");
                entity.HasKey(e => e.Id);
                entity.Property(x => x.Id).HasColumnName("id").UseIdentityAlwaysColumn();
                entity.Property(x => x.Title).HasColumnName("title");
                entity.Property(x => x.Category).HasColumnName("category");
                entity.Property(x => x.Embedding).HasColumnName("embedding")
                    .HasColumnType("vector(1536)");
            });
        }
    }
}
