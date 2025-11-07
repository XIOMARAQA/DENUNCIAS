using Microsoft.EntityFrameworkCore;

namespace DashboardDenuncias.Models
{
    public class DataMartContext : DbContext
    {
        public DataMartContext(DbContextOptions<DataMartContext> options) : base(options) { }

        // Tablas del Data Mart
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Rol> Roles { get; set; }
        public DbSet<THDenuncias> THDenuncias { get; set; }
        public DbSet<DimModalidad> DimModalidad { get; set; }
        public DbSet<DimUbicacion> DimUbicacion { get; set; }
        public DbSet<DimTiempo> DimTiempo { get; set; }
        public DbSet<ModalidadTotal> ModalidadTotales { get; set; }
        public DbSet<UbicacionTotal> UbicacionTotales { get; set; }
        public DbSet<MensualTotal> MensualTotales { get; set; }
        public DbSet<DelitoDeptoTotal> DelitoDeptoTotales { get; set; }
        public DbSet<ModalidadAnioTotal> ModalidadAnioTotales { get; set; }
        public DbSet<ViolenciaDistritoTotal> ViolenciaDistritoTotales { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 🔹 Claves primarias y relaciones de usuario/rol
            modelBuilder.Entity<Usuario>().HasKey(u => u.id_usuario);
            modelBuilder.Entity<Rol>().HasKey(r => r.id_rol);

            modelBuilder.Entity<Usuario>()
                .HasOne(u => u.Rol)
                .WithMany(r => r.Usuarios)
                .HasForeignKey(u => u.id_rol)
                .HasConstraintName("FK_Usuarios_Roles");

            // 🔹 Claves primarias de dimensiones y tabla de hechos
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

            // 🔹 Nombres de tablas en el esquema dbo
            modelBuilder.Entity<THDenuncias>().ToTable("THDenuncias", "dbo");
            modelBuilder.Entity<DimModalidad>().ToTable("DimModalidad", "dbo");
            modelBuilder.Entity<DimUbicacion>().ToTable("DimUbicacion", "dbo");
            modelBuilder.Entity<DimTiempo>().ToTable("DimTiempo", "dbo");
            modelBuilder.Entity<Usuario>().ToTable("Usuarios", "dbo");
            modelBuilder.Entity<Rol>().ToTable("Roles", "dbo");

            // 🔹 DTOs sin clave (para consultas agregadas)
            modelBuilder.Entity<ModalidadTotal>().HasNoKey();
            modelBuilder.Entity<UbicacionTotal>().HasNoKey();
            modelBuilder.Entity<MensualTotal>().HasNoKey();
            modelBuilder.Entity<DelitoDeptoTotal>().HasNoKey();
            modelBuilder.Entity<ModalidadAnioTotal>().HasNoKey();
            modelBuilder.Entity<ViolenciaDistritoTotal>().HasNoKey();

            base.OnModelCreating(modelBuilder);
        }

        // 🔹 Configuración adicional: aumentar timeout de ejecución
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Server=LITHA\\SQLEXPRESS;Database=DMDenunciasPoliciales;User Id=sa;Password=1234;TrustServerCertificate=True;",
                    sqlOptions =>
                    {
                        sqlOptions.CommandTimeout(120); // ⏱️ Espera hasta 120 segundos
                    });
            }
        }
    }
}
