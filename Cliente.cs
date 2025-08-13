using System;
class Cliente
{
    public string Nombre { get; set; }
    public string Correo { get; set; }

    public Cliente(string nombre, string correo)
    {
        Nombre = nombre;
        Correo = correo;
    }
}
