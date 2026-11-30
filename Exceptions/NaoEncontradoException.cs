using System;

namespace Chapter.WebApi.Exceptions
{
    /// <summary>Recurso solicitado não existe (HTTP 404).</summary>
    public class NaoEncontradoException : Exception
    {
        public NaoEncontradoException(string mensagem) : base(mensagem) { }
    }
}
