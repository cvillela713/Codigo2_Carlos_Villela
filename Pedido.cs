using System;
class Pedido
{
    public Cliente Cliente { get; set; }
    public Producto Producto { get; set; }

    public Pedido(Cliente cliente, Producto producto)
    {
        Cliente = cliente;
        Producto = producto;
    }

    public void MostrarResumen()
    {
        Console.WriteLine("===== Resumen del Pedido =====");
        Console.WriteLine($"Cliente: {Cliente.Nombre}");
        Console.WriteLine($"Correo: {Cliente.Correo}");
        Console.WriteLine($"Producto: {Producto.Nombre}");
        Console.WriteLine($"Precio: Q{Producto.Precio}");
        Console.WriteLine("==============================");
    }
}
