using API.W.Movies.DAL.Models.Dtos;

namespace API.W.Movies.Services.IServices
{
    public interface IMovieService
    {
        Task<IEnumerable<GetMovieDto>> GetMoviesAsync();
        Task<GetMovieDto> GetMovieAsync(int id);
        Task<GetMovieDto> CreateMovieAsync(CreateMovieDto createMovieDto);
        Task<GetMovieDto> UpdateMovieAsync(UpdateMovieDto updateMovieDto, int id);
        Task DeleteMovieAsync(int id);
    }
}
