using System;
using System.Collections.Generic;

namespace PeliculasApi.Models;

public partial class PeliculaPlataforma
{
    public int PeliculaId { get; set; }

    public int PlataformaId { get; set; }

    public DateOnly? FechaAlta { get; set; }

    public virtual Pelicula Pelicula { get; set; } = null!;

    public virtual Plataforma Plataforma { get; set; } = null!;
}
