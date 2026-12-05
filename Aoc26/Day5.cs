namespace Aoc26
{
    public class Day5
    {
        public int GetSolution(string input)
        {
            if (input == string.Empty) return 0;
            string[] operations = input.Split(" ").Select(x => x.Substring(1,x.Length-2)).ToArray();

            List<int> permutations = new();

            for(int i = 0; i < operations.Length; i++)
            {
                for (int j = 0; j < operations.Length; j++)
                {
                    for (int k = 0; k < operations.Length; k++)
                    {
                        int result = GetValue(GetValue(GetValue(0, operations[i]), operations[j]), operations[k]);
                        if (!permutations.Contains(result))
                        {
                            permutations.Add(result);
                        }
                    }

                }
            }

            return permutations.Sum();
        }

        public int GetSolutionPart2(string input)
        {
            if (input == string.Empty) return 0;
            string[] operations = input.Split(" ").Select(x => x.Substring(1, x.Length - 2)).ToArray();

            List<int> permutations = new();
            FindPermutations(0, operations, permutations);

            return permutations.Sum();
        }

        private void FindPermutations(int initialValue, string[] operations, List<int> permutations)
        {
            for (int i = 0; i < operations.Length; i++)
            {
                int result = GetValue(initialValue, operations[i]);
                if (result < 10000 && !permutations.Contains(result))
                {
                    permutations.Add(result);
                    FindPermutations(result, operations, permutations);
                }
            }
        }

        public int GetValue(int currentValue, string operation)
        {
            if (operation.Substring(1).StartsWith("->")) return HandleSwap(currentValue, operation);
            return operation switch
            {
                //This should be regex pattern matching
                "0" or "1" or "2" or "3" or "4" or "5" or "6" or "7" or "8" or "9" =>
                    HandleDigit(currentValue, operation),
                "*0" or "*1" or "*2" or "*3" or "*4" or "*5" or "*6" or "*7" or "*8" or "*9" =>
                    HandleMultiply(currentValue, operation.Substring(1)),
                "/0" or "/1" or "/2" or "/3" or "/4" or "/5" or "/6" or "/7" or "/8" or "/9" =>
                    HandleDivide(currentValue, operation.Substring(1)),
                "oct" => HandleOct(currentValue),
                "bksp" => HandleDivide(currentValue, "10"),
                _ => 0,
            };
        }

        private int HandleSwap(int currentValue, string operation)
        {
            int from = int.Parse(operation.Split("->")[0]);
            int to = int.Parse(operation.Split("->")[1]);
            return int.Parse(currentValue.ToString().Replace(from.ToString(), to.ToString()));
        }

        private int HandleDigit(int currentValue, string operation)
        {
            return (10 * currentValue) + int.Parse(operation);
        }

        private int HandleMultiply(int currentValue, string operation)
        {
            return currentValue * int.Parse(operation);
        }

        private int HandleDivide(int currentValue, string operation)
        {
            return currentValue / int.Parse(operation);
        }
        private int HandleOct(int currentValue)
        {
            if (currentValue < 8) return currentValue;
            return currentValue % 8 + 10 * HandleOct(currentValue / 8);
        }
    }
}
