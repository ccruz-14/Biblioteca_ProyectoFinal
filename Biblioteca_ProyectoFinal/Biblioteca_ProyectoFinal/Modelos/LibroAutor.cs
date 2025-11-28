using Biblioteca_ProyectoFinal.Modelos;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

public class LibroAutor
{
    [Required]
    public int LibroId { get; set; }
    public Libro? Libro { get; set; }

    [Required]
    public int AutorId { get; set; }
    public Autor? Autor { get; set; }
}

