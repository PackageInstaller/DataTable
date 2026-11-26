using System;
using System.Collections.Generic;
using Unity.Mathematics;

namespace SpaceNavigation.Chunked;

public static class ChunkPortalPathQuery
{
	private struct HeapItem
	{
		public int Node;

		public float Score;
	}

	private static readonly List<HeapItem> Heap = new List<HeapItem>();

	private static float[] _costs = Array.Empty<float>();

	private static int[] _cameFrom = Array.Empty<int>();

	private static bool[] _closed = Array.Empty<bool>();

	public static ChunkPortalRoute Search(ChunkPortalGraph graph, int2 startChunk, int2 goalChunk, IReadOnlyDictionary<int, float> startPortalCosts, IReadOnlyDictionary<int, float> goalPortalCosts, byte requiredClearance = 0)
	{
		if (graph == null || startPortalCosts == null || goalPortalCosts == null)
		{
			return Invalid();
		}
		graph.Validate();
		return SearchCore(graph, startChunk, goalChunk, startPortalCosts, goalPortalCosts, requiredClearance);
	}

	private static ChunkPortalRoute SearchCore(ChunkPortalGraph graph, int2 startChunk, int2 goalChunk, IReadOnlyDictionary<int, float> startPortalCosts, IReadOnlyDictionary<int, float> goalPortalCosts, byte requiredClearance)
	{
		int num = graph.Nodes.Length;
		if (_costs.Length < num)
		{
			_costs = new float[num];
			_cameFrom = new int[num];
			_closed = new bool[num];
		}
		float[] costs = _costs;
		int[] cameFrom = _cameFrom;
		bool[] closed = _closed;
		Array.Fill(costs, float.PositiveInfinity, 0, num);
		Array.Fill(cameFrom, -1, 0, num);
		Array.Fill(closed, value: false, 0, num);
		List<HeapItem> heap = Heap;
		heap.Clear();
		foreach (KeyValuePair<int, float> startPortalCost in startPortalCosts)
		{
			if (!IsCandidate(graph, startPortalCost.Key, startPortalCost.Value, startChunk))
			{
				return Invalid();
			}
			if (!(startPortalCost.Value >= costs[startPortalCost.Key]))
			{
				costs[startPortalCost.Key] = startPortalCost.Value;
				Push(heap, new HeapItem
				{
					Node = startPortalCost.Key,
					Score = startPortalCost.Value
				});
			}
		}
		foreach (KeyValuePair<int, float> goalPortalCost in goalPortalCosts)
		{
			if (!IsCandidate(graph, goalPortalCost.Key, goalPortalCost.Value, goalChunk))
			{
				return Invalid();
			}
		}
		int num2 = -1;
		float num3 = float.PositiveInfinity;
		while (heap.Count > 0)
		{
			HeapItem heapItem = Pop(heap);
			if (heapItem.Score >= num3)
			{
				break;
			}
			int node = heapItem.Node;
			if (closed[node])
			{
				continue;
			}
			closed[node] = true;
			if (goalPortalCosts.TryGetValue(node, out var value))
			{
				float num4 = costs[node] + value;
				if (num4 < num3)
				{
					num3 = num4;
					num2 = node;
				}
			}
			for (int i = graph.Offsets[node]; i < graph.Offsets[node + 1]; i++)
			{
				ChunkPortalEdge chunkPortalEdge = graph.Edges[i];
				if (!closed[chunkPortalEdge.Target] && chunkPortalEdge.Clearance >= requiredClearance)
				{
					float num5 = costs[node] + chunkPortalEdge.Cost;
					if (!(num5 >= costs[chunkPortalEdge.Target]))
					{
						costs[chunkPortalEdge.Target] = num5;
						cameFrom[chunkPortalEdge.Target] = node;
						Push(heap, new HeapItem
						{
							Node = chunkPortalEdge.Target,
							Score = num5
						});
					}
				}
			}
		}
		if (num2 < 0)
		{
			return new ChunkPortalRoute(ChunkPortalRouteCondition.NoRoute, Array.Empty<int2>(), 0f);
		}
		List<int> list = new List<int>();
		for (int num6 = num2; num6 >= 0; num6 = cameFrom[num6])
		{
			list.Add(num6);
		}
		list.Reverse();
		List<int2> list2 = new List<int2> { startChunk };
		foreach (int item in list)
		{
			int2 chunk = graph.Nodes[item].Chunk;
			if (!math.all(list2.get_Item(list2.Count - 1) == chunk))
			{
				list2.Add(chunk);
			}
		}
		if (!math.all(list2.get_Item(list2.Count - 1) == goalChunk))
		{
			list2.Add(goalChunk);
		}
		return new ChunkPortalRoute(ChunkPortalRouteCondition.Success, list2, num3);
	}

	public static ChunkPortalRoute SearchApproximate(ChunkPortalGraph graph, float3 start, float3 goal, int2 startChunk, int2 goalChunk, byte requiredClearance = 0)
	{
		if (graph == null)
		{
			return Invalid();
		}
		graph.Validate();
		Dictionary<int, float> dictionary = new Dictionary<int, float>();
		Dictionary<int, float> dictionary2 = new Dictionary<int, float>();
		for (int i = 0; i < graph.Nodes.Length; i++)
		{
			if (math.all(graph.Nodes[i].Chunk == startChunk))
			{
				dictionary.set_Item(i, math.distance(start, graph.Nodes[i].Position));
			}
			if (math.all(graph.Nodes[i].Chunk == goalChunk))
			{
				dictionary2.set_Item(i, math.distance(graph.Nodes[i].Position, goal));
			}
		}
		return SearchCore(graph, startChunk, goalChunk, dictionary, dictionary2, requiredClearance);
	}

	private static bool IsCandidate(ChunkPortalGraph graph, int node, float cost, int2 chunk)
	{
		if ((uint)node < (uint)graph.Nodes.Length && cost >= 0f && math.isfinite(cost))
		{
			return math.all(graph.Nodes[node].Chunk == chunk);
		}
		return false;
	}

	private static ChunkPortalRoute Invalid()
	{
		return new ChunkPortalRoute(ChunkPortalRouteCondition.InvalidGraph, Array.Empty<int2>(), 0f);
	}

	private static void Push(List<HeapItem> heap, HeapItem item)
	{
		heap.Add(item);
		int num = heap.Count - 1;
		while (num > 0)
		{
			int num2 = num - 1 >> 1;
			if (heap.get_Item(num2).Score <= item.Score)
			{
				break;
			}
			heap.set_Item(num, heap.get_Item(num2));
			num = num2;
		}
		heap.set_Item(num, item);
	}

	private static HeapItem Pop(List<HeapItem> heap)
	{
		HeapItem result = heap.get_Item(0);
		HeapItem value = heap.get_Item(heap.Count - 1);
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
			int num4 = ((num3 < heap.Count && heap.get_Item(num3).Score < heap.get_Item(num2).Score) ? num3 : num2);
			if (heap.get_Item(num4).Score >= value.Score)
			{
				break;
			}
			heap.set_Item(num, heap.get_Item(num4));
			num = num4;
		}
		heap.set_Item(num, value);
		return result;
	}
}
