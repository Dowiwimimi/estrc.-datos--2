using System;

namespace SistemaParqueDiversiones
{
    public class Visitante
    {
        public string Nombre { get; set; }
        public int NumAsiento { get; set; }
        public DateTime HoraRegistro { get; set; }

        public Visitante(string nombre)
        {
            Nombre = nombre;
            NumAsiento = 0; // 0 quiere decir que sigue en cola sin asiento asignado
            HoraRegistro = DateTime.Now;
        }
    }
}