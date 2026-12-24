using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.RozumVA.Sprint6.Task0.V29.Lib;

namespace Tyuiu.RozumVA.Sprint6.Task0.V29.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckedCalculate()
        {
            DataService ds = new DataService();
            double res = ds.Calculate(3);
            double wait = 0.722;

            Assert.AreEqual(wait, res);
        }
    }
}