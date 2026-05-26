using System.Collections.Generic;

namespace ServicioBiblioteca
{
    public interface RepositorioLibroIntf
    {
        void AniadirLibro(TLibro libro);
        void EliminarLibro(TLibro libro);
        TLibro GetLibroPorIsbn(string isbn);
        TLibro GetLibro(int pos);
        int NumLibros();
        List<TLibro> GetTodosLibros();
    }
}