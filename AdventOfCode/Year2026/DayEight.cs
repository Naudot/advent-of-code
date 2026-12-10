namespace AdventOfCode.Year2026
{
	public class DayEight : Day2026
	{
		private static readonly Dictionary<int, double> stepMemoization = new();
		private static Dictionary<double, (int, double)> stepIndexMemoization = new();

		protected override bool DeactivateJIT => true;

		protected override object ResolveFirstPart(string[] input)
		{
			string seed = input[0].Split(':')[1].Replace(" ", string.Empty);
			int passwordStart = int.Parse(input[1].Split(':')[1].Replace(" ", string.Empty));
			int passwordLength = int.Parse(input[2].Split(':')[1].Replace(" ", string.Empty));

			return GetOptimizedPassword(seed, passwordStart, passwordLength);
		}

		protected override object ResolveSecondPart(string[] input)
		{
			string seed = input[0].Split(':')[1].Replace(" ", string.Empty);
			double passwordStart = int.Parse(input[1].Split(':')[1].Replace(" ", string.Empty)) + 100000000000000;
			double passwordLength = int.Parse(input[2].Split(':')[1].Replace(" ", string.Empty));

			return GetOptimizedPassword(seed, passwordStart, passwordLength);
		}

		private static object GetOptimizedPassword(string seed, double passwordStart, double passwordLength)
		{
			string result = string.Empty;

			for (double i = passwordStart - 1; i < passwordStart + passwordLength - 1; i++)
			{
				char resultChar = GetCharAtStepAndIndex(seed, i);
				result += resultChar;

				Console.Write(resultChar);
			}

			Console.WriteLine();
			return result;
		}

		/*
		Step 1
			La lettre 5 était la lettre 0

		Step 2
			La lettre 6 était la lettre 2
			La lettre 7 était la lettre 1

		Step 3
			La lettre 8 était la lettre 4
			La lettre 9 était la lettre 3
			La lettre 10 était la lettre 2 -> d'où vient le 2 ? (3 - 1 + (3 - 3))

		Step 4
			La lettre 11 était la lettre 6 -> d'où vient le 6 ? (4 - 1 + (4 - 1))
			La lettre 12 était la lettre 5 -> d'où vient le 5 ? (4 - 1 + (4 - 2))
			La lettre 13 était la lettre 4 -> d'où vient le 4 ? (4 - 1 + (4 - 3))
			La lettre 14 était la lettre 3 -> d'où vient le 3 ? (4 - 1 + (4 - 4))

		 Step 5:
			abcdeacbedccaed
				^^^^^      vvvvv
			abcdeacbedccaedebcae

			Indexes des bounds gauche et droit

			La lettre 15 était la lettre 8 -> d'où vient le 8 ? (5 - 1 + (5 - 1))
			La lettre 16 était la lettre 7 -> d'où vient le 7 ? (5 - 1 + (5 - 2))
			La lettre 17 était la lettre 6 -> d'où vient le 6 ? (5 - 1 + (5 - 3))
			La lettre 18 était la lettre 5 -> d'où vient le 5 ? (5 - 1 + (5 - 4))
			La lettre 19 était la lettre 4 -> d'où vient le 4 ? (5 - 1 + (5 - 5))

			Donc l'index d'une lettre d'une step X est -> (X - 1) + (X - place de la lettre)
		 */
		private static char GetCharAtStepAndIndex(string seed, double charIndex)
		{
			if (charIndex < seed.Length)
				return seed[(int)charIndex];

			int step = GetStepIndex(seed, charIndex, out double left);
			int charPositionInStep = Math.Abs((int)(left - charIndex)) + 1;
			int previousCharIndex = (step - 1) + (step - charPositionInStep);

			if (previousCharIndex >= seed.Length)
				return GetCharAtStepAndIndex(seed, previousCharIndex);

			return seed[previousCharIndex];
		}

		private static int GetStepIndex(string seed, double charIndex, out double leftExtremity)
		{
			if (stepIndexMemoization.ContainsKey(charIndex))
			{
				leftExtremity = stepIndexMemoization[charIndex].Item2;
				return stepIndexMemoization[charIndex].Item1;
			}

			leftExtremity = 0;
			int seedLength = seed.Length;

			if (charIndex < seedLength)
				return 0;
			if (charIndex == seedLength)
			{
				leftExtremity = seedLength;
				return 1;
			}

			int stepIndex = 0;

			double rightExtremity;
			do
			{
				stepIndex++;

				// ExtremeLeft formula : seed.Length + (AdditionFactorial(step - 1))
				// ExtremeRight formula : seed.Length + (AdditionFactorial(step) - 1) 
				leftExtremity = seedLength + AdditionFactorial(stepIndex - 1);
				rightExtremity = seedLength + AdditionFactorial(stepIndex) - 1;

			} while (leftExtremity > charIndex || rightExtremity < charIndex);

			stepIndexMemoization.Add(charIndex, (stepIndex, leftExtremity));
			return stepIndex;
		}

		private static double AdditionFactorial(int step)
		{
			double result = step == 0 ? 0 : stepMemoization[step - 1] + step;
			stepMemoization[step] = result;
			return result;
		}
	}
}
