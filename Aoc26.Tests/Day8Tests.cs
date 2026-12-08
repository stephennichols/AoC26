namespace Aoc26.Tests
{
    public class Day8Tests
    {
        [Fact]
        public void NullCase()
        {
            var d = new Day8();
            Assert.Equal("", d.GetSolution("",0,0));
        }

        [Fact]
        public void SampleData()
        {
            var d = new Day8();
            var expected = "dceacbed";
            Assert.Equal(expected, d.GetSolution("abcde", 60, 8));
        }

        [Fact]
        public void RealDataPart1()
        {
            var d = new Day8();
            var expected = "mdjtkvmdqwdjwvmd";
            Assert.Equal(expected, d.GetSolution("tqwjdmvk", 1622, 16));
        }
    }
}
