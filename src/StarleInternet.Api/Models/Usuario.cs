using System.ComponentModel.DataAnnotations.Schema;

namespace StarleInternet.Api.Models;

public class Usuario
{
    public int UsuarioID { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string Apellido { get; set; } = string.Empty;

    [Column("Usuario")]
    public string NombreUsuario { get; set; } = string.Empty;

    public string Contrasena { get; set; } = string.Empty;

    public string Rol { get; set; } = "Propietario";

    public bool Estado { get; set; } = true;

    public DateOnly FechaRegistro { get; set; }
}
