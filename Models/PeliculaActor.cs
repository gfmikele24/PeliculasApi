using System;
using System.Collections.Generic;

namespace PeliculasApi.Models;

public partial class PeliculaActor
{
    public int PeliculaId { get; set; }

    public int ActorId { get; set; }

    public string? Personaje { get; set; }

    public virtual Actor Actor { get; set; } = null!;

    public virtual Pelicula Pelicula { get; set; } = null!;
}
