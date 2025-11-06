using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DashboardDenuncias.Models
{
    [Table("DimTiempo", Schema = "dbo")]
    public class DimTiempo
    {
        [Key]
        [Column("id_tiempo")]
        public int IdTiempo { get; set; }

        [Column("anio")]
        public int? Anio { get; set; }

        [Column("mes")]
        public int? Mes { get; set; }

        [MaxLength(10)]
        [Column("trimestre")]
        public string? Trimestre { get; set; }

        [MaxLength(10)]
        [Column("periodo")]
        public string? Periodo { get; set; }

        public ICollection<THDenuncias> THDenuncias { get; set; } = new List<THDenuncias>();
    }
}