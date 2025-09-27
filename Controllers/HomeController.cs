using Microsoft.AspNetCore.Mvc;
using PortalInmobiliario.Data;

namespace PortalInmobiliario.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var Inmueble = _context.Inmueble.Where(i => i.Activo).ToList();
            return View(Inmueble);
        }
    }
}
