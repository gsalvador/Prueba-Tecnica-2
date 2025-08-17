using Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Repositorios
{
    /// <summary>
    /// Implementation of the Cuentas repository.
    /// </summary>
    public class CuentasRepositorio : ICuentasRepositorio
    {
        private readonly ContextoDb _contexto;
        public CuentasRepositorio(ContextoDb contexto)
        {
            _contexto = contexto;
        }

        public async Task<List<Cuentas>> ObtCuentasAsinc()
        {
            return await _contexto.Set<Cuentas>().ToListAsync();
        }

        public async Task<Cuentas?> ObtCuentasPorIdAsinc(int id)
        {
            return await _contexto.Set<Cuentas>().FindAsync(id);
        }

        public async Task<List<Cuentas>> ObtCuentasPorClienteIdAsinc(int clienteId)
        {
            return await _contexto.Set<Cuentas>()
                .FromSqlInterpolated($"SELECT * FROM cuentas WHERE cliente_id = {clienteId}")
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task AgreCuentasAsinc(Cuentas cuentas)
        {
            await _contexto.Set<Cuentas>().AddAsync(cuentas);
            await _contexto.SaveChangesAsync();
        }

        public async Task ActualizarCuentasAsinc(Cuentas cuentas)
        {
            _contexto.Set<Cuentas>().Update(cuentas);
            await _contexto.SaveChangesAsync();
        }

        public async Task BorrarCuentasAsinc(int id)
        {
            var cuenta = await ObtCuentasPorIdAsinc(id);
            if (cuenta != null)
            {
                _contexto.Set<Cuentas>().Remove(cuenta);
                await _contexto.SaveChangesAsync();
            }
        }
    }
}