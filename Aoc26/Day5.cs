namespace Aoc26
{
    public class Day5
    {
        public int GetSolution()
        {
            return 0;
        }

        public int GetValue(int currentValue, string operation)
        {
            switch (operation)
            {
                case "[0]":
                case "[1]":
                case "[2]":
                case "[3]":
                case "[4]":
                case "[5]":
                case "[6]":
                case "[7]":
                case "[8]":
                case "[9]":
                    return HandleDigit(currentValue, operation);
                default:
                    return 0;
            }
        }

        private int HandleDigit(int currentValue, string operation)
        {
            return (10 * currentValue) + int.Parse(operation.Substring(1, 1));
        }
    }
}
