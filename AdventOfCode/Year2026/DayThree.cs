namespace AdventOfCode.Year2026
{
	public class DayThree : Day2026
	{
		protected override object ResolveFirstPart(string[] input)
		{
			int treeCount = 0;

			for (int y = 0; y < input.Length; y++)
			{
				for (int x = 0; x < input[y].Length; x++)
				{
					char c = input[y][x];

					if (c == '#')
					{
						for (int secondX = x + 1; secondX < input[x].Length; secondX++)
						{
							char secondC = input[y][secondX];

							if (secondC == '#')
							{
								int size = secondX - x;
								if (y + size < input.Length)
								{
									if (input[y + size][x] == '#' && input[y + size][secondX] == '#')
										treeCount++;
								}
							}
						}
					}
				}
			}

			return treeCount;
		}

		protected override object ResolveSecondPart(string[] input)
		{
			int treeCount = 0;

			for (int y = 0; y < input.Length; y++)
			{
				for (int x = 0; x < input[y].Length; x++)
				{
					char c = input[y][x];

					if (c == '#')
					{
						for (int secondX = x + 1; secondX < input[x].Length; secondX++)
						{
							char secondC = input[y][secondX];

							if (secondC == '#')
							{
								int size = secondX - x;
								if (y + size < input.Length)
								{
									if (input[y + size][x] == '#' && input[y + size][secondX] == '#')
										treeCount++;
								}
							}
						}
					}
				}
			}

			return treeCount;
		}
	}
}
