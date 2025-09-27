using Microsoft.AspNetCore.Mvc;
using PortalInmobiliario.Data;
using PortalInmobiliario.Models;

namespace PortalInmobiliario.Controllers
{
    public class ReservaController : Controller
    {
        private readonly ApplicationDbContext _context;
        public ReservaController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult Reservar(int InmuebleId)
        {
            var inmueble = _context.Inmueble
                .Where(i => i.Id == InmuebleId)
                .FirstOrDefault();

            if (inmueble == null)
            {
                TempData["ErrorMessage"] = "Inmueble no encontrado.";
                return RedirectToAction("Detalle", "Catalogo", new { id = InmuebleId });
            }

            bool reservaActiva = _context.Reservas.Any(r => r.InmuebleId == InmuebleId &&
                r.FechaExpiracion > DateTime.Now);

            if (reservaActiva)
            {
                TempData["ErrorMessage"] = "Ya existe una reserva activa para este inmueble.";
                return RedirectToAction("Detalle", "Catalogo", new { id = InmuebleId });
            }

            var reserva = new Reserva
            {
                InmuebleId = InmuebleId,
                FechaCreacion = DateTime.Now,
                FechaExpiracion = DateTime.Now.AddHours(48)
            };

            _context.Reservas.Add(reserva);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Reserva realizada por 48 horas.";
            return RedirectToAction("Detalle", "Catalogo", new { id = InmuebleId });
        }
    }
}
