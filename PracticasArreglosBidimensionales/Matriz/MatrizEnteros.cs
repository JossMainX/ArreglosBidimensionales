using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticasArreglosBidimensionales.Matriz
{
    internal class MatrizEnteros
    {
        private int[,] datos;
        private int filas;
        private int columnas;

        public MatrizEnteros(int filas, int columnas)
        {
            this.filas = filas;
            this.columnas = columnas;
            datos = new int[filas, columnas];
        }

        public void LlenarMatriz()
        {
            Console.WriteLine("\nIngrese los valores de la matriz:");
            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    Console.Write($"Elemento [{i},{j}]: ");
                    datos[i, j] = int.Parse(Console.ReadLine());
                }
            }
        }

        public void MostrarMatriz()
        {
            Console.WriteLine("\n--- MATRIZ COMPLETA ---");
            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    Console.Write($"{datos[i, j],5}");
                }
                Console.WriteLine();
            }
        }

        public Resultado ObtenerValorMaximo()
        {
            int valorMax = datos[0, 0];
            int filaMax = 0, colMax = 0;

            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    if (datos[i, j] > valorMax)
                    {
                        valorMax = datos[i, j];
                        filaMax = i;
                        colMax = j;
                    }
                }
            }
            return new Resultado(valorMax, filaMax, colMax);
        }

        public Resultado ObtenerValorMinimo()
        {
            int valorMin = datos[0, 0];
            int filaMin = 0, colMin = 0;

            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    if (datos[i, j] < valorMin)
                    {
                        valorMin = datos[i, j];
                        filaMin = i;
                        colMin = j;
                    }
                }
            }
            return new Resultado(valorMin, filaMin, colMin);
        }
    }
}
