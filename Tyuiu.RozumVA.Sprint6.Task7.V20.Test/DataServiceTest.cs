namespace Tyuiu.RozumVA.Sprint6.Task7.V20.Test
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void Test1()
        {
            string path = @"C:\DataSprint6\InPutDataFileTask7V20.csv";

            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            bool wait = true;
            Assert.That(fileExists, Is.EqualTo(wait));
        }
    }
}