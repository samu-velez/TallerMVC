using Microsoft.EntityFrameworkCore;
using TipCalculator.Web.Data.Entities;

namespace TipCalculator.Web.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options) { }

        public DbSet<Tip> Tips { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 🔹 Configurar precisión para decimales
            modelBuilder.Entity<Tip>()
                .Property(t => t.BillAmount)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Tip>()
                .Property(t => t.TipPercentage)
                .HasColumnType("decimal(5,2)");

            modelBuilder.Entity<Tip>()
                .Property(t => t.TipAmount)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Tip>()
                .Property(t => t.TotalWithTip)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Tip>()
                .Property(t => t.PerPersonAmount)
                .HasColumnType("decimal(18,2)");

            base.OnModelCreating(modelBuilder);
        }
    }
}
