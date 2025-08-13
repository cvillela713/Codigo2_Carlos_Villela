class Program
{
    static void Main(string[] args)
    {
        Cliente cliente1 = new Cliente("Carlos Villela", "CarlosVil@upana.edu.gt");

        Producto producto1 = new Producto("Comida para perros", 540.50);

        Pedido pedido1 = new Pedido(cliente1, producto1);

        pedido1.MostrarResumen();

        Console.ReadLine();
    }
}
