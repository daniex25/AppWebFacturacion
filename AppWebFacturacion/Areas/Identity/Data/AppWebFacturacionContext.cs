using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace AppWebFacturacion.Data;

public class AppWebFacturacionContext : IdentityDbContext //hacer de nuevo la migracion
{

    public class Usuario : IdentityUser
    {
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string Dni { get; set; }
        public string Sexo { get; set; }
        public string Direccion { get; set; }
    }
    public AppWebFacturacionContext(DbContextOptions<AppWebFacturacionContext> options)
        : base(options)
    {
    }

    public AppWebFacturacionContext()
    {
    }

    public DbSet<AppWebFacturacion.Models.Entidades.Producto> Producto { get; set; }
    public DbSet<AppWebFacturacion.Models.Entidades.Cliente> Cliente { get; set; }
    public DbSet<AppWebFacturacion.Models.Entidades.Registro> Registro { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=DESKTOP-6C53PKU;Database=DBFacturacion2;" +
            "Password=1234;User Id=sa;MultipleActiveResultSets=True;Encrypt=False");
    }
}
