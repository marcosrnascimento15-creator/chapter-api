using System.Threading.Tasks;
using Chapter.WebApi.DTOs;
using Chapter.WebApi.Exceptions;
using Chapter.WebApi.Interfaces;
using Chapter.WebApi.Models;
using Chapter.WebApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Chapter.WebApi.Controllers
{
    /// <summary>Cadastro de usuários.</summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuarioRepository _usuarios;

        public UsuariosController(IUsuarioRepository usuarios)
        {
            _usuarios = usuarios;
        }

        /// <summary>Cadastra um novo usuário com perfil Comum.</summary>
        /// <remarks>O perfil Administrador só pode ser atribuído diretamente no banco.</remarks>
        /// <response code="201">Usuário criado.</response>
        /// <response code="400">Dados inválidos.</response>
        /// <response code="409">E-mail já cadastrado.</response>
        [HttpPost]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Cadastrar([FromBody] UsuarioCadastroDto dto)
        {
            if (await _usuarios.BuscarPorEmailAsync(dto.Email) != null)
                throw new RegraNegocioException("Já existe um usuário com este e-mail.", StatusCodes.Status409Conflict);

            var usuario = new Usuario
            {
                Email = dto.Email,
                Senha = SenhaHasher.Gerar(dto.Senha),
                Tipo = Perfis.Comum
            };

            await _usuarios.CadastrarAsync(usuario);

            return StatusCode(StatusCodes.Status201Created, new { usuario.Id, usuario.Email, usuario.Tipo });
        }
    }
}
