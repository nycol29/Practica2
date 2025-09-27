using Microsoft.AspNetCore.Mvc;
using PortalInmobiliario.Data;
using PortalInmobiliario.Models;
using Microsoft.AspNetCore.Authorization;

namespace PortalInmobiliario.Controllers
{
    [Authorize] // solo usuarios autenticados pueden reservar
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
            var inmueble = _context.Inmueble.FirstOrDefault(i => i.Id == InmuebleId);
            if (inmueble == null)
            {
                TempData["ErrorMessage"] = "Inmueble no encontrado.";
                return RedirectToAction("Detalle", "Catalogo", new { id = InmuebleId });
            }

            bool reservaActiva = _context.Reserva.Any(r =>
                r.InmuebleId == InmuebleId &&
                r.FechaExpiracion > DateTime.UtcNow
            );

            if (reservaActiva)
            {
                TempData["ErrorMessage"] = "Ya existe una reserva activa para este inmueble.";
                return RedirectToAction("Detalle", "Catalogo", new { id = InmuebleId });
            }

            var reserva = new Reserva
            {
                InmuebleId = InmuebleId,
                UsuarioId = User.Identity.Name, // asigna usuario logueado
                FechaCreacion = DateTime.UtcNow,
                FechaExpiracion = DateTime.UtcNow.AddHours(48)
            };

            _context.Reserva.Add(reserva);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Reserva realizada por 48 horas.";
            return RedirectToAction("Detalle", "Catalogo", new { id = InmuebleId });
        }
    }
}
