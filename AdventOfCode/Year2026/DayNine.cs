namespace AdventOfCode.Year2026
{
	public class DayNine : Day2026
	{
		[Flags]
		private enum Connection
		{
			TOP = 1,
			BOTTOM = 2,
			LEFT = 4,
			RIGHT = 8,
			ALL = TOP | BOTTOM | LEFT | RIGHT
		}

		protected override bool DeactivateJIT => true;

		private Dictionary<char, GridCell> cellTemplates = new()
		{
			{ '#', new() { Character = '#', PrintMicroseconds = 0 } },
			{ '.', new() { Character = '.', PrintMicroseconds = 0, Connections = Connection.ALL } },
			{ '|', new() { Character = '|', PrintMicroseconds = 2, Connections = Connection.TOP | Connection.BOTTOM } },
			{ '-', new() { Character = '-', PrintMicroseconds = 3, Connections = Connection.LEFT | Connection.RIGHT } },
			{ 'F', new() { Character = 'F', PrintMicroseconds = 5, Connections = Connection.BOTTOM | Connection.RIGHT } },
			{ '7', new() { Character = '7', PrintMicroseconds = 7, Connections = Connection.BOTTOM | Connection.LEFT } },
			{ 'L', new() { Character = 'L', PrintMicroseconds = 11, Connections = Connection.TOP | Connection.RIGHT } },
			{ 'J', new() { Character = 'J', PrintMicroseconds = 13, Connections = Connection.TOP | Connection.LEFT } }
		};

		protected override object ResolveFirstPart(string[] input)
		{
			GridCell[,] map = ResolveMap(input);
			return CalculateMap(map);
		}

		protected override object ResolveSecondPart(string[] input)
		{
			GridCell[,] map = ResolveMap(input);

			// Step 2 : for each contiguous set of . find a workable board and apply it to the map

			return CalculateMap(map);
		}

		private GridCell[,] ResolveMap(string[] input)
		{
			// Map building
			int size = input.Length;
			GridCell[,] map = new GridCell[size, size];
			GridCell cell;

			for (int y = 0; y < size; y++)
				for (int x = 0; x < size; x++)
				{
					cell = cellTemplates[input[y][x]];
					cell.X = x;
					cell.Y = y;
					map[y, x] = cell;
				}

			// Map resolve
			int cellsFound;
			do
			{
				cellsFound = 0;
				for (int y = 0; y < size; y++)
					for (int x = 0; x < size; x++)
					{
						cell = map[y, x];

						if (cell.IsResolved)
							continue;

						// J'ai ma cell, je prends les 4 autours, je décris 4 need, si seulement 2 need -> shape obligatoire

						GridCell topCell = y != 0 ? map[y - 1, x] : cellTemplates['#'];
						GridCell bottomCell = y != size - 1 ? map[y + 1, x] : cellTemplates['#'];
						GridCell leftCell = x != 0 ? map[y, x - 1] : cellTemplates['#'];
						GridCell rightCell = x != size - 1 ? map[y, x + 1] : cellTemplates['#'];

						Connection possible = 0;

						if (topCell.Connections.HasFlag(Connection.BOTTOM))
							possible |= Connection.TOP;
						if (bottomCell.Connections.HasFlag(Connection.TOP))
							possible |= Connection.BOTTOM;
						if (leftCell.Connections.HasFlag(Connection.RIGHT))
							possible |= Connection.LEFT;
						if (rightCell.Connections.HasFlag(Connection.LEFT))
							possible |= Connection.RIGHT;

						List<char> possibleShapes = new();

						foreach (KeyValuePair<char, GridCell> pair in cellTemplates)
						{
							if (pair.Value.Character == '.' || pair.Value.Character == '#')
								continue;

							if (possible.HasFlag(pair.Value.Connections))
							{
								// Check si la shape est possible ici
								GridCell templateCell = pair.Value;

								if ((templateCell.Connections.HasFlag(Connection.TOP) && !topCell.Connections.HasFlag(Connection.BOTTOM))
									|| (!templateCell.Connections.HasFlag(Connection.TOP) && topCell.Connections.HasFlag(Connection.BOTTOM)))
									if (topCell.IsResolved)
										continue;

								if ((templateCell.Connections.HasFlag(Connection.BOTTOM) && !bottomCell.Connections.HasFlag(Connection.TOP))
									|| (!templateCell.Connections.HasFlag(Connection.BOTTOM) && bottomCell.Connections.HasFlag(Connection.TOP)))
									if (bottomCell.IsResolved)
										continue;

								if ((templateCell.Connections.HasFlag(Connection.LEFT) && !leftCell.Connections.HasFlag(Connection.RIGHT))
									|| (!templateCell.Connections.HasFlag(Connection.LEFT) && leftCell.Connections.HasFlag(Connection.RIGHT)))
									if (leftCell.IsResolved)
										continue;

								if ((templateCell.Connections.HasFlag(Connection.RIGHT) && !rightCell.Connections.HasFlag(Connection.LEFT))
									|| (!templateCell.Connections.HasFlag(Connection.RIGHT) && rightCell.Connections.HasFlag(Connection.LEFT)))
									if (rightCell.IsResolved)
										continue;

								possibleShapes.Add(pair.Key);
							}
						}

						if (possibleShapes.Count == 1)
						{
							cell = cellTemplates[possibleShapes[0]];
							cell.X = x;
							cell.Y = y;
							map[y, x] = cell;
							cellsFound++;
						}
					}
			}
			while (cellsFound > 0);

			return map;
		}

		private long CalculateMap(GridCell[,] map)
		{
			long result = 0;

			for (int y = 0; y < map.Length; y++)
			{
				for (int x = 0; x < map.Length; x++)
				{
					long positionFactor = 1 + y + 1000 * x;
					result += positionFactor * cellTemplates[map[y, x].Character].PrintMicroseconds;

					Console.Write(map[y, x].Character);
				}
				Console.WriteLine();
			}

			return result;
		}

		private struct GridCell
		{
			public char Character;
			public int X;
			public int Y;
			public int PrintMicroseconds;
			public Connection Connections;

			public bool IsResolved => Character != '.';

			//public bool IsCompatible(GridCell otherCell)
			//{

			//}
		}
	}
}
