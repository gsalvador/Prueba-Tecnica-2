using Models;
using Microsoft.EntityFrameworkCore;

namespace Repositorios
{
    /// <summary>
    /// Implementation of the Movimientos repository.
    /// </summary>
    public class MovimientosRepositorio : IMovimientosRepositorio
    {
        private readonly ContextoDb _contexto;

        public MovimientosRepositorio(ContextoDb contexto)
        {
            _contexto = contexto;
        }

        public async Task<List<Movimientos>> ObtMovimientosAsinc()
        {
            return await _contexto.Set<Movimientos>().ToListAsync();
        }

        public async Task<List<Movimientos>> ObtMovimientosPorFechaYCuenta(DateTime fechaInicio, DateTime fechaFin, int cuentasId)
        {
            return await _contexto.Set<Movimientos>()
                .FromSqlInterpolated($"SELECT * FROM movimientos WHERE cuentas_id = {cuentasId} AND movimientos_fecha BETWEEN {fechaInicio} AND {fechaFin}")
                .AsNoTracking()
                .ToListAsync();
        }
        public async Task<Movimientos?> ObtMovimientosPorIdAsinc(int id)
        {
            return await _contexto.Set<Movimientos>().FindAsync(id);
        }

        public async Task AgreMovimientosAsinc(Movimientos movimientos)
        {
            await _contexto.Set<Movimientos>().AddAsync(movimientos);
            await _contexto.SaveChangesAsync();
        }

        public async Task ActualizarMovimientosAsinc(Movimientos movimientos)
        {
            _contexto.Set<Movimientos>().Update(movimientos);
            await _contexto.SaveChangesAsync();
        }

        public async Task BorrarMovimientosAsinc(int id)
        {
            var movimiento = await ObtMovimientosPorIdAsinc(id);
            if (movimiento != null)
            {
                _contexto.Set<Movimientos>().Remove(movimiento);
                await _contexto.SaveChangesAsync();
            }
        }
    }
}