using System.Collections.Generic;
using System.Threading.Tasks;
using Chapter.WebApi.Interfaces;
using Chapter.WebApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Chapter.WebApi.Controllers
{
    /// <summary>Gerenciamento de livros do aplicativo Chapter.</summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class LivrosController : ControllerBase
    {
        private readonly ILivroService _service;

        public LivrosController(ILivroService service)
        {
            _service = service;
        }

        /// <summary>Lista todos os livros.</summary>
        /// <response code="200">Lista de livros (pode ser vazia).</response>
        [HttpGet]
        [ProducesResponseType(typeof(List<Livro>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Listar() => Ok(await _service.ListarAsync());

        /// <summary>Busca um livro pelo identificador.</summary>
        /// <param name="id">Id do livro.</param>
        /// <response code="200">Livro encontrado.</response>
        /// <response code="404">Livro inexistente.</response>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(Livro), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> BuscarPorId(int id) => Ok(await _service.BuscarPorIdAsync(id));

        /// <summary>Cadastra um novo livro. Requer autenticação.</summary>
        /// <response code="201">Livro criado; o cabeçalho Location aponta para o novo recurso.</response>
        /// <response code="400">Dados inválidos.</response>
        /// <response code="401">Token ausente ou inválido.</response>
        [HttpPost]
        [Authorize]
        [ProducesResponseType(typeof(Livro), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Cadastrar([FromBody] Livro livro)
        {
            var criado = await _service.CadastrarAsync(livro);
            return CreatedAtAction(nameof(BuscarPorId), new { id = criado.Id }, criado);
        }

        /// <summary>Atualiza um livro existente. Requer autenticação.</summary>
        /// <param name="id">Id do livro a atualizar.</param>
        /// <response code="204">Atualizado com sucesso.</response>
        /// <response code="400">Dados inválidos.</response>
        /// <response code="401">Token ausente ou inválido.</response>
        /// <response code="404">Livro inexistente.</response>
        [HttpPut("{id:int}")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Atualizar(int id, [FromBody] Livro livro)
        {
            await _service.AtualizarAsync(id, livro);
            return NoContent();
        }

        /// <summary>Exclui um livro. Requer autenticação e perfil Administrador.</summary>
        /// <param name="id">Id do livro a excluir.</param>
        /// <response code="204">Excluído com sucesso.</response>
        /// <response code="401">Token ausente ou inválido.</response>
        /// <response code="403">Usuário autenticado sem perfil Administrador.</response>
        /// <response code="404">Livro inexistente.</response>
        [HttpDelete("{id:int}")]
        [Authorize(Roles = Perfis.Administrador)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Deletar(int id)
        {
            await _service.DeletarAsync(id);
            return NoContent();
        }
    }
}
