namespace StarleInternet.Api.Models;

public class Servicio
{
    public int ServicioID { get; set; }

    public int ClienteID { get; set; }

    public int PlanID { get; set; }

    public DateOnly FechaInstalacion { get; set; }

    public DateOnly? FechaVencimiento { get; set; }

    public string Estado { get; set; } = "Pendiente";
}
