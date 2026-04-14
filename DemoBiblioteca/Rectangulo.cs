using System;
using System.Collections.Generic;
using System.Text;

namespace DemoBiblioteca
{
    public class Rectangulo : Figura
    {
        private double baseR;
        private double altura;

        public Rectangulo(double baseR, double altura)
        {
            this.baseR = baseR;
            this.altura = altura;
        }

        public override double Area()
        {
            return baseR * altura;
        }

        public override double Perimetro()
        {
            return 2 * (baseR + altura);
        }
    }
}
