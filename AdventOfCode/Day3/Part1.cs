namespace AdventOfCode.Day3
{
    class Part1
    {
        public static void Run()
        {
            string[] lines = File.ReadAllLines("AdventOfCode/Day3/input.txt");
            int count = 0;

            for (int i = 0; i < lines.Length-1; i++)
            {
                for (int j = 0; j < lines[i].Length-1; j++)
                {
                    if (lines[i][j] == '#')
                    {
                        int dole = i+1;
                        for (int k = j + 1; k < lines[i].Length && dole < lines.Length; k++)
                        {
                            if (lines[i][k] == '#' && lines[dole][j] == '#' && lines[dole][k] == '#')
                            {
                                count++;
                            }
                            dole++;
                        }
                        
                    }
                }
            }

            Console.WriteLine(count);
        }
    }
}
