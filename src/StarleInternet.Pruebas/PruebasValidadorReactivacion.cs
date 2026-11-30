using System.Globalization;
using StarleInternet.Api.Models;
using StarleInternet.Api.Servicios;
using Xunit;

namespace StarleInternet.Pruebas;

public class PruebasValidadorReactivacion
{
    private readonly ValidadorReactivacionServicio _validador = new();

    private static Servicio CrearServicio()
    {
        return new Servicio
        {
            ClienteID = 1,
            PlanID = 2,
            FechaVencimiento = new DateOnly(2026, 9, 16),
            Estado = "Suspendido"
        };
    }

    private static string ObtenerPeriodo()
    {
        var cultura = new CultureInfo("es-DO");
        return new DateOnly(2026, 9, 16)
            .ToString("MMMM yyyy", cultura)
            .ToLower(cultura);
    }

    private static Pago CrearPago()
    {
        return new Pago
        {
            ClienteID = 1,
            PlanID = 2,
            PeriodoPagado = ObtenerPeriodo(),
            Estado = "Pagado",
            Monto = 1500
        };
    }

    [Fact]
    public void DebeAceptarPagoCorrecto()
    {
        var resultado = _validador.Validar(
            CrearServicio(),
            new[] { CrearPago() });

        Assert.True(resultado.EsValido);
    }

    [Fact]
    public void DebeRechazarCuandoNoExistePago()
    {
        var resultado = _validador.Validar(
            CrearServicio(),
            Array.Empty<Pago>());

        Assert.False(resultado.EsValido);
    }

    [Fact]
    public void DebeRechazarPagoDeOtroPeriodo()
    {
        var pago = CrearPago();
        pago.PeriodoPagado = "agosto 2026";

        var resultado = _validador.Validar(
            CrearServicio(),
            new[] { pago });

        Assert.False(resultado.EsValido);
    }

    [Fact]
    public void DebeRechazarPagoDeOtroCliente()
    {
        var pago = CrearPago();
        pago.ClienteID = 99;

        var resultado = _validador.Validar(
            CrearServicio(),
            new[] { pago });

        Assert.False(resultado.EsValido);
    }

    [Fact]
    public void DebeRechazarPagoDeOtroPlan()
    {
        var pago = CrearPago();
        pago.PlanID = 99;

        var resultado = _validador.Validar(
            CrearServicio(),
            new[] { pago });

        Assert.False(resultado.EsValido);
    }

    [Fact]
    public void DebeRechazarPagoNoConfirmado()
    {
        var pago = CrearPago();
        pago.Estado = "Pendiente";

        var resultado = _validador.Validar(
            CrearServicio(),
            new[] { pago });

        Assert.False(resultado.EsValido);
    }

    [Fact]
    public void DebeRechazarServicioSinFechaDeVencimiento()
    {
        var servicio = CrearServicio();
        servicio.FechaVencimiento = null;

        var resultado = _validador.Validar(
            servicio,
            new[] { CrearPago() });

        Assert.False(resultado.EsValido);
    }
}
