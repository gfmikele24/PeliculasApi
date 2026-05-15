using PeliculasApi.DTOs;
using PeliculasApi.Models;

namespace PeliculasApi.Repositories.Interfaces
{
    public interface IPeliculaRepository
    {
        //TASK: Es como se llaman a los metodos
        Task<PagedResult<Pelicula>> GetAllAsync(string? titulo, int? anio, int? directorId, int? plataformaId, int pagina, int tamanioPagina);
        Task<Pelicula?> GetByIdAsync(int id);
        Task<Pelicula> CreateAsync(Pelicula pelicula);
        Task<Pelicula?> UpdateAsync(int id, Pelicula pelicula);
        Task<bool> DeleteAsync(int id);

    }
}
