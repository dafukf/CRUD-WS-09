using Ciclo09WS.Models;

namespace Ciclo09WS.Services
{
    public interface IAgenciaService
    {
        Task<IEnumerable<Agencia>> ObterTodasAsync();

       
        Task<Agencia> ObterPorCodigoAsync(int codigo);

        
       Task<Agencia> CriarAgencia(Agencia agencia);

        
        Task<Agencia> AtualizarAgencia(int codigo,Agencia? agencia);

        
        Task<bool> DeletarAgencia(int codigo);
    }
}