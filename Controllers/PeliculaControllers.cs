using Microsoft.AspNetCore.Mvc;
using PeliculasApi.Models;
using PeliculasApi.Services.Interfaces;

namespace PeliculasApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PeliculaControllers
    {
        private readonly IPeliculaService _peliculaService;

        public PeliculaControllers(IPeliculaService peliculaService)
        {
            _peliculaService = peliculaService;
        }

        // GET: api/pelicula
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? titulo,
            [FromQuery] int? anio,
            [FromQuery] int? directorId,
            [FromQuery] int? plataformaId,
            [FromQuery] int pagina = 1,
            [FromQuery] int tamanioPagina = 10)
        {
            var peliculas = await _peliculaService.GetAllAsync(titulo, anio, directorId, plataformaId, pagina, tamanioPagina);
            return new OkObjectResult(peliculas);
        }

        //GET: api/pelicula/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var pelicula = await _peliculaService.GetByIdAsync(id);
            if (pelicula == null)
                return new NotFoundResult();
            return new OkObjectResult(pelicula);
        }

        // POST: api/pelicula
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Pelicula pelicula)
        {
            var createdPelicula = await _peliculaService.CreateAsync(pelicula);
            return new CreatedAtActionResult(nameof(GetById), "PeliculaControllers", new { id = createdPelicula.Id }, createdPelicula);
        }

        // PUT: api/pelicula/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Pelicula pelicula)
        {
            var updatedPelicula = await _peliculaService.UpdateAsync(id, pelicula);
            if (updatedPelicula == null)
                return new NotFoundResult();
            return new OkObjectResult(updatedPelicula);
        }

        // DELETE: api/pelicula/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _peliculaService.DeleteAsync(id);
            if (!deleted)
                return new NotFoundResult();
            return new NoContentResult();
        }
    }
}
