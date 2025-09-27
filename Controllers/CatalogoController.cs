using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortalInmobiliario.Data;
using PortalInmobiliario.Models;
using PortalInmobiliario.Models.ViewModels;
using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;

namespace PortalInmobiliario.Controllers
{
    public class CatalogoController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IDistributedCache _cache;

        public CatalogoController(ApplicationDbContext context, IDistributedCache cache)
        {
            _context = context;
            _cache = cache;
        }

        // GET: Catalogo
        public async Task<IActionResult> Index([FromQuery] CatalogoViewModel filtro, int page = 1, int pageSize = 5)
        {
            // 🔹 Guardar filtros en sesión (decimales como string)
            HttpContext.Session.SetString("UltimaCiudad", filtro.Ciudad ?? "");
            HttpContext.Session.SetString("UltimoTipo", filtro.Tipo?.ToString() ?? "");
            HttpContext.Session.SetString("UltimoPrecioMin", (filtro.PrecioMin ?? 0).ToString());
            HttpContext.Session.SetString("UltimoPrecioMax", (filtro.PrecioMax ?? 0).ToString());
            HttpContext.Session.SetInt32("UltimosDormitorios", filtro.Dormitorios ?? 0);

            // 🔹 Generar clave de cache según filtros
            var cacheKey = $"inmuebles_{filtro.Ciudad}_{filtro.Tipo}_{filtro.PrecioMin}_{filtro.PrecioMax}_{filtro.Dormitorios}_page{page}";

            List<Inmueble> inmuebles;

            // 🔹 Intentar leer de Redis cache
            var cached = await _cache.GetStringAsync(cacheKey);
            if (!string.IsNullOrEmpty(cached))
            {
                inmuebles = JsonSerializer.Deserialize<List<Inmueble>>(cached) ?? new List<Inmueble>();
            }
            else
            {
                // 🔹 Si no está en cache, consultar DB
                var query = _context.Inmueble.AsQueryable().Where(i => i.Activo);

                if (!string.IsNullOrEmpty(filtro.Ciudad))
                    query = query.Where(i => i.Ciudad.Contains(filtro.Ciudad));

                if (filtro.Tipo != null)
                    query = query.Where(i => i.Tipo == filtro.Tipo);

                if (filtro.PrecioMin != null)
                    query = query.Where(i => i.Precio >= filtro.PrecioMin);

                if (filtro.PrecioMax != null)
                    query = query.Where(i => i.Precio <= filtro.PrecioMax);

                if (filtro.Dormitorios != null)
                    query = query.Where(i => i.Dormitorios >= filtro.Dormitorios);

                inmuebles = await query
                    .OrderBy(i => i.Id)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                // 🔹 Guardar en Redis cache por 60 segundos
                var json = JsonSerializer.Serialize(inmuebles);
                await _cache.SetStringAsync(cacheKey, json, new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(60)
                });
            }

            filtro.Inmuebles = inmuebles;
            ViewBag.Page = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)_context.Inmueble.Count(i => i.Activo) / pageSize);

            return View(filtro);
        }

        // GET: Catalogo/Detalle/5
        public async Task<IActionResult> Detalle(int id)
        {
            var inmueble = await _context.Inmueble.FirstOrDefaultAsync(i => i.Id == id && i.Activo);
            if (inmueble == null) return NotFound();

            // 🔹 Guardar último inmueble visitado en sesión
            HttpContext.Session.SetInt32("UltimoInmuebleId", inmueble.Id);

            return View(inmueble);
        }
    }
}
