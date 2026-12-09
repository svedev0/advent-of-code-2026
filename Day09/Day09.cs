namespace AOC2026;

internal class Day09
{
	[Flags]
	private enum Side
	{
		None = 0,
		Up = 1,
		Right = 2,
		Down = 4,
		Left = 8
	}

	private record struct Point(int Row, int Col)
	{
		public static Point operator +(Point a, Point b)
		{
			return new(a.Row + b.Row, a.Col + b.Col);
		}
	}

	private record Shape(char Symbol, int PrintTime, Side Links)
	{
		public static readonly Shape[] Traces =
		[
			new('|', 2, Side.Up | Side.Down),
			new('-', 3, Side.Left | Side.Right),
			new('F', 5, Side.Down | Side.Right),
			new('7', 7, Side.Down | Side.Left),
			new('L', 11, Side.Up | Side.Right),
			new('J', 13, Side.Up | Side.Left)
		];

		public static readonly Shape[] Wall = [new('#', 0, Side.None)];

		public static Shape[] Parse(char symbol)
		{
			return symbol == '.'
				? Traces
				: [.. Traces.Where(trace => trace.Symbol == symbol)];
		}
	}

	private record Step(Side Side, Side Opposite, Point Offset)
	{
		public static readonly Step[] All =
		[
			new(Side.Up, Side.Down, new Point(-1, 0)),
			new(Side.Right, Side.Left, new Point(0, 1)),
			new(Side.Down, Side.Up, new Point(1, 0)),
			new(Side.Left, Side.Right, new Point(0, -1))
		];
	}

	private class Mainboard
	{
		public readonly Dictionary<Point, Shape[]> Tiles = [];
		private readonly Stack<(Point Point, Shape[] Options)> _history = new();

		public Mainboard(List<string> lines)
		{
			for (int row = 0; row < lines.Count; row++)
			{
				for (int col = 0; col < lines[row].Length; col++)
				{
					if (lines[row][col] != '#')
					{
						Tiles[new Point(row, col)] = Shape.Parse(lines[row][col]);
					}
				}
			}
		}

		public int Checkpoint => _history.Count;

		// Obstacles and anything off the board
		public Shape[] this[Point point] => Tiles.GetValueOrDefault(point, Shape.Wall);

		public bool IsSettled(Point point)
		{
			return this[point].Length == 1;
		}

		public IEnumerable<Point> Neighbours(Point point)
		{
			return Step.All
				.Select(step => point + step.Offset)
				.Where(Tiles.ContainsKey);
		}

		public void Set(Point point, Shape[] options)
		{
			_history.Push((point, Tiles[point]));
			Tiles[point] = options;
		}

		public IEnumerable<Point> ChangedSince(int checkpoint)
		{
			return _history
				.Take(_history.Count - checkpoint)
				.Select(change => change.Point);
		}

		public void Undo(int checkpoint)
		{
			while (_history.Count > checkpoint)
			{
				(Point point, Shape[] options) = _history.Pop();
				Tiles[point] = options;
			}
		}

		public long CalcTotalPrintTime()
		{
			return Tiles
				.Where(t => t.Value.Length == 1)
				.Sum(t => (long)t.Value[0].PrintTime * (1 + t.Key.Row + 1000 * t.Key.Col));
		}
	}

	public static void SolvePart1(List<string> input)
	{
		Mainboard board = new(input);
		if (!Deduce(board))
		{
			throw new Exception("The traces contradict each other");
		}

		long totalPrintTime = board.CalcTotalPrintTime();
		Console.WriteLine($"[Part 1] Answer: {totalPrintTime}");
	}

	public static void SolvePart2(List<string> input)
	{
		Mainboard board = new(input);
		if (!Repair(board))
		{
			throw new Exception("No single closed loop is possible");
		}

		long totalPrintTime = board.CalcTotalPrintTime();
		Console.WriteLine($"[Part 2] Answer: {totalPrintTime}");
	}

	private static bool Propagate(Mainboard board, IEnumerable<Point> points)
	{
		Queue<Point> pending = new(points);

		while (pending.TryDequeue(out Point point))
		{
			Shape[] before = board[point];
			Shape[] after = [.. before.Where(shape => Fits(board, shape, point))];
			if (after.Length == before.Length)
			{
				continue;
			}
			if (after.Length == 0)
			{
				return false;
			}

			board.Set(point, after);
			foreach (Point neighbour in board.Neighbours(point))
			{
				pending.Enqueue(neighbour);
			}
		}

		return true;
	}

	private static bool Fits(Mainboard board, Shape shape, Point point)
	{
		return Step.All.All(step => board[point + step.Offset]
			.Any(neighbour =>
				neighbour.Links.HasFlag(step.Opposite) == shape.Links.HasFlag(step.Side)));
	}

	private static bool Deduce(Mainboard board)
	{
		return Propagate(board, board.Tiles.Keys);
	}

	private static bool Repair(Mainboard board)
	{
		return Deduce(board) &&
			!board.Tiles.Keys.Any(point => IsOnPartialLoop(board, point)) &&
			Search(board);
	}

	private static bool Search(Mainboard board)
	{
		if (FirstOpenTile(board) is not Point open)
		{
			return true;
		}

		int checkpoint = board.Checkpoint;
		foreach (Shape guess in board[open])
		{
			if (Assume(board, open, guess, checkpoint) && Search(board))
			{
				return true;
			}

			board.Undo(checkpoint);
		}

		return false;
	}

	private static Point? FirstOpenTile(Mainboard board)
	{
		return board.Tiles.Keys
			.Where(point => !board.IsSettled(point))
			.Cast<Point?>()
			.FirstOrDefault();
	}

	private static bool Assume(Mainboard board, Point point, Shape shape, int checkpoint)
	{
		board.Set(point, [shape]);
		return Propagate(board, board.Neighbours(point)) &&
			!board.ChangedSince(checkpoint)
				.Any(changed => IsOnPartialLoop(board, changed));
	}

	private static bool IsOnPartialLoop(Mainboard board, Point point)
	{
		int length = ClosedLoopLength(board, point);
		return length > 0 && length < board.Tiles.Count;
	}

	private static int ClosedLoopLength(Mainboard board, Point start)
	{
		Point point = start;
		Side cameFrom = Side.None;
		int length = 0;

		while (board.IsSettled(point))
		{
			Side links = board[point][0].Links;
			Step next = Step.All.First(step =>
				links.HasFlag(step.Side) && step.Side != cameFrom);
			point += next.Offset;
			cameFrom = next.Opposite;
			length++;

			if (point == start)
			{
				return length;
			}
		}

		return 0;
	}
}
