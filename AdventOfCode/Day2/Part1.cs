namespace AdventOfCode.Day2
{
    class Part1
    {
        private const string InputPath = "AdventOfCode/Day2/example.txt";

        private const string Program = "roggyrgyoyvyyrvyrgovrrvrgorgvrrygroyyorvgryggvrygoryoyygovrorvrvgrorgygyrvryoroorryryrgrrorvrrgrgrrvrrvgvggryoyoyvyrvrrroyrrgvorvyrrvgyggroggrrrrgyrgvgvvgvrrvrgryoogrvrrryvvgyrryorrvygrrrrrrryrorrgvoyoyyygvrrrgoyyrrrgygvoogyrvrrrygrgrooovogrryrggrvvrygygvrgrggggryrrrorygvyyrrgrrrgvyyoryvorvrgryrrrryyvrorrggryyyvrrrgovyvoogvgyorroyrvyyyvgyygorryoygrogrrrvgrvgvygovyygrvrrrrvgyyvgooryrrrryyroyorrrooogyyrrgogyvgygvoogrrvoygvvyrgvoororrvgroooovgoogrroggvvroryyyoyoyvyvvyrrvyggvoygyygoygvryyyvgyvrrgyggrryovryvyrrrrrorvrgrggvgyygogyrovrvogrvorgryrrvvgvgrvygrgyrrrvroyvovoggrgvrvrrgryrryrrggggrgvrgvyyogoygrrrygoryrvyrrryorrrrovgvrrryrorvgyygrvvggyvvygyvyyyggrvryyoorrrgvryrrvgrgvgyoryoryrogvrvyorgoggryoryrryyvrggrygvygooryggogyyggygggrrrrrvyrrgrgorgyvoryrrgrorooogrgvyrgyorvvgyoogrorrryrovogoovoogyggrgvgyygvrrvgrooygrggoovvyvrrgorrgorgryrygrrgvryrvrvrrvvrgvyrrorrorvgroorgryrrrrgvgygrrgoyggooryyrgggyoorovrygrrovgrygyoyo";

        public static void Run()
        {
            string sequence = File.ReadAllLines(InputPath)[0];

            int? finishIndex = FindFinishIndex(sequence, Program);
            if (finishIndex.HasValue)
            {
                Console.WriteLine(finishIndex.Value);
            }
        }

        // Walks through the sequence (starting at index 1) and steps through the program
        // every time the current character matches the next expected program step.
        // Returns the index where the last program step is matched, or null if it never finishes.
        private static int? FindFinishIndex(string sequence, string program)
        {
            int programStep = 0;

            for (int index = 1; index < sequence.Length; index++)
            {
                if (sequence[index] == program[programStep])
                {
                    programStep++;
                    if (programStep == program.Length)
                    {
                        return index;
                    }
                }
            }

            return null;
        }
    }
}
