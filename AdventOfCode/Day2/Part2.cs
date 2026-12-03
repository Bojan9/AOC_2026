namespace AdventOfCode.Day2
{
    class Part2
    {
        private const string InputPath = "AdventOfCode/Day2/example.txt";

        private const string Program = "roggyrgyoyvyyrvyrgovrrvrgorgvrrygroyyorvgryggvrygoryoyygovrorvrvgrorgygyrvryoroorryryrgrrorvrrgrgrrvrrvgvggryoyoyvyrvrrroyrrgvorvyrrvgyggroggrrrrgyrgvgvvgvrrvrgryoogrvrrryvvgyrryorrvygrrrrrrryrorrgvoyoyyygvrrrgoyyrrrgygvoogyrvrrrygrgrooovogrryrggrvvrygygvrgrggggryrrrorygvyyrrgrrrgvyyoryvorvrgryrrrryyvrorrggryyyvrrrgovyvoogvgyorroyrvyyyvgyygorryoygrogrrrvgrvgvygovyygrvrrrrvgyyvgooryrrrryyroyorrrooogyyrrgogyvgygvoogrrvoygvvyrgvoororrvgroooovgoogrroggvvroryyyoyoyvyvvyrrvyggvoygyygoygvryyyvgyvrrgyggrryovryvyrrrrrorvrgrggvgyygogyrovrvogrvorgryrrvvgvgrvygrgyrrrvroyvovoggrgvrvrrgryrryrrggggrgvrgvyyogoygrrrygoryrvyrrryorrrrovgvrrryrorvgyygrvvggyvvygyvyyyggrvryyoorrrgvryrrvgrgvgyoryoryrogvrvyorgoggryoryrryyvrggrygvygooryggogyyggygggrrrrrvyrrgrgorgyvoryrrgrorooogrgvyrgyorvvgyoogrorrryrovogoovoogyggrgvgyygvrrvgrooygrggoovvyvrrgorrgorgryrygrrgvryrvrvrrvvrgvyrrorrorvgroorgryrrrrgvgygrrgoyggooryyrgggyoorovrygrrovgrygyoyo";

        // The order the program's colours are sorted into before it is run.
        private const string ColourOrder = "rvbgyo";

        public static void Run()
        {
            string sequence = File.ReadAllLines(InputPath)[0];

            string sortedProgram = SortByColourOrder(Program, ColourOrder);

            int? finishIndex = FindFinishIndex(sequence, sortedProgram);
            if (finishIndex.HasValue)
            {
                Console.WriteLine(finishIndex.Value);
            }
        }

        // Reorders the program's characters so they follow the given colour order.
        private static string SortByColourOrder(string program, string colourOrder)
        {
            return new string(program
                .OrderBy(colour => colourOrder.IndexOf(colour))
                .ToArray());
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
