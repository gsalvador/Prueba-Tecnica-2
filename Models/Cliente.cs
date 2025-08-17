using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Models
{
    [Table("cliente")]
    public class Cliente
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int cliente_id { get; set; }

        [Required]
        [MaxLength(100)]
        public string cliente_clave { get; set; } = string.Empty;

        [ForeignKey("persona_id")]
        public int persona_id { get; set; }

        [Required]
        public bool cliente_estado { get; set; } = true;
    }
}