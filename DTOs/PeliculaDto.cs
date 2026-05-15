namespace PeliculasApi.DTOs;

public class PeliculaDto
{
    public int Id { get; set; }
    public string Titulo { get; set; } = null!;
    public short? Anio { get; set; }
    public short? DuracionMin { get; set; }
    public string? Sinopsis { get; set; }
    public string? Director { get; set; }
    public List<string> Generos { get; set; } = new();
    public List<ActorDto> Actores { get; set; } = new();
    public List<string> Plataformas { get; set; } = new();
}

public class ActorDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = null!;
    public string? Personaje { get; set; }
}