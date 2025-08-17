using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Models
{
    [Table("cuentas")]
    [Index(nameof(cuentas_id), IsUnique = true)]
    public class Cuentas
    {
        [Key]
        public int cuentas_id { get; set; }

        [Required]
        public bool cuentas_tipo { get; set; } = false!;

        [Column(TypeName = "decimal(18, 2)")]
        public decimal cuentas_saldo { get; set; }

        [Required]
        public bool cuentas_estado { get; set; }

        // Foreign key to Clientes
        public int cliente_id { get; set; }
        [ForeignKey("cliente_id")]
        public Cliente Cliente { get; set; } = null!;
    }
}