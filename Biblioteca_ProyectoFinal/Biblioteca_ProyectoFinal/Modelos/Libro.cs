using Biblioteca_ProyectoFinal.Modelos;
using System.ComponentModel.DataAnnotations;

public class Libro
{
    public int LibroId { get; set; }

    public required string Titulo { get; set; }
    public DateTime FechaPublicacion { get; set; }

    public int CategoriaId { get; set; }
    public Categoria? Categoria { get; set; }

    public ICollection<LibroAutor> LibroAutores { get; set; } = new List<LibroAutor>();
}

