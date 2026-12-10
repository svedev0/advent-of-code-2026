namespace AOC2026;

using Maze = string[];
using Point = (int r, int c);

internal class Day10
{
	private record MazeGraph(
		int[][] Moves, int Start, int Shelter, int[] DistToShelter);

	private static readonly (int dr, int dc)[] Directions = [
		(1, 0),
		(-1, 0),
		(0, 1),
		(0, -1)
	];

	public static void SolvePart1(List<string> input)
	{
		List<List<string>> regions = SplitIntoRegions(input);

		long result = 1;
		foreach (List<string> region in regions)
		{
			List<Maze> mazes = ParseMazes(region);
			result *= mazes.Select(BuildGraph).Sum(g => g.DistToShelter[g.Start]);
		}

		Console.WriteLine($"[Part 1] Answer: {result}");
	}

	public static void SolvePart2(List<string> input)
	{
		List<List<string>> regions = SplitIntoRegions(input);

		long result = 1;
		foreach (List<string> region in regions)
		{
			List<Maze> mazes = ParseMazes(region);
			result *= MinBroadcastInstructions(mazes);
		}

		Console.WriteLine($"[Part 2] Answer: {result}");
	}

	private static List<List<string>> SplitIntoRegions(List<string> input)
	{
		List<List<string>> regions = [[]];
		foreach (string line in input)
		{
			if (string.IsNullOrWhiteSpace(line))
			{
				regions.Add([]);
				continue;
			}
			regions[^1].Add(line);
		}
		return regions;
	}

	private static List<Maze> ParseMazes(List<string> region)
	{
		int[] walls = [.. Enumerable.Range(0, region[0].Length)
			.Where(c => region.All(row => row[c] == '#'))];
		return [.. walls
			.Zip(walls.Skip(1))
			.Where(p => p.Second - p.First > 1) // Skip double walls
			.Select(p => region
				.Select(row => row[p.First..(p.Second + 1)])
				.ToArray())];
	}

	private static MazeGraph BuildGraph(Maze maze)
	{
		Dictionary<Point, int> index = [];
		for (int r = 0; r < maze.Length; r++)
		{
			for (int c = 0; c < maze[r].Length; c++)
			{
				if (maze[r][c] != '#')
				{
					index[(r, c)] = index.Count;
				}
			}
		}

		int start = -1;
		int shelter = -1;
		int[][] moves = [.. Directions.Select(_ => new int[index.Count])];
		foreach (((int r, int c), int i) in index)
		{
			if (maze[r][c] == '@')
			{
				start = i;
			}
			if (maze[r][c] == 'S')
			{
				shelter = i;
			}

			for (int d = 0; d < 4; d++)
			{
				// Ensure blocked robot does not move into a wall
				moves[d][i] = index.GetValueOrDefault(
					(r + Directions[d].dr, c + Directions[d].dc), i);
			}
		}

		int[] dist = [.. Enumerable.Repeat(-1, index.Count)];
		dist[shelter] = 0;
		Queue<int> queue = new([shelter]);
		while (queue.Count > 0)
		{
			int curr = queue.Dequeue();
			for (int d = 0; d < 4; d++)
			{
				int n = moves[d][curr];
				if (dist[n] == -1)
				{
					dist[n] = dist[curr] + 1;
					queue.Enqueue(n);
				}
			}
		}

		return new MazeGraph(moves, start, shelter, dist);
	}

	// A* search
	private static int MinBroadcastInstructions(List<Maze> mazes)
	{
		MazeGraph[] graphs = [.. mazes.Select(BuildGraph)];
		string start = new([.. graphs.Select(g => (char)g.Start)]);
		string goal = new([.. graphs.Select(g => (char)g.Shelter)]);

		Dictionary<string, int> fewestSteps = new() { [start] = 0 };
		PriorityQueue<(string state, int steps), int> open = new();
		open.Enqueue((start, 0), MinRemaining(start));
		char[] buffer = new char[graphs.Length];

		while (open.TryDequeue(out (string, int) item, out _))
		{
			(string state, int steps) = item;
			if (state == goal)
			{
				return steps;
			}
			if (fewestSteps[state] < steps)
			{
				continue;
			}

			for (int d = 0; d < 4; d++)
			{
				for (int i = 0; i < graphs.Length; i++)
				{
					buffer[i] = (char)graphs[i].Moves[d][state[i]];
				}
				string next = new(buffer);
				if (fewestSteps.TryGetValue(next, out int old) && old <= steps + 1)
				{
					continue;
				}

				fewestSteps[next] = steps + 1;
				open.Enqueue((next, steps + 1), steps + 1 + MinRemaining(next));
			}
		}

		throw new Exception("No solution found");

		// Heuristic function
		int MinRemaining(string state)
		{
			int max = 0;
			for (int i = 0; i < graphs.Length; i++)
			{
				max = Math.Max(max, graphs[i].DistToShelter[state[i]]);
			}
			return max;
		}
	}
}
