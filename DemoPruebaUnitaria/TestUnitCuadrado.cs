using DemoBiblioteca;

namespace DemoPruebaUnitaria
{
    [TestClass]
    public class TestUnitCuadrado
    {
        [TestMethod]
        public void TestAreaCuadrado()
        {
            Cuadrado c = new Cuadrado(4);
            double resultado = c.Area();
            Assert.AreEqual(16, resultado);
        }

        [TestMethod]
        public void TestPerimetroCuadrado()
        {
            Cuadrado c = new Cuadrado(4);
            double resultado = c.Perimetro();
            Assert.AreEqual(16, resultado);
        }
    }
}
