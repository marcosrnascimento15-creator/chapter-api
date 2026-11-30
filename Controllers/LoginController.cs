using System.Threading.Tasks;
using Chapter.WebApi.DTOs;
using Chapter.WebApi.Interfaces;
using Chapter.WebApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Chapter.WebApi.Controllers
{
    /// <summary>Autenticação de usuários.</summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class LoginController : ControllerBase
    {
        private readonly IUsuarioRepository _usuarios;
        private readonly ITokenService _tokens;

        public LoginController(IUsuarioRepository usuarios, ITokenService tokens)
        {
            _usuarios = usuarios;
            _tokens = tokens;
        }

        /// <summary>Autentica o usuário e retorna um token JWT.</summary>
        /// <response code="200">Autenticado; retorna o token.</response>
        /// <response code="400">Dados inválidos.</response>
        /// <response code="401">E-mail ou senha incorretos.</response>
        [HttpPost]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var usuario = await _usuarios.BuscarPorEmailAsync(dto.Email);

            // Mesma resposta para e-mail inexistente e senha errada (evita enumeração de usuários)
            if (usuario == null || !SenhaHasher.Verificar(dto.Senha, usuario.Senha))
                return Unauthorized(new { status = 401, mensagem = "E-mail ou senha inválidos." });

            return Ok(new { token = _tokens.GerarToken(usuario) });
        }
    }
}
