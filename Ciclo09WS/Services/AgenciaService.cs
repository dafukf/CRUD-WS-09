using Ciclo09WS.Data;
using Ciclo09WS.Models;
using Microsoft.EntityFrameworkCore;


namespace Ciclo09WS.Services
{
    public class AgenciaService : IAgenciaService
    {
        private readonly AppDbContext _context;

        public AgenciaService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Agencia>> ObterTodasAsync()
        {
            return await _context.Agencias.ToListAsync();
        }

        public async Task<Agencia> ObterPorCodigoAsync(int codigo)
        {
            return await _context.Agencias.FindAsync(codigo);
        }

        // --- MÉTODOS PENDENTES (Para o compilador parar de reclamar) ---
        public async Task<Agencia> CriarAgencia(Agencia agencia)
        {
            _context.Agencias.Add(agencia);
            await _context.SaveChangesAsync();
            return agencia;
        }

        public async Task<Agencia> AtualizarAgencia(int codigo, Agencia? agencia)
        {
            _context.Entry(agencia).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return agencia;
        }

        public async Task<bool> DeletarAgencia(int codigo)
        {
            var agencia = await _context.Agencias.FindAsync(codigo);
            if (agencia == null) return false; 

            
            _context.Agencias.Remove(agencia);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}