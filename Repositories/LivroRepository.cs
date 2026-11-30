using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Chapter.WebApi.Contexts;
using Chapter.WebApi.Interfaces;
using Chapter.WebApi.Models;
using Microsoft.EntityFrameworkCore;

namespace Chapter.WebApi.Repositories
{
    /// <summary>Camada de acesso a dados dos livros (somente persistência).</summary>
    public class LivroRepository : ILivroRepository
    {
        private readonly ChapterContext _context;

        public LivroRepository(ChapterContext context)
        {
            _context = context;
        }

        public Task<List<Livro>> ListarAsync() =>
            _context.Livros.AsNoTracking().OrderBy(l => l.Id).ToListAsync();

        public Task<Livro> BuscarPorIdAsync(int id) =>
            _context.Livros.FirstOrDefaultAsync(l => l.Id == id);

        public async Task CadastrarAsync(Livro livro)
        {
            _context.Livros.Add(livro);
            await _context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(Livro livro)
        {
            _context.Livros.Update(livro);
            await _context.SaveChangesAsync();
        }

        public async Task DeletarAsync(Livro livro)
        {
            _context.Livros.Remove(livro);
            await _context.SaveChangesAsync();
        }
    }
}
