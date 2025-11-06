using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DashboardDenuncias.Models
{
    [Table("DimModalidad", Schema = "dbo")]
    public class DimModalidad
    {
        [Key]
        [Column("id_modalidad")]
        public int IdModalidad { get; set; }

        [Column("p_modalidad")]
        [MaxLength(100)]
        public string? Modalidad { get; set; }

        public ICollection<THDenuncias> THDenuncias { get; set; } = new List<THDenuncias>();
    }
}
