using System.Text;

namespace Aoc26
{
    public class Day4
    {
        public long GetSolution(string[] input)
        {
            return input.ToList().Sum(GetSolutionForLine);
        }

        public int GetSolutionForLine(string input)
        {
            for (int i = 1; i < input.Length; i++)
            {
                string segment = input[..i];
                string fullPattern = GetFullPattern(segment, input);
                if (MatchesWholeString(segment, input, fullPattern))
                {
                    char[] segmentChars = segment.ToCharArray();
                    //Replace the ? with the first real match and check again
                    for (int j = 0; j < input.Length; j++)
                    {
                        if (input[j] != '?')
                        {
                            if (segmentChars[j % segment.Length] == '?')
                            {
                                segmentChars[j % segment.Length] = input[j];
                            }
                        }
                    }
                    var newSegment = new string(segmentChars);
                    //If there are no ?, then this works
                    if (newSegment == segment) return i;
                    //If this pattern matches with the ? replaced, then this works
                    if (MatchesWholeString(newSegment, input, GetFullPattern(newSegment, input))) return i;
                }
            }
            return input.Length;
        }

        public bool MatchesWholeString(string segment, string fullString)
        {
            if (segment.Length == 0) return false;
            string fullPattern = GetFullPattern(segment, fullString);
            return MatchesWholeString(segment, fullString, fullPattern);
        }

        public bool MatchesWholeString(string segment, string fullString, string fullPattern)
        {
            if (segment.Length == 0) return false;
            for (int i = 0; i < fullPattern.Length; i++)
            {
                if (fullPattern[i] != '?' && fullString[i] != '?' && fullPattern[i] != fullString[i])
                {
                    return false;
                }
            }
            return true;
        }

        private static string GetFullPattern(string segment, string fullString)
        {
            StringBuilder repeatedSegment = new();
            while (repeatedSegment.Length < fullString.Length)
            {
                repeatedSegment.Append(segment);
            }
            string fullPattern = repeatedSegment.ToString()[..fullString.Length];
            return fullPattern;
        }

        public long GetSolutionPart2(string[] input)
        {
            return 0;
        }
    }
}
