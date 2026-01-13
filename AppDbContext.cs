using Microsoft.EntityFrameworkCore;
// A linha "using webapp.Models;" foi removida porque o ficheiro está na raiz

namespace webapp
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Como o PedidoFatura está no mesmo namespace (webapp), não precisa de import
        public DbSet<PedidoFatura> PedidosFaturas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<PedidoFatura>()
                .Property(p => p.ValorComIva)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<PedidoFatura>()
                .Property(p => p.ValorSemIva)
                .HasColumnType("decimal(18,2)");
        }
    }
}