namespace Entitidades
{
    /// <summary>
    /// Data Transfer Object for Cuentas.
    /// </summary>
    public class MovimientosDTO
    {
        public int MovimientosId { get; set; }
        public DateTime MovimientosFecha { get; set; }
        public decimal MovimientosMonto { get; set; }
        public decimal MovimientosSaldo { get; set; }

        // Foreign key to Clientes
        public int CuentasId { get; set; }
    }
}