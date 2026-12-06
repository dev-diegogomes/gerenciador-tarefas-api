using Microsoft.AspNetCore.Mvc;
using GerenciadorTarefas.DTOs;
using GerenciadorTarefas.Services.Interfaces;

namespace GerenciadorTarefas.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TarefasController : ControllerBase
    {
        private readonly ITarefaService _tarefaService;

        public TarefasController(ITarefaService tarefaService)
        {
            _tarefaService = tarefaService;
        }

        [HttpGet]
        public async Task<IActionResult> ListarTodas()
        {
            var tarefas = await _tarefaService.ListarTodasAsync();
            return Ok(tarefas);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> BuscarPorId(int id)
        {
            var tarefa = await _tarefaService.BuscarPorIdAsync(id);

            if (tarefa == null)
            {
                return NotFound("Tarefa não encontrada");
            }
            return Ok(tarefa);
        }

        [HttpPost]
        public async Task<IActionResult> Criar(CriarTarefaDto dto)
        {
            var tarefa = await _tarefaService.CriarAsync(dto);

            return CreatedAtAction(
                nameof(BuscarPorId),
                new {id = tarefa.Id},
                tarefa
                );
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Atualizar(int id, AtualizarTarefaDto dto)
        {
            var atualizado = await _tarefaService.AtualizarAsync(id, dto);

            if (!atualizado)
            {
                return NotFound("Tarefa não encontrada");
            }
            return NoContent();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Excluir(int id) 
        {
            var excluir = await _tarefaService.ExcluirAsync(id);

            if (!excluir)
            {
                return NotFound("Tarefa não encontrada");
            }
            return NoContent();
        }
        [HttpPatch("{id}/status")]
        public async Task<IActionResult> AtualizarStatus(int id, AtualizarStatusTarefaDto dto)
        {
            var atualizado = await _tarefaService.AtualizarStatusAsync(id, dto);

            if (!atualizado)
            {
                return NotFound("Tarefa não encontrada");
            }
            return NoContent();
        }
    }
}
