using System.ComponentModel.DataAnnotations;

namespace Chapter.WebApi.Models
{
    /// <summary>Livro cadastrado no aplicativo Chapter.</summary>
    public class Livro
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O título do livro é obrigatório.")]
        [StringLength(150, ErrorMessage = "O título deve ter no máximo 150 caracteres.")]
        public string Titulo { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "A quantidade de páginas deve ser maior que zero.")]
        public int? QuantidadePaginas { get; set; }

        public bool? Disponivel { get; set; }
    }
}
