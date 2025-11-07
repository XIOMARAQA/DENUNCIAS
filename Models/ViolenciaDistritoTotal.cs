using Microsoft.EntityFrameworkCore;

namespace DashboardDenuncias.Models
{
    [Keyless]
    public class ViolenciaDistritoTotal
    {
        public string? Ubicacion { get; set; }
        public int Total { get; set; }
    }
}


