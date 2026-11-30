using Chapter.WebApi.Models;

namespace Chapter.WebApi.Interfaces
{
    public interface ITokenService
    {
        string GerarToken(Usuario usuario);
    }
}
