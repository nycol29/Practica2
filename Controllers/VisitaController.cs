using Microsoft.AspNetCore.Mvc;
using PortalInmobiliario.Data;
using PortalInmobiliario.Models;

namespace PortalInmobiliario.Controllers
{
    public class VisitaController : Controller
    {
        private readonly ApplicationDbContext _context;
        public VisitaController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult Agendar(int InmuebleId, DateTime FechaInicio, DateTime FechaFin, string Notas)
        {
            var inmueble = _context.Inmueble
                .Where(i => i.Id == InmuebleId)
                .FirstOrDefault();

            if (inmueble == null)
            {
                TempData["ErrorMessage"] = "Inmueble no encontrado.";
                return RedirectToAction("Detalle", "Catalogo", new { id = InmuebleId });
            }

            // Validaciones
            if (FechaInicio >= FechaFin)
            {
                TempData["ErrorMessage"] = "La fecha inicio debe ser menor a la fecha fin.";
                return RedirectToAction("Detalle", "Catalogo", new { id = InmuebleId });
            }

            if (FechaInicio.Hour < 8 || FechaFin.Hour > 19)
            {
                TempData["ErrorMessage"] = "Las visitas deben ser en horario laboral (08:00 - 19:00).";
                return RedirectToAction("Detalle", "Catalogo", new { id = InmuebleId });
            }

            bool solapada = _context.Visitas.Any(v => v.InmuebleId == InmuebleId &&
                ((FechaInicio >= v.FechaInicio && FechaInicio < v.FechaFin) ||
                 (FechaFin > v.FechaInicio && FechaFin <= v.FechaFin)));

            if (solapada)
            {
                TempData["ErrorMessage"] = "Ya existe una visita en ese horario.";
                return RedirectToAction("Detalle", "Catalogo", new { id = InmuebleId });
            }

            // Crear visita
            var visita = new Visita
            {
                InmuebleId = InmuebleId,
                FechaInicio = FechaInicio,
                FechaFin = FechaFin,
                Estado = "Solicitada",
                Notas = Notas
            };

            _context.Visitas.Add(visita);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Visita agendada correctamente.";
            return RedirectToAction("Detalle", "Catalogo", new { id = InmuebleId });
        }
    }
}
