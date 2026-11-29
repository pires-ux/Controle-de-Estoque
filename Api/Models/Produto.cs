 using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Api.Models
{
    public class Produto
    {
        public int Id { get; set; }

        public int UsuarioId { get; set; }

        [Required]
        public string ProdutoNome { get; set; }

        [Required]
        public string Descricao { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Preco { get; set; }

        [Required]
        public int Quantidade { get; set; }

        [Required]
        public decimal TotalValor { get; set; }

        [Required]
        public Usuario usuario { get; set; }
    }
}
