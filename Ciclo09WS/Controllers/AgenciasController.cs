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

        // Exemplo da rota GET: api/agencias
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Agencia>>> GetAgencias()
        {
            var agencias = await _agenciaService.ObterTodasAsync();
            return Ok(agencias);
        }
    }
}