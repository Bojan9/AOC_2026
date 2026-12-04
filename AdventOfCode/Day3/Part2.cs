namespace AdventOfCode.Day3
{
    class Part2
    {
        public static void Run()
        {
            string[] lines = File.ReadAllLines("AdventOfCode/Day3/input.txt");
            int count = 0;

            for (int i = 0; i < lines.Length - 1; i++)
            {
                for (int j = 0; j < lines[i].Length - 1; j++)
                {
                    for (int v = i; v < lines.Length; v++)
                    {
                        for (int s = j + 1; s < lines[i].Length; s++)
                        {
                            int row3 = v + (s - j);
                            int col3 = s - (v - i);
                            int row4 = i + (s - j);
                            int col4 = j - (v - i);

                            int rows = lines.Length;
                            int cols = lines[0].Length;

                            if (row3 < 0 || row3 >= rows || col3 < 0 || col3 >= cols ||
                                row4 < 0 || row4 >= rows || col4 < 0 || col4 >= cols)
                            {
                                continue; // this square sticks out of the grid, skip it
                            }

                            if (lines[i][j] == '#' && lines[v][s] == '#' && lines[row3][col3] == '#' && lines[row4][col4] == '#')
                            {
                                count++;
                            }
                        }
                    }
                }
            }

            Console.WriteLine(count);
        }
    }
}
