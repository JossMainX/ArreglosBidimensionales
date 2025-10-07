using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticasArreglosBidimensionales.Promedio
{
    internal class Estudiante
    {
        public string Nombre { get; set; }
        public double[] Calificaciones { get; set; }

        public Estudiante(string nombre, int cantidadAsignaturas)
        {
            Nombre = nombre;
            Calificaciones = new double[cantidadAsignaturas];
        }

        public double CalcularPromedio()
        {
            double suma = 0;
            foreach (double nota in Calificaciones)
                suma += nota;

            return suma / Calificaciones.Length;
        }
    }
}
