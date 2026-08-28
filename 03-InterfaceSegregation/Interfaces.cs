using System;

namespace DemoInterfaceSegregationPrinciple
{
    // En vez de una única ITrabajador con Trabajar(), Comer() y Dormir()
    // (que obligaría a un Robot a implementar Comer/Dormir sin sentido),
    // separamos cada capacidad en su propia interfaz pequeña.
    public interface ITrabajable
    {
        void Trabajar();
    }

    public interface IComible
    {
        void Comer();
    }

    public interface IDurmiente
    {
        void Dormir();
    }
}
