namespace Aoc26.Tests
{
    public class Day5Tests
    {
        [Fact]
        public void TestSingleNumber()
        {
            var d = new Day5();
            Assert.Equal(0, d.GetValue(0, "[0]"));
            Assert.Equal(1, d.GetValue(0, "[1]"));
            Assert.Equal(2, d.GetValue(0, "[2]"));
            Assert.Equal(3, d.GetValue(0, "[3]"));
            Assert.Equal(4, d.GetValue(0, "[4]"));
            Assert.Equal(5, d.GetValue(0, "[5]"));
            Assert.Equal(6, d.GetValue(0, "[6]"));
            Assert.Equal(7, d.GetValue(0, "[7]"));
            Assert.Equal(8, d.GetValue(0, "[8]"));
            Assert.Equal(9, d.GetValue(0, "[9]"));
            Assert.Equal(39, d.GetValue(3, "[9]"));
            Assert.Equal(99, d.GetValue(9, "[9]"));
        }
    }
}
