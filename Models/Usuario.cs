namespace DashboardDenuncias.Models
{
    public class Usuario
    {
        public int id_usuario { get; set; }
        public string nombre_usuario { get; set; } = string.Empty;
        public string clave_hash { get; set; } = string.Empty;
        public int id_rol { get; set; }

        public Rol Rol { get; set; } = null!;
    }
}
