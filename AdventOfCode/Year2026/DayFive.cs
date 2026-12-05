namespace AdventOfCode.Year2026
{
	public class DayFive : Day2026
	{
		private static HashSet<int> allPossibleValues = new();

		protected override bool DeactivateJIT { get { return true; } }

		protected override object ResolveFirstPart(string[] input)
		{
			string[] instructions = input[0].Split(" ").Select(l_val => l_val.Replace("[", string.Empty).Replace("]", string.Empty)).ToArray();
			SortedDictionary<int, (int, int, int)> allPossibleValues = new();

			for (int i = 0; i < instructions.Length; i++)
				for (int j = 0; j < instructions.Length; j++)
					for (int k = 0; k < instructions.Length; k++)
					{
						int value = GetValue(instructions, 0, i, j, k);
						if (!allPossibleValues.ContainsKey(value))
							allPossibleValues.Add(value, (i, j, k));
					}

			foreach (KeyValuePair<int, (int, int, int)> pair in allPossibleValues)
				Console.WriteLine(pair.Key + ":" + " [" + instructions[pair.Value.Item1] + "][" + instructions[pair.Value.Item2] + "][" + instructions[pair.Value.Item3] + "]");

			return allPossibleValues.Keys.Sum();
		}

		private static int GetValue(string[] instructions, int startValue, params int[] instructionIndexes)
		{
			int screenValue = startValue;
			for (int i = 0; i < instructionIndexes.Length; i++)
				screenValue = ProcessValue(instructions, screenValue, instructionIndexes[i]);
			return screenValue;
		}

		protected override object ResolveSecondPart(string[] input)
		{
			string[] instructions = input[0].Split(" ").Select(l_val => l_val.Replace("[", string.Empty).Replace("]", string.Empty)).ToArray();

			allPossibleValues.Clear();
			for (int i = 0; i < instructions.Length; i++)
				GetAllValues(instructions, 0, i);
			return allPossibleValues.Sum();
		}

		private static void GetAllValues(string[] instructions, int startValue, int instructionIndex)
		{
			int screenValue = ProcessValue(instructions, startValue, instructionIndex);

			if (allPossibleValues.Contains(screenValue))
				return;
			allPossibleValues.Add(screenValue);

			for (int i = 0; i < instructions.Length; i++)
				GetAllValues(instructions, screenValue, i);
		}

		private static int ProcessValue(string[] instructions, int value, int instructionIndex)
		{
			int previousValue = value;
			string instruction = instructions[instructionIndex];

			if (instruction.StartsWith("*"))
			{
				value *= int.Parse(instruction.Substring(1));
			}
			else if (instruction.StartsWith("/"))
			{
				value /= int.Parse(instruction.Substring(1));
			}
			else if (instruction.Contains("->"))
			{
				int[] values = instruction.Split("->").Select(val => int.Parse(val)).ToArray();
				string screenValString = value.ToString();
				screenValString = screenValString.Replace(values[0].ToString(), values[1].ToString());
				value = int.Parse(screenValString);
			}
			else if (instruction == "oct")
			{
				value = int.Parse(Convert.ToString(value, 8));
			}
			else if (instruction == "bksp")
			{
				value /= 10;
			}
			else
			{
				if (value == 0)
					value = int.Parse(instruction);
				else
					value = (value * 10) + int.Parse(instruction);
			}

			// Cancel any button press which would rise the numbers count to more than 4
			if (value.ToString().Length > 4)
				value = previousValue;

			return value;
		}
	}
}
