using System;

namespace DemoInterfaceSegregationPrinciple
{
    // Robot solo implementa ITrabajable: no está forzado a tener
    // métodos Comer() o Dormir() vacíos o con "throw new NotImplementedException()".
    public class Robot : ITrabajable
    {
        public string Modelo { get; set; } = string.Empty;

        public void Trabajar() => Console.WriteLine($"El robot {Modelo} está trabajando sin parar.");
    }
}
