namespace Aoc26.Tests
{
    public class Day5Tests
    {
        long answerDay5 = 22118;
        long answerDay5Part2 = 43595896;

        [Fact]
        public void TestSingleNumber()
        {
            var d = new Day5();
            Assert.Equal(0, d.GetValue(0, "0"));
            Assert.Equal(1, d.GetValue(0, "1"));
            Assert.Equal(2, d.GetValue(0, "2"));
            Assert.Equal(3, d.GetValue(0, "3"));
            Assert.Equal(4, d.GetValue(0, "4"));
            Assert.Equal(5, d.GetValue(0, "5"));
            Assert.Equal(6, d.GetValue(0, "6"));
            Assert.Equal(7, d.GetValue(0, "7"));
            Assert.Equal(8, d.GetValue(0, "8"));
            Assert.Equal(9, d.GetValue(0, "9"));
            Assert.Equal(39, d.GetValue(3, "9"));
            Assert.Equal(99, d.GetValue(9, "9"));
        }

        [Fact]
        public void TestMultiply()
        {
            var d = new Day5();
            Assert.Equal(0, d.GetValue(0, "*0"));
            Assert.Equal(0, d.GetValue(1, "*0"));
            Assert.Equal(0, d.GetValue(0, "*1"));
            Assert.Equal(1, d.GetValue(1, "*1"));
            Assert.Equal(2, d.GetValue(2, "*1"));
            Assert.Equal(0, d.GetValue(0, "*2"));
            Assert.Equal(2, d.GetValue(1, "*2"));
            Assert.Equal(4, d.GetValue(2, "*2"));
            Assert.Equal(63, d.GetValue(9, "*7"));
        }

        [Fact]
        public void TestDivide()
        {
            var d = new Day5();
            Assert.Equal(0, d.GetValue(0, "/1"));
            Assert.Equal(1, d.GetValue(1, "/1"));
            Assert.Equal(2, d.GetValue(2, "/1"));
            Assert.Equal(0, d.GetValue(0, "/2"));
            Assert.Equal(0, d.GetValue(1, "/2"));
            Assert.Equal(1, d.GetValue(2, "/2"));
            Assert.Equal(4, d.GetValue(9, "/2"));
            Assert.Equal(5, d.GetValue(10, "/2"));
            Assert.Equal(1, d.GetValue(9, "/7"));
        }

        [Fact]
        public void TestSwap()
        {
            var d = new Day5();
            Assert.Equal(808, d.GetValue(101, "1->8"));
            Assert.Equal(8, d.GetValue(0, "0->8"));
        }

        [Fact]
        public void TestOct()
        {
            var d = new Day5();
            Assert.Equal(0, d.GetValue(0, "oct"));
            Assert.Equal(7, d.GetValue(7, "oct"));
            Assert.Equal(10, d.GetValue(8, "oct"));
            Assert.Equal(11, d.GetValue(9, "oct"));
            Assert.Equal(173, d.GetValue(123, "oct"));
            Assert.Equal(255, d.GetValue(173, "oct"));
        }

        [Fact]
        public void TestBackspace()
        {
            var d = new Day5();
            Assert.Equal(2, d.GetValue(26, "bksp"));
            Assert.Equal(0, d.GetValue(2, "bksp"));
            Assert.Equal(0, d.GetValue(0, "bksp"));
        }

        [Fact]
        public void NullCase()
        {
            var d = new Day5();
            Assert.Equal(0, d.GetSolution(""));
        }

        [Fact]
        public void SampleData()
        {
            var d = new Day5();
            Assert.Equal(4268, d.GetSolution("[9] [*9] [/2] [1->9] [oct] [bksp]"));
        }

        [Fact]
        public void SampleDataPart2()
        {
            var d = new Day5();
            Assert.Equal(35332647, d.GetSolutionPart2("[9] [*9] [/2] [1->9] [oct] [bksp]"));
        }

        [Fact]
        public void RealInput()
        {
            string raw = File.ReadAllText("Inputs/Day5.txt");
            var d = new Day5();
            Assert.Equal(answerDay5, d.GetSolution(raw));
        }

        [Fact]
        public void RealInputPart2()
        {
            string raw = File.ReadAllText("Inputs/Day5.txt");
            var d = new Day5();
            Assert.Equal(answerDay5Part2, d.GetSolutionPart2(raw));
        }
    }
}
