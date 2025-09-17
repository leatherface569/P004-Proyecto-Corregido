using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P004_Proyecto_Corregido
{
    internal class Acciones
    {
        public List<double> lista = new List<double>();
        public Acciones(string nombre, string carrera, string matricula)
        {
            Nombre = nombre;
            Carrera = carrera;
            Matricula = matricula;
        }
        public string Nombre { get; set; }
        public string Carrera { get; set; }
        public string Matricula { get; set; }
        public void agregar()
        {
            Console.WriteLine("Dame el numero a agregar: ");
            double numero = Convert.ToDouble(Console.ReadLine());
            lista.Add(numero);
        }
        public void mostrar()
        {
            Console.WriteLine("Los numeros en la lista son: ");
            foreach (double numero in lista)
            {
                Console.WriteLine(numero);
            }
        }
        public bool actualizar(int indice, double nuevoNumero)
        {
            if (indice >= 0 && indice < lista.Count)
            {
                lista[indice] = nuevoNumero;
                return true;
            }
            else
            {
                return false;
            }
        }
        public bool eliminar(double numero)
        {
            return lista.Remove(numero);
        }

        public double minimo()
        {
            return lista.Min();
        }
        public double maximo()
        {
            return lista.Max();
        }
        public double primero()
        {
            return lista.First();
        }
        public void ordenar()
        {
            lista.Sort();
        }
        public void reversa()
        {
            lista.Reverse();
        }
        public double[] convertirarreglo()
        {
            return lista.ToArray();
        }
        public void exportarexcel(string ruta)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Numeros");
            foreach (double numero in lista)
            {
                sb.AppendLine(numero.ToString());
            }
            System.IO.File.WriteAllText("numeros.csv", sb.ToString());
            Console.WriteLine("Archivo exportado como numeros.csv");
        }
    }
}