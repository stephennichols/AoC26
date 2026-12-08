using System.Text;

namespace Aoc26
{
    public class Day8
    {
        public string GetSolution(string seed, int startPosition, int length, int step = 0)
        {
            if (seed == "") return "";
            string current = seed;
            if (current.Length >= startPosition + length)
            {
                return current.Substring(startPosition - 1, length);
            } else
            {
                char[] suffix = seed.Substring(step, step + 1).Reverse().ToArray();
                StringBuilder nextSeed = new StringBuilder(seed);
                nextSeed.Append(suffix);
                return GetSolution(nextSeed.ToString(), startPosition, length, step + 1);
            }
        }
    }
}
