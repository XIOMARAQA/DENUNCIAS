using Microsoft.EntityFrameworkCore;

namespace DashboardDenuncias.Models
{
    [Keyless]
    public class MensualTotal
    {
        public string? Periodo { get; set; }
        public int Anio { get; set; }
        public int Mes { get; set; }
        public int Total { get; set; }
    }
}


