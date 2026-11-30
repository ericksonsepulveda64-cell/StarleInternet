namespace StarleInternet.Api.Models;

public class Cliente
{
    public int ClienteID { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string Apellido { get; set; } = string.Empty;

    public string? Cedula { get; set; }

    public string Telefono { get; set; } = string.Empty;

    public string? Correo { get; set; }

    public string Direccion { get; set; } = string.Empty;

    public DateOnly FechaRegistro { get; set; }

    public bool Estado { get; set; }
}