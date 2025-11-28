using Biblioteca_ProyectoFinal.Data;
using Biblioteca_ProyectoFinal.Modelos;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca_ProyectoFinal.Servicios
{
    public class AutorRepositorio
    {
        private readonly BibliotecaContexto _context;

        public AutorRepositorio(BibliotecaContexto context)
        {
            _context = context;
        }

        public async Task<List<Autor>> ObtenerTodos()
        {
            return await _context.Autores.ToListAsync();
        }

        public async Task Crear(Autor autor)
        {
            _context.Autores.Add(autor);
            await _context.SaveChangesAsync();
        }
        // Añadir al AutorRepositorio.cs
        public async Task Actualizar(Autor autor)
        {
            _context.Autores.Update(autor);
            await _context.SaveChangesAsync();
        }

        public async Task Eliminar(int autorId)
        {
            var autor = await _context.Autores.FindAsync(autorId);
            if (autor != null)
            {
                _context.Autores.Remove(autor);
                await _context.SaveChangesAsync();
            }
        }
    }
}
