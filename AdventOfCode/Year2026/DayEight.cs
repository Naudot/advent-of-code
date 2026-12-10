namespace AdventOfCode.Year2026
{
	public class DayEight : Day2026
	{
		protected override object ResolveFirstPart(string[] input)
		{
			return GetPassword(input, false);
		}

		protected override object ResolveSecondPart(string[] input)
		{
			return GetPassword(input, true);
		}

		private string GetPassword(string[] input, bool isSecondPart)
		{
			string seed = input[0].Split(':')[1].Replace(" ", string.Empty);
			int passwordStart = int.Parse(input[1].Split(':')[1].Replace(" ", string.Empty));
			int passwordLength = int.Parse(input[2].Split(':')[1].Replace(" ", string.Empty));

			// Letter with their indexes
			Dictionary<char, HashSet<int>> indexesByLetter = new();
			Dictionary<int, char> letterByIndex = new();

			for (int i = 0; i < seed.Length; i++)
			{
				indexesByLetter.Add(seed[i], new() { i });
				letterByIndex.Add(i, seed[i]);
			}

			int highestIndex = seed.Length - 1;
			int targetMaxIndex = passwordStart + passwordLength;

			int step = 1;
			while (highestIndex < targetMaxIndex)
			{
				for (int i = 0; i < step; i++)
				{
					highestIndex++;
					int letterIndex = (step - 1) + (step - i - 1); // step - 1 to start at N, step - i - 1 for reverse
					char movedLetter = letterByIndex[letterIndex];

					indexesByLetter[movedLetter].Add(highestIndex);
					letterByIndex.Add(highestIndex, movedLetter);
				}

				step++;
			}

			string result = string.Empty;
			for (int i = 0; i < passwordLength; i++)
				result += letterByIndex[passwordStart + i - 1]; // -1 because password start is an index
			return result;
		}
	}
}
