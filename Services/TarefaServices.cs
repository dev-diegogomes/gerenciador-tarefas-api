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
    }
}
