using Microsoft.EntityFrameworkCore;
using WMS.Models;

namespace WMS.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<Movement> Movements { get; set; }
        public DbSet<Triage> Triages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configurações adicionais para os modelos, se necessário
            modelBuilder.Entity<Product>().HasIndex(p => p.SKU).IsUnique();
        }
    }
}
