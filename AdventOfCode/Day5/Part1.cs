using System.Text.RegularExpressions;

namespace AdventOfCode.Day5
{
    class Part1
    {
        public static void Run()
        {
            string[] lines = File.ReadAllLines("AdventOfCode/Day5/input.txt");
            List<string> list = new List<string>();

            foreach (string line in lines)
            {
                list.AddRange(line.Split(' ', StringSplitOptions.RemoveEmptyEntries));
            }

            Dictionary<long, long> numbers = new Dictionary<long, long>();

            for (int first = 0; first < list.Count; first++)
            {
                long currentResult = 0;
                currentResult = GetValue(list[first], currentResult);

                numbers.TryAdd(currentResult, 1);
                for (int second = 0; second < list.Count; second++)
                {
                    long currentResult2 = GetValue(list[second], currentResult);
                    numbers.TryAdd(currentResult2, 1);
                    for (int third = 0; third < list.Count; third++)
                    {
                        long currentResult3 = GetValue(list[third], currentResult2);
                        numbers.TryAdd(currentResult3, 1);
                    }
                }
            }

            long result = 0;
            foreach (var pair in numbers)
            {
                result += pair.Key;
            }
            Console.WriteLine(result);
        }

        public static long GetValue(string button, long current)
        {
            if (Regex.IsMatch(button, @"^\[\d+\]$"))
            {
                return long.Parse(current.ToString() + button.Substring(1, button.Length - 2));
            }
            else if (Regex.IsMatch(button, @"^\[\*\d+\]$"))
            {
                return current * long.Parse(button.Substring(2, button.Length - 3));
            }
            else if (Regex.IsMatch(button, @"^\[/\d+\]$") && current != 0)
            {
                return current / long.Parse(button.Substring(2, button.Length - 3));
            }
            else if (Regex.IsMatch(button, @"^\[\d+->\d+\]$"))
            {
                string[] parts = button.Trim('[', ']').Split("->");

                string from = parts[0];
                string to = parts[1];

                return long.Parse(current.ToString().Replace(from, to));
            }
            else if (button == "[oct]")
            {
                return Convert.ToInt64(Convert.ToString(current, 8));
            }
            else if (button == "[bksp]" && current != 0)
            {
                return current / 10;
            }

            return current;
        }
    }
}
