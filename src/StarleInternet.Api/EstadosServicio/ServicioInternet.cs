namespace StarleInternet.Api.EstadosServicio;

public interface IEstadoServicio
{
    string Nombre { get; }
    void Activar(ServicioInternet servicio);
    void SuspenderPorFaltaDePago(ServicioInternet servicio);
    void ReactivarPorPago(ServicioInternet servicio);
    void Cancelar(ServicioInternet servicio);
}

public sealed class ServicioInternet
{
    private IEstadoServicio _estado;

    public ServicioInternet(string estadoInicial)
    {
        _estado = estadoInicial switch
        {
            "Pendiente" => new EstadoPendiente(),
            "Activo" => new EstadoActivo(),
            "Suspendido" => new EstadoSuspendido(),
            "Cancelado" => new EstadoCancelado(),
            _ => throw new InvalidOperationException(
                $"El estado '{estadoInicial}' no es válido.")
        };
    }

    public string EstadoActual => _estado.Nombre;

    public void Activar() => _estado.Activar(this);

    public void SuspenderPorFaltaDePago() =>
        _estado.SuspenderPorFaltaDePago(this);

    public void ReactivarPorPago() =>
        _estado.ReactivarPorPago(this);

    public void Cancelar() => _estado.Cancelar(this);

    internal void CambiarEstado(IEstadoServicio nuevoEstado)
    {
        _estado = nuevoEstado;
    }
}

internal abstract class EstadoServicioBase : IEstadoServicio
{
    public abstract string Nombre { get; }

    public virtual void Activar(ServicioInternet servicio) =>
        throw new InvalidOperationException(
            $"No se puede activar un servicio en estado {Nombre}.");

    public virtual void SuspenderPorFaltaDePago(ServicioInternet servicio) =>
        throw new InvalidOperationException(
            $"No se puede suspender un servicio en estado {Nombre}.");

    public virtual void ReactivarPorPago(ServicioInternet servicio) =>
        throw new InvalidOperationException(
            $"No se puede reactivar un servicio en estado {Nombre}.");

    public virtual void Cancelar(ServicioInternet servicio) =>
        throw new InvalidOperationException(
            $"No se puede cancelar un servicio en estado {Nombre}.");
}

internal sealed class EstadoPendiente : EstadoServicioBase
{
    public override string Nombre => "Pendiente";

    public override void Activar(ServicioInternet servicio) =>
        servicio.CambiarEstado(new EstadoActivo());

    public override void Cancelar(ServicioInternet servicio) =>
        servicio.CambiarEstado(new EstadoCancelado());
}

internal sealed class EstadoActivo : EstadoServicioBase
{
    public override string Nombre => "Activo";

    public override void SuspenderPorFaltaDePago(ServicioInternet servicio) =>
        servicio.CambiarEstado(new EstadoSuspendido());

    public override void Cancelar(ServicioInternet servicio) =>
        servicio.CambiarEstado(new EstadoCancelado());
}

internal sealed class EstadoSuspendido : EstadoServicioBase
{
    public override string Nombre => "Suspendido";

    public override void ReactivarPorPago(ServicioInternet servicio) =>
        servicio.CambiarEstado(new EstadoActivo());

    public override void Cancelar(ServicioInternet servicio) =>
        servicio.CambiarEstado(new EstadoCancelado());
}

internal sealed class EstadoCancelado : EstadoServicioBase
{
    public override string Nombre => "Cancelado";
}
