using System;

namespace DemoInterfaceSegregationPrinciple
{
    public class Humano : ITrabajable, IComible, IDurmiente
    {
        public string Nombre { get; set; } = string.Empty;

        public void Trabajar() => Console.WriteLine($"{Nombre} está trabajando.");
        public void Comer() => Console.WriteLine($"{Nombre} está comiendo.");
        public void Dormir() => Console.WriteLine($"{Nombre} está durmiendo.");
    }
}
