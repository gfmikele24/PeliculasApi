using PeliculasApi.DTOs;
using PeliculasApi.Models;

namespace PeliculasApi.Services.Interfaces
{
    public interface IPeliculaService
    {
        Task<PagedResult<PeliculaDto>> GetAllAsync(string? titulo, int? anio, int? directorId, int? plataformaId, int pagina = 0, int tamanioPagina = 10);
        Task<PeliculaDto?> GetByIdAsync(int id);
        Task<Pelicula> CreateAsync(Pelicula pelicula);
        Task<Pelicula?> UpdateAsync(int id, Pelicula pelicula);
        Task<bool> DeleteAsync(int id);
    }
}
