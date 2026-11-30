
using StarleInternet.Api.EstadosServicio;
using Xunit;

namespace StarleInternet.Pruebas;

public class PruebasEstadoServicio
{
    [Fact]
    public void ServicioDebeIniciarComoPendiente()
    {
        var servicio = new ServicioInternet("Pendiente");

        Assert.Equal("Pendiente", servicio.EstadoActual);
    }

    [Fact]
    public void ServicioDebeActivarseDesdePendiente()
    {
        var servicio = new ServicioInternet("Pendiente");

        servicio.Activar();

        Assert.Equal("Activo", servicio.EstadoActual);
    }

    [Fact]
    public void ServicioDebeSuspendersePorFaltaDePago()
    {
        var servicio = new ServicioInternet("Activo");

        servicio.SuspenderPorFaltaDePago();

        Assert.Equal("Suspendido", servicio.EstadoActual);
    }

    [Fact]
    public void ServicioDebeReactivarseDespuesDelPago()
    {
        var servicio = new ServicioInternet("Suspendido");

        servicio.ReactivarPorPago();

        Assert.Equal("Activo", servicio.EstadoActual);
    }

    [Fact]
    public void ServicioDebeCancelarseDesdeActivo()
    {
        var servicio = new ServicioInternet("Activo");

        servicio.Cancelar();

        Assert.Equal("Cancelado", servicio.EstadoActual);
    }

    [Fact]
    public void ServicioCanceladoNoDebePermitirReactivacion()
    {
        var servicio = new ServicioInternet("Cancelado");

        Assert.Throws<InvalidOperationException>(
            () => servicio.ReactivarPorPago());
    }

    [Fact]
    public void ServicioActivoNoDebePermitirActivacionNuevamente()
    {
        var servicio = new ServicioInternet("Activo");

        Assert.Throws<InvalidOperationException>(
            () => servicio.Activar());
    }

    [Fact]
    public void ServicioPendienteNoDebePermitirSuspension()
    {
        var servicio = new ServicioInternet("Pendiente");

        Assert.Throws<InvalidOperationException>(
            () => servicio.SuspenderPorFaltaDePago());
    }

    [Fact]
    public void ServicioActivoNoDebePermitirReactivacionSinSuspension()
    {
        var servicio = new ServicioInternet("Activo");

        Assert.Throws<InvalidOperationException>(
            () => servicio.ReactivarPorPago());
    }

    [Fact]
    public void ServicioNoDebeAceptarUnEstadoInicialInvalido()
    {
        Assert.Throws<InvalidOperationException>(
            () => new ServicioInternet("Desconocido"));
    }
}
