using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DashboardDenuncias.Models
{
    [Table("THDenuncias", Schema = "dbo")]
    public class THDenuncias
    {
        [Key]
        [Column("id_hecho")]
        public int IdHecho { get; set; }

        [Column("id_tiempo")]
        public int IdTiempo { get; set; }

        [Column("id_ubicacion")]
        public int IdUbicacion { get; set; }

        [Column("id_modalidad")]
        public int IdModalidad { get; set; }

        [Column("cantidad")]
        public int Cantidad { get; set; }

        // Relaciones de navegación con anotaciones explícitas
        [ForeignKey("IdTiempo")]
        public DimTiempo? DimTiempo { get; set; }

        [ForeignKey("IdUbicacion")]
        public DimUbicacion? DimUbicacion { get; set; }

        [ForeignKey("IdModalidad")]
        public DimModalidad? DimModalidad { get; set; }
    }
}