using System;

namespace Chapter.WebApi.Exceptions
{
    /// <summary>Violação de regra de negócio (HTTP 400 ou 409).</summary>
    public class RegraNegocioException : Exception
    {
        public int StatusCode { get; }

        public RegraNegocioException(string mensagem, int statusCode = 400) : base(mensagem)
        {
            StatusCode = statusCode;
        }
    }
}
