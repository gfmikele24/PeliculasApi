using Microsoft.EntityFrameworkCore;
using PeliculasApi.DTOs;

namespace PeliculasApi.Extensions;

public static class QueryableExtensions
{
    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
        this IQueryable<T> query,
        int pagina,
        int tamanioPagina)
    {
        var total = await query.CountAsync();

        var data = await query
            .Skip((pagina - 1) * tamanioPagina)
            .Take(tamanioPagina)
            .ToListAsync();

        return new PagedResult<T>
        {
            Data = data,
            PaginaActual = pagina,
            TamanioPagina = tamanioPagina,
            TotalRegistros = total
        };
    }
}