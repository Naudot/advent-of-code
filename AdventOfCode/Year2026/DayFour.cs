using AdventOfCode.Year2021;

namespace AdventOfCode.Year2026
{
	public class DayFour : Day2026
	{
		protected override object ResolveFirstPart(string[] input)
		{
			Dictionary<string, int> values = new();

			int total = 0;
			for (int i = 0; i < input.Length; i++)
			{
				string barcode = input[i];

				List<char> distinctChars = barcode.Distinct().ToList();
				distinctChars.Remove('?');

				if (distinctChars.Count == 0 || distinctChars.Count == 1)
				{
					total += 1;
					continue;
				}

				barcode = Sanitize(barcode, distinctChars.Count);

				for (int j = 0; j < distinctChars.Count; j++)
				{
					for (int k = j - 1; k < distinctChars.Count; k++)
					{

					}
				}
			}


			return total;
		}

		protected override object ResolveSecondPart(string[] input)
		{
			return 0;
		}

		private static bool IsRepeating(string sanitizedBarcode, int charCount)
		{
			string pattern = sanitizedBarcode.Substring(0, charCount);
			int patternCount = sanitizedBarcode.Length / charCount;

			for (int i = 1; i < patternCount; i++)
				if (sanitizedBarcode.Substring(charCount * i, charCount) != pattern)
					return false;

			return true;
		}

		private static string Sanitize(string toSanitize, int charCount)
		{
			bool isRound = (((double)toSanitize.Length / (double)charCount)) % 1 == 0;

			if (!isRound)
			{
				int wantedCharCount = (int)Math.Ceiling((double)toSanitize.Length / (double)charCount) * charCount;
				for (int i = toSanitize.Length; i < wantedCharCount; i++)
					toSanitize += "?";
			}

			return toSanitize;
		}
	}
}
