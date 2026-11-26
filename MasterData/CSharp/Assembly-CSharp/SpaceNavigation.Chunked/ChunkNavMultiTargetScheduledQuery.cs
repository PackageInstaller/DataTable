using System;
using System.Collections.Generic;
using TaggedAlloc;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace SpaceNavigation.Chunked;

public sealed class ChunkNavMultiTargetScheduledQuery : IDisposable
{
	private NativeArray<float3> _targets;

	private NativeArray<float> _costs;

	private NativePriorityQueue<ResidentCellId> _open;

	private NativeHashSet<ResidentCellId> _closed;

	private NativeHashMap<ResidentCellId, float> _scores;

	private NativeParallelMultiHashMap<ResidentCellId, int> _targetIndices;

	private NativeReference<ChunkMultiTargetCostResult> _result;

	private JobHandle _handle;

	private bool _disposed;

	internal int RetainedCapacityMax
	{
		get
		{
			if (!_disposed)
			{
				return Math.Max(Math.Max(_targets.Length, _costs.Length), Math.Max(Math.Max(_open.IsCreated ? _open.Capacity : 0, _closed.IsCreated ? _closed.Capacity : 0), Math.Max(_scores.IsCreated ? _scores.Capacity : 0, _targetIndices.IsCreated ? _targetIndices.Capacity : 0)));
			}
			return int.MaxValue;
		}
	}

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

	internal ChunkNavMultiTargetScheduledQuery()
	{
	}

	internal ChunkNavMultiTargetScheduledQuery(ChunkNavResidentWorld world, Vector3 source, IReadOnlyList<Vector3> targets, int maxIterations, float requiredRadius)
	{
		Initialize(world, source, targets, maxIterations, requiredRadius);
	}

	internal void Initialize(ChunkNavResidentWorld world, Vector3 source, IReadOnlyList<Vector3> targets, int maxIterations, float requiredRadius)
	{
		if (_disposed)
		{
			throw new ObjectDisposedException("ChunkNavMultiTargetScheduledQuery");
		}
		_handle.Complete();
		if (world == null)
		{
			throw new ArgumentNullException("world");
		}
		if (targets == null)
		{
			throw new ArgumentNullException("targets");
		}
		byte requiredClearance = world.Config.EncodeRequiredClearance(requiredRadius);
		try
		{
			int count = targets.Count;
			if (!_targets.IsCreated || _targets.Length != count)
			{
				if (_targets.IsCreated)
				{
					NativeTaggedDisposeExtensions.DisposeWithStat(ref _targets);
				}
				_targets = NativeTagFactory.CreateArray<float3>(count, Allocator.Persistent, NativeTagId.SpaceNavigation);
			}
			if (!_costs.IsCreated || _costs.Length != count)
			{
				if (_costs.IsCreated)
				{
					NativeTaggedDisposeExtensions.DisposeWithStat(ref _costs);
				}
				_costs = NativeTagFactory.CreateArray<float>(count, Allocator.Persistent, NativeTagId.SpaceNavigation);
			}
			for (int i = 0; i < count; i++)
			{
				_targets.set_Item(i, (float3)targets.get_Item(i));
			}
			if (!_open.IsCreated)
			{
				_open = new NativePriorityQueue<ResidentCellId>(128, Allocator.Persistent);
			}
			if (!_closed.IsCreated)
			{
				_closed = NativeTagFactory.CreateHashSet<ResidentCellId>(128, Allocator.Persistent, NativeTagId.SpaceNavigation);
			}
			if (!_scores.IsCreated)
			{
				_scores = NativeTagFactory.CreateHashMap<ResidentCellId, float>(128, Allocator.Persistent, NativeTagId.SpaceNavigation);
			}
			if (!_targetIndices.IsCreated)
			{
				_targetIndices = NativeTagFactory.CreateParallelMultiHashMap<ResidentCellId, int>(Math.Max(count, 1), Allocator.Persistent, NativeTagId.SpaceNavigation);
			}
			if (!_result.IsCreated)
			{
				_result = NativeTagFactory.CreateReference<ChunkMultiTargetCostResult>(Allocator.Persistent, NativeTagId.SpaceNavigation);
			}
			_handle = new ChunkMultiTargetCostJob
			{
				World = world.View,
				SourcePosition = source,
				RequiredRadius = requiredRadius,
				RequiredClearance = requiredClearance,
				TargetPositions = _targets,
				MaxIterations = maxIterations,
				SnapshotGeneration = world.Generation,
				OpenSet = _open,
				ClosedSet = _closed,
				GScore = _scores,
				TargetIndices = _targetIndices,
				TargetCosts = _costs,
				Result = _result
			}.Schedule();
		}
		catch
		{
			Dispose();
			throw;
		}
	}

	internal void Reset()
	{
		_handle.Complete();
	}

	public ChunkMultiTargetCostOutput Complete()
	{
		if (_disposed)
		{
			throw new ObjectDisposedException("ChunkNavMultiTargetScheduledQuery");
		}
		_handle.Complete();
		float[] array = new float[_costs.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = _costs.get_Item(i);
		}
		return new ChunkMultiTargetCostOutput(_result.Value, array);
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
			if (_targets.IsCreated)
			{
				NativeTaggedDisposeExtensions.DisposeWithStat(ref _targets);
			}
			if (_costs.IsCreated)
			{
				NativeTaggedDisposeExtensions.DisposeWithStat(ref _costs);
			}
			if (_open.IsCreated)
			{
				_open.Dispose();
			}
			if (_closed.IsCreated)
			{
				_closed.Dispose();
			}
			if (_scores.IsCreated)
			{
				_scores.Dispose();
			}
			if (_targetIndices.IsCreated)
			{
				_targetIndices.Dispose();
			}
			if (_result.IsCreated)
			{
				_result.Dispose();
			}
		}
	}
}
