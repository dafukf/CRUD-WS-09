using Ciclo09WS.Models;

namespace Ciclo09WS.Services
{
    public interface IAgenciaService
    {
        Task<IEnumerable<Agencia>> ObterTodasAsync();

        // 2. Obter por Código (Recebe um int e devolve UMA Agencia)
        Task<Agencia> ObterPorCodigoAsync(int codigo);

        // 3. Criar (Recebe o objeto Agencia e devolve a Agencia criada)
       Task<Agencia> CriarAgencia(Agencia agencia);

        // 4. Atualizar (Recebe o int do codigo, o objeto Agencia, e pode devolver só um Task)
        Task<Agencia> AtualizarAgencia(int codigo,Agencia? agencia);

        // 5. Deletar (Recebe o int do codigo e pode devolver só um Task)
        Task<bool> DeletarAgencia(int codigo);
    }
}