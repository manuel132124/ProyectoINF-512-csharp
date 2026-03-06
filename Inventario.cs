using System;

public class Inventario
{
    private Producto[] productos;
    private int cantidad;

    public Inventario()
    {
        productos = new Producto[50];
    }

    public void RegistrarProducto()
    {
        if (cantidad >= productos.Length)
        {
            Console.WriteLine("No hay espacio para más productos.");
            return;
        }

        Console.Write("Ingrese el código del producto: ");
        int codigo = Convert.ToInt32(Console.ReadLine());

        if (codigo == 0)
        {
            Console.WriteLine("El código no puede estar vacío.");
            return;
        }

        for (int i = 0; i < cantidad; i++)
        {
            if (productos[i].Codigo == codigo)
            {
                Console.WriteLine("Ya existe un producto con ese código.");
                return;
            }
        }

        Console.Write("Ingrese el nombre del producto: ");
        string nombre = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(nombre))
        {
            Console.WriteLine("El nombre no puede estar vacío.");
            return;
        }

        Console.Write("Ingrese el precio: ");
        if (!double.TryParse(Console.ReadLine(), out double precio))
        {
            Console.WriteLine("El precio debe ser un número válido.");
            return;
        }

        productos[cantidad] = new Producto(codigo, nombre, precio);
        cantidad++;

        Console.WriteLine("Producto registrado correctamente.");
    }

    public Producto[] Buscarproductos(int codigo)
    {
        Producto[] encontrados = new Producto[cantidad];
        int encontradosCount = 0;

        for (int i = 0; i < cantidad; i++)
        {
            if (productos[i].Codigo == codigo)
            {
                encontrados[encontradosCount++] = productos[i];
            }
        }

        Producto[] resultado = new Producto[encontradosCount];
        Array.Copy(encontrados, resultado, encontradosCount);
        return resultado;
    }

    public void Buscarproductos()
    {
        Console.Write("Ingrese el código del producto: ");
        if (!int.TryParse(Console.ReadLine(), out int criterio))
        {
            Console.WriteLine("Código inválido.");
            return;
        }

        Producto[] encontrados = Buscarproductos(criterio);

        if (encontrados.Length == 0)
        {
            Console.WriteLine("No se encontró ningún producto con ese código.");
        }
        else
        {
            Console.WriteLine("Productos encontrados:");
            foreach (var prod in encontrados)
            {
                Console.WriteLine($"|Código: {prod.Codigo}" +
                                  $"|Nombre: {prod.Nombre}" +
                                  $"|Precio: {prod.Precio}");
            }
        }
    }

    public void eliminarproducto()
    {
        Console.WriteLine("Ingrese el codigo del producto a eliminar");
        int codigo = Convert.ToInt32(Console.ReadLine());

        int posicion = -1;

        for (int i = 0; i < cantidad; i++)
        {
            if (productos[i].Codigo == codigo)
            {
                posicion = i;
                break;
            }
        }

        if (posicion == -1)
        {
            Console.WriteLine("Producto no encontrado.");
            return;
        }

        for (int i = posicion; i < cantidad - 1; i++)
        {
            productos[i] = productos[i + 1];
        }

        cantidad--;

        Console.WriteLine("Producto eliminado correctamente.");
    }

    public void ListarProductos()
    {
        if (cantidad == 0)
        {
            Console.WriteLine("No hay productos registrados.");
            return;
        }

        Console.WriteLine("\n--- LISTADO DE PRODUCTOS ---");

        int contador = 0;

        for (int i = 0; i < cantidad; i++)
        {
            Console.WriteLine(
                " | Codigo: " + productos[i].Codigo +
                " | Nombre: " + productos[i].Nombre +
                " | Precio: " + productos[i].Precio
            );

            contador++;
        }

        Console.WriteLine("\nCantidad total de productos: " + contador);
    }
}