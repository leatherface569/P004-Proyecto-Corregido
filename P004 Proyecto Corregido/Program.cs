using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P004_Proyecto_Corregido
{
    internal class Program
    {
        public enum Menu
        {
                Agregar = 1, Mostrar, Actualizar, Eliminar, Minimo, Maximo, Primero, Ordenar, Revrsa, Convertir, Exportar, Salir
        }
            static void Main(string[] args)
            {
                Acciones acciones = new Acciones("Joshua", "ISC", "113340");
                while (true)
                {
                    switch (men())
                    {
                        case Menu.Agregar:
                            acciones.agregar();
                            break;
                        case Menu.Mostrar:
                            acciones.mostrar();
                            break;
                        case Menu.Actualizar:
                            Console.Write("Indice a actualizar: ");
                            if (!int.TryParse(Console.ReadLine(), out int indiceActualizar))
                            {
                                Console.WriteLine("Indice no válido.");
                                break;
                            }
                            break;
                        case Menu.Eliminar:
                            Console.Write("Valor a eliminar: ");
                            if (double.TryParse(Console.ReadLine(), out var valorEliminar))
                            {
                                if (acciones.eliminar(valorEliminar))
                                    Console.WriteLine("Se eliminó el valor.");
                                else
                                    Console.WriteLine("Valor no encontrado en la lista.");
                            }
                            else
                            {
                                Console.WriteLine("Valor no válido.");
                            }
                            break;
                        case Menu.Minimo:
                            Console.WriteLine($"Valor minimo: {acciones.minimo()}");
                            break;
                        case Menu.Maximo:
                            Console.WriteLine($"Valor maximo: {acciones.maximo()}");
                            break;
                        case Menu.Primero:
                            Console.WriteLine($"Primer Valor: {acciones.primero()}");
                            break;
                        case Menu.Ordenar:
                            Console.WriteLine($"Ordenado: {acciones.minimo()}");
                            break;
                        case Menu.Revrsa:
                            Console.WriteLine($"Reversa: {acciones.minimo()}");
                            break;
                        case Menu.Convertir:
                            Console.WriteLine($"Arreglo: {acciones.convertirarreglo()}");

                            break;
                        case Menu.Exportar:
                            var ruta = Path.Combine(Environment.CurrentDirectory, "edades.xml");
                            try
                            {
                                acciones.exportarexcel(ruta);
                                Console.WriteLine("Lista exportada a: " + ruta);
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine("Error al exportar: " + ex.Message);
                            }
                            break;
                        case Menu.Salir:
                            break;
                        default:
                            break;
                    }
                }
            }
            static Menu men()
            {
                Console.WriteLine("1)Agragar");
                Console.WriteLine("2)Mostrar");
                Console.WriteLine("3)Actualizar");
                Console.WriteLine("4)Eliminar");
                Console.WriteLine("5)Minimo");
                Console.WriteLine("6)Maximo");
                Console.WriteLine("7)Primero");
                Console.WriteLine("8)Ordenar");
                Console.WriteLine("9)Invertir lista");
                Console.WriteLine("10)Convertir a arreglo");
                Console.WriteLine("11)Exportar a Excel");
                Console.WriteLine("0)Salir");
                Menu opc = (Menu)Convert.ToInt32(Console.ReadLine());
                return opc;
            }
        }
    }
