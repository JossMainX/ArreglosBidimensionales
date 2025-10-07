using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticasArreglosBidimensionales.Matriz
{
    internal class Resultado
    {
        public int Valor { get; set; }
        public int Fila { get; set; }
        public int Columna { get; set; }

        public Resultado(int valor, int fila, int columna)
        {
            Valor = valor;
            Fila = fila;
            Columna = columna;
        }

        public override string ToString()
        {
            return $"{Valor} (posición [{Fila}, {Columna}])";
        }
    }
}
