using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortalInmobiliario.Data;
using PortalInmobiliario.Models;
using PortalInmobiliario.Models.ViewModels;

namespace PortalInmobiliario.Controllers
{
    public class CatalogoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CatalogoController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Catalogo
        public IActionResult Index([FromQuery] CatalogoViewModel filtro, int page = 1, int pageSize = 5)
        {
            var query = _context.Inmueble.AsQueryable().Where(i => i.Activo);

            if (!string.IsNullOrEmpty(filtro.Ciudad))
                query = query.Where(i => i.Ciudad.Contains(filtro.Ciudad));

            if (filtro.Tipo != null)
                query = query.Where(i => i.Tipo == filtro.Tipo);

            if (filtro.PrecioMin != null)
                query = query.Where(i => i.Precio >= filtro.PrecioMin);

            if (filtro.PrecioMax != null)
                query = query.Where(i => i.Precio <= filtro.PrecioMax);

            if (filtro.PrecioMin != null && filtro.PrecioMax != null && filtro.PrecioMin > filtro.PrecioMax)
                ModelState.AddModelError("", "Precio mínimo no puede ser mayor al máximo.");

            if (filtro.Dormitorios != null)
                query = query.Where(i => i.Dormitorios >= filtro.Dormitorios);

            var totalItems = query.Count();
            var inmuebles = query
                .OrderBy(i => i.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            filtro.Inmuebles = inmuebles;
            ViewBag.Page = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            return View(filtro);
        }

        // GET: Catalogo/Detalle/5
        public IActionResult Detalle(int id)
        {
            var inmueble = _context.Inmueble.FirstOrDefault(i => i.Id == id && i.Activo);
            if (inmueble == null) return NotFound();

            return View(inmueble);
        }
    }
}
