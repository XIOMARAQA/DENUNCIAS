namespace DashboardDenuncias.Models
{
    public class Rol
    {
        public int id_rol { get; set; }
        public string nombre_rol { get; set; } = string.Empty;

        // 🔹 Relación inversa con Usuario
        public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
    }
}
