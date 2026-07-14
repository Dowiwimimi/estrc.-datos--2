using System;
using System.Collections.Generic;

namespace SistemaParqueDiversiones
{
    public class ControladorAtraccion
    {
        // Fila de espera FIFO
        private Queue<Visitante> colaEspera;
        // Registro de asientos vendidos - máximo 30
        private List<Visitante> asientosAsignados;
        private const int CapacidadMaxima = 30;

        public ControladorAtraccion()
        {
            colaEspera = new Queue<Visitante>();
            asientosAsignados = new List<Visitante>();
        }

        // Método para agregar un visitante a la línea de espera 
        public bool EncolarVisitante(string nombre)
        {
            if (asientosAsignados.Count >= CapacidadMaxima)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n[ERROR] Los 30 asientos ya fueron vendidos. Atracción llena.");
                Console.ResetColor();
                return false;
            }

            Visitante nuevo = new Visitante(nombre);
            colaEspera.Enqueue(nuevo);
            
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n[ÉXITO] {nombre} entró a la línea de espera.");
            Console.ResetColor();
            return true;
        }

        // Método para asignar los asientos en estricto orden de llegada 
        public void ProcesarAsignacion()
        {
            if (colaEspera.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\n[AVISO] No hay nadie en la cola de espera.");
                Console.ResetColor();
                return;
            }

            Console.WriteLine("\n--- Asignando asientos en orden de llegada ---");
            while (colaEspera.Count > 0 && asientosAsignados.Count < CapacidadMaxima)
            {
                Visitante actual = colaEspera.Dequeue(); // Primero en llegar, primero en salir 
                actual.NumAsiento = asientosAsignados.Count + 1;
                asientosAsignados.Add(actual);
                Console.WriteLine($">> Asiento #{actual.NumAsiento:D2} asignado a: {actual.Nombre}");
            }
        }

        // Visualizar y consultar elementos de la estructura
        public void GenerarReporte()
        {
            Console.WriteLine("\n==================================================");
            Console.WriteLine("            Reporte general del sistema          ");
            Console.WriteLine("==================================================");
            Console.WriteLine($"Asientos ocupados: {asientosAsignados.Count} / {CapacidadMaxima}");
            Console.WriteLine($"Personas esperando en cola: {colaEspera.Count}");
            Console.WriteLine("--------------------------------------------------");

            Console.WriteLine("\n[1] LÍNEA DE ESPERA ACTUAL (Estructura Cola):");
            if (colaEspera.Count == 0) Console.WriteLine("    (Cola vacía)");
            else
            {
                int pos = 1;
                foreach (var v in colaEspera)
                {
                    Console.WriteLine($"    {pos}. {v.Nombre} [{v.HoraRegistro:HH:mm:ss}]");
                    pos++;
                }
            }

            Console.WriteLine("\n[2] MAPA DE ASIENTOS ASIGNADOS:");
            if (asientosAsignados.Count == 0) Console.WriteLine("    (Ninguno asignado aún)");
            else
            {
                foreach (var v in asientosAsignados)
                {
                    Console.WriteLine($"    [Asiento #{v.NumAsiento:D2}] -> {v.Nombre}");
                }
            }
            Console.WriteLine("==================================================\n");
        }
    }
}