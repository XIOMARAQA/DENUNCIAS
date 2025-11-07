using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using System.Security.Cryptography;
using System.Text;
using DashboardDenuncias.Models;

namespace DashboardDenuncias.Controllers
{
    public class AccountController : Controller
    {
        private readonly DataMartContext _context;

        public AccountController(DataMartContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string usuario, string clave)
        {
            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(clave))
            {
                ViewBag.Error = "Debe ingresar usuario y contraseña.";
                return View();
            }

            // 🔐 Generar hash de la contraseña ingresada
            using var sha = SHA256.Create();
            var claveBytes = Encoding.UTF8.GetBytes(clave);
            var claveHash = Convert.ToBase64String(sha.ComputeHash(claveBytes));

            // 🔎 Validar usuario en base de datos
            var user = _context.Usuarios
                .Include(u => u.Rol)
                .FirstOrDefault(u => u.nombre_usuario == usuario && u.clave_hash == claveHash);

            if (user == null)
            {
                ViewBag.Error = "Usuario o contraseña incorrectos.";
                return View();
            }

            // 💾 Guardar en sesión
            HttpContext.Session.SetString("usuario", user.nombre_usuario);
            HttpContext.Session.SetString("rol", user.Rol?.nombre_rol ?? "sin rol");

            // 🚀 Redirigir al Dashboard
            return RedirectToAction("Index", "Dashboard");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
