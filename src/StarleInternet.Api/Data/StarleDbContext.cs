
using Microsoft.EntityFrameworkCore;
using StarleInternet.Api.Models;

namespace StarleInternet.Api.Data;

public class StarleDbContext : DbContext
{
    public StarleDbContext(DbContextOptions<StarleDbContext> options)
        : base(options)
    {
    }

    public DbSet<Cliente> Clientes { get; set; }

    public DbSet<Usuario> Usuarios { get; set; }

    public DbSet<Servicio> Servicios { get; set; }

    public DbSet<Pago> Pagos { get; set; }
}
