using System.Globalization;
using StarleInternet.Api.Models;

namespace StarleInternet.Api.Servicios;

public sealed record ResultadoValidacionPago(
    bool EsValido,
    string PeriodoRequerido,
    string Mensaje
);

public class ValidadorReactivacionServicio
{
    public ResultadoValidacionPago Validar(
        Servicio servicio,
        IEnumerable<Pago> pagos)
    {
        if (servicio.FechaVencimiento == null)
        {
            return new ResultadoValidacionPago(
                false,
                string.Empty,
                "No se puede validar el pago porque el servicio no tiene fecha de vencimiento."
            );
        }

        var cultura = new CultureInfo("es-DO");

        var periodoRequerido = servicio.FechaVencimiento.Value
            .ToString("MMMM yyyy", cultura)
            .ToLower(cultura);

        var pagoConfirmado = pagos.Any(p =>
            p.ClienteID == servicio.ClienteID &&
            p.PlanID == servicio.PlanID &&
            string.Equals(p.Estado, "Pagado", StringComparison.OrdinalIgnoreCase) &&
            string.Equals(p.PeriodoPagado, periodoRequerido, StringComparison.OrdinalIgnoreCase)
        );

        if (!pagoConfirmado)
        {
            return new ResultadoValidacionPago(
                false,
                periodoRequerido,
                $"No se puede reactivar el servicio. No existe un pago confirmado para el período {periodoRequerido}."
            );
        }

        return new ResultadoValidacionPago(
            true,
            periodoRequerido,
            "El pago fue verificado correctamente."
        );
    }
}
