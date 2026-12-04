using System;
using CSnap.Core;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Jobs;
using UnityEngine.Rendering;

namespace CSnap.Client.Job;

public class TeamNodeInitSystem : Singleton<TeamNodeInitSystem>
{
	[BurstCompile]
	private struct InternalJob : IJobParallelForTransform
	{
		[ReadOnly]
		public NativeArray<VFXSpawnerTeamFlag> nodeTeamFlags;

		[ReadOnly]
		public NativeArray<VFXSpawnerTeamFlag> spawnerTeamFlags;

		[ReadOnly]
		public NativeArray<Vector3> originalPositions;

		[ReadOnly]
		public Vector3 invalidPosition;

		public void Execute(int index, TransformAccess transform)
		{
			bool flag = CheckNodeVisible(spawnerTeamFlags.get_Item(index), nodeTeamFlags.get_Item(index));
			transform.position = (flag ? originalPositions.get_Item(index) : invalidPosition);
		}

		private bool CheckNodeVisible(VFXSpawnerTeamFlag spawnerFlag, VFXSpawnerTeamFlag nodeFlag)
		{
			if (spawnerFlag == VFXSpawnerTeamFlag.Player && (nodeFlag & VFXSpawnerTeamFlag.Player) == 0)
			{
				return false;
			}
			if (spawnerFlag == VFXSpawnerTeamFlag.Teammate && (nodeFlag & VFXSpawnerTeamFlag.Teammate) == 0)
			{
				return false;
			}
			if (spawnerFlag == VFXSpawnerTeamFlag.Enemy && (nodeFlag & VFXSpawnerTeamFlag.Enemy) == 0)
			{
				return false;
			}
			return true;
		}
	}

	private InternalJob _job;

	private JobHandle _jobHandle;

	private int _count;

	private int _curCapacity = 128;

	private NativeArray<VFXSpawnerTeamFlag> _nodeTeamFlags;

	private NativeArray<VFXSpawnerTeamFlag> _spawnerTeamFlags;

	private NativeArray<Vector3> _originalPositions;

	private TransformAccessArray _transformAccessArray;

	private static readonly Vector3 INVALID_POSITION = new Vector3(-5000f, -5000f, -5000f);

	public void Init()
	{
		_nodeTeamFlags = new NativeArray<VFXSpawnerTeamFlag>(_curCapacity, Allocator.Persistent);
		_spawnerTeamFlags = new NativeArray<VFXSpawnerTeamFlag>(_curCapacity, Allocator.Persistent);
		_originalPositions = new NativeArray<Vector3>(_curCapacity, Allocator.Persistent);
		_transformAccessArray = new TransformAccessArray(_curCapacity);
	}

	public void Dispose()
	{
		_jobHandle.Complete();
		if (_nodeTeamFlags.IsCreated)
		{
			_nodeTeamFlags.Dispose();
		}
		if (_spawnerTeamFlags.IsCreated)
		{
			_spawnerTeamFlags.Dispose();
		}
		if (_originalPositions.IsCreated)
		{
			_originalPositions.Dispose();
		}
		_transformAccessArray.Dispose();
	}

	public void Register(Transform transform, VFXSpawnerTeamFlag nodeTeamFlag, VFXSpawnerTeamFlag spawnerTeamFlag)
	{
		if (_count >= _curCapacity)
		{
			_curCapacity = (int)((float)_curCapacity * 1.5f);
			_transformAccessArray.ResizeArray(_curCapacity);
			ArrayExtensions.ResizeArray(ref _nodeTeamFlags, _curCapacity);
			ArrayExtensions.ResizeArray(ref _spawnerTeamFlags, _curCapacity);
			ArrayExtensions.ResizeArray(ref _originalPositions, _curCapacity);
			Debug.LogWarning($"Resize capacity: {_curCapacity}");
		}
		int index = _count++;
		_nodeTeamFlags.set_Item(index, nodeTeamFlag);
		_spawnerTeamFlags.set_Item(index, spawnerTeamFlag);
		_originalPositions.set_Item(index, transform.position);
		_transformAccessArray.Add(transform);
	}

	public void ScheduleJob()
	{
		if (_count != 0)
		{
			_job = new InternalJob
			{
				nodeTeamFlags = _nodeTeamFlags,
				spawnerTeamFlags = _spawnerTeamFlags,
				originalPositions = _originalPositions,
				invalidPosition = INVALID_POSITION
			};
			_jobHandle = _job.Schedule(_transformAccessArray);
			_jobHandle.Complete();
			Clear();
		}
	}

	private void Clear()
	{
		_count = 0;
		_transformAccessArray.SetTransforms(Array.Empty<Transform>());
	}
}
