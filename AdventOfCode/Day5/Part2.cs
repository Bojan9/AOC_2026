using System.Text.RegularExpressions;

namespace AdventOfCode.Day5
{
    class Part2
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
            numbers.TryAdd(0, 1);
            recursiveResults(numbers, list, 0);

            long result = 0;
            foreach (var pair in numbers)
            {
                result += pair.Key;
            }
            Console.WriteLine(result);
        }

        public static void recursiveResults(Dictionary<long, long> numbers,List<string> list, long currentResult)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (GetValue(list[i], currentResult) > 9999)
                {
                    continue;
                }
                if (numbers.ContainsKey(GetValue(list[i], currentResult)))
                {
                    continue;
                }
                numbers.TryAdd(GetValue(list[i], currentResult), 1);
                recursiveResults(numbers, list, GetValue(list[i], currentResult));
            }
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
