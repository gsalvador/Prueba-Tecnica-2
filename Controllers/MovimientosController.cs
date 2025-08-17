using Microsoft.AspNetCore.Mvc;
using Models;
using Repositorios;
using Entitidades;

namespace Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MovimientosController : ControllerBase
    {
        private readonly IMovimientosRepositorio _movimientosRepositorio;

        public MovimientosController(IMovimientosRepositorio movimientosRepositorio)
        {
            _movimientosRepositorio = movimientosRepositorio;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MovimientosDTO>>> ObtMovimentos()
        {
            var movimientos = await _movimientosRepositorio.ObtMovimientosAsinc();
            return Ok(movimientos.Select(m => ToDTO(m)));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtMovimientoPorId(int id)
        {
            var movimiento = await _movimientosRepositorio.ObtMovimientosPorIdAsinc(id);
            if (movimiento == null)
            {
                return NotFound();
            }
            return Ok(ToDTO(movimiento));
        }

        [HttpGet("fecha/{fechaInicio}/{fechaFin}/{cuentasId}")]
        public async Task<ActionResult<IEnumerable<MovimientosDTO>>> ObtMovimientosPorFechaYCuenta(DateTime fechaInicio, DateTime fechaFin, int cuentasId)
        {
            var movimientos = await _movimientosRepositorio.ObtMovimientosPorFechaYCuenta(fechaInicio, fechaFin, cuentasId);
            if (movimientos == null || !movimientos.Any())
            {
                return NotFound();
            }
            return Ok(movimientos.Select(m => ToDTO(m)));
        }

        [HttpPost]
        public async Task<IActionResult> AgreMovimiento(MovimientosDTO movimientoDTO)
        {
            var movimiento = new Movimientos
            {
                movimientos_id = movimientoDTO.MovimientosId,
                movimientos_fecha = movimientoDTO.MovimientosFecha,
                movimientos_valor = movimientoDTO.MovimientosMonto,
                movimientos_saldo = movimientoDTO.MovimientosSaldo,
                cuentas_id = movimientoDTO.CuentasId
            };

            await _movimientosRepositorio.AgreMovimientosAsinc(movimiento);
            return CreatedAtAction(nameof(ObtMovimientoPorId), new { id = movimiento.movimientos_id }, ToDTO(movimiento));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarMovimiento(int id, MovimientosDTO movimientoDTO)
        {
            if (id != movimientoDTO.MovimientosId)
            {
                return BadRequest();
            }

            var existingMovimiento = await _movimientosRepositorio.ObtMovimientosPorIdAsinc(id);
            if (existingMovimiento == null)
            {
                return NotFound();
            }

            var movimiento = new Movimientos
            {
                movimientos_id = movimientoDTO.MovimientosId,
                movimientos_fecha = movimientoDTO.MovimientosFecha,
                movimientos_valor = movimientoDTO.MovimientosMonto,
                movimientos_saldo = movimientoDTO.MovimientosSaldo,
                cuentas_id = movimientoDTO.CuentasId
            };

            await _movimientosRepositorio.ActualizarMovimientosAsinc(movimiento);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> BorrarMovimiento(int id)
        {
            var movimiento = await _movimientosRepositorio.ObtMovimientosPorIdAsinc(id);
            if (movimiento == null)
            {
                return NotFound();
            }

            await _movimientosRepositorio.BorrarMovimientosAsinc(id);
            return NoContent();
        }

        private MovimientosDTO ToDTO(Movimientos movimiento)
        {
            return new MovimientosDTO
            {
                MovimientosId = movimiento.movimientos_id,
                MovimientosFecha = movimiento.movimientos_fecha,
                MovimientosMonto = movimiento.movimientos_valor,
                MovimientosSaldo = movimiento.movimientos_saldo,
                CuentasId = movimiento.cuentas_id
            };
        }
    }
}