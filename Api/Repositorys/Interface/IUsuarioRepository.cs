using Api.DTOs.UsuarioDTO;
using Api.Models;

namespace Api.Repositorys.Interface
{
    public interface IUsuarioRepository
    {

        Task<Usuario> CriarUsuario(CriarUsuarioDTO criar);
        Task<bool> VerificarEmail(string email);
        Task<Usuario> BuscarEmail(string email);

    }
}
