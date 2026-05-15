using Microsoft.EntityFrameworkCore;
using PeliculasApi.Data;
using PeliculasApi.DTOs;
using PeliculasApi.Extensions;
using PeliculasApi.Models;
using PeliculasApi.Repositories.Interfaces;

namespace PeliculasApi.Repositories
{
    public class PeliculaRepository : IPeliculaRepository
    {

        private readonly PeliculasContext _context;
        public PeliculaRepository(PeliculasContext context)
        {
            _context = context;
        }

        // Método privado de apoyo para no repetir código al incluir las relaciones
        private IQueryable<Pelicula> GetBaseQuery()
        {
            return _context.Peliculas
                .Include(p => p.Director)
                .Include(p => p.Generos)
                .Include(p => p.PeliculaActors)
                    .ThenInclude(pa => pa.Actor)
                .Include(p => p.PeliculaPlataformas)
                    .ThenInclude(pp => pp.Plataforma);
        }

        //Este metodo devuelve todas las peliculas con filtrados
        public async Task<PagedResult<Pelicula>> GetAllAsync(string? titulo, int? anio, int? directorId, int? plataformaId, int pagina = 0, int tamanioPagina = 10)
        {
            var query = GetBaseQuery()
                .AsQueryable(); // Construye la query SQL de forma dinamica

            // Filtros

            // Filtro por título
            if (!string.IsNullOrEmpty(titulo))
                query = query.Where(p => p.Titulo.ToLower().Contains(titulo.ToLower()));

            //Filtro por año
            if (anio.HasValue)
                query = query.Where(p => p.Anio == anio.Value);

            //Filtro por director
            if (directorId.HasValue)
                query = query.Where(p => p.DirectorId == directorId.Value);

            //Paginacion
            //Cuenta el total de peliculas que cumplen los filtros, antes de aplicar la paginacion
            var total = await query.ToPagedResultAsync(pagina, tamanioPagina); 
                                                  

            return total;
        }

        // Este metodo devuelve una pelicula por su id, incluyendo sus relaciones
        public async Task<Pelicula?> GetByIdAsync(int id)
        {
            return await GetBaseQuery()
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        // Este metodo crea una nueva pelicula en la base de datos
        public async Task<Pelicula> CreateAsync(Pelicula pelicula)
        {
            _context.Peliculas.Add(pelicula);
            await _context.SaveChangesAsync();
            return pelicula;
        }

        // Este metodo actualiza una pelicula existente en la base de datos
        public async Task<Pelicula?> UpdateAsync(int id, Pelicula pelicula)
        {
            var peliculaExistente = await _context.Peliculas.FindAsync(id);
            if (peliculaExistente == null)
                return null;
            // Actualizar las propiedades de la película existente con los valores de la película proporcionada
            peliculaExistente.Titulo = pelicula.Titulo;
            peliculaExistente.Anio = pelicula.Anio;
            peliculaExistente.DuracionMin = pelicula.DuracionMin;
            peliculaExistente.Sinopsis = pelicula.Sinopsis;
            peliculaExistente.DirectorId = pelicula.DirectorId;
            await _context.SaveChangesAsync();
            return peliculaExistente;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var peliculaExistente = await _context.Peliculas.FindAsync(id);
            if (peliculaExistente == null)
                return false;
            _context.Peliculas.Remove(peliculaExistente);
            await _context.SaveChangesAsync();
            return true;

        }
    }
}
