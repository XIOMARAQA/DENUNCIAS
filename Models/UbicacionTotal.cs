using Microsoft.EntityFrameworkCore;

namespace DashboardDenuncias.Models
{
    [Keyless]
    public class UbicacionTotal
    {
        public string? Ubicacion { get; set; }
        public int Total { get; set; }
    }
}


