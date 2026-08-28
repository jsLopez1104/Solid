using DemoLiskovPrinciple;

List<Ave> aves = new List<Ave>
{
    new Aguila { Nombre = "Águila real" },
    new Pinguino { Nombre = "Pingüino emperador" }
};

// Cualquier Ave, sin importar la subclase concreta, se comporta
// correctamente aquí: ese es justamente el LSP en acción.
foreach (Ave ave in aves)
{
    ave.Comer();

    // Solo los que implementan IVolador vuelan; no hay excepciones
    // lanzadas por métodos "Volar()" vacíos o inválidos.
    if (ave is IVolador volador)
    {
        volador.Volar();
    }

    if (ave is Pinguino pinguino)
    {
        pinguino.Nadar();
    }

    Console.WriteLine("---");
}
