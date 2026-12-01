namespace AOC2026;

internal class Day01
{
	public static void SolvePart1(List<string> input)
	{
		List<(int Id, int Count)> counts = CountIds(input);
		int[] top3 = [.. counts[^3..].Select(t => t.Id)];
		int product = top3.Aggregate(1, (a, b) => a * b);

		Console.WriteLine($"[Part 1] Answer: {product}");
	}

	public static void SolvePart2(List<string> input)
	{
		List<(int Id, int Count)> counts = CountIds(input);
		int[] bottom3 = [.. counts[..3].Select(t => t.Id)];
		int product = bottom3.Aggregate(1, (a, b) => a * b);
	
		Console.WriteLine($"[Part 2] Answer: {product}");
	}

	private static List<(int Id, int Count)> CountIds(List<string> input)
	{
		return [.. input
			.Select(int.Parse)
			.GroupBy(id => id)
			.Select(g => (g.Key, g.Count()))
			.OrderBy(t => t.Item2)];
	}
}
