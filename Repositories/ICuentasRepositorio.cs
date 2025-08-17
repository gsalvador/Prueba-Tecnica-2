using Models;

namespace Repositorios
{
    /// <summary>
    /// Interface for Cuentas repository.
    /// </summary>
    public interface ICuentasRepositorio
    {
        Task<List<Cuentas>> ObtCuentasAsinc();
        Task<Cuentas?> ObtCuentasPorIdAsinc(int id);
        Task<List<Cuentas>> ObtCuentasPorClienteIdAsinc(int clienteId);
        Task AgreCuentasAsinc(Cuentas cuentas);
        Task ActualizarCuentasAsinc(Cuentas cuentas);
        Task BorrarCuentasAsinc(int id);
    }
}