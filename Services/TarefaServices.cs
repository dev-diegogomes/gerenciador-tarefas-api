using GerenciadorTarefas.Data;
using GerenciadorTarefas.DTOs;
using GerenciadorTarefas.Models;
using GerenciadorTarefas.Services.Interfaces;
using Microsoft.EntityFrameworkCore;


namespace GerenciadorTarefas.Services
{
    public class TarefaService : ITarefaService
    {
        private readonly AppDbContext _context;
        public TarefaService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<TarefaRespostaDto>> ListarTodasAsync() 
        {
            return await _context.Tarefas
                .Select(tarefa => new TarefaRespostaDto
                {
                    Id = tarefa.Id,
                    Titulo = tarefa.Titulo,
                    Descricao = tarefa.Descricao,
                    DataCriacao = tarefa.DataCriacao,
                    Status = tarefa.Status
                })
                .ToListAsync();
        }
        public async Task<TarefaRespostaDto?> BuscarPorIdAsync(int id)
        {
            var tarefa = await _context.Tarefas
                .FirstOrDefaultAsync(t => t.Id == id);

            if (tarefa == null)
            {
                return null;
            }

            return new TarefaRespostaDto
            {
                Id = tarefa.Id,
                Titulo = tarefa.Titulo,
                Descricao = tarefa.Descricao,
                DataCriacao = tarefa.DataCriacao,
                Status = tarefa.Status
            };
        }

        public async Task<TarefaRespostaDto> CriarAsync(CriarTarefaDto dto)
        {
            var tarefa = new Tarefa
            {
                Titulo = dto.Titulo,
                Descricao = dto.Descricao,
                DataCriacao = DateTime.Now,
                Status = StatusTarefa.Pendente
            };
        
        _context.Tarefas.Add(tarefa);

        await _context.SaveChangesAsync();
            return new TarefaRespostaDto
            {
                Id = tarefa.Id,
                Titulo = tarefa.Titulo,
                Descricao = tarefa.Descricao,
                DataCriacao = tarefa.DataCriacao,
                Status = tarefa.Status
            };
        }
        public async Task<bool> AtualizarAsync(int id, AtualizarTarefaDto dto)
        {
            var tarefa = await _context.Tarefas
                .FirstOrDefaultAsync(t => t.Id == id);

            if (tarefa == null)
            {
                return false;
            }

            tarefa.Titulo = dto.Titulo;
            tarefa.Descricao = dto.Descricao;

            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> ExcluirAsync(int id)
        {
            var tarefa = await _context.Tarefas
                .FirstOrDefaultAsync (t => t.Id == id);
            if (tarefa == null)
            {
                return false;
            }
            _context.Tarefas.Remove(tarefa);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> AtualizarStatusAsync(int id, AtualizarStatusTarefaDto dto)
        {
            var tarefa = await _context.Tarefas
                .FirstOrDefaultAsync(t => t.Id == id);
            if (tarefa == null)
            {
                return false;
            }
            tarefa.Status = dto.Status;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}