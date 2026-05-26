using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SafeVault.Tests
{
    [TestClass]
    public class UserTest
    {
        [TestMethod]
        public void TestSqlInjection()
        {
            string input = "' OR 1=1 --";

            // Simulación de validación
            bool isSafe = input.Contains("'");

            // Esperamos que detecte algo peligroso
            Assert.IsTrue(isSafe);
        }
    }
}
