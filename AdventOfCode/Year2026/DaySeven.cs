namespace AdventOfCode.Year2026
{
	public class DaySeven : Day2026
	{
		public enum LocationLinkType
		{
			FROM,
			BETWEEN,
			FIRST_OUTER_BETWEEN,
			SECOND_OUTER_BETWEEN,
		}

		public class LocationLink
		{
			public LocationLinkType Type;

			// From
			public string FromLocationName;
			public int FromX;
			public int FromY;

			// Between
			public string FirstBetweenLocationName;
			public string SecondBetweenLocationName;
		}

		public class Location
		{
			public string Name;
			public bool IsResolved;
			public int X;
			public int Y;

			public List<LocationLink> Links = new();
		}

		protected override object ResolveFirstPart(string[] input)
		{
			Dictionary<string, Location> locations = GetResolvedLocations(input);
			return locations["SHOVEL"].X + "," + locations["SHOVEL"].Y;
		}

		protected override object ResolveSecondPart(string[] input)
		{
			Dictionary<string, Location> locations = GetResolvedLocations(input);
			return locations["X"].X + "," + locations["X"].Y;
		}

		private Dictionary<string, Location> GetResolvedLocations(string[] input)
		{
			// Location by name
			Dictionary<string, Location> locations = new();

			for (int i = 0; i < input.Length; i++)
			{
				string line = input[i];
				string[] content = line.Split(' ');
				string name = content[0];

				Location location = GetOrAddLocation(locations, name);

				if (line.Contains("from"))
				{
					string otherName = content[4];
					int fromX = int.Parse(content[2].Split(',')[0]);
					int fromY = int.Parse(content[2].Split(',')[1]);
					Location other = GetOrAddLocation(locations, otherName);

					// Creating two ways link
					location.Links.Add(new()
					{
						Type = LocationLinkType.FROM,
						FromLocationName = otherName,
						FromX = fromX,
						FromY = fromY
					});

					other.Links.Add(new()
					{
						Type = LocationLinkType.FROM,
						FromLocationName = name,
						FromX = -fromX,
						FromY = -fromY
					});
				}
				else if (line.Contains("between"))
				{
					string firstBetweenLocationName = content[3];
					string secondBetweenLocationName = content[5];

					Location firstOther = GetOrAddLocation(locations, firstBetweenLocationName);
					Location secondOther = GetOrAddLocation(locations, secondBetweenLocationName);

					location.Links.Add(new()
					{
						Type = LocationLinkType.BETWEEN,
						FirstBetweenLocationName = firstBetweenLocationName,
						SecondBetweenLocationName = secondBetweenLocationName
					});

					firstOther.Links.Add(new()
					{
						Type = LocationLinkType.FIRST_OUTER_BETWEEN,
						FirstBetweenLocationName = name,
						SecondBetweenLocationName = secondBetweenLocationName
					});

					secondOther.Links.Add(new()
					{
						Type = LocationLinkType.SECOND_OUTER_BETWEEN,
						FirstBetweenLocationName = firstBetweenLocationName,
						SecondBetweenLocationName = name
					});
				}
				else
				{
					location.X = int.Parse(content[3].Split(',')[0]);
					location.Y = int.Parse(content[3].Split(',')[1]);
					location.IsResolved = true;
				}
			}

			List<Location> resolved = locations.Values.Where(loc => loc.IsResolved).ToList();
			while (resolved.Count != locations.Keys.Count && !locations["SHOVEL"].IsResolved)
			{
				foreach (KeyValuePair<string, Location> pair in locations)
				{
					Location location = pair.Value;

					if (location.IsResolved)
					{
						for (int i = 0; i < location.Links.Count; i++)
						{
							LocationLink link = location.Links[i];

							if (link.Type == LocationLinkType.FROM)
							{
								Location other = GetOrAddLocation(locations, link.FromLocationName);

								if (!other.IsResolved)
								{
									other.X = location.X - link.FromX;
									other.Y = location.Y - link.FromY;
									other.IsResolved = true;
								}
							}

							// Means our location is between first and second
							if (link.Type == LocationLinkType.BETWEEN)
							{
								Location leftValue = GetOrAddLocation(locations, link.FirstBetweenLocationName);
								Location rightValue = GetOrAddLocation(locations, link.SecondBetweenLocationName);

								if (leftValue.IsResolved && !rightValue.IsResolved)
								{
									rightValue.X = location.X + (location.X - leftValue.X);
									rightValue.Y = location.Y + (location.Y - leftValue.Y);
									rightValue.IsResolved = true;
								}
								if (!leftValue.IsResolved && rightValue.IsResolved)
								{
									leftValue.X = location.X + (location.X - rightValue.X);
									leftValue.Y = location.Y + (location.Y - rightValue.Y);
									leftValue.IsResolved = true;
								}
							}

							// Means our location is the first of a between relationship
							if (link.Type == LocationLinkType.FIRST_OUTER_BETWEEN)
							{
								Location middleValue = GetOrAddLocation(locations, link.FirstBetweenLocationName); // Middle value
								Location rightValue = GetOrAddLocation(locations, link.SecondBetweenLocationName); // Right value

								if (middleValue.IsResolved && !rightValue.IsResolved)
								{
									rightValue.X = middleValue.X + (middleValue.X - location.X);
									rightValue.Y = middleValue.Y + (middleValue.Y - location.Y);
									rightValue.IsResolved = true;
								}
								// When resolving middle value, we do a simple distance calculation
								if (!middleValue.IsResolved && rightValue.IsResolved)
								{
									middleValue.X = (rightValue.X + location.X) / 2;
									middleValue.Y = (rightValue.Y + location.Y) / 2;
									middleValue.IsResolved = true;
								}
							}

							// Means our location is the third of a between relationship
							if (link.Type == LocationLinkType.FIRST_OUTER_BETWEEN)
							{
								Location leftValue = GetOrAddLocation(locations, link.FirstBetweenLocationName); // Left value
								Location middleValue = GetOrAddLocation(locations, link.SecondBetweenLocationName); // Middle value

								if (leftValue.IsResolved && !middleValue.IsResolved)
								{
									middleValue.X = (leftValue.X + location.X) / 2;
									middleValue.Y = (leftValue.Y + location.Y) / 2;
									middleValue.IsResolved = true;
								}
								if (!leftValue.IsResolved && middleValue.IsResolved)
								{
									leftValue.X = middleValue.X + (middleValue.X - location.X);
									leftValue.Y = middleValue.Y + (middleValue.Y - location.Y);
									leftValue.IsResolved = true;
								}
							}
						}
					}
				}

				resolved = locations.Values.Where(loc => loc.IsResolved).ToList();
				Console.WriteLine(resolved.Count + " Resolved");
			}

			return locations;
		}

		private static Location GetOrAddLocation(Dictionary<string, Location> locations, string name)
		{
			Location location;
			if (locations.ContainsKey(name))
				location = locations[name];
			else
			{
				location = new() { Name = name };
				locations.Add(name, location);
			}

			return location;
		}
	}
}
