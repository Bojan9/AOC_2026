namespace AdventOfCode.Day4
{
    class Part1
    {

        public static void Run()
        {
            string[] lines = File.ReadAllLines("AdventOfCode/Day4/input.txt");
            int total = 0;

            foreach (string line in lines)
            {
                for (int p = 1; p <= line.Length; p++)
                {
                    char[] memory = new char[p];
                    for (int i = 0; i < p; i++)
                        memory[i] = '?';

                    bool ok = true;

                    for (int j = 0; j < line.Length; j++)
                    {
                        char c = line[j];
                        if (c == '?')
                            continue;

                        int slot = j % p;

                        if (memory[slot] == '?')
                        {
                            memory[slot] = c;
                        }
                        else if (memory[slot] != c)
                        {
                            ok = false;
                            break;
                        }
                    }

                    if (ok)
                    {
                        total += p;
                        break;
                    }
                }
            }

            Console.WriteLine(total);
        }
    }
}
