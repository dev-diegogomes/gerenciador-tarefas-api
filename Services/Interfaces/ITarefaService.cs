using GerenciadorTarefas.DTOs;

namespace GerenciadorTarefas.Services.Interfaces
{
    public interface ITarefaService
    {
        Task<List<TarefaRespostaDto>> ListarTodasAsync();
        Task<TarefaRespostaDto?> BuscarPorIdAsync(int id);
        Task<TarefaRespostaDto> CriarAsync(CriarTarefaDto dto);
        Task<bool> AtualizarAsync(int id, AtualizarTarefaDto dto);
        Task<bool> ExcluirAsync(int id);
        Task<bool> AtualizarStatusAsync(int id, AtualizarStatusTarefaDto dto);
    }
}
