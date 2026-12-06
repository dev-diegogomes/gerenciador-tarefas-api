using System.ComponentModel.DataAnnotations;

namespace GerenciadorTarefas.DTOs
{
    public class CriarTarefaDto
    {
        [Required(ErrorMessage = "O título é obrigatorio.")]
        [MaxLength(100, ErrorMessage = "O título deve ter no máximo 100 caracteres.")]
        [MinLength(3, ErrorMessage = "O título deve ter pelo menos 3 caracteres.")]
        public string Titulo {  get; set; } = string.Empty;

        [Required(ErrorMessage = "A descrição é obrigatoria.")]
        [MaxLength(100, ErrorMessage = "O título deve ter no máximo 100 caracteres.")]
        public string Descricao { get; set; } = string.Empty;
    }
}
