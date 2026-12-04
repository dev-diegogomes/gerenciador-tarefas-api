using GerenciadorTarefas.Models;

namespace GerenciadorTarefas.DTOs
{
    public class TarefaRespostaDto
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public DateTime DataCriacao { get; set; }
        public StatusTarefa Status { get; set; }
    }
}
