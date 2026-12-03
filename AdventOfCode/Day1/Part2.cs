namespace AdventOfCode.Day1
{
    class Part2
    {
        private const string InputPath = "AdventOfCode/Day1/input.txt";
        private const int BottomCount = 3;

        public static void Run()
        {
            string[] values = File.ReadAllLines(InputPath);

            Dictionary<string, int> occurrencesByValue = CountOccurrences(values);
            List<KeyValuePair<string, int>> leastFrequent = GetLeastFrequent(occurrencesByValue, BottomCount);

            int product = 1;
            foreach (KeyValuePair<string, int> entry in leastFrequent)
            {
                Console.WriteLine($"bottom 3: {entry.Key}");
                product *= int.Parse(entry.Key);
            }

            Console.WriteLine($"Product of bottom 3: {product}");
        }

        // Counts how many times each line appears in the input.
        private static Dictionary<string, int> CountOccurrences(string[] values)
        {
            Dictionary<string, int> occurrencesByValue = [];

            foreach (string value in values)
            {
                if (occurrencesByValue.ContainsKey(value))
                {
                    occurrencesByValue[value]++;
                }
                else
                {
                    occurrencesByValue.Add(value, 1);
                }
            }

            return occurrencesByValue;
        }

        // Returns the least frequent values, lowest count first.
        // Ties are broken by the value itself, in alphabetical order.
        private static List<KeyValuePair<string, int>> GetLeastFrequent(Dictionary<string, int> occurrencesByValue, int count)
        {
            return occurrencesByValue
                .OrderBy(entry => entry.Value)
                .ThenBy(entry => entry.Key)
                .Take(count)
                .ToList();
        }
    }
}
