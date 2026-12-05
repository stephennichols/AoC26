namespace Aoc26.Tests
{
    public class Day3Tests
    {
        long answerDay3 = 405;
        long answerDay3Part2 = 2433;

        [Fact]
        public void NullCase()
        {
            Assert.Equal(0, new Day3().GetSolution([]));
        }

        [Fact]
        public void SampleDataA()
        {
            Assert.Equal(1, new Day3().GetSolution([
                "#...#",
                ".....",
                ".....",
                ".....",
                "#...#"
            ]));
        }

        [Fact]
        public void SampleDataB()
        {
            Assert.Equal(1, new Day3().GetSolution([
                ".#..#",
                ".....",
                ".....",
                ".#..#",
                "....."
            ]));
        }

        [Fact]
        public void SampleDataC()
        {
            Assert.Equal(1, new Day3().GetSolution([
                ".....",
                ".....",
                ".##..",
                ".##..",
                ".....",
            ]));
        }

        [Fact]
        public void SampleDataD()
        {
            Assert.Equal(1, new Day3().GetSolution([
                "#.###",
                ".##.#",
                "##.##",
                ".#.#.",
                ".##.#"
            ]));
        }

        [Fact]
        public void SampleDataE()
        {
            Assert.Equal(2, new Day3().GetSolution([
                "#..#",
                ".##.",
                ".##.",
                "#..#"
            ]));
        }

        [Fact]
        public void SampleDataF()
        {
            Assert.Equal(2, new Day3().GetSolution([
                "#...#",
                ".....",
                "..#.#",
                ".....",
                "#.#.#"
            ]));
        }

        [Fact]
        public void SampleDataG()
        {
            Assert.Equal(2, new Day3().GetSolution([
                "#...#..",
                ".......",
                "..#...#",
                ".......",
                "#...#..",
                ".......",
                "..#...#"
            ]));
        }

        [Fact]
        public void SampleDataH()
        {
            Assert.Equal(2, new Day3().GetSolution([
                ".##..",
                ".##.#",
                ".....",
                "#.##.",
                "..##."
            ]));
        }

        [Fact]
        public void SampleDataI()
        {
            Assert.Equal(5, new Day3().GetSolution([
                "#.#.#",
                ".....",
                "#.#.#",
                ".....",
                "#.#.#"
            ]));
        }

        [Fact]
        public void SampleDataJ()
        {
            Assert.Equal(30, new Day3().GetSolution([
                "#####",
                "#####",
                "#####",
                "#####",
                "#####",
            ]));
        }

        [Fact]
        public void RealInput()
        {
            string[] input = File.ReadAllLines("Inputs/Day3.txt");
            Assert.Equal(answerDay3, new Day3().GetSolution(input));
        }

        [Fact]
        public void SampleData2A()
        {
            Assert.Equal(1, new Day3().GetSolutionPart2([
                "#...#",
                ".....",
                ".....",
                ".....",
                "#...#"
            ]));
        }

        [Fact]
        public void SampleData2B()
        {
            Assert.Equal(1, new Day3().GetSolutionPart2([
                ".#...",
                "....#",
                ".....",
                "#....",
                "...#."
            ]));
        }
        [Fact]
        public void SampleData2C()
        {
            Assert.Equal(1, new Day3().GetSolutionPart2([
                "..#..",
                ".....",
                "#...#",
                ".....",
                "..#.."
            ]));
        }
        [Fact]
        public void SampleData2D()
        {
            Assert.Equal(1, new Day3().GetSolutionPart2([
                "....#..",
                ".......",
                "#......",
                ".......",
                "......#",
                ".......",
                "..#...."
            ]));
        }
        [Fact]
        public void SampleData2E()
        {
            Assert.Equal(6, new Day3().GetSolutionPart2([
                "#..#..#",
                ".......",
                ".......",
                "#..#..#",
                ".......",
                ".......",
                "#..#..#"
            ]));
        }
        [Fact]
        public void SampleData2F()
        {
            Assert.Equal(6, new Day3().GetSolutionPart2([
                "..#....",
                "....#..",
                ".#....#",
                "...#...",
                "#....#.",
                "..#....",
                "....#.."
            ]));
        }
        [Fact]
        public void SampleData2G()
        {
            Assert.Equal(5, new Day3().GetSolutionPart2([
                "#.###",
                ".##.#",
                "##.##",
                ".#.#.",
                ".##.#"
            ]));
        }
        [Fact]
        public void SampleData2H()
        {
            Assert.Equal(196, new Day3().GetSolutionPart2([
                "#######",
                "#######",
                "#######",
                "#######",
                "#######",
                "#######",
                "#######"
            ]));
        }

        [Fact]
        public void RealInputPart2()
        {
            string[] input = File.ReadAllLines("Inputs/Day3.txt");
            Assert.Equal(answerDay3Part2, new Day3().GetSolutionPart2(input));
        }

    }
}