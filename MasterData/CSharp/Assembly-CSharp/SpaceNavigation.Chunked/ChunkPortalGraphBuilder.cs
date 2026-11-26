using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Unity.Mathematics;

namespace SpaceNavigation.Chunked;

public static class ChunkPortalGraphBuilder
{
	private sealed class BoundaryInfo
	{
		public int2 Coord;

		public int[][] Components;

		public uint[][] Gateways;

		public byte[][] Clearances;
	}

	private struct HeapItem
	{
		public uint Cell;

		public int Dense;

		public byte Clearance;

		public float Cost;
	}

	private struct RouteLabel
	{
		public byte Clearance;

		public float Cost;
	}

	private struct IntraChunkStats
	{
		public int2 Coord;

		public int EdgeCount;

		public int Nodes;

		public int Sources;

		public long Expanded;

		public long Generated;

		public double Ms;
	}

	private sealed class ChunkSearchContext
	{
		public ChunkNavConfig Config;

		public uint[] Cells;

		public float3[] Centers;

		public byte[] Clearances;

		public int[][] Neighbors;

		public Dictionary<uint, int> DenseOf;

		public int Count => Cells.Length;

		public static ChunkSearchContext Create(ChunkNavData chunk)
		{
			Dictionary<uint, int> dictionary = new Dictionary<uint, int>();
			List<uint> list = new List<uint>();
			for (int i = 0; i < chunk.Config.CoarseCount; i++)
			{
				if (IsMaskSet(chunk.FreeMasks, i))
				{
					dictionary.Add(ChunkNavGrid.EncodeCoarseId(i), list.Count);
					list.Add(ChunkNavGrid.EncodeCoarseId(i));
				}
				else
				{
					if (!IsMaskSet(chunk.RefinedMasks, i))
					{
						continue;
					}
					ulong occupancy = GetOccupancy(chunk, i);
					if (occupancy == ulong.MaxValue)
					{
						continue;
					}
					for (int j = 0; j < 64; j++)
					{
						if ((occupancy & (ulong)(1L << j)) == 0L)
						{
							dictionary.Add(ChunkNavGrid.EncodeFineId(i, j), list.Count);
							list.Add(ChunkNavGrid.EncodeFineId(i, j));
						}
					}
				}
			}
			int count = list.Count;
			ChunkSearchContext chunkSearchContext = new ChunkSearchContext
			{
				Config = chunk.Config,
				Cells = list.ToArray(),
				Centers = new float3[count],
				Clearances = new byte[count],
				Neighbors = new int[count][],
				DenseOf = dictionary
			};
			List<uint> list2 = new List<uint>(96);
			HashSet<uint> neighborSet = new HashSet<uint>();
			for (int k = 0; k < count; k++)
			{
				uint num = list.get_Item(k);
				chunkSearchContext.Centers[k] = GetLocalCenter(chunk.Config, num);
				chunkSearchContext.Clearances[k] = chunk.GetClearance(num);
				GetNeighbors(chunk, num, list2, neighborSet);
				int[] array = new int[list2.Count];
				for (int l = 0; l < list2.Count; l++)
				{
					array[l] = dictionary.get_Item(list2.get_Item(l));
				}
				chunkSearchContext.Neighbors[k] = array;
			}
			return chunkSearchContext;
		}
	}

	private sealed class SearchWorkspace
	{
		public readonly byte[] State;

		public readonly RouteLabel[] First;

		public readonly List<RouteLabel>[] Extra;

		public readonly List<HeapItem> Heap = new List<HeapItem>(1024);

		public readonly List<int> Touched = new List<int>();

		public SearchWorkspace(int capacity)
		{
			State = new byte[capacity];
			First = new RouteLabel[capacity];
			Extra = new List<RouteLabel>[capacity];
		}
	}

	private const int West = 0;

	private const int East = 1;

	private const int South = 2;

	private const int North = 3;

	private const int MaxBoundarySamplesPerFace = 1048576;

	private const int MaxTraversableCellsPerChunk = 4194304;

	private const int MaxPortalNodes = 1048576;

	private const int MaxPortalEdges = 8388608;

	private const int MaxRouteLabelsPerSearch = 1048576;

	private const int MaxRouteWorkItemsPerSearch = 4194304;

	private const double SlowIntraChunkMs = 2000.0;

	public static ChunkPortalGraph Build(IReadOnlyDictionary<int2, ChunkNavData> chunks, ChunkNavConfig config, IReadOnlyList<ChunkNavPackEntry> entries, Func<int, int, bool> progress = null, Action<string> diagnostics = null)
	{
		if (chunks == null || entries == null || entries.Count == 0)
		{
			throw new ArgumentException("Invalid portal input");
		}
		config.Validate();
		for (int i = 0; i < entries.Count; i++)
		{
			if (!chunks.ContainsKey(entries.get_Item(i).Coord))
			{
				throw new InvalidDataException($"Portal input is missing chunk {entries.get_Item(i).Coord.x},{entries.get_Item(i).Coord.y}");
			}
		}
		List<ChunkPortalNode> nodes = new List<ChunkPortalNode>();
		Dictionary<(int, int, uint, int), int> nodeKeys = new Dictionary<(int, int, uint, int), int>();
		List<List<ChunkPortalEdge>> edgeLists = new List<List<ChunkPortalEdge>>();
		int edgeCount = 0;
		int num = 0;
		int arg = entries.Count * 3;
		Dictionary<int, List<int2>> dictionary = new Dictionary<int, List<int2>>();
		foreach (int2 key3 in chunks.Keys)
		{
			if (!dictionary.TryGetValue(key3.y, out var value))
			{
				dictionary.Add(key3.y, value = new List<int2>());
			}
			value.Add(key3);
		}
		Dictionary<int2, BoundaryInfo> dictionary2 = new Dictionary<int2, BoundaryInfo>();
		foreach (IGrouping<int, ChunkNavPackEntry> item in from e in entries
			group e by e.Coord.y)
		{
			List<int2> list = new List<int2>();
			foreach (KeyValuePair<int2, BoundaryInfo> item2 in dictionary2)
			{
				if (item2.Key.y < item.Key)
				{
					list.Add(item2.Key);
				}
			}
			foreach (int2 item3 in list)
			{
				dictionary2.Remove(item3);
			}
			List<int2> toBuild = new List<int2>();
			CollectMissingBoundaries(dictionary, dictionary2, item.Key, toBuild);
			CollectMissingBoundaries(dictionary, dictionary2, item.Key + 1, toBuild);
			if (toBuild.Count > 0)
			{
				BoundaryInfo[] built = new BoundaryInfo[toBuild.Count];
				Parallel.For(0, toBuild.Count, (int num12) =>
				{
					built[num12] = BuildBoundary(chunks.get_Item(toBuild.get_Item(num12)));
				});
				for (int num2 = 0; num2 < toBuild.Count; num2++)
				{
					dictionary2.Add(toBuild.get_Item(num2), built[num2]);
				}
				num += toBuild.Count;
				if (progress != null && progress(num, arg))
				{
					throw new OperationCanceledException("Portal graph build cancelled");
				}
			}
			foreach (ChunkNavPackEntry item4 in item)
			{
				BoundaryInfo left = dictionary2.get_Item(item4.Coord);
				int2 key = new int2(item4.Coord.x + 1, item4.Coord.y);
				if (chunks.ContainsKey(key))
				{
					Stitch(config, left, 1, dictionary2.get_Item(key), 0, nodes, nodeKeys, edgeLists, ref edgeCount);
				}
				int2 key2 = new int2(item4.Coord.x, item4.Coord.y + 1);
				if (chunks.ContainsKey(key2))
				{
					Stitch(config, left, 3, dictionary2.get_Item(key2), 2, nodes, nodeKeys, edgeLists, ref edgeCount);
				}
				num++;
				if (progress != null && progress(num, arg))
				{
					throw new OperationCanceledException("Portal graph build cancelled");
				}
			}
		}
		Dictionary<int2, List<int>> dictionary3 = new Dictionary<int2, List<int>>();
		for (int num3 = 0; num3 < nodes.Count; num3++)
		{
			if (!dictionary3.TryGetValue(nodes.get_Item(num3).Chunk, out var value2))
			{
				dictionary3.Add(nodes.get_Item(num3).Chunk, value2 = new List<int>());
			}
			value2.Add(num3);
		}
		long num4 = edgeCount;
		foreach (KeyValuePair<int2, List<int>> item5 in dictionary3)
		{
			Dictionary<int, int> dictionary4 = new Dictionary<int, int>();
			foreach (int item6 in item5.Value)
			{
				int component = nodes.get_Item(item6).Component;
				dictionary4.TryGetValue(component, out var value3);
				dictionary4.set_Item(component, value3 + 1);
			}
			checked
			{
				foreach (int value4 in dictionary4.Values)
				{
					num4 += unchecked((long)value4) * unchecked((long)checked(value4 - 1));
				}
			}
		}
		if (num4 > 8388608)
		{
			throw new InvalidDataException("Portal graph exceeds the build edge limit");
		}
		foreach (IGrouping<int, KeyValuePair<int2, List<int>>> item7 in from p in dictionary3
			group p by p.Key.y into g
			orderby g.Key
			select g)
		{
			List<KeyValuePair<int2, List<int>>> rowChunks = item7.ToList();
			IntraChunkStats[] rowStats = new IntraChunkStats[rowChunks.Count];
			Parallel.For(0, rowChunks.Count, (int num12) =>
			{
				rowStats[num12] = AddIntraChunkEdges(chunks.get_Item(rowChunks.get_Item(num12).Key), rowChunks.get_Item(num12).Value, nodes, edgeLists);
			});
			double num5 = 0.0;
			double num6 = 0.0;
			int2 int5 = default;
			IntraChunkStats[] array = rowStats;
			for (int num7 = 0; num7 < array.Length; num7++)
			{
				IntraChunkStats intraChunkStats = array[num7];
				edgeCount = checked(edgeCount + intraChunkStats.EdgeCount);
				num5 += intraChunkStats.Ms;
				if (intraChunkStats.Ms > num6)
				{
					num6 = intraChunkStats.Ms;
					int5 = intraChunkStats.Coord;
				}
				if (diagnostics != null && intraChunkStats.Ms >= 2000.0)
				{
					diagnostics($"[SpaceChunkBake] Portal intra slow chunk {intraChunkStats.Coord}: {intraChunkStats.Ms:F0}ms, nodes={intraChunkStats.Nodes}, sources={intraChunkStats.Sources}, expanded={intraChunkStats.Expanded}, labels={intraChunkStats.Generated}");
				}
			}
			diagnostics?.Invoke($"[SpaceChunkBake] Portal intra row {item7.Key}: chunks={rowChunks.Count}, total={num5:F0}ms, max={num6:F0}ms @ {int5}");
			num += rowChunks.Count;
			if (progress != null && progress(num, arg))
			{
				throw new OperationCanceledException("Portal graph build cancelled");
			}
		}
		int[] array2 = new int[nodes.Count + 1];
		int num8 = 0;
		for (int num9 = 0; num9 < edgeLists.Count; num9++)
		{
			edgeLists.get_Item(num9).Sort((ChunkPortalEdge a, ChunkPortalEdge b) =>
			{
				int num12 = a.Target.CompareTo(b.Target);
				if (num12 != 0)
				{
					return num12;
				}
				int num13 = b.Clearance.CompareTo(a.Clearance);
				return (num13 == 0) ? a.Cost.CompareTo(b.Cost) : num13;
			});
			array2[num9] = num8;
			num8 = checked(num8 + edgeLists.get_Item(num9).Count);
		}
		if (num8 != edgeCount)
		{
			throw new InvalidDataException("Portal graph edge count mismatch");
		}
		array2[nodes.Count] = num8;
		ChunkPortalEdge[] array3 = new ChunkPortalEdge[num8];
		int num10 = 0;
		foreach (List<ChunkPortalEdge> item8 in edgeLists)
		{
			for (int num11 = 0; num11 < item8.Count; num11++)
			{
				array3[num10++] = item8.get_Item(num11);
			}
		}
		ChunkPortalGraph chunkPortalGraph = new ChunkPortalGraph();
		chunkPortalGraph.Nodes = nodes.ToArray();
		chunkPortalGraph.Offsets = array2;
		chunkPortalGraph.Edges = array3;
		chunkPortalGraph.Validate();
		return chunkPortalGraph;
	}

	private static void CollectMissingBoundaries(Dictionary<int, List<int2>> chunksByRow, Dictionary<int2, BoundaryInfo> boundaries, int row, List<int2> toBuild)
	{
		if (!chunksByRow.TryGetValue(row, out var value))
		{
			return;
		}
		foreach (int2 item in value)
		{
			if (!boundaries.ContainsKey(item))
			{
				toBuild.Add(item);
			}
		}
	}

	private static BoundaryInfo BuildBoundary(ChunkNavData chunk)
	{
		chunk.Validate();
		int num = checked(chunk.Config.FinePerChunkAxis * chunk.Config.CoarseY * 4);
		if (num > 1048576)
		{
			throw new InvalidDataException("Chunk boundary exceeds the portal build limit");
		}
		long num2 = 0L;
		for (int i = 0; i < chunk.Config.CoarseCount; i++)
		{
			if (IsMaskSet(chunk.FreeMasks, i))
			{
				num2++;
			}
			else if (IsMaskSet(chunk.RefinedMasks, i))
			{
				num2 += 64 - math.countbits(GetOccupancy(chunk, i));
			}
			if (num2 > 4194304)
			{
				throw new InvalidDataException("Chunk exceeds the portal flood cell limit");
			}
		}
		int[][] components = new int[4][];
		uint[][] gateways = new uint[4][];
		byte[][] clearances = new byte[4][];
		for (int j = 0; j < 4; j++)
		{
			components[j] = new int[num];
			Array.Fill(components[j], -1);
			gateways[j] = new uint[num];
			clearances[j] = new byte[num];
		}
		Dictionary<uint, int> visited = new Dictionary<uint, int>();
		Queue<uint> queue = new Queue<uint>();
		List<uint> neighbors = new List<uint>(96);
		HashSet<uint> neighborSet = new HashSet<uint>();
		int component = 0;
		for (int k = 0; k < chunk.Config.CoarseCount; k++)
		{
			if (IsMaskSet(chunk.FreeMasks, k))
			{
				Flood(ChunkNavGrid.EncodeCoarseId(k));
			}
			else
			{
				if (!IsMaskSet(chunk.RefinedMasks, k))
				{
					continue;
				}
				ulong occupancy = GetOccupancy(chunk, k);
				for (int l = 0; l < 64; l++)
				{
					if ((occupancy & (ulong)(1L << l)) == 0L)
					{
						Flood(ChunkNavGrid.EncodeFineId(k, l));
					}
				}
			}
		}
		return new BoundaryInfo
		{
			Coord = chunk.Coord,
			Components = components,
			Gateways = gateways,
			Clearances = clearances
		};
		void Flood(uint start)
		{
			if (!visited.ContainsKey(start))
			{
				visited.Add(start, component);
				queue.Enqueue(start);
				while (queue.Count > 0)
				{
					uint cell = queue.Dequeue();
					MarkBoundary(chunk, cell, component, components, gateways, clearances);
					GetNeighbors(chunk, cell, neighbors, neighborSet);
					for (int m = 0; m < neighbors.Count; m++)
					{
						uint num3 = neighbors.get_Item(m);
						if (visited.TryAdd(num3, component))
						{
							queue.Enqueue(num3);
						}
					}
				}
				component++;
			}
		}
	}

	private static void Stitch(ChunkNavConfig config, BoundaryInfo left, int leftFace, BoundaryInfo right, int rightFace, List<ChunkPortalNode> nodes, Dictionary<(int, int, uint, int), int> nodeKeys, List<List<ChunkPortalEdge>> edgeLists, ref int edgeCount)
	{
		int[] leftComponents = left.Components[leftFace];
		int[] rightComponents = right.Components[rightFace];
		byte[] leftClearances = left.Clearances[leftFace];
		byte[] rightClearances = right.Clearances[rightFace];
		bool[] visited = new bool[leftComponents.Length];
		int finePerChunkAxis = config.FinePerChunkAxis;
		Queue<int> queue = new Queue<int>();
		List<int> list = new List<int>();
		byte[] array = new byte[leftComponents.Length];
		for (int i = 0; i < leftComponents.Length; i++)
		{
			if (visited[i] || leftComponents[i] < 0 || rightComponents[i] < 0)
			{
				continue;
			}
			int leftComponent = leftComponents[i];
			int rightComponent = rightComponents[i];
			list.Clear();
			visited[i] = true;
			queue.Enqueue(i);
			while (queue.Count > 0)
			{
				int num = queue.Dequeue();
				list.Add(num);
				int num2 = num % finePerChunkAxis;
				TryVisit(num - finePerChunkAxis);
				TryVisit(num + finePerChunkAxis);
				if (num2 > 0)
				{
					TryVisit(num - 1);
				}
				if (num2 + 1 < finePerChunkAxis)
				{
					TryVisit(num + 1);
				}
			}
			foreach (int item in list)
			{
				array[item] = GetCrossingClearance(item);
			}
			foreach (int item2 in SelectClearanceRepresentatives(list, array, finePerChunkAxis))
			{
				byte clearance = GetCrossingClearance(item2);
				int num3 = GetOrAddNode(left, leftFace, item2, leftComponent);
				int num4 = GetOrAddNode(right, rightFace, item2, rightComponent);
				float cost = math.distance(nodes.get_Item(num3).Position, nodes.get_Item(num4).Position);
				AddEdge(edgeLists, num3, num4, cost, clearance, ref edgeCount);
				AddEdge(edgeLists, num4, num3, cost, clearance, ref edgeCount);
			}
			void TryVisit(int candidate)
			{
				if ((uint)candidate < (uint)visited.Length && !visited[candidate] && leftComponents[candidate] == leftComponent && rightComponents[candidate] == rightComponent)
				{
					visited[candidate] = true;
					queue.Enqueue(candidate);
				}
			}
		}
		byte GetCrossingClearance(int candidate)
		{
			return GetTransitionClearance(config, left.Gateways[leftFace][candidate], leftClearances[candidate], right.Gateways[rightFace][candidate], rightClearances[candidate], crossChunk: true);
		}
		int GetOrAddNode(BoundaryInfo info, int face, int sample, int component)
		{
			uint num5 = info.Gateways[face][sample];
			(int, int, uint, int) key = (info.Coord.x, info.Coord.y, num5, component);
			if (nodeKeys.TryGetValue(key, out var value))
			{
				return value;
			}
			int count = nodes.Count;
			if (count >= 1048576)
			{
				throw new InvalidDataException("Portal graph exceeds the build node limit");
			}
			nodeKeys.Add(key, count);
			nodes.Add(new ChunkPortalNode
			{
				Chunk = info.Coord,
				GatewayLocalId = num5,
				Component = component,
				Position = GetCenter(config, info.Coord, num5)
			});
			edgeLists.Add(new List<ChunkPortalEdge>());
			return count;
		}
	}

	private static List<int> SelectClearanceRepresentatives(IReadOnlyList<int> region, IReadOnlyList<byte> clearances, int width)
	{
		HashSet<int> regionSet = new HashSet<int>(region);
		SortedSet<byte> sortedSet = new SortedSet<byte>(Comparer<byte>.Create((byte a, byte b) => b.CompareTo(a)));
		for (int num = 0; num < region.Count; num++)
		{
			sortedSet.Add(clearances.get_Item(region.get_Item(num)));
		}
		List<int> list = new List<int>();
		HashSet<int> hashSet = new HashSet<int>();
		HashSet<int> visited = new HashSet<int>();
		Queue<int> queue = new Queue<int>();
		foreach (byte item in sortedSet)
		{
			byte threshold = item;
			visited.Clear();
			for (int num2 = 0; num2 < region.Count; num2++)
			{
				int num3 = region.get_Item(num2);
				if (clearances.get_Item(num3) < threshold || !visited.Add(num3))
				{
					continue;
				}
				queue.Enqueue(num3);
				int num4 = num3;
				bool flag = false;
				while (queue.Count > 0)
				{
					int num5 = queue.Dequeue();
					flag |= hashSet.Contains(num5);
					if (clearances.get_Item(num5) > clearances.get_Item(num4) || (clearances.get_Item(num5) == clearances.get_Item(num4) && num5 < num4))
					{
						num4 = num5;
					}
					int num6 = num5 % width;
					TryVisit(num5 - width);
					TryVisit(num5 + width);
					if (num6 > 0)
					{
						TryVisit(num5 - 1);
					}
					if (num6 + 1 < width)
					{
						TryVisit(num5 + 1);
					}
				}
				if (!flag && hashSet.Add(num4))
				{
					list.Add(num4);
				}
			}
			void TryVisit(int candidate)
			{
				if (regionSet.Contains(candidate) && clearances.get_Item(candidate) >= threshold && visited.Add(candidate))
				{
					queue.Enqueue(candidate);
				}
			}
		}
		return list;
	}

	private static IntraChunkStats AddIntraChunkEdges(ChunkNavData chunk, List<int> chunkNodes, List<ChunkPortalNode> nodes, List<List<ChunkPortalEdge>> edgeLists)
	{
		bool flag = chunk.Config.MaxAgentRadius <= 0.01f;
		IntraChunkStats result = new IntraChunkStats
		{
			Coord = chunk.Coord,
			Nodes = chunkNodes.Count
		};
		Stopwatch stopwatch = Stopwatch.StartNew();
		int edgeCount = 0;
		Dictionary<uint, List<int>> dictionary = new Dictionary<uint, List<int>>();
		foreach (int chunkNode in chunkNodes)
		{
			uint gatewayLocalId = nodes.get_Item(chunkNode).GatewayLocalId;
			if (!dictionary.TryGetValue(gatewayLocalId, out var value))
			{
				dictionary.Add(gatewayLocalId, value = new List<int>());
			}
			value.Add(chunkNode);
		}
		Dictionary<int, HashSet<uint>> componentGateways = new Dictionary<int, HashSet<uint>>();
		foreach (int chunkNode2 in chunkNodes)
		{
			ChunkPortalNode chunkPortalNode = nodes.get_Item(chunkNode2);
			if (!componentGateways.TryGetValue(chunkPortalNode.Component, out var value2))
			{
				componentGateways.Add(chunkPortalNode.Component, value2 = new HashSet<uint>());
			}
			value2.Add(chunkPortalNode.GatewayLocalId);
		}
		List<(uint Gateway, int Component)> sources = new List<(uint, int)>();
		HashSet<(uint, int)> hashSet = new HashSet<(uint, int)>();
		foreach (int chunkNode3 in chunkNodes)
		{
			ChunkPortalNode chunkPortalNode2 = nodes.get_Item(chunkNode3);
			if (componentGateways.TryGetValue(chunkPortalNode2.Component, out var value3) && value3.Count > 1 && hashSet.Add((chunkPortalNode2.GatewayLocalId, chunkPortalNode2.Component)))
			{
				sources.Add((chunkPortalNode2.GatewayLocalId, chunkPortalNode2.Component));
			}
		}
		result.Sources = sources.Count;
		Dictionary<uint, List<RouteLabel>>[] sourceDistances = new Dictionary<uint, List<RouteLabel>>[sources.Count];
		long[] sourceExpanded = new long[sources.Count];
		long[] sourceGenerated = new long[sources.Count];
		if (sources.Count > 0)
		{
			ChunkSearchContext context = ChunkSearchContext.Create(chunk);
			Parallel.For(0, sources.Count, () => new SearchWorkspace(context.Count), (int i, ParallelLoopState _, SearchWorkspace workspace) =>
			{
				sourceDistances[i] = FindDistances(context, sources.get_Item(i).Item1, componentGateways.get_Item(sources.get_Item(i).Item2), out sourceExpanded[i], out sourceGenerated[i], workspace);
				return workspace;
			}, (SearchWorkspace _) =>
			{
			});
		}
		Dictionary<(uint, int), Dictionary<uint, List<RouteLabel>>> dictionary2 = new Dictionary<(uint, int), Dictionary<uint, List<RouteLabel>>>(sources.Count);
		for (int num = 0; num < sources.Count; num++)
		{
			dictionary2.Add(sources.get_Item(num), sourceDistances[num]);
			result.Expanded += sourceExpanded[num];
			result.Generated += sourceGenerated[num];
		}
		foreach (int chunkNode4 in chunkNodes)
		{
			ChunkPortalNode chunkPortalNode3 = nodes.get_Item(chunkNode4);
			if (!componentGateways.TryGetValue(chunkPortalNode3.Component, out var value4) || value4.Count < 2)
			{
				continue;
			}
			Dictionary<uint, List<RouteLabel>> dictionary3 = dictionary2.get_Item((chunkPortalNode3.GatewayLocalId, chunkPortalNode3.Component));
			foreach (uint item in value4)
			{
				if (item == chunkPortalNode3.GatewayLocalId)
				{
					continue;
				}
				if (!dictionary3.TryGetValue(item, out var value5))
				{
					throw new InvalidDataException("Portal component is not internally connected");
				}
				foreach (int item2 in dictionary.get_Item(item))
				{
					if (item2 == chunkNode4 || nodes.get_Item(item2).Component != chunkPortalNode3.Component)
					{
						continue;
					}
					foreach (RouteLabel item3 in value5)
					{
						if (flag)
						{
							if (!(item3.Cost > 0f) || !math.isfinite(item3.Cost))
							{
								throw new InvalidDataException("Invalid portal edge");
							}
							if (edgeCount >= 8388608)
							{
								throw new InvalidDataException("Portal graph exceeds the build edge limit");
							}
							edgeLists.get_Item(chunkNode4).Add(new ChunkPortalEdge
							{
								Target = item2,
								Cost = item3.Cost,
								Clearance = item3.Clearance
							});
							edgeCount++;
						}
						else
						{
							AddEdge(edgeLists, chunkNode4, item2, item3.Cost, item3.Clearance, ref edgeCount);
						}
					}
				}
			}
		}
		result.EdgeCount = edgeCount;
		result.Ms = stopwatch.Elapsed.TotalMilliseconds;
		return result;
	}

	private static Dictionary<uint, List<RouteLabel>> FindDistances(ChunkSearchContext context, uint start, HashSet<uint> targets, out long expandedCount, out long generatedCount, SearchWorkspace workspace, bool forceMultiLabel = false)
	{
		bool flag = !forceMultiLabel && context.Config.MaxAgentRadius <= 0.01f;
		int num = targets.Count;
		byte[] state = workspace.State;
		RouteLabel[] first = workspace.First;
		List<RouteLabel>[] extra = workspace.Extra;
		List<HeapItem> heap = workspace.Heap;
		List<int> touched = workspace.Touched;
		foreach (int item in touched)
		{
			state[item] = 0;
			extra[item]?.Clear();
		}
		touched.Clear();
		heap.Clear();
		expandedCount = 0L;
		long liveLabelCount = 0L;
		long generatedLabelCount = 0L;
		int num2 = context.DenseOf.get_Item(start);
		RouteLabel candidate = new RouteLabel
		{
			Clearance = context.Clearances[num2],
			Cost = 0f
		};
		TryAddLabel(workspace, num2, candidate, ref liveLabelCount, ref generatedLabelCount);
		Push(heap, new HeapItem
		{
			Cell = start,
			Dense = num2,
			Clearance = candidate.Clearance,
			Cost = 0f
		}, flag);
		while (heap.Count > 0)
		{
			HeapItem heapItem = Pop(heap, flag);
			if ((flag && state[heapItem.Dense] == 2) || !ContainsLabel(workspace, heapItem.Dense, heapItem.Clearance, heapItem.Cost))
			{
				continue;
			}
			expandedCount++;
			if (flag)
			{
				state[heapItem.Dense] = 2;
				if (targets.Contains(heapItem.Cell) && --num == 0)
				{
					break;
				}
			}
			float3 x = context.Centers[heapItem.Dense];
			int[] array = context.Neighbors[heapItem.Dense];
			foreach (int num3 in array)
			{
				RouteLabel routeLabel = new RouteLabel
				{
					Clearance = (byte)math.min((int)heapItem.Clearance, (int)GetTransitionClearance(context, heapItem.Dense, num3)),
					Cost = heapItem.Cost + math.distance(x, context.Centers[num3])
				};
				if (flag)
				{
					if (state[num3] == 2 || (state[num3] != 0 && first[num3].Cost <= routeLabel.Cost))
					{
						continue;
					}
					if (generatedLabelCount >= 4194304)
					{
						throw new InvalidDataException("Portal route labels exceed the build limit");
					}
					if (state[num3] == 0)
					{
						if (liveLabelCount >= 1048576)
						{
							throw new InvalidDataException("Portal route labels exceed the build limit");
						}
						state[num3] = 1;
						touched.Add(num3);
						liveLabelCount++;
					}
					first[num3] = routeLabel;
					generatedLabelCount++;
				}
				else if (!TryAddLabel(workspace, num3, routeLabel, ref liveLabelCount, ref generatedLabelCount))
				{
					continue;
				}
				Push(heap, new HeapItem
				{
					Cell = context.Cells[num3],
					Dense = num3,
					Clearance = routeLabel.Clearance,
					Cost = routeLabel.Cost
				}, flag);
			}
		}
		generatedCount = generatedLabelCount;
		Dictionary<uint, List<RouteLabel>> dictionary = new Dictionary<uint, List<RouteLabel>>();
		foreach (uint target in targets)
		{
			if (context.DenseOf.TryGetValue(target, out var value) && state[value] != 0)
			{
				List<RouteLabel> list = new List<RouteLabel> { first[value] };
				List<RouteLabel> list2 = extra[value];
				if (list2 != null)
				{
					list.AddRange(list2);
				}
				dictionary.set_Item(target, list);
			}
		}
		return dictionary;
	}

	private static byte GetTransitionClearance(ChunkSearchContext context, int fromDense, int toDense)
	{
		byte b = (byte)math.min((int)context.Clearances[fromDense], (int)context.Clearances[toDense]);
		bool flag = ChunkNavGrid.IsCoarseId(context.Cells[fromDense]);
		bool flag2 = ChunkNavGrid.IsCoarseId(context.Cells[toDense]);
		if (flag & flag2)
		{
			return b;
		}
		float num = ((flag | flag2) ? (math.sqrt(3f) * 0.5f * context.Config.FineSize) : (math.distance(context.Centers[fromDense], context.Centers[toDense]) * 0.5f));
		return context.Config.EncodeBakedClearance(context.Config.DecodeClearance(b) - num);
	}

	private static bool TryAddLabel(SearchWorkspace workspace, int dense, RouteLabel candidate, ref long liveLabelCount, ref long generatedLabelCount)
	{
		if (workspace.State[dense] == 0)
		{
			if (liveLabelCount >= 1048576 || generatedLabelCount >= 4194304)
			{
				throw new InvalidDataException("Portal route labels exceed the build limit");
			}
			workspace.State[dense] = 1;
			workspace.First[dense] = candidate;
			workspace.Touched.Add(dense);
			liveLabelCount++;
			generatedLabelCount++;
			return true;
		}
		RouteLabel routeLabel = workspace.First[dense];
		if (routeLabel.Clearance >= candidate.Clearance && routeLabel.Cost <= candidate.Cost)
		{
			return false;
		}
		List<RouteLabel> list = workspace.Extra[dense];
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				if (list.get_Item(i).Clearance >= candidate.Clearance && list.get_Item(i).Cost <= candidate.Cost)
				{
					return false;
				}
			}
		}
		bool flag = candidate.Clearance >= routeLabel.Clearance && candidate.Cost <= routeLabel.Cost;
		if (flag)
		{
			workspace.First[dense] = candidate;
			liveLabelCount--;
		}
		if (list != null)
		{
			for (int num = list.Count - 1; num >= 0; num--)
			{
				if (candidate.Clearance >= list.get_Item(num).Clearance && candidate.Cost <= list.get_Item(num).Cost)
				{
					list.RemoveAt(num);
					liveLabelCount--;
				}
			}
		}
		if (liveLabelCount >= 1048576 || generatedLabelCount >= 4194304)
		{
			throw new InvalidDataException("Portal route labels exceed the build limit");
		}
		if (!flag)
		{
			if (list == null)
			{
				list = (workspace.Extra[dense] = new List<RouteLabel>());
			}
			list.Add(candidate);
		}
		liveLabelCount++;
		generatedLabelCount++;
		return true;
	}

	private static bool ContainsLabel(SearchWorkspace workspace, int dense, byte clearance, float cost)
	{
		if (workspace.State[dense] == 0)
		{
			return false;
		}
		RouteLabel routeLabel = workspace.First[dense];
		if (routeLabel.Clearance == clearance && routeLabel.Cost == cost)
		{
			return true;
		}
		List<RouteLabel> list = workspace.Extra[dense];
		if (list == null)
		{
			return false;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).Clearance == clearance && list.get_Item(i).Cost == cost)
			{
				return true;
			}
		}
		return false;
	}

	private static void GetNeighbors(ChunkNavData chunk, uint cell, List<uint> neighbors, HashSet<uint> neighborSet)
	{
		neighbors.Clear();
		neighborSet.Clear();
		int3 int5 = ChunkNavGrid.DecodeCoarseIndex(ChunkNavGrid.GetCoarseIndex(cell), chunk.Config.CoarseAxisShift);
		int3 min;
		int size;
		if (ChunkNavGrid.IsCoarseId(cell))
		{
			min = int5 * 4;
			size = 4;
		}
		else
		{
			min = int5 * 4 + ChunkNavGrid.DecodeFineBit(ChunkNavGrid.GetFineBit(cell));
			size = 1;
		}
		SampleFace(new int3(-1, 0, 0), 0);
		SampleFace(new int3(1, 0, 0), 0);
		SampleFace(new int3(0, -1, 0), 1);
		SampleFace(new int3(0, 1, 0), 1);
		SampleFace(new int3(0, 0, -1), 2);
		SampleFace(new int3(0, 0, 1), 2);
		void SampleFace(int3 direction, int axis)
		{
			for (int i = 0; i < size; i++)
			{
				for (int j = 0; j < size; j++)
				{
					int3 unit = min;
					switch (axis)
					{
					case 0:
						unit.x += ((direction.x < 0) ? (-1) : size);
						unit.y += i;
						unit.z += j;
						break;
					case 1:
						unit.x += i;
						unit.y += ((direction.y < 0) ? (-1) : size);
						unit.z += j;
						break;
					default:
						unit.x += i;
						unit.y += j;
						unit.z += ((direction.z < 0) ? (-1) : size);
						break;
					}
					if (TryLocateUnit(chunk, unit, out var cell2) && neighborSet.Add(cell2))
					{
						neighbors.Add(cell2);
					}
				}
			}
		}
	}

	private static bool TryLocateUnit(ChunkNavData chunk, int3 unit, out uint cell)
	{
		cell = 0u;
		int num = chunk.Config.CoarseY * 4;
		int finePerChunkAxis = chunk.Config.FinePerChunkAxis;
		if ((uint)unit.x >= (uint)finePerChunkAxis || (uint)unit.z >= (uint)finePerChunkAxis || (uint)unit.y >= (uint)num)
		{
			return false;
		}
		int3 int5 = unit / 4;
		int num2 = ChunkNavGrid.EncodeCoarseIndex(int5.x, int5.y, int5.z, chunk.Config.CoarseAxisShift);
		if (IsMaskSet(chunk.FreeMasks, num2))
		{
			cell = ChunkNavGrid.EncodeCoarseId(num2);
			return true;
		}
		if (!IsMaskSet(chunk.RefinedMasks, num2))
		{
			return false;
		}
		int3 int6 = unit - int5 * 4;
		int num3 = ChunkNavGrid.EncodeFineBit(int6.x, int6.y, int6.z);
		if ((GetOccupancy(chunk, num2) & (ulong)(1L << num3)) != 0L)
		{
			return false;
		}
		cell = ChunkNavGrid.EncodeFineId(num2, num3);
		return true;
	}

	private static void MarkBoundary(ChunkNavData chunk, uint cell, int component, int[][] components, uint[][] gateways, byte[][] clearances)
	{
		int3 int5 = ChunkNavGrid.DecodeCoarseIndex(ChunkNavGrid.GetCoarseIndex(cell), chunk.Config.CoarseAxisShift);
		int3 int6;
		int num;
		if (ChunkNavGrid.IsCoarseId(cell))
		{
			int6 = int5 * 4;
			num = 4;
		}
		else
		{
			int6 = int5 * 4 + ChunkNavGrid.DecodeFineBit(ChunkNavGrid.GetFineBit(cell));
			num = 1;
		}
		int fineAxis = chunk.Config.FinePerChunkAxis;
		if (int6.x == 0)
		{
			Fill(0, int6.y, int6.z, num);
		}
		if (int6.x + num == fineAxis)
		{
			Fill(1, int6.y, int6.z, num);
		}
		if (int6.z == 0)
		{
			Fill(2, int6.y, int6.x, num);
		}
		if (int6.z + num == fineAxis)
		{
			Fill(3, int6.y, int6.x, num);
		}
		void Fill(int face, int y, int horizontal, int length)
		{
			for (int i = 0; i < length; i++)
			{
				for (int j = 0; j < length; j++)
				{
					int num2 = (y + i) * fineAxis + horizontal + j;
					components[face][num2] = component;
					gateways[face][num2] = cell;
					clearances[face][num2] = chunk.GetClearance(cell);
				}
			}
		}
	}

	private static float3 GetCenter(ChunkNavConfig config, int2 coord, uint cell)
	{
		return ChunkNavGrid.GetChunkOrigin(config, coord) + GetLocalCenter(config, cell);
	}

	private static float3 GetLocalCenter(ChunkNavConfig config, uint cell)
	{
		int3 int5 = ChunkNavGrid.DecodeCoarseIndex(ChunkNavGrid.GetCoarseIndex(cell), config.CoarseAxisShift);
		if (ChunkNavGrid.IsCoarseId(cell))
		{
			return ((float3)int5 + 0.5f) * config.CoarseSize;
		}
		int3 int6 = ChunkNavGrid.DecodeFineBit(ChunkNavGrid.GetFineBit(cell));
		return (float3)int5 * config.CoarseSize + ((float3)int6 + 0.5f) * config.FineSize;
	}

	private static bool IsMaskSet(ulong[] mask, int index)
	{
		return (mask[index >> 6] & (ulong)(1L << index)) != 0;
	}

	private static ulong GetOccupancy(ChunkNavData chunk, int coarseIndex)
	{
		int num = coarseIndex >> 6;
		int num2 = coarseIndex & 0x3F;
		ulong num3 = (ulong)((num2 == 0) ? 0 : ((1L << num2) - 1));
		uint num4 = chunk.RefinedPrefixes[num] + (uint)math.countbits(chunk.RefinedMasks[num] & num3);
		return chunk.Occupancy[num4];
	}

	private static byte GetTransitionClearance(ChunkNavConfig config, uint from, byte fromClearance, uint to, byte toClearance, bool crossChunk = false)
	{
		byte b = (byte)math.min((int)fromClearance, (int)toClearance);
		if (ChunkNavGrid.IsCoarseId(from) && ChunkNavGrid.IsCoarseId(to))
		{
			return b;
		}
		float num;
		if (ChunkNavGrid.IsCoarseId(from) || ChunkNavGrid.IsCoarseId(to))
		{
			num = math.sqrt(3f) * 0.5f * config.FineSize;
		}
		else
		{
			num = (crossChunk ? (0.5f * config.FineSize) : (math.distance(GetLocalCenter(config, from), GetLocalCenter(config, to)) * 0.5f));
		}
		return config.EncodeBakedClearance(config.DecodeClearance(b) - num);
	}

	private static void AddEdge(List<List<ChunkPortalEdge>> edgeLists, int source, int target, float cost, byte clearance, ref int edgeCount)
	{
		if (!(cost > 0f) || !math.isfinite(cost))
		{
			throw new InvalidDataException("Invalid portal edge");
		}
		ChunkPortalEdge item = new ChunkPortalEdge
		{
			Target = target,
			Cost = cost,
			Clearance = clearance
		};
		List<ChunkPortalEdge> list = edgeLists.get_Item(source);
		for (int i = 0; i < list.Count; i++)
		{
			ChunkPortalEdge chunkPortalEdge = list.get_Item(i);
			if (chunkPortalEdge.Target == target && chunkPortalEdge.Clearance >= clearance && chunkPortalEdge.Cost <= cost)
			{
				return;
			}
		}
		for (int num = list.Count - 1; num >= 0; num--)
		{
			ChunkPortalEdge chunkPortalEdge2 = list.get_Item(num);
			if (chunkPortalEdge2.Target == target && clearance >= chunkPortalEdge2.Clearance && cost <= chunkPortalEdge2.Cost)
			{
				list.RemoveAt(num);
				edgeCount--;
			}
		}
		if (edgeCount >= 8388608)
		{
			throw new InvalidDataException("Portal graph exceeds the build edge limit");
		}
		list.Add(item);
		edgeCount++;
	}

	private static void Push(List<HeapItem> heap, HeapItem item, bool pointAgent = false)
	{
		heap.Add(item);
		int num = heap.Count - 1;
		while (num > 0)
		{
			int num2 = num - 1 >> 1;
			if (!HasPriority(item, heap.get_Item(num2), pointAgent))
			{
				break;
			}
			heap.set_Item(num, heap.get_Item(num2));
			num = num2;
		}
		heap.set_Item(num, item);
	}

	private static HeapItem Pop(List<HeapItem> heap, bool pointAgent = false)
	{
		HeapItem result = heap.get_Item(0);
		HeapItem heapItem = heap.get_Item(heap.Count - 1);
		heap.RemoveAt(heap.Count - 1);
		if (heap.Count == 0)
		{
			return result;
		}
		int num = 0;
		while (true)
		{
			int num2 = num * 2 + 1;
			if (num2 >= heap.Count)
			{
				break;
			}
			int num3 = num2 + 1;
			int num4 = ((num3 < heap.Count && HasPriority(heap.get_Item(num3), heap.get_Item(num2), pointAgent)) ? num3 : num2);
			if (!HasPriority(heap.get_Item(num4), heapItem, pointAgent))
			{
				break;
			}
			heap.set_Item(num, heap.get_Item(num4));
			num = num4;
		}
		heap.set_Item(num, heapItem);
		return result;
	}

	private static bool HasPriority(HeapItem left, HeapItem right, bool pointAgent)
	{
		if (pointAgent)
		{
			if (!(left.Cost < right.Cost))
			{
				if (left.Cost == right.Cost)
				{
					return left.Clearance > right.Clearance;
				}
				return false;
			}
			return true;
		}
		if (left.Clearance <= right.Clearance)
		{
			if (left.Clearance == right.Clearance)
			{
				return left.Cost < right.Cost;
			}
			return false;
		}
		return true;
	}
}
