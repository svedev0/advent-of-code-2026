using System.Diagnostics;

namespace AOC2026;

internal class Program
{
	public static void Main(string[] args)
	{
		int day = ValidateArgs(args);

		Console.WriteLine($"===== Advent of Code 2026 =====\nDay {day:D2}:");
		long startTime = Stopwatch.GetTimestamp();
		List<string> input = [.. File.ReadAllLines($"Day{day:D2}/input.txt")];

		switch (day)
		{
			case 1:
				Day01.SolvePart1(input);
				Day01.SolvePart2(input);
				break;
			case 2:
				Day02.SolvePart1(input);
				Day02.SolvePart2(input);
				break;
			case 3:
				Day03.SolvePart1(input);
				Day03.SolvePart2(input);
				break;
			case 4:
				Day04.SolvePart1(input);
				Day04.SolvePart2(input);
				break;
			case 5:
				Day05.SolvePart1(input);
				Day05.SolvePart2(input);
				break;
			case 6:
				Day06.SolvePart1(input);
				Day06.SolvePart2(input);
				break;
			case 7:
				Day07.SolvePart1(input);
				Day07.SolvePart2(input);
				break;
			case 8:
				Day08.SolvePart1(input);
				Day08.SolvePart2(input);
				break;
			case 9:
				Day09.SolvePart1(input);
				Day09.SolvePart2(input);
				break;
			case 10:
				Day10.SolvePart1(input);
				Day10.SolvePart2(input);
				break;
			default:
				Console.WriteLine("Day not found");
				break;
		}

		TimeSpan elapsed = Stopwatch.GetElapsedTime(startTime);
		int elapsedMs = (int)Math.Floor(elapsed.TotalMilliseconds);
		Console.WriteLine($"The program finished in {elapsedMs} ms");
	}

	private static int ValidateArgs(string[] args)
	{
		if (args.Length != 1 || !args[0].StartsWith("-day="))
		{
			throw new Exception("Missing argument 'day'. Example: '-day=1'");
		}
		if (!int.TryParse(args[0][5..].Trim(), out int day) || day is < 1 or > 12)
		{
			throw new Exception("Invalid value for 'day'");
		}
		return day;
	}
}
