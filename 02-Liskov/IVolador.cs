using System;

namespace DemoLiskovPrinciple
{
    // Separamos "volar" en su propia abstracción para que solo
    // las aves que realmente vuelan la implementen.
    public interface IVolador
    {
        void Volar();
    }
}
