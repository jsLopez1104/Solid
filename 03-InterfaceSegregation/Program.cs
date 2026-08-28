using DemoInterfaceSegregationPrinciple;

Humano humano = new Humano { Nombre = "Jachi" };
Robot robot = new Robot { Modelo = "R2-D2" };

List<ITrabajable> trabajadores = new List<ITrabajable> { humano, robot };

foreach (ITrabajable trabajador in trabajadores)
{
    trabajador.Trabajar();
}

// Solo el humano puede comer y dormir; el robot nunca se ve
// obligado a "fingir" que lo hace.
humano.Comer();
humano.Dormir();
