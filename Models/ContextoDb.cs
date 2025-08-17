using Microsoft.EntityFrameworkCore;

namespace Models
{
    /// <summary>
    /// Represents the database context for the application.
    /// </summary>
    public class ContextoDb : DbContext
    {
        public ContextoDb(DbContextOptions<ContextoDb> options) : base(options)
        {
        }

        public DbSet<Cuentas> Cuentas { get; set; } = null!;
        public DbSet<Cliente> Clientes { get; set; } = null!;
        public DbSet<Movimientos> Movimientos { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Cuentas>().ToTable("Cuentas");
            modelBuilder.Entity<Cliente>().ToTable("Clientes");
            modelBuilder.Entity<Movimientos>().ToTable("movimientos");

            modelBuilder.Entity<Cuentas>()
                .HasOne<Cliente>()
                .WithMany()
                .HasForeignKey(c => c.cliente_id)
                .OnDelete(DeleteBehavior.Cascade);
                
            modelBuilder.Entity<Movimientos>()
                .HasOne<Cuentas>()
                .WithMany()
                .HasForeignKey(m => m.cuentas_id)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}