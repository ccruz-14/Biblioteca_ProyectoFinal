using System.ComponentModel.DataAnnotations;
using Biblioteca_ProyectoFinal.Modelos;
using Microsoft.EntityFrameworkCore;

public class Autor
{
    public int AutorId { get; set; }

    public required string Nombre { get; set; }

    public ICollection<LibroAutor> LibroAutores { get; set; } = new List<LibroAutor>();
}
