using PeliculasApi.DTOs;
using PeliculasApi.Models;
using PeliculasApi.Repositories.Interfaces;
using PeliculasApi.Services.Interfaces;

namespace PeliculasApi.Services;

public class PeliculaService : IPeliculaService
{
    private readonly IPeliculaRepository _peliculaRepository;

    public PeliculaService(IPeliculaRepository peliculaRepository)
    {
        _peliculaRepository = peliculaRepository;
    }

    private PeliculaDto ToDto(Pelicula p) => new PeliculaDto
    {
        Id = p.Id,
        Titulo = p.Titulo,
        Anio = p.Anio,
        DuracionMin = p.DuracionMin,
        Sinopsis = p.Sinopsis,
        Director = p.Director?.Nombre,
        Generos = p.Generos.Select(g => g.Nombre).ToList(),
        Actores = p.PeliculaActors.Select(pa => new ActorDto
        {
            Id = pa.Actor!.Id,
            Nombre = pa.Actor.Nombre,
            Personaje = pa.Personaje
        }).ToList(),
        Plataformas = p.PeliculaPlataformas.Select(pp => pp.Plataforma!.Nombre).ToList()
    };

    public async Task<PagedResult<PeliculaDto>> GetAllAsync(string? titulo, int? anio, int? directorId, int? plataformaId, int pagina = 0, int tamanioPagina = 10)
    {
        var peliculas = await _peliculaRepository.GetAllAsync(titulo, anio, directorId, plataformaId, pagina, tamanioPagina);
        return new PagedResult<PeliculaDto>
        {
            Data = peliculas.Data.Select(ToDto),
            PaginaActual = peliculas.PaginaActual,
            TamanioPagina = peliculas.TamanioPagina,
            TotalRegistros = peliculas.TotalRegistros
        };
    }

    public async Task<PeliculaDto?> GetByIdAsync(int id)
    {
        var pelicula = await _peliculaRepository.GetByIdAsync(id);
        if (pelicula is null) return null;
        return ToDto(pelicula);
    }

    public async Task<Pelicula> CreateAsync(Pelicula pelicula)
    {
        return await _peliculaRepository.CreateAsync(pelicula);
    }

    public async Task<Pelicula?> UpdateAsync(int id, Pelicula pelicula)
    {
        return await _peliculaRepository.UpdateAsync(id, pelicula);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _peliculaRepository.DeleteAsync(id);
    }
}