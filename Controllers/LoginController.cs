using Microsoft.AspNetCore.Mvc;
using DashboardDenuncias.Models;
using Microsoft.AspNetCore.Http;
using System.Linq;

namespace DashboardDenuncias.Controllers
{
    public class LoginController : Controller
    {
        private readonly DataMartContext _context;

        public LoginController(DataMartContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(); // Muestra el formulario de login
        }

        [HttpPost]
        public IActionResult Login(string usuario, string clave)
        {
            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(clave))
            {
                ViewBag.Error = "Debe ingresar usuario y contraseña.";
                return View("Index");
            }

            // 🔍 Validar usuario en base de datos sin encriptación
            var user = _context.Usuarios
                .FirstOrDefault(u => u.nombre_usuario == usuario && u.clave_hash == clave);

            if (user == null)
            {
                ViewBag.Error = "Usuario o contraseña incorrectos.";
                return View("Index");
            }

            // 🧠 Guardar datos en sesión
            HttpContext.Session.SetString("Usuario", user.nombre_usuario);
            HttpContext.Session.SetString("Rol", user.id_rol.ToString());

            // 🚀 Redirigir al Dashboard
            return RedirectToAction("Index", "Dashboard");
        }

        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }
    }
}