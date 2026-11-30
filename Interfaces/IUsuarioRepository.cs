using System.Threading.Tasks;
using Chapter.WebApi.Models;

namespace Chapter.WebApi.Interfaces
{
    public interface IUsuarioRepository
    {
        Task<Usuario> BuscarPorEmailAsync(string email);
        Task CadastrarAsync(Usuario usuario);
    }
}
