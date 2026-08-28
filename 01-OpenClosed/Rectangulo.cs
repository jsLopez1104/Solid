using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoOpenClosePrinciple
{
    // Nueva figura agregada: no modifica ninguna clase existente,
    // solo extiende Shape (principio Open/Closed).
    public class Rectangulo : Shape
    {
        public double Base { get; set; }
        public double Altura { get; set; }
        public override double Area() => (this.Base * this.Altura);
    }
}
