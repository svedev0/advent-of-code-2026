namespace AOC2026;

internal class Day08
{
	private record Parameters(string Seed, int Start, int Len);

	public static void SolvePart1(List<string> input)
	{
		Parameters p = ParseParameters(input);
		string password = Substring(p.Seed, p.Start - 1, p.Len);
		Console.WriteLine($"[Part 1] Answer: {password}");
	}

	public static void SolvePart2(List<string> input)
	{
		Parameters p = ParseParameters(input);
		string password = Substring(p.Seed, p.Start - 1 + 100000000000000, p.Len);
		Console.WriteLine($"[Part 2] Answer: {password}");
	}

	private static Parameters ParseParameters(List<string> lines)
	{
		string seed = lines[0].Split(':')[1].Trim();
		int pStart = int.Parse(lines[1].Split(':')[1].Trim());
		int pLength = int.Parse(lines[2].Split(':')[1].Trim());
		return new Parameters(seed, pStart, pLength);
	}

	private static char CharAt(string seed, long index)
	{
		int seedLen = seed.Length;

		while (index >= seedLen)
		{
			long appendedPos = index - seedLen;
			long block = (long)((Math.Sqrt(8.0 * appendedPos + 1) - 1) / 2);
			while (block * (block + 1) / 2 > appendedPos)
			{
				block--;
			}
			while ((block + 1) * (block + 2) / 2 <= appendedPos)
			{
				block++;
			}

			long blockStart = block * (block + 1) / 2;
			long offsetInBlock = appendedPos - blockStart;
			index = 2 * block - offsetInBlock; // Reversed copy
		}

		return seed[(int)index];
	}

	private static string Substring(string seed, long start, int length)
	{
		return string.Create(length, (seed, start), static (span, s) =>
		{
			for (int i = 0; i < span.Length; i++)
			{
				span[i] = CharAt(s.seed, s.start + i);
			}
		});
	}
}
