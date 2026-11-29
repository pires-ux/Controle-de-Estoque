using Api.DTOs.ProdutoDTO;
using Api.Models;

namespace Api.Repositorys.Interface
{
    public interface IProdutoRepository
    {

        Task<bool> Adicionar(Produto adicionar);
        Task<Produto> Editar(EditProdutoDTO edit, int id, int usuarioId);
        Task<bool> Excluir(int id, int usuarioId);
        Task<List<Produto>> Mostrar(int usuarioId);

    }
}
