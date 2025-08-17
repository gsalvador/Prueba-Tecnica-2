namespace Entitidades
{

    /// <summary>
    /// Data Transfer Object for Cuentas.
    /// </summary>
    public class CuentasDTO
    {
        public int CuentasId { get; set; }
        public bool CuentasTipo { get; set; } = false!;
        public decimal CuentasSaldo { get; set; }
        public bool CuentasEstado { get; set; }

        // Foreign key to Cliente
        public int ClienteId { get; set; }        
    }
}