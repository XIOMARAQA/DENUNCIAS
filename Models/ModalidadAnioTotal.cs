using Microsoft.EntityFrameworkCore;

namespace DashboardDenuncias.Models
{
    [Keyless]
    public class ModalidadAnioTotal
    {
        public string? Modalidad { get; set; }
        public int Anio { get; set; }
        public int Total { get; set; }
    }
}


