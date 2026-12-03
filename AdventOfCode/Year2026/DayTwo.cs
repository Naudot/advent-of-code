using System;

namespace AdventOfCode.Year2026
{
	public class DayTwo : Day2026
	{
		protected override object ResolveFirstPart(string[] input)
		{
			string program = input[0];

			int indexOnMap = 0; // Repeating pattern of r o y g b v, index of 0 means red, index of 1 means orange, etc.

			int totalTraveled = 0;

			for (int i = 0; i < program.Length; i++)
			{
				int next = CharToValue(program[i]);
				if (indexOnMap >= next)
					next += 6;
				int traveled = Math.Abs(indexOnMap - next);
				indexOnMap += traveled;
				totalTraveled += traveled;
				indexOnMap %= 6;
			}

			return totalTraveled;
		}

		protected override object ResolveSecondPart(string[] input)
		{
			string program = input[0];

			int indexOnMap = 0; // Repeating pattern of r o y g b v, index of 0 means red, index of 1 means orange, etc.

			int totalTraveled = 0;

			for (int i = 0; i < program.Length; i++)
			{
				int bestIndex = -1;
				int max = -1;

				for (int j = 0; j < program.Length; j++)
				{
					int possibleNext = CharToValue(program[j]);
					if (indexOnMap >= possibleNext)
						possibleNext += 6;
					int possibleNextTraveled = Math.Abs(indexOnMap - possibleNext);

					if (possibleNextTraveled > max)
					{
						max = possibleNextTraveled;
						bestIndex = j;
					}
				}

				int next = CharToValue(program[bestIndex]);
				if (indexOnMap >= next)
					next += 6;
				int traveled = Math.Abs(indexOnMap - next);
				indexOnMap += traveled;
				totalTraveled += traveled;
				indexOnMap %= 6;

				i--;
				program = program.Remove(bestIndex, 1);
			}

			return totalTraveled;
		}

		// red(r), orange(o), yellow(y), green(g), blue(b), and violet(v)

		private int CharToValue(char c)
		{
			if (c == 'r')
				return 0;
			if (c == 'o')
				return 1;
			if (c == 'y')
				return 2;
			if (c == 'g')
				return 3;
			if (c == 'b')
				return 4;

			return 5;
		}
	}
}
