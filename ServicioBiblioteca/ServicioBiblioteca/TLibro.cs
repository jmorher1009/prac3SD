using System;

namespace ServicioBiblioteca
{
    [Serializable]
    public class TLibro
    {
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public string Pais { get; set; }
        public string Idioma { get; set; }
        public string Isbn { get; set; }
        public int Anio { get; set; }
        public int Disponibles { get; set; }
        public int Prestados { get; set; }
        public int Reservados { get; set; }

        public TLibro() { }

        public TLibro(string titulo, string autor, string pais, string idioma, string isbn, int anio, int disponibles, int prestados, int reservados)
        {
            Titulo = titulo;
            Autor = autor;
            Pais = pais;
            Idioma = idioma;
            Isbn = isbn;
            Anio = anio;
            Disponibles = disponibles;
            Prestados = prestados;
            Reservados = reservados;
        }

        public override int GetHashCode()
        {
            if (Isbn != null)
            {
                return Isbn.GetHashCode();
            }
            return 0;
        }

        public override bool Equals(object obj)
        {
            TLibro other = obj as TLibro;
            if (other == null)
            {
                return false;
            }

            return Anio == other.Anio && Disponibles == other.Disponibles && Prestados == other.Prestados &&
                   Reservados == other.Reservados && Titulo == other.Titulo && Autor == other.Autor &&
                   Pais == other.Pais && Idioma == other.Idioma && Isbn == other.Isbn;
        }

        public override string ToString()
        {
            return "{" + Titulo + ", " + Autor + ", " + Anio + ", " + Pais + ", " + Idioma + ", " + Isbn + ", " + Disponibles + ", " + Prestados + ", " + Reservados + "}";
        }
    }
}