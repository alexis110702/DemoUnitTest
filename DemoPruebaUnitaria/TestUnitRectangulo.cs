using DemoBiblioteca;

namespace DemoPruebaUnitaria
{
    [TestClass]
    public class TestUnitRectangulo
    {
        [TestMethod]
        public void TestAreaRectangulo()
        {
            Rectangulo r = new Rectangulo(5, 3);
            Assert.AreEqual(15, r.Area());
        }

        [TestMethod]
        public void TestPerimetroRectangulo()
        {
            Rectangulo r = new Rectangulo(5, 3);
            Assert.AreEqual(16, r.Perimetro());
        }
    }
}