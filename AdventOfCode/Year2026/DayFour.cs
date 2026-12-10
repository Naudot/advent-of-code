using System.Text;

namespace AdventOfCode.Year2026
{
	public class DayFour : Day2026
	{
		protected override bool DeactivateJIT => true;

		protected override object ResolveFirstPart(string[] input)
		{
			StringBuilder builder = new();

			int total = 0;
			for (int i = 0; i < input.Length; i++)
			{
				string barcode = input[i];

				List<char> charactersList = barcode.Distinct().Where(c => c != '?').ToList();
				int charCount = charactersList.Count;

				if (charCount == 0 || charCount == 1)
				{
					total += 1;
					continue;
				}

				List<int> unknownIndexes = GetUnknownIndexes(barcode);
				double numberOfPossibilities = Math.Pow(charCount, unknownIndexes.Count);

				int fewest = barcode.Length;
				for (int j = 0; j < numberOfPossibilities; j++)
				{
					builder.Clear();
					builder.Append(barcode);

					for (int k = 0; k < unknownIndexes.Count; k++)
					{
						int charIndex = (j / (int)Math.Pow(charCount, k)) % charCount;
						int unknownIndex = unknownIndexes[unknownIndexes.Count - 1 - k];
						builder[unknownIndex] = charactersList[charIndex];
					}

					for (int k = 1; k < barcode.Length; k++)
					{
						if (IsRepeating(builder.ToString(), k))
						{
							if (k < fewest)
								fewest = k;
							break;
						}
					}
				}

				if (fewest != int.MaxValue)
					total += fewest;
			}

			return total;
		}

		protected override object ResolveSecondPart(string[] input)
		{
			string fullLine = input.Aggregate((str, next) => str + next).Replace("\n", string.Empty);

			for (int i = 2; i < fullLine.Length; i++)
				if (IsRepeatingWhileIgnoringUnknowns(fullLine, i))
					return i;

			return -1;
		}

		private static List<int> GetUnknownIndexes(string bardcode)
		{
			List<int> foundIndexes = new();

			for (int i = 0; i < bardcode.Length; i++)
				if (bardcode[i] == '?')
					foundIndexes.Add(i);

			return foundIndexes;
		}

		private static bool IsRepeating(string barcode, int repeatLength)
		{
			string pattern = barcode[..repeatLength];
			int patternCount = barcode.Length / repeatLength;

			for (int i = 1; i < patternCount; i++)
				if (barcode.Substring(repeatLength * i, repeatLength) != pattern)
					return false;

			int leftToCheck = barcode.Length % repeatLength;
			if (leftToCheck != 0)
				for (int i = 0; i < leftToCheck; i++)
					if (barcode[repeatLength * patternCount + i] != pattern[i])
						return false;

			return true;
		}

		private static bool IsRepeatingWhileIgnoringUnknowns(string barcode, int repeatLength)
		{
			string pattern = barcode[..repeatLength];

			for (int i = repeatLength; i < barcode.Length; i++)
			{
				char barcodeChar = barcode[i];
				char patternChar = pattern[i % repeatLength];

				if (barcodeChar != '?' && patternChar != '?' && barcodeChar != patternChar)
					return false;
			}

			return true;
		}
	}
}
