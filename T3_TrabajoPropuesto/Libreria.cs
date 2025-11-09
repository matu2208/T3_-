using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T3_TrabajoPropuesto
{
    internal class Libreria
    {
        private string[] nombres;
        private decimal[] precios;
        private int cantidad;

        public Libreria()
        {
            nombres = new string[100];
            precios = new decimal[100];
            cantidad = 0;
        }

        public void Registrar()
        {
            Console.Clear();
            Console.WriteLine("=== REGISTRAR LIBRO ===\n");

            if (cantidad >= 100)
            {
                Console.WriteLine("Error: No hay espacio para más libros.");
                Console.ReadKey();
                return;
            }

            Console.Write("Ingrese el nombre del libro: ");
            string nombre = Console.ReadLine();

            if (string.IsNullOrEmpty(nombre))
            {
                Console.WriteLine("Error: El nombre no puede estar vacío.");
                Console.ReadKey();
                return;
            }

            for (int i = 0; i < cantidad; i++)
            {
                if (nombres[i].ToLower() == nombre.ToLower())
                {
                    Console.WriteLine("Error: El libro ya existe.");
                    Console.ReadKey();
                    return;
                }
            }

            Console.Write("Ingrese el precio: ");
            decimal precio;

            if (!decimal.TryParse(Console.ReadLine(), out precio))
            {
                Console.WriteLine("Error: El precio debe ser numérico.");
                Console.ReadKey();
                return;
            }

            if (precio <= 0)
            {
                Console.WriteLine("Error: El precio debe ser mayor a 0.");
                Console.ReadKey();
                return;
            }

            if (precio > 1000)
            {
                Console.WriteLine("Error: El precio no puede ser mayor a 1000.");
                Console.ReadKey();
                return;
            }

            nombres[cantidad] = nombre;
            precios[cantidad] = precio;
            cantidad++;

            Console.WriteLine("\nLibro registrado correctamente.");
            Console.ReadKey();
        }

        public void Mostrar()
        {
            Console.Clear();
            Console.WriteLine("=== LISTA DE LIBROS ===\n");

            if (cantidad == 0)
            {
                Console.WriteLine("No hay libros registrados.");
                Console.ReadKey();
                return;
            }

            for (int i = 0; i < cantidad; i++)
            {
                Console.WriteLine("Libro " + (i + 1));
                Console.WriteLine("Nombre: " + nombres[i]);
                Console.WriteLine("Precio: " + precios[i]);
                Console.WriteLine("-------------------");
            }

            Console.ReadKey();
        }

        // Método para modificar libros
        public void Modificar()
        {
            Console.Clear();
            Console.WriteLine("=== MODIFICAR LIBRO ===\n");

            if (cantidad == 0)
            {
                Console.WriteLine("No hay libros para modificar.");
                Console.ReadKey();
                return;
            }

            // Buscar libro
            Console.Write("Ingrese el nombre del libro a modificar: ");
            string buscar = Console.ReadLine();

            int posicion = -1;
            for (int i = 0; i < cantidad; i++)
            {
                if (nombres[i].ToLower() == buscar.ToLower())
                {
                    posicion = i;
                    break;
                }
            }

            if (posicion == -1)
            {
                Console.WriteLine("Error: El libro no existe.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("\nDatos actuales:");
            Console.WriteLine("Nombre: " + nombres[posicion]);
            Console.WriteLine("Precio: " + precios[posicion]);

            Console.Write("\nIngrese el nuevo nombre: ");
            string nuevoNombre = Console.ReadLine();

            if (!string.IsNullOrEmpty(nuevoNombre))
            {
                for (int i = 0; i < cantidad; i++)
                {
                    if (i != posicion && nombres[i].ToLower() == nuevoNombre.ToLower())
                    {
                        Console.WriteLine("Error: Ya existe un libro con ese nombre.");
                        Console.ReadKey();
                        return;
                    }
                }
                nombres[posicion] = nuevoNombre;
            }

            // Modificar precio
            Console.Write("Ingrese el nuevo precio: ");
            string precioTexto = Console.ReadLine();

            if (!string.IsNullOrEmpty(precioTexto))
            {
                decimal nuevoPrecio;
                if (decimal.TryParse(precioTexto, out nuevoPrecio))
                {
                    if (nuevoPrecio <= 0)
                    {
                        Console.WriteLine("Error: El precio debe ser mayor a 0.");
                        Console.ReadKey();
                        return;
                    }
                    if (nuevoPrecio > 1000)
                    {
                        Console.WriteLine("Error: El precio no puede ser mayor a 1000.");
                        Console.ReadKey();
                        return;
                    }
                    precios[posicion] = nuevoPrecio;
                }
            }

            Console.WriteLine("\nLibro modificado correctamente.");
            Console.ReadKey();
        }

        public void Eliminar()
        {
            Console.Clear();
            Console.WriteLine("=== ELIMINAR LIBRO ===\n");

            if (cantidad == 0)
            {
                Console.WriteLine("No hay libros para eliminar.");
                Console.ReadKey();
                return;
            }

            Console.Write("Ingrese el nombre del libro a eliminar: ");
            string buscar = Console.ReadLine();

            int posicion = -1;
            for (int i = 0; i < cantidad; i++)
            {
                if (nombres[i].ToLower() == buscar.ToLower())
                {
                    posicion = i;
                    break;
                }
            }

            if (posicion == -1)
            {
                Console.WriteLine("Error: El libro no existe.");
                Console.ReadKey();
                return;
            }

            for (int i = posicion; i < cantidad - 1; i++)
            {
                nombres[i] = nombres[i + 1];
                precios[i] = precios[i + 1];
            }

            cantidad--;

            Console.WriteLine("\nLibro eliminado correctamente.");
            Console.ReadKey();
        }
    }
}

