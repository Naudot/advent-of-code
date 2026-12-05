using Newtonsoft.Json.Linq;

namespace AdventOfCode.Year2026
{
	public class DayFive : Day2026
	{
		protected override bool DeactivateJIT
		{
			get
			{
				return true;
			}
		}

		protected override object ResolveFirstPart(string[] input)
		{
			string[] instructions = input[0].Split(" ").Select(l_val => l_val.Replace("[", string.Empty).Replace("]", string.Empty)).ToArray();
			SortedDictionary<int, (int, int, int)> allPossibleValues = new();

			for (int i = 0; i < instructions.Length; i++)
				for (int j = 0; j < instructions.Length; j++)
					for (int k = 0; k < instructions.Length; k++)
					{
						int value = GetValue(instructions, i, j, k);
						if (!allPossibleValues.ContainsKey(value))
							allPossibleValues.Add(value, (i, j, k));
					}

			foreach (KeyValuePair<int, (int, int, int)> pair in allPossibleValues)
				Console.WriteLine(pair.Key + ":" + " [" + instructions[pair.Value.Item1] + "][" + instructions[pair.Value.Item2] + "][" + instructions[pair.Value.Item3] + "]");

			return allPossibleValues.Keys.Sum();
		}

		protected override object ResolveSecondPart(string[] input)
		{
			return 0;
		}

		private int GetValue(string[] instructions, params int [] instructionIndexes)
		{
			int screenValue = 0;

			for (int i = 0; i < instructionIndexes.Length; i++)
			{
				string instruction = instructions[instructionIndexes[i]];

				if (instruction.StartsWith("*"))
				{
					screenValue *= int.Parse(instruction.Substring(1));
				}
				else if (instruction.StartsWith("/"))
				{
					screenValue /= int.Parse(instruction.Substring(1));
				}
				else if (instruction.Contains("->"))
				{
					int[] values = instruction.Split("->").Select(val => int.Parse(val)).ToArray();
					string screenValString = screenValue.ToString();
					screenValString = screenValString.Replace(values[0].ToString(), values[1].ToString());
					screenValue = int.Parse(screenValString);
				}
				else if (instruction == "oct")
				{
					screenValue = int.Parse(Convert.ToString(screenValue, 8));
				}
				else if (instruction == "bksp")
				{
					screenValue /= 10;
				}
				else
				{
					if (screenValue == 0)
						screenValue = int.Parse(instruction);
					else
						screenValue = (screenValue * 10) + int.Parse(instruction);
				}
			}

			return screenValue;
		}
	}
}
