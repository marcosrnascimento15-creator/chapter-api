using System.Collections.Generic;
using System.Threading.Tasks;
using Chapter.WebApi.Models;

namespace Chapter.WebApi.Interfaces
{
    public interface ILivroRepository
    {
        Task<List<Livro>> ListarAsync();
        Task<Livro> BuscarPorIdAsync(int id);
        Task CadastrarAsync(Livro livro);
        Task AtualizarAsync(Livro livro);
        Task DeletarAsync(Livro livro);
    }
}
