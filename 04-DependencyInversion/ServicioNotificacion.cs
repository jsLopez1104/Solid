using System;

namespace DemoDependencyInversionPrinciple
{
    // Sin DIP, esta clase crearía "new EmailNotificador()" internamente,
    // quedando acoplada a esa implementación concreta. Con DIP, recibe
    // la dependencia por constructor (inyección de dependencias) y solo
    // conoce la abstracción INotificador.
    public class ServicioNotificacion
    {
        private readonly INotificador _notificador;

        public ServicioNotificacion(INotificador notificador)
        {
            _notificador = notificador;
        }

        public void NotificarUsuario(string mensaje)
        {
            _notificador.Enviar(mensaje);
        }
    }
}
