namespace AdventOfCode.Day1
{
    class Part1
    {
            private const string InputPath = "AdventOfCode/Day1/input.txt";
        private const int TopCount = 3;

        public static void Run()
        {
            string[] values = File.ReadAllLines(InputPath);

            Dictionary<string, int> occurrencesByValue = CountOccurrences(values);
            List<KeyValuePair<string, int>> mostFrequent = GetMostFrequent(occurrencesByValue, TopCount);

            int product = 1;
            foreach (KeyValuePair<string, int> entry in mostFrequent)
            {
                Console.WriteLine($"top 3: {entry.Key}");
                product *= int.Parse(entry.Key);
            }

            Console.WriteLine($"Product of top 3: {product}");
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

        // Returns the most frequent values, highest count first.
        // Ties are broken by the value itself, in alphabetical order.
        private static List<KeyValuePair<string, int>> GetMostFrequent(Dictionary<string, int> occurrencesByValue, int count)
        {
            return occurrencesByValue
                .OrderByDescending(entry => entry.Value)
                .ThenBy(entry => entry.Key)
                .Take(count)
                .ToList();
        }
    }
}