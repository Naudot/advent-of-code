namespace AdventOfCode.Year2026
{
	public class DayOne : Day2026
	{
		protected override object ResolveFirstPart(string[] input)
		{
			List<int> orderedValues = GetOrderedValues(input);
			return orderedValues[0] * orderedValues[1] * orderedValues[2];
		}

		protected override object ResolveSecondPart(string[] input)
		{
			List<int> orderedValues = GetOrderedValues(input);
			return orderedValues[^1] * orderedValues[^2] * orderedValues[^3];
		}

		private static List<int> GetOrderedValues(string[] input)
		{
			Dictionary<int, int> valuesCount = new();

			for (int i = 0; i < input.Length; i++)
			{
				int val = int.Parse(input[i]);
				if (valuesCount.ContainsKey(val))
					valuesCount[val]++;
				else
					valuesCount[val] = 1;
			}

			List<int> orderedValues = valuesCount
				.OrderByDescending(pair => pair.Value)
				.ToDictionary(pair => pair.Key, pair => pair.Value).Keys
				.ToList();

			return orderedValues;
		}
	}
}
