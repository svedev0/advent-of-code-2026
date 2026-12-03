namespace AOC2026;

internal class Day03
{
	private record Grid(char[][] Cells, int Rows, int Cols);

	public static void SolvePart1(List<string> input)
	{
		Grid grid = ParseGrid(input);
		int squares = CountSquares(grid, false);

		Console.WriteLine($"[Part 1] Answer: {squares}");
	}

	public static void SolvePart2(List<string> input)
	{
		Grid grid = ParseGrid(input);
		int squares = CountSquares(grid, true);

		Console.WriteLine($"[Part 2] Answer: {squares}");
	}

	private static Grid ParseGrid(List<string> input)
	{
		char[][] cells = [.. input.Select(s => s.ToCharArray())];
		return new Grid(cells, cells.Length, cells[0].Length);
	}

	private static int CountSquares(Grid grid, bool allowRotation)
	{
		int squares = 0;

		for (int row = 0; row < grid.Rows; row++)
		{
			for (int col = 0; col < grid.Cols; col++)
			{
				if (!IsHash(row, col))
				{
					continue;
				}

				int maxDRow = allowRotation ? col : 0; // 0 delta row = no rotation
				for (int dRow = 0; dRow <= maxDRow; dRow++)
				{
					int maxDCol = Math.Min(grid.Cols - col, grid.Rows - row - dRow);
					for (int dCol = 1; dCol < maxDCol; dCol++)
					{
						if (IsHash(row + dRow, col + dCol) &&
							IsHash(row + dCol, col - dRow) &&
							IsHash(row + dRow + dCol, col + dCol - dRow))
						{
							squares++;
						}
					}
				}
			}
		}

		return squares;

		bool IsHash(int row, int col) => grid.Cells[row][col] == '#';
	}
}
