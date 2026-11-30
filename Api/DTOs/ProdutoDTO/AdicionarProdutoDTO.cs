using Api.Models;
using System.ComponentModel.DataAnnotations;

namespace Api.DTOs.ProdutoDTO
{
    public class AdicionarProdutoDTO
    {
        public int UsuarioId { get; set; }

        [Required]
        public string NomeProduto { get; set; }

        public string Descricao { get; set; }

        [Required]
        public decimal Preco { get; set; }

        [Required]
        public int Estoque { get; set; }

        public decimal TotalValor { get; set; }
    
    }
}
