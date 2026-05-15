using System;
using System.Collections.Generic;

namespace PeliculasApi.Models;

public partial class Actor
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public DateOnly? FechaNacimiento { get; set; }

    public string? Nacionalidad { get; set; }

    public virtual ICollection<PeliculaActor> PeliculaActors { get; set; } = new List<PeliculaActor>();
}
