using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DashboardDenuncias.Models;

namespace DashboardDenuncias.Controllers
{
    public class DashboardController : Controller
    {
        private readonly DataMartContext _context;

        public DashboardController(DataMartContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewData["Title"] = "Dashboard";
            
            // Carga los primeros 10 registros con sus relaciones
            var datos = _context.THDenuncias
                .Include(d => d.DimModalidad)
                .Include(d => d.DimUbicacion)
                .Include(d => d.DimTiempo)
                .Take(10)
                .ToList();

            return View(datos);
        }
    }
}