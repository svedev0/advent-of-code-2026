namespace AOC2026;

internal class Day07
{
	private record Rational
	{
		public long Numerator { get; }
		public long Denominator { get; }

		public Rational(long numerator, long denominator)
		{
			long gcd = Gcd(numerator, denominator);
			long divisor = Math.Sign(denominator) * gcd;
			Numerator = numerator / divisor;
			Denominator = denominator / divisor;
		}

		public static implicit operator Rational(int value)
		{
			return new Rational(value, 1);
		}

		public static Rational operator -(Rational a, Rational b)
		{
			return new Rational(
				a.Numerator * b.Denominator - b.Numerator * a.Denominator,
				a.Denominator * b.Denominator);
		}

		public static Rational operator *(Rational a, Rational b)
		{
			return new Rational(
				a.Numerator * b.Numerator, a.Denominator * b.Denominator);
		}

		public static Rational operator /(Rational a, Rational b)
		{
			return new Rational(
				a.Numerator * b.Denominator, a.Denominator * b.Numerator);
		}

		public override string ToString()
		{
			return Denominator == 1
				? $"{Numerator}"
				: $"{Numerator}/{Denominator}";
		}

		private static long Gcd(long a, long b)
		{
			while (b != 0)
			{
				long temp = b;
				b = a % b;
				a = temp;
			}
			return Math.Abs(a);
		}
	}

	private class Equation
	{
		public Dictionary<string, Rational> Terms { get; } = [];
		public Rational X { get; private set; }
		public Rational Y { get; private set; }

		public Equation(string point, params (string Name, int Weight)[] terms)
		{
			string[] parts = point.Split(',');
			X = int.Parse(parts[0]);
			Y = int.Parse(parts[1]);

			foreach ((string name, int weight) in terms)
			{
				Terms.Add(name, weight);
			}
		}

		public void Subtract(Equation other, Rational scale)
		{
			foreach ((string name, Rational weight) in other.Terms)
			{
				Rational current = 0;
				if (Terms.TryGetValue(name, out Rational? existing))
				{
					current = existing;
				}
				Rational updated = current - scale * weight;

				if (updated.Numerator == 0)
				{
					Terms.Remove(name);
				}
				else
				{
					Terms[name] = updated;
				}
			}

			X -= scale * other.X;
			Y -= scale * other.Y;
		}
	}

	public static void SolvePart1(List<string> input)
	{
		string answer = Locate("SHOVEL", input);
		Console.WriteLine($"[Part 1] Answer: {answer}");
	}

	public static void SolvePart2(List<string> input)
	{
		string answer = Locate("X", input);
		Console.WriteLine($"[Part 2] Answer: {answer}");
	}

	private static Equation Parse(string line)
	{
		return line.Split(' ') switch
		{
			[string a, "is", "at", string point]
				=> new(point, (a, 1)),
			[string a, "is", string delta, "from", string b]
				=> new(delta, (a, 1), (b, -1)),
			[string a, "is", "between", string b, "and", string c]
				=> new("0,0", (a, 2), (b, -1), (c, -1)),
			_ => throw new Exception($"Unrecognized instruction: {line}")
		};
	}

	private static string Locate(string target, List<string> input)
	{
		List<Equation> clues = [.. input.Select(Parse)];
		Dictionary<string, Equation> rules = [];

		foreach (Equation clue in clues)
		{
			while (clue.Terms.Keys.FirstOrDefault(rules.ContainsKey) is string name)
			{
				Equation rule = rules[name];
				clue.Subtract(rule, clue.Terms[name] / rule.Terms[name]);
			}

			if (clue.Terms.Keys.FirstOrDefault(name => name != target) is string other)
			{
				rules[other] = clue;
			}
			else if (clue.Terms.TryGetValue(target, out Rational? weight))
			{
				return $"{clue.X / weight},{clue.Y / weight}";
			}
		}

		throw new Exception($"The clues do not pin down {target}");
	}
}
