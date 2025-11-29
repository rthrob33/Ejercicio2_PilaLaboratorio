using System;
using System.Collections.Generic;

class Registro
{
    public int Id { get; set; }
    public string Zona { get; set; }
    public string Hora { get; set; }

    public override string ToString()
    {
        return $"({Id}, {Zona}, {Hora})";
    }
}

class Program
{
    static void Main()
    {
        Stack<Registro> pila = new Stack<Registro>();

        void MostrarPila(string operacion)
        {
            Console.WriteLine($"\nDespués de {operacion}:");
            Console.WriteLine("TOPE ↓");

            foreach (var r in pila)
                Console.WriteLine(r);

            Console.WriteLine("BASE ↑");
        }

        pila.Push(new Registro { Id = 101, Zona = "Zona Química", Hora = "08:10" });
        pila.Push(new Registro { Id = 204, Zona = "Zona Biológica", Hora = "08:15" });
        pila.Push(new Registro { Id = 101, Zona = "Zona Esterilización", Hora = "08:20" });
        pila.Push(new Registro { Id = 309, Zona = "Zona Química", Hora = "08:25" });

        MostrarPila("registros iniciales");


        pila.Pop();
        MostrarPila("salida del trabajador 309");

        pila.Push(new Registro { Id = 150, Zona = "Zona Láser", Hora = "08:30" });
        MostrarPila("entrada del 150");

        Console.WriteLine("\nElemento en el tope: " + pila.Peek());
    }
}
