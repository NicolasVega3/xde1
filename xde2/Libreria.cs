using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace xde2
{
    internal class Libreria
    {
        string[] nomLibros = new string[0];
        double[] precioLibros = new double[0];
        string newBook;
        double newPrecio;
        int pos = 0;
        int contador = 0;
        string searchlibro;

        public void regilibro()
        {
            Console.Clear();
            Console.WriteLine("--- Registrar nuevo libro ----");
            Console.Write("Ingrese nombre del libro: ");
            newBook = Console.ReadLine();

            bool existelibro = false;

            if (newBook == "")
            {
                Console.WriteLine("El nombre no puede estar vacio. Intente de nuevo");
                return;
            }

            for (int i = 0; i < nomLibros.Length; i++)
            {
                if (nomLibros[i] == newBook)
                {
                    existelibro = true;
                    break;
                }
            }

            if (existelibro == true)
            {
                Console.WriteLine("El libro ya existe. Intente con otro");
                Console.WriteLine("");
                return;
            }

            double precio;
            while (true)
            {
                Console.Write("Ingrese el precio(0 - 1000): ");
                if (double.TryParse(Console.ReadLine(), out precio))
                {
                    if (precio >= 0 && precio <= 1000)
                    {
                        break;
                    }
                }

                Console.WriteLine("Ingrese un precio correcto(0 - 1000)!\n");
            }

            Array.Resize(ref nomLibros, nomLibros.Length + 1);
            Array.Resize(ref precioLibros, precioLibros.Length + 1);

            nomLibros[nomLibros.Length - 1] = newBook;
            precioLibros[precioLibros.Length - 1] = precio;
            contador++;

            Console.WriteLine("\nLibro registrado correctamente");
        }

        public void mostrar()
        {
            Console.Clear();
            if (contador == 0)
            {
                Console.Clear();
                Console.Write("No hay clientes registrados.\n");
            }
            else
            {
                Console.Write("\nNOMBRE\t\tPRECIO\n");
                for (int i = 0; i < precioLibros.Length; i++)
                {
                    Console.WriteLine($"{nomLibros[i]}\t\t{precioLibros[i]}");
                }
            }
        }

        public void modificar()
        {
            Console.Clear();
            Console.WriteLine("--- Modificar libro ----");
            Console.Write("Ingrese el nombre del libro a modificar: ");
            searchlibro = Console.ReadLine();
            int pos = -1;

            for (int i = 0; i < contador; i++)
            {
                if (nomLibros[i] == searchlibro)
                {
                    pos = i;
                    break;
                }
            }

            if (pos == -1)
            {
                Console.WriteLine("Cliente no encontrado.");
                return;
            }
            else
            {
                Console.Clear();
                Console.WriteLine($"Libro encontrado: {nomLibros[pos]}");
                Console.Write("Nuevo nombre del libro: ");
                nomLibros[pos] = Console.ReadLine();

                double precio;
                while (true)
                {
                    Console.Write("");
                    Console.Write("Ingrese el nuevo precio(0 - 1000): ");
                    if (double.TryParse(Console.ReadLine(), out precio))
                    {
                        if (precio >= 0 && precio <= 1000)
                        {
                            break;
                        }
                    }
                    Console.WriteLine("Ingrese un precio correcto(0 - 1000)!\n");
                }
                precioLibros[pos] = precio;

                Console.WriteLine("Libro modificado con éxito");
            }

        }

        public void eliminar()
        {
            Console.Clear();
            Console.WriteLine("--- Eliminar libro ----");
            Console.Write("Ingrese el nombre del libro a eliminar: ");
            searchlibro = Console.ReadLine();
            int pos = -1;
            for (int i = 0; i < contador; i++)
            {
                if (nomLibros[i] == searchlibro)
                {
                    pos = i;
                    break;
                }
            }
            if (pos == -1)
            {
                Console.WriteLine("Libro no encontrado.");
                return;
            }
            else
            {
                for (int i = pos; i < contador - 1; i++)
                {
                    nomLibros[i] = nomLibros[i + 1];
                    precioLibros[i] = precioLibros[i + 1];
                }
                Array.Resize(ref nomLibros, nomLibros.Length - 1);
                Array.Resize(ref precioLibros, precioLibros.Length - 1);
                contador--;
                Console.WriteLine("Libro eliminado con éxito");
            }
        }
    }
}
