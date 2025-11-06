using Microsoft.EntityFrameworkCore;

namespace DashboardDenuncias.Models
{
    public class DataMartContext : DbContext
    {
        public DataMartContext(DbContextOptions<DataMartContext> options) : base(options) { }

        // Tablas del Data Mart
        public DbSet<THDenuncias> THDenuncias { get; set; }
        public DbSet<DimModalidad> DimModalidad { get; set; }
        public DbSet<DimUbicacion> DimUbicacion { get; set; }
        public DbSet<DimTiempo> DimTiempo { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 🔹 Claves primarias
            modelBuilder.Entity<THDenuncias>().HasKey(d => d.IdHecho);
            modelBuilder.Entity<DimModalidad>().HasKey(m => m.IdModalidad);
            modelBuilder.Entity<DimUbicacion>().HasKey(u => u.IdUbicacion);
            modelBuilder.Entity<DimTiempo>().HasKey(t => t.IdTiempo);

            // 🔹 Relaciones entre tablas
            modelBuilder.Entity<THDenuncias>()
                .HasOne(d => d.DimModalidad)
                .WithMany(m => m.THDenuncias)
                .HasForeignKey(d => d.IdModalidad)
                .HasConstraintName("FK_Hechos_De_id_modalidad");

            modelBuilder.Entity<THDenuncias>()
                .HasOne(d => d.DimUbicacion)
                .WithMany(u => u.THDenuncias)
                .HasForeignKey(d => d.IdUbicacion)
                .HasConstraintName("FK_Hechos_De_id_ubicacion");

            modelBuilder.Entity<THDenuncias>()
                .HasOne(d => d.DimTiempo)
                .WithMany(t => t.THDenuncias)
                .HasForeignKey(d => d.IdTiempo)
                .HasConstraintName("FK_Hechos_De_id_tiempo");

            // 🔹 Nombres de tablas
            modelBuilder.Entity<THDenuncias>().ToTable("THDenuncias", "dbo");
            modelBuilder.Entity<DimModalidad>().ToTable("DimModalidad", "dbo");
            modelBuilder.Entity<DimUbicacion>().ToTable("DimUbicacion", "dbo");
            modelBuilder.Entity<DimTiempo>().ToTable("DimTiempo", "dbo");

            base.OnModelCreating(modelBuilder);
        }

        // 🔹 Configuración adicional: aumentar timeout de ejecución
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Server=LITHA\\SQLEXPRESS;Database=DM_Denuncias_Policiales;User Id=sa;Password=1234;TrustServerCertificate=True;",
                    sqlOptions =>
                    {
                        sqlOptions.CommandTimeout(120); // ⏱️ Espera hasta 120 segundos
                    });
            }
        }
    }
}
