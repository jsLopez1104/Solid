using System;

namespace DemoDependencyInversionPrinciple
{
    public class SmsNotificador : INotificador
    {
        public void Enviar(string mensaje) => Console.WriteLine($"[SMS] {mensaje}");
    }
}
