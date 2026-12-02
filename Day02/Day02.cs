namespace AOC2026;

internal class Day02
{
	private static readonly char[] valid = ['r', 'o', 'y', 'g', 'b', 'v'];

	public static void SolvePart1(List<string> input)
	{
		char[] program = input[0].ToCharArray();
		int steps = CountSteps(program);

		Console.WriteLine($"[Part 1] Answer: {steps}");
	}

	public static void SolvePart2(List<string> input)
	{
		char[] program = input[0].ToCharArray();
		Array.Sort(program, (a, b) => GetDistance('r', b) - GetDistance('r', a));
		int steps = CountSteps(program);

		Console.WriteLine($"[Part 2] Answer: {steps}");
	}

	private static int GetDistance(char a, char b)
	{
		int aIdx = valid.IndexOf(a);
		int bIdx = valid.IndexOf(b);
		return bIdx > aIdx ? bIdx - aIdx : bIdx - aIdx + valid.Length;
	}

	private static int CountSteps(char[] program)
	{
		int steps = 0;
		char last = 'r';
		foreach (char c in program)
		{
			steps += GetDistance(last, c);
			last = c;
		}
		return steps;
	}
}
