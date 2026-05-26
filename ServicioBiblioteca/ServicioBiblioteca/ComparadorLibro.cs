using System.Collections.Generic;

namespace ServicioBiblioteca
{
    class ComparadorLibro : IComparer<TLibro>
    {
        private readonly int campoOrdenacion;

        public ComparadorLibro(int campoOrdenacion)
        {
            this.campoOrdenacion = campoOrdenacion;
        }

        public int Compare(TLibro x, TLibro y)
        {
            switch (campoOrdenacion)
            {
                case 0:
                    return string.Compare(x.Isbn, y.Isbn);
                case 1:
                    return string.Compare(x.Titulo, y.Titulo);
                case 2:
                    return string.Compare(x.Autor, y.Autor);
                case 3:
                    return x.Anio.CompareTo(y.Anio);
                case 4:
                    return string.Compare(x.Pais, y.Pais);
                case 5:
                    return string.Compare(x.Idioma, y.Idioma);
                case 6:
                    return x.Disponibles.CompareTo(y.Disponibles);
                case 7:
                    return x.Prestados.CompareTo(y.Prestados);
                case 8:
                    return x.Reservados.CompareTo(y.Reservados);
                default:
                    return 0;
            }
        }
    }
}