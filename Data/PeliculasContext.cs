using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using PeliculasApi.Models;

namespace PeliculasApi.Data;

public partial class PeliculasContext : DbContext
{
    public PeliculasContext(DbContextOptions<PeliculasContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Actor> Actors { get; set; }

    public virtual DbSet<Director> Directors { get; set; }

    public virtual DbSet<Genero> Generos { get; set; }

    public virtual DbSet<Pelicula> Peliculas { get; set; }

    public virtual DbSet<PeliculaActor> PeliculaActors { get; set; }

    public virtual DbSet<PeliculaPlataforma> PeliculaPlataformas { get; set; }

    public virtual DbSet<Plataforma> Plataformas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Actor>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("actor_pkey");

            entity.ToTable("actor");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.FechaNacimiento).HasColumnName("fecha_nacimiento");
            entity.Property(e => e.Nacionalidad)
                .HasMaxLength(100)
                .HasColumnName("nacionalidad");
            entity.Property(e => e.Nombre)
                .HasMaxLength(150)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Director>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("director_pkey");

            entity.ToTable("director");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.FechaNacimiento).HasColumnName("fecha_nacimiento");
            entity.Property(e => e.Nacionalidad)
                .HasMaxLength(100)
                .HasColumnName("nacionalidad");
            entity.Property(e => e.Nombre)
                .HasMaxLength(150)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Genero>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("genero_pkey");

            entity.ToTable("genero");

            entity.HasIndex(e => e.Nombre, "genero_nombre_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Pelicula>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pelicula_pkey");

            entity.ToTable("pelicula");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Anio).HasColumnName("anio");
            entity.Property(e => e.DirectorId).HasColumnName("director_id");
            entity.Property(e => e.DuracionMin).HasColumnName("duracion_min");
            entity.Property(e => e.Sinopsis).HasColumnName("sinopsis");
            entity.Property(e => e.Titulo)
                .HasMaxLength(255)
                .HasColumnName("titulo");

            entity.HasOne(d => d.Director).WithMany(p => p.Peliculas)
                .HasForeignKey(d => d.DirectorId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("pelicula_director_id_fkey");

            entity.HasMany(d => d.Generos).WithMany(p => p.Peliculas)
                .UsingEntity<Dictionary<string, object>>(
                    "PeliculaGenero",
                    r => r.HasOne<Genero>().WithMany()
                        .HasForeignKey("GeneroId")
                        .HasConstraintName("pelicula_genero_genero_id_fkey"),
                    l => l.HasOne<Pelicula>().WithMany()
                        .HasForeignKey("PeliculaId")
                        .HasConstraintName("pelicula_genero_pelicula_id_fkey"),
                    j =>
                    {
                        j.HasKey("PeliculaId", "GeneroId").HasName("pelicula_genero_pkey");
                        j.ToTable("pelicula_genero");
                        j.IndexerProperty<int>("PeliculaId").HasColumnName("pelicula_id");
                        j.IndexerProperty<int>("GeneroId").HasColumnName("genero_id");
                    });
        });

        modelBuilder.Entity<PeliculaActor>(entity =>
        {
            entity.HasKey(e => new { e.PeliculaId, e.ActorId }).HasName("pelicula_actor_pkey");

            entity.ToTable("pelicula_actor");

            entity.Property(e => e.PeliculaId).HasColumnName("pelicula_id");
            entity.Property(e => e.ActorId).HasColumnName("actor_id");
            entity.Property(e => e.Personaje)
                .HasMaxLength(150)
                .HasColumnName("personaje");

            entity.HasOne(d => d.Actor).WithMany(p => p.PeliculaActors)
                .HasForeignKey(d => d.ActorId)
                .HasConstraintName("pelicula_actor_actor_id_fkey");

            entity.HasOne(d => d.Pelicula).WithMany(p => p.PeliculaActors)
                .HasForeignKey(d => d.PeliculaId)
                .HasConstraintName("pelicula_actor_pelicula_id_fkey");
        });

        modelBuilder.Entity<PeliculaPlataforma>(entity =>
        {
            entity.HasKey(e => new { e.PeliculaId, e.PlataformaId }).HasName("pelicula_plataforma_pkey");

            entity.ToTable("pelicula_plataforma");

            entity.Property(e => e.PeliculaId).HasColumnName("pelicula_id");
            entity.Property(e => e.PlataformaId).HasColumnName("plataforma_id");
            entity.Property(e => e.FechaAlta)
                .HasDefaultValueSql("CURRENT_DATE")
                .HasColumnName("fecha_alta");

            entity.HasOne(d => d.Pelicula).WithMany(p => p.PeliculaPlataformas)
                .HasForeignKey(d => d.PeliculaId)
                .HasConstraintName("pelicula_plataforma_pelicula_id_fkey");

            entity.HasOne(d => d.Plataforma).WithMany(p => p.PeliculaPlataformas)
                .HasForeignKey(d => d.PlataformaId)
                .HasConstraintName("pelicula_plataforma_plataforma_id_fkey");
        });

        modelBuilder.Entity<Plataforma>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("plataforma_pkey");

            entity.ToTable("plataforma");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
            entity.Property(e => e.Url)
                .HasMaxLength(255)
                .HasColumnName("url");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
