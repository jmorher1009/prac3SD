using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ServicioBiblioteca
{
    public class GestorBiblioteca : MarshalByRefObject, GestorBiblioteca_Intf
    {
        private int numAdministradores = 0;
        private int idAdmin = -1;
        private readonly List<TDatosRepositorio> repositoriosCargados = new List<TDatosRepositorio>();
        private readonly List<TLibro> librosTodosRepositorios = new List<TLibro>();
        private int campoOrdenacion = 0;

        public int AbrirRepositorio(int pIda, string pNomFichero)
        {
            if (pIda != idAdmin || numAdministradores > 1) return -1;

            try
            {
               
                using (FileStream fs = File.OpenRead(pNomFichero))
                {
                    using (BinaryReader binaryReader = new BinaryReader(fs))
                    {
                        int numeroLibros = binaryReader.ReadInt32();
                        string nombreRepositorio = binaryReader.ReadString();
                        string direccionRepositorio = binaryReader.ReadString();

                        var repositorioLibro = new ListRepositorioLibro();
                        var datosRepositorio = new TDatosRepositorio(numeroLibros, nombreRepositorio, direccionRepositorio, repositorioLibro, pNomFichero);

                        if (repositoriosCargados.Contains(datosRepositorio)) return -2;

                        for (int i = 0; i < numeroLibros; i++)
                        {
                            string isbn = binaryReader.ReadString();
                            string titulo = binaryReader.ReadString();
                            string autor = binaryReader.ReadString();
                            int anio = binaryReader.ReadInt32();
                            string pais = binaryReader.ReadString();
                            string idioma = binaryReader.ReadString();
                            int disponibles = binaryReader.ReadInt32();
                            int prestados = binaryReader.ReadInt32();
                            int reservados = binaryReader.ReadInt32();

                            TLibro libro = new TLibro(titulo, autor, pais, idioma, isbn, anio, disponibles, prestados, reservados);

                            datosRepositorio.RepositorioLibro.AniadirLibro(libro);
                            librosTodosRepositorios.Add(libro);
                           
                        }

                        repositoriosCargados.Add(datosRepositorio);
                        Ordenar(pIda, campoOrdenacion);
                    }
                } 
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex);
                return 0;
            }

            return 1;
        }

        public int Buscar(int pIda, string pIsbn)
        {
            if (pIda != idAdmin) return -1;
            var tmp =librosTodosRepositorios.FindIndex(l => l.Isbn == pIsbn);
            if (tmp == -1) return -2;
            else return tmp;
        }

        public int Comprar(int pIda, string pIsbn, int pNoLibros)
        {
            if (pIda != idAdmin) return -1;

            int posLibro = Buscar(pIda, pIsbn);
            if (posLibro == -1) return 0;

            var libro = librosTodosRepositorios[posLibro];
            libro.Disponibles += pNoLibros;

            if (libro.Disponibles >= libro.Reservados)
            {
                libro.Disponibles -= libro.Reservados;
                libro.Prestados += libro.Reservados;
                libro.Reservados = 0;
            }
            else
            {
                libro.Reservados -= libro.Disponibles;
                libro.Prestados += libro.Disponibles;
                libro.Disponibles = 0;
            }

            ReordenarRepositorioContenedor(pIsbn);
            return 1;
        }

        public int Conexion(string pPasswd)
        {
            if (numAdministradores == 1) return -1;

            if (pPasswd == "5634989")
            {
                numAdministradores++;
                idAdmin = new Random().Next(1, 1000001);
                return idAdmin;
            }

            return -2;
        }

        public TDatosRepositorio DatosRepositorio(int pIda, int pRepo)
        {
            if (pIda != idAdmin || numAdministradores > 1 || pRepo < 0 || pRepo >= repositoriosCargados.Count)
                return null;

            return repositoriosCargados[pRepo];
        }

        public TLibro Descargar(int pIda, int pRepo, int pPos)
        {
            TLibro libro;

            if (pRepo == -1)
            {
                if (pPos < 0 || pPos >= librosTodosRepositorios.Count) return null;
                libro = librosTodosRepositorios[pPos];
            }
            else
            {
                if (pRepo < 0 || pRepo >= repositoriosCargados.Count) return null;
                var librosRepositorios = repositoriosCargados[pRepo].RepositorioLibro.GetTodosLibros();
                if (pPos < 0 || pPos >= librosRepositorios.Count) return null;
                libro = librosRepositorios[pPos];
            }

            var copiaLibro = new TLibro(libro.Titulo, libro.Autor, libro.Pais, libro.Idioma, libro.Isbn, libro.Anio, libro.Disponibles, libro.Prestados, libro.Reservados);

            if (pIda != idAdmin)
            {
                copiaLibro.Reservados = 0;
                copiaLibro.Prestados = 0;
            }

            return copiaLibro;
        }

        public bool Desconexion(int pIda)
        {
            if (idAdmin == pIda)
            {
                idAdmin = -1;
                numAdministradores--;
                return true;
            }
            return false;
        }

        public int Devolver(int pPos)
        {
            if (pPos < 0 || pPos >= librosTodosRepositorios.Count) return -1;

            var libro = librosTodosRepositorios[pPos];

            if (libro.Reservados == 0 && libro.Prestados > 0)
            {
                libro.Prestados--;
                libro.Disponibles++;
                ReordenarRepositorioContenedor(libro.Isbn);
                return 1;
            }

            if (libro.Reservados > 0 && libro.Prestados > 0)
            {
                libro.Reservados--;
                ReordenarRepositorioContenedor(libro.Isbn);
                return 0;
            }

            return 2;
        }

        public int GuardarRepositorio(int pIda, int pRepo)
        {
            if (repositoriosCargados.Count == 0)
            {
                return -2;
            }
            if (pIda != idAdmin || numAdministradores > 1)
            {
                return -1;
            }
            if (pRepo < -1 || pRepo >= repositoriosCargados.Count)
            {
                return -2;
            }

            try
            {
                TDatosRepositorio[] reposToSave;

                if (pRepo != -1)
                {
                    reposToSave = new TDatosRepositorio[] { repositoriosCargados[pRepo] };
                }
                else
                {
                    reposToSave = repositoriosCargados.ToArray();
                }

                foreach (TDatosRepositorio repo in reposToSave)
                {
                    // Usamos File.Create para que sobrescriba el archivo de forma segura y limpia
                    using (FileStream fs = File.Create(repo.RutaRepositorio))
                    {
                        using (BinaryWriter binaryWriter = new BinaryWriter(fs))
                        {
                            binaryWriter.Write(repo.NumeroLibros);
                            binaryWriter.Write(repo.NombreRepositorio);
                            binaryWriter.Write(repo.DireccionRepositorio);

                            for (int j = 0; j < repo.NumeroLibros; j++)
                            {
                                TLibro libro = repo.RepositorioLibro.GetLibro(j);
                                binaryWriter.Write(libro.Isbn);
                                binaryWriter.Write(libro.Titulo);
                                binaryWriter.Write(libro.Autor);
                                binaryWriter.Write(libro.Anio);
                                binaryWriter.Write(libro.Pais);
                                binaryWriter.Write(libro.Idioma);
                                binaryWriter.Write(libro.Disponibles);
                                binaryWriter.Write(libro.Prestados);
                                binaryWriter.Write(libro.Reservados);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex);
                return 0;
            }

            return 1;
        }

        public int NLibros(int pRepo) => pRepo == -1 ? librosTodosRepositorios.Count :
            (pRepo >= 0 && pRepo < repositoriosCargados.Count ? repositoriosCargados[pRepo].RepositorioLibro.NumLibros() : -1);

        public int NRepositorios(int pIda) => (pIda == idAdmin && numAdministradores <= 1) ? repositoriosCargados.Count : -1;

        public int NuevoLibro(int pIda, TLibro L, int pRepo)
        {
            if (pIda != idAdmin || numAdministradores > 1) return -1;
            if (pRepo < 0 || pRepo >= repositoriosCargados.Count) return -2;
            if (repositoriosCargados.Any(r => r.RepositorioLibro.GetLibroPorIsbn(L.Isbn) != null)) return 0;

            var repoDestino = repositoriosCargados[pRepo];
            repoDestino.RepositorioLibro.AniadirLibro(L);
            repoDestino.NumeroLibros++;
            librosTodosRepositorios.Add(L);

            repoDestino.RepositorioLibro.GetTodosLibros().Sort(new ComparadorLibro(campoOrdenacion));
            return 1;
        }

        public bool Ordenar(int pIda, int pCampo)
        {
            if (pIda != idAdmin || pCampo < 0 || pCampo > 8) return false;

            var comp = new ComparadorLibro(pCampo);
            librosTodosRepositorios.Sort(comp);
            foreach (var repositorio in repositoriosCargados)
            {
                repositorio.RepositorioLibro.GetTodosLibros().Sort(comp);
            }

            campoOrdenacion = pCampo;
            return true;
        }

        public int Prestar(int pPos)
        {
            if (pPos < 0 || pPos >= librosTodosRepositorios.Count) return -1;

            var libro = librosTodosRepositorios[pPos];

            if (libro.Disponibles > 0)
            {
                libro.Disponibles--;
                libro.Prestados++;
                ReordenarRepositorioContenedor(libro.Isbn);
                return 1;
            }

            libro.Reservados++;
            ReordenarRepositorioContenedor(libro.Isbn);
            return 0;
        }

        public int Retirar(int pIda, string pIsbn, int pNoLibros)
        {
            if (pIda != idAdmin) return -1;

            int posLibro = Buscar(pIda, pIsbn);
            if (posLibro == -1) return 0;

            var libro = librosTodosRepositorios[posLibro];

            if (libro.Disponibles >= pNoLibros)
            {
                libro.Disponibles -= pNoLibros;
            }
            else
            {
                return 2;
            }

            ReordenarRepositorioContenedor(pIsbn);
            return 1;
        }

        private void ReordenarRepositorioContenedor(string isbn)
        {
            var repo = repositoriosCargados.FirstOrDefault(r => r.RepositorioLibro.GetLibroPorIsbn(isbn) != null);
            repo?.RepositorioLibro.GetTodosLibros().Sort(new ComparadorLibro(campoOrdenacion));
        }
    }
}