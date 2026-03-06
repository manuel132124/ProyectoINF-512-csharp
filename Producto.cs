using System;

public class Producto
{
    public int Codigo { get; set; }
    public string Nombre { get; set; }
    public double Precio { get; set; }

    public Producto(int codigo, string nombre, double precio)
    {
        Codigo = codigo;
        Nombre = nombre;
        Precio = precio;
    }
}