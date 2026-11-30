namespace Chapter.WebApi.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Email { get; set; }

        /// <summary>Hash PBKDF2 (salt + hash em Base64). Nunca a senha em texto puro.</summary>
        public string Senha { get; set; }

        /// <summary>Perfil de acesso: "Administrador" ou "Comum".</summary>
        public string Tipo { get; set; }
    }

    public static class Perfis
    {
        public const string Administrador = "Administrador";
        public const string Comum = "Comum";
    }
}
