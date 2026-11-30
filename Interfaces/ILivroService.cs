using System.Collections.Generic;
using System.Threading.Tasks;
using Chapter.WebApi.Models;

namespace Chapter.WebApi.Interfaces
{
    public interface ILivroService
    {
        Task<List<Livro>> ListarAsync();
        Task<Livro> BuscarPorIdAsync(int id);
        Task<Livro> CadastrarAsync(Livro livro);
        Task AtualizarAsync(int id, Livro livro);
        Task DeletarAsync(int id);
    }
}
