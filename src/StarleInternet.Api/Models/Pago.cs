namespace StarleInternet.Api.Models;

public class Pago
{
    public int PagoID { get; set; }
    public int ClienteID { get; set; }
    public int PlanID { get; set; }
    public DateOnly FechaPago { get; set; }
    public decimal Monto { get; set; }
    public string MetodoPago { get; set; } = string.Empty;
    public string PeriodoPagado { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
}