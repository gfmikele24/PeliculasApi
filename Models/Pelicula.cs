using System;
using System.Collections.Generic;

namespace PeliculasApi.Models;

public partial class Pelicula
{
    public int Id { get; set; }

    public string Titulo { get; set; } = null!;

    public short? Anio { get; set; }

    public short? DuracionMin { get; set; }

    public string? Sinopsis { get; set; }

    public int? DirectorId { get; set; }

    public virtual Director? Director { get; set; }

    public virtual ICollection<PeliculaActor> PeliculaActors { get; set; } = new List<PeliculaActor>();

    public virtual ICollection<PeliculaPlataforma> PeliculaPlataformas { get; set; } = new List<PeliculaPlataforma>();

    public virtual ICollection<Genero> Generos { get; set; } = new List<Genero>();
}
