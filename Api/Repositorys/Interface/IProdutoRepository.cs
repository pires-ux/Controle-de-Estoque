using Api.DTOs.ProdutoDTO;
using Api.Models;

namespace Api.Repositorys.Interface
{
    public interface IProdutoRepository
    {

        Task<bool> Adicionar(Produto adicionar);
        Task<Produto> Editar(EditProdutoDTO edit, int id);
        Task<bool> Excluir(int id);
        Task<List<Produto>> Mostrar();

    }
}
