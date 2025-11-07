using Microsoft.EntityFrameworkCore;

namespace DashboardDenuncias.Models
{
    [Keyless]
    public class DelitoDeptoTotal
    {
        public string? Modalidad { get; set; }
        public string? Departamento { get; set; }
        public int Total { get; set; }
    }
}


