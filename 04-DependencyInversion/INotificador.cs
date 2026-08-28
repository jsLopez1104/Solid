using System;

namespace DemoDependencyInversionPrinciple
{
    // El módulo de alto nivel (ServicioNotificacion) va a depender
    // de esta abstracción, no de una clase concreta como EmailNotificador.
    public interface INotificador
    {
        void Enviar(string mensaje);
    }
}
