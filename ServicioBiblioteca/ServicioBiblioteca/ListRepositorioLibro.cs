using System.Collections.Generic;
using System.Linq;

namespace ServicioBiblioteca
{
    public class ListRepositorioLibro : RepositorioLibroIntf
    {
        private readonly List<TLibro> libros = new List<TLibro>();

        public void AniadirLibro(TLibro libro)
        {
            libros.Add(libro);
        }

        public void EliminarLibro(TLibro libro)
        {
            libros.Remove(libro);
        }

        public TLibro GetLibroPorIsbn(string isbn)
        {
            return libros.FirstOrDefault(l => l.Isbn == isbn);
        }

        public TLibro GetLibro(int pos)
        {
            return libros.ElementAtOrDefault(pos);
        }

        public int NumLibros()
        {
            return libros.Count;
        }

        public List<TLibro> GetTodosLibros()
        {
            return libros;
        }
    }
}