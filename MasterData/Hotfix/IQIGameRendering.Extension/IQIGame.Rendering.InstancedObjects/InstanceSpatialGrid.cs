using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace IQIGame.Rendering.InstancedObjects;

internal sealed class InstanceSpatialGrid : IDisposable
{
	private sealed class Cell
	{
		public readonly int3 Coordinate;

		public readonly List<InstanceHandle> Members;

		public InstanceAabb Bounds;

		public bool BoundsDirty;

		public int OrderedIndex;

		public Cell(int3 coordinate, int orderedIndex)
		{
			Coordinate = coordinate;
			OrderedIndex = orderedIndex;
			Members = new List<InstanceHandle>(4);
			Bounds = default;
			BoundsDirty = true;
		}
	}

	private struct Membership
	{
		public Cell Cell;

		public int MemberIndex;
	}

	private readonly InstanceWorld _world;

	private readonly Dictionary<int3, Cell> _cells;

	private readonly Dictionary<InstanceHandle, Membership> _memberships;

	private readonly List<Cell> _orderedCells;

	private NativeList<InstanceAabb> _jobBounds;

	private NativeList<byte> _jobVisibility;

	private JobHandle _pendingCullingHandle;

	private int _dirtyCellCount;

	private bool _jobLayoutDirty;

	private bool _disposed;

	public int CellCount
	{
		get
		{
			EnsureNotDisposed();
			return _cells.Count;
		}
	}

	internal int JobCellCount => _orderedCells.Count;

	internal bool HasPendingBoundsWork
	{
		get
		{
			if (!_jobLayoutDirty)
			{
				return _dirtyCellCount > 0;
			}
			return true;
		}
	}

	internal NativeArray<byte> JobVisibility
	{
		get
		{
			EnsureNotDisposed();
			CompletePendingCulling();
			return _jobVisibility.AsArray();
		}
	}

	public InstanceSpatialGrid(InstanceWorld world, Allocator allocator)
	{
		_world = world ?? throw new ArgumentNullException("world");
		_cells = new Dictionary<int3, Cell>();
		_memberships = new Dictionary<InstanceHandle, Membership>();
		_orderedCells = new List<Cell>();
		try
		{
			_jobBounds = new NativeList<InstanceAabb>(16, allocator);
			_jobVisibility = new NativeList<byte>(16, allocator);
		}
		catch
		{
			if (_jobBounds.IsCreated)
			{
				_jobBounds.Dispose();
			}
			if (_jobVisibility.IsCreated)
			{
				_jobVisibility.Dispose();
			}
			throw;
		}
		_pendingCullingHandle = default;
		_dirtyCellCount = 0;
		_jobLayoutDirty = false;
	}

	public void AddInstance(InstanceHandle handle)
	{
		EnsureNotDisposed();
		if (_memberships.ContainsKey(handle))
		{
			throw new InvalidOperationException($"Instance {handle} is already registered in the grid.");
		}
		_world.CompletePendingJobs();
		if (!_world.TryGetRenderDataNoSync(handle, out var pose, out var _, out var _))
		{
			throw new ArgumentException($"Instance {handle} is not alive.", "handle");
		}
		AddToCell(handle, InstanceGridUtility.PositionToCell(pose.Position));
	}

	public bool RemoveInstance(InstanceHandle handle)
	{
		EnsureNotDisposed();
		if (!_memberships.TryGetValue(handle, out var value))
		{
			return false;
		}
		RemoveFromCell(handle, value);
		return true;
	}

	public void UpdateInstancePose(InstanceHandle handle, in InstancePose previousPose, in InstancePose currentPose)
	{
		EnsureNotDisposed();
		if (!_memberships.TryGetValue(handle, out var value))
		{
			throw new ArgumentException($"Instance {handle} is not registered in the grid.", "handle");
		}
		int3 int5 = InstanceGridUtility.PositionToCell(previousPose.Position);
		int3 int6 = InstanceGridUtility.PositionToCell(currentPose.Position);
		if (math.all(int5 == int6))
		{
			MarkCellBoundsDirty(value.Cell);
			return;
		}
		RemoveFromCell(handle, value);
		AddToCell(handle, int6);
	}

	public void RebuildDirtyBounds()
	{
		EnsureNotDisposed();
		if (!HasPendingBoundsWork)
		{
			return;
		}
		CompletePendingCulling();
		if (_dirtyCellCount > 0)
		{
			_world.CompletePendingJobs();
		}
		bool jobLayoutDirty = _jobLayoutDirty;
		if (jobLayoutDirty)
		{
			_jobBounds.ResizeUninitialized(_orderedCells.Count);
			_jobVisibility.ResizeUninitialized(_orderedCells.Count);
		}
		for (int i = 0; i < _orderedCells.Count; i++)
		{
			Cell cell = _orderedCells.get_Item(i);
			bool boundsDirty = cell.BoundsDirty;
			if (boundsDirty)
			{
				RebuildCellBounds(cell);
			}
			if (jobLayoutDirty | boundsDirty)
			{
				_jobBounds.set_Item(i, cell.Bounds);
			}
		}
		_jobLayoutDirty = false;
		_dirtyCellCount = 0;
	}

	public JobHandle ScheduleCulling(NativeArray<float4> frustumPlanes, JobHandle dependency = default(JobHandle))
	{
		EnsureNotDisposed();
		CompletePendingCulling();
		RebuildDirtyBounds();
		if (_orderedCells.Count == 0)
		{
			return dependency;
		}
		JobGridCulling jobData = new JobGridCulling
		{
			CellBounds = _jobBounds.AsArray(),
			FrustumPlanes = frustumPlanes,
			Visible = _jobVisibility.AsArray()
		};
		_pendingCullingHandle = jobData.Schedule(_orderedCells.Count, 32, dependency);
		return _pendingCullingHandle;
	}

	public bool TryGetCellState(int3 coordinate, out InstanceGridCellState state)
	{
		EnsureNotDisposed();
		if (_cells.TryGetValue(coordinate, out var value))
		{
			state = new InstanceGridCellState(value.Coordinate, value.Bounds, value.Members.Count, value.BoundsDirty);
			return true;
		}
		state = default;
		return false;
	}

	internal IReadOnlyList<InstanceHandle> GetMembersByJobIndex(int jobIndex)
	{
		return _orderedCells.get_Item(jobIndex).Members;
	}

	internal InstanceAabb GetBoundsByJobIndex(int jobIndex)
	{
		return _orderedCells.get_Item(jobIndex).Bounds;
	}

	public void Dispose()
	{
		if (_disposed)
		{
			return;
		}
		try
		{
			CompletePendingCulling();
		}
		finally
		{
			if (_jobBounds.IsCreated)
			{
				_jobBounds.Dispose();
			}
			if (_jobVisibility.IsCreated)
			{
				_jobVisibility.Dispose();
			}
			_cells.Clear();
			_memberships.Clear();
			_orderedCells.Clear();
			_disposed = true;
		}
	}

	private void AddToCell(InstanceHandle handle, int3 coordinate)
	{
		if (!_cells.TryGetValue(coordinate, out var value))
		{
			value = new Cell(coordinate, _orderedCells.Count);
			_cells.Add(coordinate, value);
			_orderedCells.Add(value);
			_dirtyCellCount++;
			_jobLayoutDirty = true;
		}
		int count = value.Members.Count;
		value.Members.Add(handle);
		MarkCellBoundsDirty(value);
		_memberships.Add(handle, new Membership
		{
			Cell = value,
			MemberIndex = count
		});
	}

	private void RemoveFromCell(InstanceHandle handle, Membership membership)
	{
		Cell cell = membership.Cell;
		int num = cell.Members.Count - 1;
		if (membership.MemberIndex != num)
		{
			InstanceHandle instanceHandle = cell.Members.get_Item(num);
			cell.Members.set_Item(membership.MemberIndex, instanceHandle);
			Membership value = _memberships.get_Item(instanceHandle);
			value.MemberIndex = membership.MemberIndex;
			_memberships.set_Item(instanceHandle, value);
		}
		cell.Members.RemoveAt(num);
		_memberships.Remove(handle);
		if (cell.Members.Count == 0)
		{
			RemoveEmptyCell(cell);
		}
		else
		{
			MarkCellBoundsDirty(cell);
		}
	}

	private void RemoveEmptyCell(Cell cell)
	{
		if (cell.BoundsDirty)
		{
			_dirtyCellCount--;
		}
		_cells.Remove(cell.Coordinate);
		int orderedIndex = cell.OrderedIndex;
		int num = _orderedCells.Count - 1;
		if (orderedIndex != num)
		{
			Cell cell2 = _orderedCells.get_Item(num);
			_orderedCells.set_Item(orderedIndex, cell2);
			cell2.OrderedIndex = orderedIndex;
		}
		_orderedCells.RemoveAt(num);
		_jobLayoutDirty = true;
	}

	private void MarkCellBoundsDirty(Cell cell)
	{
		if (!cell.BoundsDirty)
		{
			cell.BoundsDirty = true;
			_dirtyCellCount++;
		}
	}

	private void CompletePendingCulling()
	{
		try
		{
			_pendingCullingHandle.Complete();
		}
		finally
		{
			_pendingCullingHandle = default;
		}
	}

	private void RebuildCellBounds(Cell cell)
	{
		bool flag = false;
		InstanceAabb bounds = default;
		for (int i = 0; i < cell.Members.Count; i++)
		{
			InstanceHandle handle = cell.Members.get_Item(i);
			if (_world.TryGetRenderDataNoSync(handle, out var pose, out var definition, out var _))
			{
				InstanceAabb other = InstanceGridUtility.TransformBounds(in definition, in pose);
				if (!flag)
				{
					bounds = other;
					flag = true;
				}
				else
				{
					bounds.Encapsulate(in other);
				}
			}
		}
		if (!flag)
		{
			bounds = InstanceAabb.FromCenterExtents(((float3)cell.Coordinate + 0.5f) * 4f, float3.zero);
		}
		cell.Bounds = bounds;
		cell.BoundsDirty = false;
	}

	private void EnsureNotDisposed()
	{
		if (_disposed)
		{
			throw new ObjectDisposedException("InstanceSpatialGrid");
		}
	}
}
