namespace Aoc26.Tests
{
    public class Day2Tests
    {
        long answerDay2 = 3415;
        long answerDay2Part2 = 5467;
        [Fact]
        public void NullCase()
        {
            Assert.Equal(0, new Day2().GetSolution(""));
        }
        [Fact]
        public void InvalidChar()
        {
            var invalid = "acdefhijklmnpqstuwxz";
            foreach(char c in invalid.ToCharArray())
            {
                Assert.Equal(-1, new Day2().GetSolution(c.ToString()));
            }
        }

        [Fact]
        public void SampleData()
        {
            Assert.Equal(11, new Day2().GetSolution("roygbv"));
            Assert.Equal(30, new Day2().GetSolution("vbgyor"));
            Assert.Equal(35, new Day2().GetSolution("vvvvvv"));
        }

        [Fact]
        public void RealData()
        {
            Assert.Equal(answerDay2, new Day2().GetSolution(File.ReadAllText("Inputs/Day2.txt")));
        }

        [Fact]
        public void SampleDataPart2()
        {
            Assert.Equal("rrbbyy", new Day2().GetSortedInput("rybryb"));
            Assert.Equal(32, new Day2().GetSolutionPart2("rybryb"));
            Assert.Equal("rvvvbg", new Day2().GetSortedInput("vrvbvg"));
            Assert.Equal(33, new Day2().GetSolutionPart2("vrvbvg"));
            Assert.Equal(55, new Day2().GetSolutionPart2("groovyyoyo"));
            Assert.Equal(103, new Day2().GetSolutionPart2("roygbvroygbvroygbv"));
        }

        [Fact]
        public void RealDataPart2()
        {
            Assert.Equal(answerDay2Part2, new Day2().GetSolutionPart2(File.ReadAllText("Inputs/Day2.txt")));
        }
    }
}
