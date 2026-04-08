using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClaseSemana3
{
    internal class Circulo
    {
        private float p;
        private float r;

        public Circulo(float p, float r)
        {
            this.p = p;
            this.r = r;
        }

        public float CalculateArea()
        {
            return (3.14f * (r * r));
        }
    }
}
