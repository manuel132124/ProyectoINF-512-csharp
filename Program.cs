using System;

class Program
{
    static void Main(string[] args)
    {
        Inventario inventario = new();

        int opcion;

        do
        {
            Console.WriteLine("\n----- MENU -----");
            Console.WriteLine("|1. Registrar producto");
            Console.WriteLine("|2. Buscar producto");
            Console.WriteLine("|3. Eliminar producto");
            Console.WriteLine("|4. Listar productos");
            Console.WriteLine("|5. Salir");
            Console.Write("Seleccione una opción: ");

            int.TryParse(Console.ReadLine(), out opcion);

            switch (opcion)
            {
                case 1:
                    Console.Clear();
                    inventario.RegistrarProducto();
                    break;

                case 2:
                    Console.Clear();
                    inventario.Buscarproductos();
                    break;

                case 3:
                    Console.Clear();
                    inventario.eliminarproducto();
                    break;

                case 4:
                    Console.Clear();
                    inventario.ListarProductos();
                    break;

                case 5:
                    Console.WriteLine("Saliendo del programa");
                    break;

                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }

        } while (opcion != 5);
    }
}