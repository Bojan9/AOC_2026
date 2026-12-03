// Which day to run. Pass it as an argument (dotnet run --project AdventOfCode -- 3)
// or change the default number below.
int day = args.Length > 0 ? int.Parse(args[0]) : 1;

Console.WriteLine($"--- Day {day} ---");

switch (day)
{
    case 1:
        AdventOfCode.Day1.Part1.Run();
        AdventOfCode.Day1.Part2.Run();
        break;
    case 2:
        AdventOfCode.Day2.Part1.Run();
        AdventOfCode.Day2.Part2.Run();
        break;
    case 3:
        AdventOfCode.Day3.Part1.Run();
        AdventOfCode.Day3.Part2.Run();
        break;
    case 4:
        AdventOfCode.Day4.Part1.Run();
        AdventOfCode.Day4.Part2.Run();
        break;
    case 5:
        AdventOfCode.Day5.Part1.Run();
        AdventOfCode.Day5.Part2.Run();
        break;
    case 6:
        AdventOfCode.Day6.Part1.Run();
        AdventOfCode.Day6.Part2.Run();
        break;
    case 7:
        AdventOfCode.Day7.Part1.Run();
        AdventOfCode.Day7.Part2.Run();
        break;
    case 8:
        AdventOfCode.Day8.Part1.Run();
        AdventOfCode.Day8.Part2.Run();
        break;
    case 9:
        AdventOfCode.Day9.Part1.Run();
        AdventOfCode.Day9.Part2.Run();
        break;
    case 10:
        AdventOfCode.Day10.Part1.Run();
        AdventOfCode.Day10.Part2.Run();
        break;
    case 11:
        AdventOfCode.Day11.Part1.Run();
        AdventOfCode.Day11.Part2.Run();
        break;
    case 12:
        AdventOfCode.Day12.Part1.Run();
        AdventOfCode.Day12.Part2.Run();
        break;
    default:
        Console.WriteLine($"Day {day} does not exist");
        break;
}

// How to run:
// From the solution root (AOC_2026): dotnet run --project AdventOfCode -- <day>
