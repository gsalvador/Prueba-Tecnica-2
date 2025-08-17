using Microsoft.AspNetCore.Mvc;
using Models;
using Entitidades;
using Repositorios;

namespace Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CuentasController : ControllerBase
    {
        private readonly ICuentasRepositorio _cuentasRepositorio;

        public CuentasController(ICuentasRepositorio cuentasRepositorio)
        {
            _cuentasRepositorio = cuentasRepositorio;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CuentasDTO>>> ObtCuentas()
        {
            var cuentas = await _cuentasRepositorio.ObtCuentasAsinc();
            return Ok(cuentas.Select(c => ToDTO(c)));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CuentasDTO>> ObtCuentaPorId(int id)
        {
            var cuenta = await _cuentasRepositorio.ObtCuentasPorIdAsinc(id);
            if (cuenta == null)
            {
                return NotFound();
            }
            return Ok(ToDTO(cuenta));
        }
        
        [HttpGet("cliente/{clienteId}")]
        public async Task<ActionResult<IEnumerable<CuentasDTO>>> ObtCuentasPorClienteId(int clienteId)
        {
            var cuentas = await _cuentasRepositorio.ObtCuentasPorClienteIdAsinc(clienteId);
            if (cuentas == null || !cuentas.Any())
            {
                return NotFound();
            }
            return Ok(cuentas.Select(c => ToDTO(c)));
        }

        [HttpPost]
        public async Task<ActionResult<CuentasDTO>> CrearCuenta([FromBody] CuentasDTO cuentaDTO)
        {
            var cuenta = new Cuentas
            {
                cuentas_id = cuentaDTO.CuentasId,
                cuentas_tipo = cuentaDTO.CuentasTipo,
                cuentas_saldo = cuentaDTO.CuentasSaldo,
                cuentas_estado = cuentaDTO.CuentasEstado,
                cliente_id = cuentaDTO.ClienteId
            };
            await _cuentasRepositorio.AgreCuentasAsinc(cuenta);
            return CreatedAtAction(nameof(ObtCuentaPorId), new { id = cuenta.cuentas_id }, ToDTO(cuenta));
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> ActualizarCuenta(int id, [FromBody] CuentasDTO cuentaDTO)
        {
            if (id != cuentaDTO.CuentasId)
            {
                return BadRequest();
            }

            var existingCuenta = await _cuentasRepositorio.ObtCuentasPorIdAsinc(id);
            if (existingCuenta == null)
            {
                return NotFound();
            }

            var cuenta = new Cuentas
            {
                cuentas_id = cuentaDTO.CuentasId,
                cuentas_tipo = cuentaDTO.CuentasTipo,
                cuentas_saldo = cuentaDTO.CuentasSaldo,
                cuentas_estado = cuentaDTO.CuentasEstado,
                cliente_id = cuentaDTO.ClienteId
            };

            // Valida el saldo de la cuenta
            if (cuenta.cuentas_saldo < 0)
            {
                return BadRequest("El saldo de la cuenta no puede ser negativo.");
            }

            // Update the existing cuenta
            await _cuentasRepositorio.ActualizarCuentasAsinc(cuenta);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> BorrarCuenta(int id)
        {
            var existingCuenta = await _cuentasRepositorio.ObtCuentasPorIdAsinc(id);
            if (existingCuenta == null)
            {
                return NotFound();
            }

            await _cuentasRepositorio.BorrarCuentasAsinc(id);
            return NoContent();
        }
        private CuentasDTO ToDTO(Cuentas cuenta)
        {
            return new CuentasDTO
            {
                CuentasId = cuenta.cuentas_id,
                CuentasTipo = cuenta.cuentas_tipo,
                CuentasSaldo = cuenta.cuentas_saldo,
                CuentasEstado = cuenta.cuentas_estado,
                ClienteId = cuenta.cliente_id
            };
        }
    }
}