namespace AOC2026;

internal class Day04
{
	private static readonly char[] colors = ['r', 'o', 'y', 'g', 'b', 'v'];

	public static void SolvePart1(List<string> input)
	{
		int total = input.Sum(CountInstructions);
		Console.WriteLine($"[Part 1] Answer: {total}");
	}

	public static void SolvePart2(List<string> input)
	{
		string joined = string.Join("", input);
		int total = CountInstructions(joined);
		Console.WriteLine($"[Part 2] Answer: {total}");
	}

	private static int CountInstructions(string line)
	{
		// No legible colors in the line
		if (line.All(c => c == '?'))
		{
			return 1;
		}

		// Only one unique legible color in the line
		char[] uniqueLegible = [.. line.Where(c => colors.Contains(c)).Distinct()];
		if (uniqueLegible.Length == 1)
		{
			return 1;
		}

		// All are legible and unique
		if (uniqueLegible.Length == line.Length)
		{
			return line.Length;
		}

		// Check for repeating patterns
		for (int period = 1; period <= line.Length; period++)
		{
			if (IsValidGroup(line, period))
			{
				return period;
			}
		}

		throw new Exception($"Failed to count instructions for line: {line}");
	}

	private static bool IsValidGroup(string line, int period)
	{
		for (int offset = 0; offset < period; offset++)
		{
			char expectedColor = '?';
			for (int pos = offset; pos < line.Length; pos += period)
			{
				char color = line[pos];
				if (color == '?')
				{
					continue;
				}
				if (expectedColor == '?')
				{
					expectedColor = color;
				}
				else if (color != expectedColor)
				{
					return false;
				}
			}
		}
		return true;
	}
}
