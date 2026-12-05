namespace AOC2026;

internal class Day05
{
	public static void SolvePart1(List<string> input)
	{
		Func<long, long>[] ops = [.. input[0].Split(' ').Select(ParseButton)];

		HashSet<long> seen = [0];
		List<long> current = [0];

		for (int i = 0; i < 3; i++)
		{
			List<long> next = [];
			foreach (long state in current)
			{
				foreach (Func<long, long> op in ops)
				{
					long result = op(state);
					if (seen.Add(result))
					{
						next.Add(result);
					}
				}
			}
			current = next;
		}

		long answer = seen.Sum();
		Console.WriteLine($"[Part 1] Answer: {answer}");
	}

	public static void SolvePart2(List<string> input)
	{
		Func<long, long>[] ops = [.. input[0].Split(' ').Select(ParseButton)];

		HashSet<long> seen = [0];
		Stack<long> todo = new([0]);

		while (todo.Count > 0)
		{
			long state = todo.Pop();
			foreach (Func<long, long> op in ops)
			{
				long next = op(state);
				if (next > 9999)
				{
					continue;
				}
				if (seen.Add(next))
				{
					todo.Push(next);
				}
			}
		}

		long answer = seen.Sum();
		Console.WriteLine($"[Part 2] Answer: {answer}");
	}

	private static Func<long, long> ParseButton(string button)
	{
		string val = button[1..^1];
		if (val.All(char.IsDigit))
		{
			return state => long.Parse($"{state}{Int(val)}");
		}
		if (val[0] == '*') {
			return state => state * Int(val);
		}
		if (val[0] == '/') {
			return state => state / Int(val);
		}
		if (val.Contains("->"))
		{
			string[] parts = val.Split("->");
			return state => long.Parse($"{state}".Replace(parts[0], parts[1]));
		}
		if (val == "oct")
		{
			return state => long.Parse(Convert.ToString(state, 8));
		}
		if (val == "bksp")
		{
			return state => state < 10 ? 0 : long.Parse($"{state}"[..^1]);
		}
		throw new ArgumentException($"Unknown button: {button}");
	}

	private static int Int(string button)
	{
		if (button.StartsWith('/') || button.StartsWith('*'))
		{
			return int.Parse(button[1..]);
		}
		return int.Parse(button);
	}
}
