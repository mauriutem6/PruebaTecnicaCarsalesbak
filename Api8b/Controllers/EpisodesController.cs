using Microsoft.AspNetCore.Mvc;
using Api8b.Models;
using Api8b.Interfaces;

namespace Api8b.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EpisodesController : ControllerBase
    {
        private readonly IEpisodeService _episodeService;

        public EpisodesController(IEpisodeService episodeService)
        {
            _episodeService = episodeService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<Episode>))]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Get()
        {
            try
            {
                var episodes = await _episodeService.GetEpisodesAsync();
                return Ok(episodes);
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { error = "No se pudo conectar o consumir el servicio externo de Rick and Morty.", message = ex.Message });
            }
        }
    }
}