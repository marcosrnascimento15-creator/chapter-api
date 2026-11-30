using System;
using System.Text.Json;
using System.Threading.Tasks;
using Chapter.WebApi.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Chapter.WebApi.Middlewares
{
    /// <summary>
    /// Captura exceções lançadas em qualquer camada e devolve JSON padronizado
    /// com o status HTTP adequado.
    /// </summary>
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (NaoEncontradoException ex)
            {
                await Responder(context, StatusCodes.Status404NotFound, ex.Message);
            }
            catch (RegraNegocioException ex)
            {
                await Responder(context, ex.StatusCode, ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro não tratado ao processar {Metodo} {Caminho}",
                    context.Request.Method, context.Request.Path);

                await Responder(context, StatusCodes.Status500InternalServerError,
                    "Ocorreu um erro interno. Tente novamente mais tarde.");
            }
        }

        private static Task Responder(HttpContext context, int status, string mensagem)
        {
            context.Response.Clear();
            context.Response.StatusCode = status;
            context.Response.ContentType = "application/json";

            var corpo = JsonSerializer.Serialize(new { status, mensagem });
            return context.Response.WriteAsync(corpo);
        }
    }
}
