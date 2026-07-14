using System;
using System.Diagnostics;

namespace SistemaParqueDiversiones
{
    class Program
    {
        static void Main(string[] args)
        {
            ControladorAtraccion parque = new ControladorAtraccion();
            Stopwatch cronometro = new Stopwatch();
            bool ejecutando = true;

            while (ejecutando)
            {
                Console.WriteLine("=== SISTEMA ATRACCIÓN PARQUE DE DIVERSIONES :D ===");
                Console.WriteLine("1. Registrar visitante ");
                Console.WriteLine("2. Asignar asientos ");
                Console.WriteLine("3. Ver Reportería");
                Console.WriteLine("4. Salir");
                Console.WriteLine("==============================================");
                Console.Write("Seleccione una opción: ");
                
                string op = Console.ReadLine();
                switch (op)
                {
                    case "1":
                        Console.Write("\nNombre del visitante: ");
                        string nom = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(nom)) parque.EncolarVisitante(nom);
                        break;
                    case "2":
                        cronometro.Restart();
                        parque.ProcesarAsignacion();
                        cronometro.Stop();
                        Console.WriteLine($"\nTiempo de ejecución del algoritmo: {cronometro.Elapsed.TotalMilliseconds} ms");
                        break;
                    case "3":
                        parque.GenerarReporte();
                        break;
                    case "4":
                        ejecutando = false;
                        break;
                    default:
                        Console.WriteLine("\nOpción inválida.");
                        break;
                }
                if (ejecutando)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar.");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }
    }
}