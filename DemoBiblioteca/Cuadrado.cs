using System;
using System.Collections.Generic;
using System.Text;

namespace DemoBiblioteca
{
    public class Cuadrado : Figura
    {
        private double lado;

        public Cuadrado(double lado)
        {
            this.lado = lado;
        }

        public override double Area()
        {
            return lado * lado;
        }

        public override double Perimetro()
        {
            return 4 * lado;
        }
    }
}
