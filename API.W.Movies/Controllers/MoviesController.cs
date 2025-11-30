using API.W.Movies.DAL.Models.Dtos;
using API.W.Movies.Services;
using API.W.Movies.Services.IServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;

namespace API.W.Movies.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        private readonly IMovieService _movieService;

        public MoviesController(IMovieService movieService)
        {
            _movieService = movieService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<GetMovieDto>>> GetMoviesAsync()
        {
            var movies = await _movieService.GetMoviesAsync();
            return Ok(movies);
        }

        // GET: api/movies/5
        [HttpGet("{id}", Name = "GetMovieById")] // <--- ESTO ES CRUCIAL
        public async Task<ActionResult<GetMovieDto>> GetMovieAsync(int id)
        {
            var movie = await _movieService.GetMovieAsync(id);
            if (movie == null)
            {
                return NotFound();
            }
            return Ok(movie);
        }

        // POST: api/movies
        [HttpPost]
        public async Task<ActionResult<GetMovieDto>> CreateMovieAsync([FromBody] CreateMovieDto createMovieDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var createdMovie = await _movieService.CreateMovieAsync(createMovieDto);

            // --- CAMBIO OBLIGATORIO ---
            // Usamos el nombre exacto que pusimos arriba ("GetMovieById")
            // El objeto new { id = ... } debe coincidir con el {id} del Get
            return CreatedAtRoute("GetMovieById", new { id = createdMovie.Id }, createdMovie);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMovieAsync(int id, [FromBody] UpdateMovieDto updateMovieDto)
        {
            if (id != updateMovieDto.Id)
            {
                return BadRequest("El ID de la URL no coincide con el ID del cuerpo.");
            }

            var updatedMovie = await _movieService.UpdateMovieAsync(updateMovieDto, id);

            if (updatedMovie == null)
            {
                return NotFound();
            }

            return Ok(updatedMovie);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMovieAsync(int id)
        {
            var movie = await _movieService.GetMovieAsync(id);
            if (movie == null)
            {
                return NotFound();
            }

            await _movieService.DeleteMovieAsync(id);
            return Ok("Película eliminada"); 
        }
    }
}
