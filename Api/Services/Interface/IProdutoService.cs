using Api.DTOs.ProdutoDTO;
using Api.Models;

namespace Api.Services.Interface
{
    public interface IProdutoService
    {

        Task<bool> Adicionar(AdicionarProdutoDTO adicionar);
        Task<Produto> Editar(EditProdutoDTO edit, int id, int usuarioId);
        Task<bool> Excluir(int id, int usuarioId);
        Task<List<Produto>> Mostrar(int usuarioId);

    }
}
