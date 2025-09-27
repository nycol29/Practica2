using System.ComponentModel.DataAnnotations;
using PortalInmobiliario.Models;

namespace PortalInmobiliario.Models.ViewModels
{
    public class CatalogoViewModel
    {
        public IEnumerable<Inmueble> Inmuebles { get; set; } = new List<Inmueble>();

        [StringLength(50)]
        public string? Ciudad { get; set; }

        public TipoInmueble? Tipo { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Precio mínimo no puede ser negativo")]
        public decimal? PrecioMin { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Precio máximo no puede ser negativo")]
        public decimal? PrecioMax { get; set; }

        [Range(0, 50, ErrorMessage = "Dormitorios no puede ser negativo")]
        public int? Dormitorios { get; set; }
    }
}
