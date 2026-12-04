namespace Aoc27.Tests
{
    public class Day4Tests
    {
        long answerDay4 = 7909;
        long answerDay4Part2 = 1989;

        [Fact]
        public void NullTest()
        {
            Assert.Equal(0, new Day4().GetSolution([]));
        }

        [Fact]
        public void SampleA()
        {
            Assert.Equal(3, new Day4().GetSolutionForLine("rgbrgbrgbr"));
        }

        [Fact]
        public void SampleB()
        {
            Assert.Equal(2, new Day4().GetSolutionForLine("?rv"));
        }

        [Fact]
        public void SampleC()
        {
            Assert.Equal(5, new Day4().GetSolutionForLine("o??v???y"));
        }

        [Fact]
        public void SampleD()
        {
            Assert.Equal(4, new Day4().GetSolutionForLine("??bg?v??"));
        }

        [Fact]
        public void SampleE()
        {
            Assert.Equal(1, new Day4().GetSolutionForLine("??b?????"));
        }

        [Fact]
        public void SampleF()
        {
            Assert.Equal(1, new Day4().GetSolutionForLine("???"));
        }

        [Fact]
        public void SampleG()
        {
            Assert.Equal(7, new Day4().GetSolutionForLine("yg??gor"));
        }

        [Fact]
        public void SampleFile()
        {
            Assert.Equal(16, new Day4().GetSolution([
                "rgbrgbrgbr",
                "?rv",
                "o??v???y",
                "??bg?v??",
                "??b?????",
                "???",
                ]));
        }

        [Fact]
        public void MatchesWholeString()
        {
            var d = new Day4();
            Assert.True(d.MatchesWholeString("?", "a"));
            Assert.True(d.MatchesWholeString("a", "a"));
            Assert.False(d.MatchesWholeString("b", "a"));
            Assert.True(d.MatchesWholeString("rgb", "rgb"));
            Assert.False(d.MatchesWholeString("rg", "rgb"));
            Assert.False(d.MatchesWholeString("r", "rgb"));
            Assert.True(d.MatchesWholeString("rgb", "rgbrgbrgb"));
            Assert.True(d.MatchesWholeString("rgb", "rgbrgbrgbr"));
            Assert.True(d.MatchesWholeString("rgb", "rgbrgbrgbrg"));
            Assert.True(d.MatchesWholeString("?rv", "vrv"));
            Assert.True(d.MatchesWholeString("vrv", "?rv"));
            Assert.True(d.MatchesWholeString("?rv", "?rv"));
            Assert.False(d.MatchesWholeString("?rv", "vbv"));
            Assert.True(d.MatchesWholeString("o??v?", "o??v???y"));
            Assert.False(d.MatchesWholeString("o??v", "o??v???y"));
            Assert.False(d.MatchesWholeString("o??", "o??v???y"));
            //This case needs dealing with separately - the ? is initially wild, but the 4th char defines it as a v, and 8th as a y, which is invalid
            Assert.True(d.MatchesWholeString("o?", "o??v???y"));
            Assert.False(d.MatchesWholeString("o", "o??v???y"));
            Assert.False(d.MatchesWholeString("", "o??v???y"));
        }

        [Fact]
        public void RealInput()
        {
            string[] input = File.ReadAllLines("Inputs/Day4.txt");
            Assert.Equal(answerDay4, new Day4().GetSolution(input));
        }

        [Fact]
        public void RealInputPart2()
        {
            string[] input = File.ReadAllLines("Inputs/Day4.txt");
            Assert.Equal(answerDay4Part2, new Day4().GetSolutionForLine(string.Join("",input)));
        }
    }
}
