using System;

namespace ServicioBiblioteca
{
    [Serializable]
    public class TDatosRepositorio
    {
        public int NumeroLibros { get; set; }
        public string NombreRepositorio { get; set; }
        public string DireccionRepositorio { get; set; }
        public string RutaRepositorio { get; set; }

        [NonSerialized]
        private RepositorioLibroIntf repositorioLibro;

        public RepositorioLibroIntf RepositorioLibro
        {
            get { return repositorioLibro; }
            set { repositorioLibro = value; }
        }

        public TDatosRepositorio() { }

        public TDatosRepositorio(int numeroLibros, string nombreRepositorio, string direccionRepositorio, RepositorioLibroIntf repositorioLibro, string rutaRepositorio)
        {
            NumeroLibros = numeroLibros;
            NombreRepositorio = nombreRepositorio;
            DireccionRepositorio = direccionRepositorio;
            RepositorioLibro = repositorioLibro;
            RutaRepositorio = rutaRepositorio;
        }

    
    }
}