namespace AdventOfCode.Year2026
{
	public class DaySix : Day2026
	{
		protected override object ResolveFirstPart(string[] input)
		{
			// Node to connected nodes
			Dictionary<int, HashSet<int>> connections = new();

			for (int i = 0; i < input.Length; i++)
			{
				string[] values = input[i].Split('-');
				int main = int.Parse(values[0]);
				int[] connected = values[1].Split(',').Select(int.Parse).ToArray();

				for (int j = 0; j < connected.Length; j++)
				{
					if (connections.ContainsKey(main))
						connections[main].Add(connected[j]);
					else
						connections[main] = new() { connected[j] };

					if (connections.ContainsKey(connected[j]))
						connections[connected[j]].Add(main);
					else
						connections[connected[j]] = new() { main };
				}
			}

			connections = connections.OrderBy(pair => pair.Value.Count).ToDictionary(pair => pair.Key, pair => pair.Value);

			// Find the node at equidistance from the corners
			Dictionary<int, int> l_distancesFirstCorner = GetDistances(connections, connections.ElementAt(0).Key);
			Dictionary<int, int> l_distancesSecondCorner = GetDistances(connections, connections.ElementAt(1).Key);
			Dictionary<int, int> l_distancesThirdCorner = GetDistances(connections, connections.ElementAt(2).Key);
			Dictionary<int, int> l_distancesFourthCorner = GetDistances(connections, connections.ElementAt(3).Key);

			Dictionary<int, HashSet<int>> distancesPerNode = new();
			foreach (KeyValuePair<int, HashSet<int>> pair in connections)
			{
				int node = pair.Key;
				distancesPerNode.Add(node, new()
				{
					l_distancesFirstCorner[node],
					l_distancesSecondCorner[node],
					l_distancesThirdCorner[node],
					l_distancesFourthCorner[node]
				});
			}

			int centerNode = distancesPerNode.FirstOrDefault(pair => pair.Value.Count == 1).Key;

			return centerNode;
		}

		protected override object ResolveSecondPart(string[] input)
		{
			return 0;
		}

		private static Dictionary<int, int> GetDistances(Dictionary<int, HashSet<int>> connections, int referenceNode)
		{
			Dictionary<int, int> distances = new() { { referenceNode, 0 } };
			HashSet<int> nodesToProcess = new(connections[referenceNode]);

			int distance = 0;
			while (nodesToProcess.Count > 0)
			{
				distance++;
				foreach(int node in nodesToProcess)
					distances.Add(node, distance);

				HashSet<int> next = new(nodesToProcess);
				nodesToProcess.Clear();

				// Keep nodesToProcess in his own loop to easily keep track of distance
				foreach (int node in next)
				{
					foreach (int connection in connections[node])
						if (!distances.ContainsKey(connection))
							nodesToProcess.Add(connection);
				}
			}

			return distances;
		}
	}
}
