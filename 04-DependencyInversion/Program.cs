using DemoDependencyInversionPrinciple;

// Cambiar de canal de notificación (Email -> SMS) no requiere
// tocar ServicioNotificacion en absoluto: solo se inyecta otra
// implementación de INotificador.
ServicioNotificacion servicioEmail = new ServicioNotificacion(new EmailNotificador());
servicioEmail.NotificarUsuario("Tu pedido fue confirmado.");

ServicioNotificacion servicioSms = new ServicioNotificacion(new SmsNotificador());
servicioSms.NotificarUsuario("Tu pedido fue confirmado.");
