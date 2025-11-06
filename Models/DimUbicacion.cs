using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DashboardDenuncias.Models
{
    [Table("DimUbicacion", Schema = "dbo")]
    public class DimUbicacion
    {
        [Key]
        [Column("id_ubicacion")]
        public int IdUbicacion { get; set; }

        [MaxLength(50)]
        [Column("dpto_hecho")]
        public string? DptoHecho { get; set; }

        [MaxLength(50)]
        [Column("prov_hecho")]
        public string? ProvHecho { get; set; }

        [MaxLength(50)]
        [Column("dist_hecho")]
        public string? DistHecho { get; set; }

        [MaxLength(50)]
        [Column("ubigeo_hecho")] // corregido según el esquema real
        public int? UbigeoHecho { get; set; }

        public ICollection<THDenuncias> THDenuncias { get; set; } = new List<THDenuncias>();
    }
}