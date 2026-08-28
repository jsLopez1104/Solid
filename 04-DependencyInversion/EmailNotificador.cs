using System;

namespace DemoDependencyInversionPrinciple
{
    public class EmailNotificador : INotificador
    {
        public void Enviar(string mensaje) => Console.WriteLine($"[Email] {mensaje}");
    }
}
