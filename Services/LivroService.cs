using System.Collections.Generic;
using System.Threading.Tasks;
using Chapter.WebApi.Exceptions;
using Chapter.WebApi.Interfaces;
using Chapter.WebApi.Models;

namespace Chapter.WebApi.Services
{
    /// <summary>Regras de negócio dos livros. Lança exceções tratadas pelo ExceptionMiddleware.</summary>
    public class LivroService : ILivroService
    {
        private readonly ILivroRepository _repository;

        public LivroService(ILivroRepository repository)
        {
            _repository = repository;
        }

        public Task<List<Livro>> ListarAsync() => _repository.ListarAsync();

        public async Task<Livro> BuscarPorIdAsync(int id)
        {
            var livro = await _repository.BuscarPorIdAsync(id);

            if (livro == null)
                throw new NaoEncontradoException($"Livro com id {id} não foi encontrado.");

            return livro;
        }

        public async Task<Livro> CadastrarAsync(Livro livro)
        {
            livro.Id = 0; // o Id é gerado pelo banco (IDENTITY)
            await _repository.CadastrarAsync(livro);
            return livro;
        }

        public async Task AtualizarAsync(int id, Livro dados)
        {
            var livro = await BuscarPorIdAsync(id);

            livro.Titulo = dados.Titulo;
            livro.QuantidadePaginas = dados.QuantidadePaginas;
            livro.Disponivel = dados.Disponivel;

            await _repository.AtualizarAsync(livro);
        }

        public async Task DeletarAsync(int id)
        {
            var livro = await BuscarPorIdAsync(id);
            await _repository.DeletarAsync(livro);
        }
    }
}
