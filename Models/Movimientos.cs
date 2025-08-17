using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Models
{
    [Table("movimientos")]
    [Index(nameof(movimientos_id), IsUnique = true)]
    public class Movimientos
    {
        [Key]
        public int movimientos_id { get; set; }

        [Required]
        public DateTime movimientos_fecha { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(18, 2)")]
        public decimal movimientos_valor { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal movimientos_saldo { get; set; }

        [Required]
        public bool movimientos_tipo { get; set; }

        // Foreign key to Cuentas
        public int cuentas_id { get; set; }
        [ForeignKey("cuentas_id")]
        public Cuentas Cuentas { get; set; } = null!;
    }
}