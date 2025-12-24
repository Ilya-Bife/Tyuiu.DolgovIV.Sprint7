using Tyuiu.DolgovIV.Sprint7.Project.V15.Lib;

namespace Tyuiu.DolgovIV.Sprint7.Project.V15.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void FileExist()
        {
            string path = @"C:\Lessons\source\repos\Tyuiu.DolgovIV.Sprint7\Tyuiu.DolgovIV.Srint7.Project.V15\bin\Debug\net8.0-windows\Staff.csv";
            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            bool wait = true;
            Assert.AreEqual(wait, fileExists);
        }

        [TestMethod]
        public void ValidLoadFromFileData()
        {
            DataService ds = new DataService();

            string testData = "АБВ-001;Тестовая фирма;01.01.2007";
            string tempFile = "testfile.csv";
            File.WriteAllText(tempFile, testData);

            string[,] resstart = ds.LoadFromFileData(tempFile);
            string[] resend = { "АБВ-001", "Тестовая фирма", "01.01.2007" };

            CollectionAssert.AreEqual(resstart, resend);

            File.Delete(tempFile);
        }
    }

}
