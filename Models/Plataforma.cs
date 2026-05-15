using System;
using System.Collections.Generic;

namespace PeliculasApi.Models;

public partial class Plataforma
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Url { get; set; }

    public virtual ICollection<PeliculaPlataforma> PeliculaPlataformas { get; set; } = new List<PeliculaPlataforma>();
}
