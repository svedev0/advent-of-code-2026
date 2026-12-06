namespace AOC2026;

using AdjacentMap = Dictionary<int, HashSet<int>>;
using Point = (int X, int Y);

internal class Day06
{
	public static void SolvePart1(List<string> input)
	{
		Dictionary<int, Point> positions = Layout(Parse(input));
		Point center = (
			positions.Values.Max(p => p.X) / 2,
			positions.Values.Max(p => p.Y) / 2);
		int id = positions.Single(p => p.Value == center).Key;

		Console.WriteLine($"[Part 1] Answer: {id}");
	}

	public static void SolvePart2(List<string> input)
	{
		Dictionary<int, Point> positions = Layout(Parse(input));
		positions = Align(positions, new()
		{
			[1] = (47, 30),
			[2] = (29, 59),
			[3] = (56, 35),
		});
		(int x, int y) = positions[2026];

		Console.WriteLine($"[Part 2] Answer: {x},{y}");
	}

	private static AdjacentMap Parse(List<string> lines)
	{
		AdjacentMap map = [];
		foreach (string line in lines)
		{
			string[] parts = line.Split('-');
			int a = int.Parse(parts[0]);
			foreach (int b in parts[1].Split(',').Select(int.Parse))
			{
				Link(map, a, b);
				Link(map, b, a);
			}
		}
		return map;
	}

	private static void Link(AdjacentMap map, int from, int to)
	{
		if (!map.TryGetValue(from, out HashSet<int>? set))
		{
			map[from] = set = [];
		}
		set.Add(to);
	}

	private static Dictionary<int, Point> Layout(AdjacentMap map)
	{
		List<int> corners = [.. map.Keys.Where(id => map[id].Count == 2)];

		int a = corners[0];
		Dictionary<int, int> fromA = Distances(map, a);

		int b = corners.Skip(1).MinBy(id => fromA[id]);
		Dictionary<int, int> fromB = Distances(map, b);

		int width = fromA[b];
		return map.Keys.ToDictionary(id => id, id =>
		{
			int y = (fromA[id] + fromB[id] - width) / 2;
			return (fromA[id] - y, y);
		});
	}

	private static Dictionary<int, int> Distances(AdjacentMap map, int start)
	{
		Dictionary<int, int> distances = new()
		{
			[start] = 0
		};
		Queue<int> queue = new([start]);
		while (queue.TryDequeue(out int id))
		{
			foreach (int next in map[id])
			{
				if (distances.TryAdd(next, distances[id] + 1))
				{
					queue.Enqueue(next);
				}
			}
		}
		return distances;
	}

	private static Dictionary<int, Point> Align(
		Dictionary<int, Point> positions, Dictionary<int, Point> anchors)
	{
		(int id, Point target) = anchors.First();

		foreach (Func<Point, Point> orient in Orientations())
		{
			Dictionary<int, Point> oriented = positions
				.ToDictionary(p => p.Key, p => orient(p.Value));

			int dx = target.X - oriented[id].X;
			int dy = target.Y - oriented[id].Y;
			Dictionary<int, Point> shifted = oriented.ToDictionary(
				p => p.Key, p => (p.Value.X + dx, p.Value.Y + dy));

			if (anchors.All(anchor => shifted[anchor.Key] == anchor.Value))
			{
				return shifted;
			}
		}

		throw new InvalidOperationException("No orientation matches");
	}

	private static List<Func<Point, Point>> Orientations()
	{
		List<Func<Point, Point>> orientations = [];
		foreach (int signX in (int[])[1, -1])
		{
			foreach (int signY in (int[])[1, -1])
			{
				orientations.Add(p => (signX * p.X, signY * p.Y));
				orientations.Add(p => (signX * p.Y, signY * p.X));
			}
		}
		return orientations;
	}
}
