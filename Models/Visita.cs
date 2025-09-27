using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PortalInmobiliario.Models
{
    [Table("Visita")] // 👈 tabla singular
    public class Visita
    {
        public int Id { get; set; }
        public int InmuebleId { get; set; }
        public string UsuarioId { get; set; } = string.Empty;

        [Required]
        public DateTime FechaInicio { get; set; }

        [Required]
        public DateTime FechaFin { get; set; }

        [Required]
        public string Estado { get; set; } = "Solicitada";

        public string? Notas { get; set; }

        public Inmueble? Inmueble { get; set; }
    }
}
