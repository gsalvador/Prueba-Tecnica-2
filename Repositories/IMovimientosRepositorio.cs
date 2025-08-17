using Models;

namespace Repositorios
{
    /// <summary>
    /// Interface for Movimientos repository.
    /// </summary>
    public interface IMovimientosRepositorio
    {
        Task<List<Movimientos>> ObtMovimientosAsinc();
        Task<Movimientos?> ObtMovimientosPorIdAsinc(int id);
        Task<List<Movimientos>> ObtMovimientosPorFechaYCuenta(DateTime fechaInicio, DateTime fechaFin, int cuentasId);
        Task AgreMovimientosAsinc(Movimientos movimientos);
        Task ActualizarMovimientosAsinc(Movimientos movimientos);
        Task BorrarMovimientosAsinc(int id);
    }
}