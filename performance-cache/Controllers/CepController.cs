using Domain;
using Microsoft.AspNetCore.Mvc;
using Repository;
using Service;

namespace performance_cache.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CepController : ControllerBase
    {
        private readonly ICepService _cepService;
        private readonly ICepRepository _cepRepository;

        public CepController(ICepService cepService, ICepRepository cepRepository)
        {
            _cepService = cepService;
            _cepRepository = cepRepository;
        }

        [HttpPost]
        public async Task<IActionResult> AddCep([FromBody] string cep)
        {
            if (string.IsNullOrWhiteSpace(cep))
                return BadRequest("O CEP não pode ser vazio.");

            try
            {
                // Chama o serviço que consulta o ViaCEP e salva o CEP completo no banco
                var id = await _cepService.AdicionarCepAsync(cep);
                return CreatedAtAction(nameof(GetAllCeps), new { id }, new { id });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro ao adicionar o CEP: {ex.Message}");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCeps()
        {
            try
            {
                var ceps = await _cepService.GetAllCepsAsync();
                return Ok(ceps);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro ao buscar os CEPs: {ex.Message}");
            }
        }
    }
}