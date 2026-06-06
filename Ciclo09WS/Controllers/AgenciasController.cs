using Ciclo09WS.Models;
using Ciclo09WS.Services;
using Microsoft.AspNetCore.Mvc;

namespace Ciclo09WS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AgenciasController : ControllerBase
    {
        private readonly IAgenciaService _agenciaService;


        public AgenciasController(IAgenciaService agenciaService)
        {
            _agenciaService = agenciaService;
        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<Agencia>>> GetAgencias()
        {
            var agencias = await _agenciaService.ObterTodasAsync();
            return Ok(agencias);
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<Agencia>> GetAgenciaPorId(int id)
        {
            var agencia = await _agenciaService.ObterPorCodigoAsync(id);
            if (agencia == null) return NotFound();

            return Ok(agencia);
        }


        [HttpPost]
        public async Task<ActionResult<Agencia>> CriarAgencia(Agencia agencia)
        {
            var novaAgencia = await _agenciaService.CriarAgencia(agencia);
            return Ok(novaAgencia);
        }

        [HttpPut("{id}", Name = "AlterarAgencia")]
        public async Task<ActionResult<Agencia>> AtualizarAgencia(int id, Agencia? agencia)
        {
            var atualizarAgencia = await _agenciaService.AtualizarAgencia(id, agencia);
            return Ok(atualizarAgencia);
        }

        [HttpDelete("{id}", Name = "ExcluirAgencia")]
        public async Task<ActionResult<Agencia>> DeletarAgencia(int id)
        {
            var sucesso = await _agenciaService.DeletarAgencia(id);
            if (!sucesso) return NotFound();
            return NoContent();
        }
    }
}