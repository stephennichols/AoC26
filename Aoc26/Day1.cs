namespace Aoc26
{
    public class Day1
    {
        public long GetSolution(IEnumerable<int> input)
        {
            //The products of the three most common IDs in the list
            Dictionary<int, int> counts = new Dictionary<int, int>();
            foreach (int i in input)
            {
                if (counts.ContainsKey(i))
                {
                    counts[i] = counts[i] + 1;
                } else
                {
                    counts.Add(i, 1);
                }
            }
            var ordered = counts.OrderByDescending(x => x.Value).Select(x => x.Key).ToList();
            if (ordered.Count > 3)
            {
                return ordered[0] * ordered[1] * ordered[2];
            }
            return 0;
        }

        public long GetSolutionPart2(IEnumerable<int> input)
        {
            //The products of the three least common IDs in the list
            Dictionary<int, int> counts = new Dictionary<int, int>();
            foreach (int i in input)
            {
                if (counts.ContainsKey(i))
                {
                    counts[i] = counts[i] + 1;
                }
                else
                {
                    counts.Add(i, 1);
                }
            }
            var ordered = counts.OrderBy(x => x.Value).Select(x => x.Key).ToList();
            if (ordered.Count > 3)
            {
                return ordered[0] * ordered[1] * ordered[2];
            }
            return 0;
        }
    }
}
