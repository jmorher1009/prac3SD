using System;
using System.Runtime.Remoting;
using System.Runtime.Remoting.Channels;
using System.Runtime.Remoting.Channels.Tcp;

namespace ServicioBiblioteca
{
    public class Servidor
    {
        static void Main()
        {
            int puerto;
            bool parsingResult;

            do
            {
                Console.WriteLine("Introduce el nº de puerto para comunicarse: ");
                parsingResult = int.TryParse(Console.ReadLine(), out puerto);

                if (!parsingResult)
                {
                    Console.WriteLine("\nPor favor, indique un puerto válido.");
                }
            } while (!parsingResult);

            try
            {
                ChannelServices.RegisterChannel(new TcpChannel(puerto), false);
                Console.WriteLine("\nRegistrando el servicio del Gestor Bibliotecario en modo Singleton...");
                RemotingConfiguration.RegisterWellKnownServiceType(typeof(GestorBiblioteca), "GestorBiblioteca", WellKnownObjectMode.Singleton);
                Console.WriteLine("\nEsperando llamadas Remotas...\nPulsa Enter para Salir..");
                Console.ReadLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex}\nPresiona una tecla para continuar");
                Console.ReadLine();
            }
        }
    }
}