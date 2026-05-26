namespace ServicioBiblioteca
{
    public interface GestorBiblioteca_Intf
    {
        int Conexion(string pPasswd);
        bool Desconexion(int pIda);
        int NRepositorios(int pIda);
        TDatosRepositorio DatosRepositorio(int pIda, int pRepo);
        int AbrirRepositorio(int pIda, string pNomFichero);
        int GuardarRepositorio(int pIda, int pRepo);
        int NuevoLibro(int pIda, TLibro L, int pRepo);
        int Comprar(int pIda, string pIsbn, int pNoLibros);
        int Retirar(int pIda, string pIsbn, int pNoLibros);
        bool Ordenar(int pIda, int pCampo);
        int NLibros(int pRepo);
        int Buscar(int pIda, string pIsbn);
        TLibro Descargar(int pIda, int pRepo, int pPos);
        int Prestar(int pPos);
        int Devolver(int pPos);
    }
}