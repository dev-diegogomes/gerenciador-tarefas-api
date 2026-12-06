using GerenciadorTarefas.Models;
using System.ComponentModel.DataAnnotations;

namespace GerenciadorTarefas.DTOs
{
    public class AtualizarStatusTarefaDto
    {
    [EnumDataType(typeof(StatusTarefa),
        ErrorMessage = "O status informado é inválido.")]
        public StatusTarefa Status {  get; set; }
    }
}
