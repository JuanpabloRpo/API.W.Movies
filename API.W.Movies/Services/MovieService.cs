using API.W.Movies.DAL.Models;
using API.W.Movies.DAL.Models.Dtos;
using API.W.Movies.Repository.IRepository;
using API.W.Movies.Services.IServices;
using AutoMapper;

namespace API.W.Movies.Services
{
    public class MovieService : IMovieService
    {
        private readonly IMovieRepository _movieRepository;

        public MovieService(IMovieRepository movieRepository)
        {
            _movieRepository = movieRepository;
        }

        public async Task<IEnumerable<GetMovieDto>> GetMoviesAsync()
        {
            var movies = await _movieRepository.GetMoviesAsync();

            // Mapeo manual de Entidad a DTO (Puedes usar Automapper si lo tienes configurado)
            return movies.Select(m => new GetMovieDto
            {
                Id = m.Id,
                Name = m.Name,
                Duration = m.Duration,
                Description = m.Description,
                Clasification = m.Clasification,
                CreatedDate = m.CreatedDate,
                UpdatedDate = m.ModifiedDate
            });
        }

        public async Task<GetMovieDto> GetMovieAsync(int id)
        {
            var movie = await _movieRepository.GetMovieAsync(id);
            if (movie == null) return null;

            return new GetMovieDto
            {
                Id = movie.Id,
                Name = movie.Name,
                Duration = movie.Duration,
                Description = movie.Description,
                Clasification = movie.Clasification,
                CreatedDate = movie.CreatedDate,
                UpdatedDate = movie.ModifiedDate
            };
        }

        public async Task<GetMovieDto> CreateMovieAsync(CreateMovieDto createMovieDto)
        {
            var movie = new Movie
            {
                Name = createMovieDto.Name,
                Duration = createMovieDto.Duration,
                Description = createMovieDto.Description,
                Clasification = createMovieDto.Clasification,
                CreatedDate = DateTime.Now // Fecha de creación [cite: 24]
            };

            var createdMovie = await _movieRepository.CreateMovieAsync(movie);

            return new GetMovieDto
            {
                Id = createdMovie.Id,
                Name = createdMovie.Name,
                Duration = createdMovie.Duration,
                Description = createdMovie.Description,
                Clasification = createdMovie.Clasification,
                CreatedDate = createdMovie.CreatedDate
            };
        }

        public async Task<GetMovieDto> UpdateMovieAsync(UpdateMovieDto updateMovieDto, int id)
        {
            var existingMovie = await _movieRepository.GetMovieAsync(id);
            if (existingMovie == null) return null; // Para control en Controller

            // Actualizar campos
            existingMovie.Name = updateMovieDto.Name;
            existingMovie.Duration = updateMovieDto.Duration;
            existingMovie.Description = updateMovieDto.Description;
            existingMovie.Clasification = updateMovieDto.Clasification;
            existingMovie.ModifiedDate = DateTime.Now; // Fecha de actualización [cite: 25]

            var updatedMovie = await _movieRepository.UpdateMovieAsync(existingMovie);

            return new GetMovieDto
            {
                Id = updatedMovie.Id,
                Name = updatedMovie.Name,
                Duration = updatedMovie.Duration,
                Description = updatedMovie.Description,
                Clasification = updatedMovie.Clasification,
                CreatedDate = updatedMovie.CreatedDate,
                UpdatedDate = updatedMovie.ModifiedDate
            };
        }

        public async Task DeleteMovieAsync(int id)
        {
            var existingMovie = await _movieRepository.GetMovieAsync(id);
            if (existingMovie != null)
            {
                await _movieRepository.DeleteMovieAsync(id);
            }
            // Si es null, el controller manejará el 404
        }
    }
}
