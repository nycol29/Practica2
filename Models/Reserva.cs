using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PortalInmobiliario.Models
{
    [Table("Reserva")] // 👈 tabla singular
    public class Reserva
    {
        public int Id { get; set; }
        public int InmuebleId { get; set; }
        public string UsuarioId { get; set; } = string.Empty;

        [Required]
        public DateTime FechaExpiracion { get; set; }

        [Required]
        public DateTime FechaCreacion { get; set; }

        public Inmueble? Inmueble { get; set; }
    }
}
