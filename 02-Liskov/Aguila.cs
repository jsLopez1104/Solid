using System;

namespace DemoLiskovPrinciple
{
    public class Aguila : Ave, IVolador
    {
        public void Volar()
        {
            Console.WriteLine($"{Nombre} está volando alto.");
        }
    }
}
