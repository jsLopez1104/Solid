using System;

namespace DemoLiskovPrinciple
{
    // Pinguino NO implementa IVolador porque no vuela.
    // Al no heredar un método Volar() que tendría que romper o vaciar,
    // Pinguino sigue siendo 100% sustituible por Ave en cualquier parte
    // del programa que espere una Ave: se respeta el LSP.
    public class Pinguino : Ave
    {
        public void Nadar()
        {
            Console.WriteLine($"{Nombre} está nadando.");
        }
    }
}
