namespace Aoc26
{
    public class Day2
    {
        private static readonly char[] CHARS = ['r','o','y','g','b','v'];

        public long GetSolution(string input)
        {
            int score = 0;
            int currentIndex = 0;
            int arrayLength = CHARS.Length;
            char[] inputChars = input.ToCharArray();
            foreach (char c in inputChars)
            {
                if (CHARS.Contains(c))
                {
                    int itemIndex = CHARS.IndexOf(c);
                    if (itemIndex == currentIndex)
                    {
                        score += arrayLength;
                    } else
                    {
                        int steps = itemIndex - currentIndex;
                        if (steps < 0) steps += arrayLength;
                        score += steps;
                    }
                    currentIndex = itemIndex;
                }
                else
                {
                    //An invalid char; abort
                    return -1;
                }
            }
            return score;
        }

        public long GetSolutionPart2(string input)
        {
            //The highest possible score is if we have all the r chars (first in CHARS) then all the v chars, (last item in chars), then all the second last item in chars etc
            string sortedInput = GetSortedInput(input);
            return GetSolution(sortedInput);
        }

        public string GetSortedInput(string input)
        {
            return new([.. input.ToCharArray().ToList().OrderBy(SortChars)]);
        }

        private int SortChars(char x)
        {
            //if CHARS is roygbv, we want rvbgyo (first, then the rest reversed)
            if (x == CHARS[0]) return 0;
            return CHARS.Length - CHARS.IndexOf(x);
        }
    }
}
