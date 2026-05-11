using CITraining;

namespace TestProject1
{
    public class UnitTest1
    {
        [Fact]
        public void Test1()
        {
            var ciTest = new Class1();
            Assert.Equal(4, ciTest.Add(1, 3));
        }
    }
}
