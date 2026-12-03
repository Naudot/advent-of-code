using System;

namespace AdventOfCode.Year2026
{
	public class DayTwo : Day2026
	{
		protected override object ResolveFirstPart(string[] input)
		{
			return ComputeTraveled(input, false);
		}

		protected override object ResolveSecondPart(string[] input)
		{
			return ComputeTraveled(input, true);
		}

		private int ComputeTraveled(string[] input, bool isSecondPart)
		{
			int indexOnMap = 0;
			int totalTraveled = 0;

			string program = input[0];
			for (int i = 0; i < program.Length; i++)
			{
				int usedIndex = i;

				if (isSecondPart)
				{
					int maxPossibleTravel = -1;
					for (int j = 0; j < program.Length; j++)
					{
						int possibleNext = CharToValue(program[j]);
						if (indexOnMap >= possibleNext)
							possibleNext += 6;
						int possibleNextTraveled = Math.Abs(indexOnMap - possibleNext);
						if (possibleNextTraveled > maxPossibleTravel)
						{
							maxPossibleTravel = possibleNextTraveled;
							usedIndex = j;
						}
					}
				}

				int next = CharToValue(program[usedIndex]);
				if (indexOnMap >= next)
					next += 6;
				int traveled = Math.Abs(indexOnMap - next);

				indexOnMap += traveled;
				totalTraveled += traveled;
				indexOnMap %= 6;

				if (isSecondPart)
				{
					i--;
					program = program.Remove(usedIndex, 1);
				}
			}

			return totalTraveled;
		}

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
