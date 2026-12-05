namespace Aoc26.Tests
{
    public class Day1Tests
    {
        long answerDay1 = 66505852;
        long answerDay1Part2 = 192262290;
        int[] sampleData = [57,
57,
55,
57,
76,
78,
57,
45,
43,
78,
43,
76,
43,
78,
57,
45,
57,
76,
43,
43,
76];

        [Fact]
        public void NullCase()
        {
            Assert.Equal(0, new Day1().GetSolution([]));
        }

        [Fact]
        public void NullCasePart2()
        {
            Assert.Equal(0, new Day1().GetSolutionPart2([]));
        }

        [Fact]
        public void SampleData()
        {
            Assert.Equal(186276, new Day1().GetSolution(sampleData));
        }

        [Fact]
        public void SampleDataPart2()
        {
            Assert.Equal(193050, new Day1().GetSolutionPart2(sampleData));
        }

        [Fact]
        public void RealInput()
        {
            string[] raw = File.ReadAllLines("Inputs/Day1.txt");
            int[] input = [.. raw.Select(int.Parse)];
            Assert.Equal(answerDay1, new Day1().GetSolution(input));
        }

        [Fact]
        public void RealInputPart2()
        {
            string[] raw = File.ReadAllLines("Inputs/Day1.txt");
            int[] input = [.. raw.Select(int.Parse)];
            Assert.Equal(answerDay1Part2, new Day1().GetSolutionPart2(input));
        }
    }
}