using Microsoft.EntityFrameworkCore;

namespace DashboardDenuncias.Models
{
    [Keyless]
    public class ModalidadTotal
    {
        public string? Modalidad { get; set; }
        public int TotalDenuncias { get; set; }
    }
}


