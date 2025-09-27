using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PortalInmobiliario.Models
{
    [Table("Reserva")] // nombre de la tabla singular
    public class Reserva
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int InmuebleId { get; set; }

        [Required]
        public string UsuarioId { get; set; } = string.Empty;

        [Required]
        public DateTime FechaCreacion { get; set; }

        [Required]
        public DateTime FechaExpiracion { get; set; }

        // Relación opcional con Inmueble
        public Inmueble? Inmueble { get; set; }
    }
}
