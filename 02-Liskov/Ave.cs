using System;

namespace DemoLiskovPrinciple
{
    // Clase base con solo lo que TODA ave puede hacer.
    // Si aquí hubiera un método Volar(), cualquier subclase (ej. Pinguino)
    // que no vuele estaría obligada a implementarlo mal (lanzando una
    // excepción o dejándolo vacío), rompiendo así el LSP: no podría
    // sustituir a Ave sin cambiar el comportamiento esperado del programa.
    public abstract class Ave
    {
        public string Nombre { get; set; } = string.Empty;

        public virtual void Comer()
        {
            Console.WriteLine($"{Nombre} está comiendo.");
        }
    }
}
