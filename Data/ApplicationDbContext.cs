using LuftbornCodeTest.Models;
using Microsoft.EntityFrameworkCore;

namespace LuftbornCodeTest.Data
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options):base(options) { }
        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(product => product.Id);

                entity.Property(product => product.Name).IsRequired().HasMaxLength(150);

                entity.Property(product => product.Description).HasMaxLength(500);

                entity.Property(product => product.Price).HasColumnType("decimal(18,2)");

                entity.Property(product => product.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

            });
        }
    }
}
