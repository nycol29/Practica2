using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PortalInmobiliario.Models;

namespace PortalInmobiliario.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Inmueble> Inmueble { get; set; }
        public DbSet<Visita> Visitas { get; set; }
        public DbSet<Reserva> Reservas { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Código único
            builder.Entity<Inmueble>()
                .HasIndex(i => i.Codigo)
                .IsUnique();

            // Semilla inicial (usamos números en vez de enums)
            builder.Entity<Inmueble>().HasData(
                new Inmueble { Id = 1, Codigo = "DEP001", Titulo = "Departamento céntrico", Tipo = (TipoInmueble)0, Ciudad = "Lima", Direccion = "Av. Principal 123", Dormitorios = 2, Banos = 1, MetrosCuadrados = 75, Precio = 120000, Activo = true },
                new Inmueble { Id = 2, Codigo = "CAS001", Titulo = "Casa familiar", Tipo = (TipoInmueble)1, Ciudad = "Arequipa", Direccion = "Jr. Flores 456", Dormitorios = 3, Banos = 2, MetrosCuadrados = 120, Precio = 200000, Activo = true },
                new Inmueble { Id = 3, Codigo = "LOC001", Titulo = "Local comercial", Tipo = (TipoInmueble)3, Ciudad = "Cusco", Direccion = "Plaza Mayor 789", Dormitorios = 0, Banos = 1, MetrosCuadrados = 90, Precio = 150000, Activo = true },
                new Inmueble { Id = 4, Codigo = "OFI001", Titulo = "Oficina moderna", Tipo = (TipoInmueble)2, Ciudad = "Trujillo", Direccion = "Calle Empresarial 222", Dormitorios = 0, Banos = 2, MetrosCuadrados = 60, Precio = 100000, Activo = true }
            );
        }
    }
}
