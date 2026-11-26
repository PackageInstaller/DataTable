using System;
using System.Collections.Generic;
using TaggedAlloc;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace SpaceNavigation.Chunked;

public sealed class ChunkPortalRouteScheduledQuery : IDisposable
{
	private NativeArray<int> _startNodes;

	private NativeArray<float> _startCosts;

	private NativeParallelHashMap<int, float> _goalCostMap;

	private NativeArray<float> _costs;

	private NativeArray<int> _cameFrom;

	private NativeArray<byte> _closed;

	private NativePriorityQueue<int> _open;

	private NativeList<int2> _corridor;

	private NativeReference<ChunkPortalRouteResult> _result;

	private JobHandle _handle;

	private bool _disposed;

	public bool IsCompleted
	{
		get
		{
			if (!_disposed)
			{
				return _handle.IsCompleted;
			}
			return false;
		}
	}

	internal int RetainedCapacityMax
	{
		get
		{
			if (!_disposed)
			{
				return Math.Max(Math.Max(Math.Max(_startNodes.Length, _startCosts.Length), _goalCostMap.IsCreated ? _goalCostMap.Capacity : 0), Math.Max(Math.Max(_costs.Length, Math.Max(_cameFrom.Length, _closed.Length)), Math.Max(_open.IsCreated ? _open.Capacity : 0, _corridor.IsCreated ? _corridor.Capacity : 0)));
			}
			return int.MaxValue;
		}
	}

	internal void Initialize(ChunkPortalGraphView graph, int2 startChunk, int2 goalChunk, IReadOnlyDictionary<int, float> startPortalCosts, IReadOnlyDictionary<int, float> goalPortalCosts, byte requiredClearance)
	{
		if (_disposed)
		{
			throw new ObjectDisposedException("ChunkPortalRouteScheduledQuery");
		}
		_handle.Complete();
		if (!_result.IsCreated)
		{
			_result = NativeTagFactory.CreateReference<ChunkPortalRouteResult>(Allocator.Persistent, NativeTagId.SpaceNavigation);
		}
		if (_corridor.IsCreated)
		{
			_corridor.Clear();
		}
		if (!graph.IsCreated || startPortalCosts == null || goalPortalCosts == null)
		{
			_result.Value = new ChunkPortalRouteResult
			{
				Condition = ChunkPortalRouteCondition.InvalidGraph
			};
			_handle = default;
			return;
		}
		int count = startPortalCosts.Count;
		EnsureExact(ref _startNodes, count);
		EnsureExact(ref _startCosts, count);
		bool flag = true;
		int num = 0;
		foreach (KeyValuePair<int, float> startPortalCost in startPortalCosts)
		{
			_startNodes.set_Item(num, startPortalCost.Key);
			_startCosts.set_Item(num, startPortalCost.Value);
			if (!IsCandidate(graph, startPortalCost.Key, startPortalCost.Value, startChunk))
			{
				flag = false;
			}
			num++;
		}
		if (!_goalCostMap.IsCreated)
		{
			_goalCostMap = NativeTagFactory.CreateParallelHashMap<int, float>(64, Allocator.Persistent, NativeTagId.SpaceNavigation);
		}
		_goalCostMap.Clear();
		foreach (KeyValuePair<int, float> goalPortalCost in goalPortalCosts)
		{
			_goalCostMap.set_Item(goalPortalCost.Key, goalPortalCost.Value);
			if (!IsCandidate(graph, goalPortalCost.Key, goalPortalCost.Value, goalChunk))
			{
				flag = false;
			}
		}
		if (!flag)
		{
			_result.Value = new ChunkPortalRouteResult
			{
				Condition = ChunkPortalRouteCondition.InvalidGraph
			};
			_handle = default;
			return;
		}
		int length = graph.Nodes.Length;
		if (length == 0 || count == 0 || goalPortalCosts.Count == 0)
		{
			_result.Value = new ChunkPortalRouteResult
			{
				Condition = ChunkPortalRouteCondition.NoRoute
			};
			_handle = default;
			return;
		}
		float3 float5 = new float3(float.PositiveInfinity);
		float3 float6 = new float3(float.NegativeInfinity);
		float num2 = float.PositiveInfinity;
		foreach (KeyValuePair<int, float> goalPortalCost2 in goalPortalCosts)
		{
			float3 position = graph.Nodes.get_Item(goalPortalCost2.Key).Position;
			float5 = math.min(float5, position);
			float6 = math.max(float6, position);
			num2 = math.min(num2, goalPortalCost2.Value);
		}
		if (_costs.Length < length)
		{
			if (_costs.IsCreated)
			{
				NativeTaggedDisposeExtensions.DisposeWithStat(ref _costs);
			}
			if (_cameFrom.IsCreated)
			{
				NativeTaggedDisposeExtensions.DisposeWithStat(ref _cameFrom);
			}
			if (_closed.IsCreated)
			{
				NativeTaggedDisposeExtensions.DisposeWithStat(ref _closed);
			}
			_costs = NativeTagFactory.CreateArray<float>(length, Allocator.Persistent, NativeTagId.SpaceNavigation, NativeArrayOptions.UninitializedMemory);
			_cameFrom = NativeTagFactory.CreateArray<int>(length, Allocator.Persistent, NativeTagId.SpaceNavigation, NativeArrayOptions.UninitializedMemory);
			_closed = NativeTagFactory.CreateArray<byte>(length, Allocator.Persistent, NativeTagId.SpaceNavigation, NativeArrayOptions.UninitializedMemory);
		}
		if (!_open.IsCreated)
		{
			_open = new NativePriorityQueue<int>(256, Allocator.Persistent);
		}
		if (!_corridor.IsCreated)
		{
			_corridor = NativeTagFactory.CreateList<int2>(64, Allocator.Persistent, NativeTagId.SpaceNavigation);
		}
		_handle = new ChunkPortalRouteJob
		{
			Graph = graph,
			StartChunk = startChunk,
			GoalChunk = goalChunk,
			RequiredClearance = requiredClearance,
			StartNodes = _startNodes,
			StartCosts = _startCosts,
			GoalCosts = _goalCostMap,
			GoalBoundsMin = float5,
			GoalBoundsMax = float6,
			MinimumGoalCost = num2,
			Costs = _costs,
			CameFrom = _cameFrom,
			Closed = _closed,
			Open = _open,
			Corridor = _corridor,
			Result = _result
		}.Schedule();
	}

	public ChunkPortalRoute Complete()
	{
		if (_disposed)
		{
			throw new ObjectDisposedException("ChunkPortalRouteScheduledQuery");
		}
		_handle.Complete();
		ChunkPortalRouteResult value = _result.Value;
		if (value.Condition != ChunkPortalRouteCondition.Success)
		{
			return new ChunkPortalRoute(value.Condition, Array.Empty<int2>(), 0f, value.ExpandedNodes);
		}
		int2[] array = new int2[_corridor.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = _corridor.get_Item(i);
		}
		return new ChunkPortalRoute(value.Condition, array, value.GraphCost, value.ExpandedNodes);
	}

	internal void Reset()
	{
		_handle.Complete();
	}

	public void Dispose()
	{
		if (_disposed)
		{
			return;
		}
		_disposed = true;
		try
		{
			_handle.Complete();
		}
		finally
		{
			if (_startNodes.IsCreated)
			{
				NativeTaggedDisposeExtensions.DisposeWithStat(ref _startNodes);
			}
			if (_startCosts.IsCreated)
			{
				NativeTaggedDisposeExtensions.DisposeWithStat(ref _startCosts);
			}
			if (_goalCostMap.IsCreated)
			{
				_goalCostMap.Dispose();
			}
			if (_costs.IsCreated)
			{
				NativeTaggedDisposeExtensions.DisposeWithStat(ref _costs);
			}
			if (_cameFrom.IsCreated)
			{
				NativeTaggedDisposeExtensions.DisposeWithStat(ref _cameFrom);
			}
			if (_closed.IsCreated)
			{
				NativeTaggedDisposeExtensions.DisposeWithStat(ref _closed);
			}
			if (_open.IsCreated)
			{
				_open.Dispose();
			}
			if (_corridor.IsCreated)
			{
				_corridor.Dispose();
			}
			if (_result.IsCreated)
			{
				_result.Dispose();
			}
		}
	}

	private static void EnsureExact<T>(ref NativeArray<T> array, int count) where T : unmanaged
	{
		if (!array.IsCreated || array.Length != count)
		{
			if (array.IsCreated)
			{
				NativeTaggedDisposeExtensions.DisposeWithStat(ref array);
			}
			array = NativeTagFactory.CreateArray<T>(count, Allocator.Persistent, NativeTagId.SpaceNavigation, NativeArrayOptions.UninitializedMemory);
		}
	}

	private static bool IsCandidate(ChunkPortalGraphView graph, int node, float cost, int2 chunk)
	{
		if ((uint)node < (uint)graph.Nodes.Length && cost >= 0f && math.isfinite(cost))
		{
			return math.all(graph.Nodes.get_Item(node).Chunk == chunk);
		}
		return false;
	}
}
