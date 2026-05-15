using System;
using System.Collections.Generic;

namespace PeliculasApi.Models;

public partial class Director
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public DateOnly? FechaNacimiento { get; set; }

    public string? Nacionalidad { get; set; }

    public virtual ICollection<Pelicula> Peliculas { get; set; } = new List<Pelicula>();
}
