using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PortalInmobiliario.Models
{
    public enum TipoInmueble { Departamento = 0, Casa = 1, Oficina = 2, Local = 3 }

    [Table("Inmueble")] // 👈 se mapea a la tabla singular
    public class Inmueble
    {
        public int Id { get; set; }

        [Required, StringLength(20)]
        public string Codigo { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Titulo { get; set; } = string.Empty;

        public string? Imagen { get; set; }

        [Required]
        public TipoInmueble Tipo { get; set; }

        [Required, StringLength(50)]
        public string Ciudad { get; set; } = string.Empty;

        [Required, StringLength(200)]
        public string Direccion { get; set; } = string.Empty;

        [Range(0, 50)]
        public int Dormitorios { get; set; }

        [Range(0, 50)]
        public int Banos { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Metros cuadrados debe ser > 0")]
        public int MetrosCuadrados { get; set; }

        [Range(1, double.MaxValue, ErrorMessage = "Precio debe ser > 0")]
        public decimal Precio { get; set; }

        public bool Activo { get; set; } = true;

        public ICollection<Visita>? Visitas { get; set; }
        public ICollection<Reserva>? Reservas { get; set; }
    }
}
