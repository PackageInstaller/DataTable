using System;
using System.Collections.Generic;
using TaggedAlloc;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace SpaceNavigation.Chunked;

public sealed class ChunkNavScheduledQuery : IDisposable
{
	private ChunkNavResidentWorld _world;

	private Vector3 _start;

	private Vector3 _goal;

	private float _requiredRadius;

	private NativePriorityQueue<ResidentCellId> _open;

	private NativeHashSet<ResidentCellId> _closed;

	private NativeHashMap<ResidentCellId, ResidentCellId> _cameFrom;

	private NativeHashMap<ResidentCellId, float> _scores;

	private NativeList<ResidentCellId> _cellPath;

	private NativeReference<ChunkPathResult> _result;

	private JobHandle _handle;

	private bool _disposed;

	internal int RetainedCapacityMax
	{
		get
		{
			if (!_disposed)
			{
				return Math.Max(Math.Max(_open.IsCreated ? _open.Capacity : 0, _closed.IsCreated ? _closed.Capacity : 0), Math.Max(_cameFrom.IsCreated ? _cameFrom.Capacity : 0, Math.Max(_scores.IsCreated ? _scores.Capacity : 0, _cellPath.IsCreated ? _cellPath.Capacity : 0)));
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

	internal ChunkNavScheduledQuery()
	{
	}

	internal ChunkNavScheduledQuery(ChunkNavResidentWorld world, Vector3 start, Vector3 goal, int maxIterations, float requiredRadius, float fineCellWeight)
	{
		Initialize(world, start, goal, maxIterations, requiredRadius, fineCellWeight);
	}

	internal void Initialize(ChunkNavResidentWorld world, Vector3 start, Vector3 goal, int maxIterations, float requiredRadius, float fineCellWeight = 2f)
	{
		if (_disposed)
		{
			throw new ObjectDisposedException("ChunkNavScheduledQuery");
		}
		_handle.Complete();
		_world = world ?? throw new ArgumentNullException("world");
		_start = start;
		_goal = goal;
		_requiredRadius = requiredRadius;
		byte requiredClearance = world.Config.EncodeRequiredClearance(requiredRadius);
		try
		{
			if (!_open.IsCreated)
			{
				_open = new NativePriorityQueue<ResidentCellId>(128, Allocator.Persistent);
			}
			if (!_closed.IsCreated)
			{
				_closed = NativeTagFactory.CreateHashSet<ResidentCellId>(128, Allocator.Persistent, NativeTagId.SpaceNavigation);
			}
			if (!_cameFrom.IsCreated)
			{
				_cameFrom = NativeTagFactory.CreateHashMap<ResidentCellId, ResidentCellId>(128, Allocator.Persistent, NativeTagId.SpaceNavigation);
			}
			if (!_scores.IsCreated)
			{
				_scores = NativeTagFactory.CreateHashMap<ResidentCellId, float>(128, Allocator.Persistent, NativeTagId.SpaceNavigation);
			}
			if (!_cellPath.IsCreated)
			{
				_cellPath = NativeTagFactory.CreateList<ResidentCellId>(128, Allocator.Persistent, NativeTagId.SpaceNavigation);
			}
			if (!_result.IsCreated)
			{
				_result = NativeTagFactory.CreateReference<ChunkPathResult>(Allocator.Persistent, NativeTagId.SpaceNavigation);
			}
			_handle = new ChunkPathJob
			{
				World = world.View,
				StartPosition = start,
				GoalPosition = goal,
				RequiredRadius = requiredRadius,
				RequiredClearance = requiredClearance,
				FineCellWeight = fineCellWeight,
				MaxIterations = maxIterations,
				SnapshotGeneration = world.Generation,
				OpenSet = _open,
				ClosedSet = _closed,
				CameFrom = _cameFrom,
				GScore = _scores,
				Path = _cellPath,
				Result = _result
			}.Schedule();
		}
		catch
		{
			Dispose();
			throw;
		}
	}

	public ChunkPathOutput Complete()
	{
		if (_disposed)
		{
			throw new ObjectDisposedException("ChunkNavScheduledQuery");
		}
		_handle.Complete();
		ChunkPathResult value = _result.Value;
		ChunkPathCondition condition = value.Condition;
		if (condition != ChunkPathCondition.Success && condition != ChunkPathCondition.Partial && _cellPath.Length <= 0)
		{
			return new ChunkPathOutput(value, new List<Vector3>(0));
		}
		ChunkNavWorldView view = _world.View;
		bool flag = value.Condition == ChunkPathCondition.Success;
		SmoothCellPath(view, flag);
		List<Vector3> list = new List<Vector3>(1 + _cellPath.Length + (flag ? 1 : 0)) { _start };
		for (int i = 0; i < _cellPath.Length; i++)
		{
			if (!ChunkNavGrid.TryGetCenter(view, _cellPath.get_Item(i), out var center))
			{
				throw new InvalidOperationException("Path contains an invalid resident cell");
			}
			list.Add(center);
		}
		if (flag)
		{
			list.Add(_goal);
		}
		return new ChunkPathOutput(value, list);
	}

	private void SmoothCellPath(ChunkNavWorldView world, bool includeGoal)
	{
		int length = _cellPath.Length;
		int num = 1 + length + (includeGoal ? 1 : 0);
		if (num <= 2)
		{
			return;
		}
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int length2 = 0;
		while (num4 < num - 1)
		{
			Vector3 point = GetPoint(world, num4, length);
			int num5 = num - 1;
			int num6 = num4 + 1;
			for (int num7 = 2; num7 <= num5 - num4; num7 = Math.Min(num7 * 2, num5 - num4))
			{
				if (num2 >= 64 || num3 >= 16384)
				{
					if (num6 <= length)
					{
						_cellPath.set_Item(length2++, _cellPath.get_Item(num6 - 1));
					}
					for (int i = num6 + 1; i <= length; i++)
					{
						_cellPath.set_Item(length2++, _cellPath.get_Item(i - 1));
					}
					_cellPath.ResizeUninitialized(length2);
					return;
				}
				int num8 = num4 + Math.Min(num7, num5 - num4);
				bool flag = ChunkNavGrid.HasLineOfSight(world, point, GetPoint(world, num8, length), _requiredRadius, 16384 - num3, out var visitedCells);
				num2++;
				num3 += visitedCells;
				if (!flag)
				{
					break;
				}
				num6 = num8;
				if (num6 == num5)
				{
					break;
				}
			}
			if (num6 <= length)
			{
				_cellPath.set_Item(length2++, _cellPath.get_Item(num6 - 1));
			}
			num4 = num6;
		}
		_cellPath.ResizeUninitialized(length2);
	}

	private Vector3 GetPoint(ChunkNavWorldView world, int index, int cellCount)
	{
		if (index == 0)
		{
			return _start;
		}
		if (index > cellCount)
		{
			return _goal;
		}
		if (!ChunkNavGrid.TryGetCenter(world, _cellPath.get_Item(index - 1), out var center))
		{
			throw new InvalidOperationException("Path contains an invalid resident cell");
		}
		return center;
	}

	internal void Reset()
	{
		_handle.Complete();
		_world = null;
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
			if (_open.IsCreated)
			{
				_open.Dispose();
			}
			if (_closed.IsCreated)
			{
				_closed.Dispose();
			}
			if (_cameFrom.IsCreated)
			{
				_cameFrom.Dispose();
			}
			if (_scores.IsCreated)
			{
				_scores.Dispose();
			}
			if (_cellPath.IsCreated)
			{
				_cellPath.Dispose();
			}
			if (_result.IsCreated)
			{
				_result.Dispose();
			}
		}
	}
}
