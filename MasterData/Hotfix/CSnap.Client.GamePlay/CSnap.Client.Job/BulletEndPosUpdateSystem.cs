using System.Collections.Generic;
using CSnap.Core;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;
using UnityEngine.Rendering;

namespace CSnap.Client.Job;

public class BulletEndPosUpdateSystem : Singleton<BulletEndPosUpdateSystem>
{
	[BurstCompile]
	private struct InternalJob : IJobParallelForTransform
	{
		[ReadOnly]
		public NativeArray<float3> startPositions;

		[ReadOnly]
		public NativeArray<float3> endPositions;

		[ReadOnly]
		public NativeArray<float> totalTimes;

		[ReadOnly]
		public float deltaTime;

		public NativeArray<float> passTimes;

		public void Execute(int index, TransformAccess transform)
		{
			passTimes.get_Item(index) += deltaTime;
			float t = ((totalTimes.get_Item(index) == 0f) ? 0f : (passTimes.get_Item(index) / totalTimes.get_Item(index)));
			float3 float5 = math.lerp(startPositions.get_Item(index), endPositions.get_Item(index), t);
			transform.position = float5;
		}
	}

	private InternalJob _job;

	private JobHandle _jobHandle;

	private int _count;

	private int _curCapacity = 128;

	private NativeArray<float3> _startPositions;

	private NativeArray<float3> _endPositions;

	private NativeArray<float> _totalTimes;

	private NativeArray<float> _passTimes;

	private TransformAccessArray _transformAccessArray;

	private List<IVFXJobItem> _jobItems;

	public void Init()
	{
		_startPositions = new NativeArray<float3>(_curCapacity, Allocator.Persistent);
		_endPositions = new NativeArray<float3>(_curCapacity, Allocator.Persistent);
		_totalTimes = new NativeArray<float>(_curCapacity, Allocator.Persistent);
		_passTimes = new NativeArray<float>(_curCapacity, Allocator.Persistent);
		_transformAccessArray = new TransformAccessArray(_curCapacity);
		_jobItems = new List<IVFXJobItem>(_curCapacity);
	}

	public void Dispose()
	{
		_jobHandle.Complete();
		if (_startPositions.IsCreated)
		{
			_startPositions.Dispose();
		}
		if (_endPositions.IsCreated)
		{
			_endPositions.Dispose();
		}
		if (_totalTimes.IsCreated)
		{
			_totalTimes.Dispose();
		}
		if (_passTimes.IsCreated)
		{
			_passTimes.Dispose();
		}
		_transformAccessArray.Dispose();
	}

	public void Register(IVFXJobItem item, float3 start, float3 end, float totalTime, Transform dstTransform)
	{
		if (item.JobIndex < 0)
		{
			if (_count >= _curCapacity)
			{
				_curCapacity = (int)((float)_curCapacity * 1.5f);
				_transformAccessArray.ResizeArray(_curCapacity);
				ArrayExtensions.ResizeArray(ref _startPositions, _curCapacity);
				ArrayExtensions.ResizeArray(ref _endPositions, _curCapacity);
				ArrayExtensions.ResizeArray(ref _totalTimes, _curCapacity);
				ArrayExtensions.ResizeArray(ref _passTimes, _curCapacity);
				Debug.LogWarning($"Resize capacity: {_curCapacity}");
			}
			int index = (item.JobIndex = _count++);
			_jobItems.Add(item);
			_startPositions.set_Item(index, start);
			_endPositions.set_Item(index, end);
			_totalTimes.set_Item(index, totalTime);
			_passTimes.set_Item(index, 0f);
			_transformAccessArray.Add(dstTransform);
		}
	}

	public void Unregister(IVFXJobItem item)
	{
		if (item.JobIndex >= 0)
		{
			_count--;
			int count = _count;
			int jobIndex = item.JobIndex;
			item.JobIndex = -1;
			if (jobIndex != count)
			{
				_startPositions.set_Item(jobIndex, _startPositions.get_Item(count));
				_endPositions.set_Item(jobIndex, _endPositions.get_Item(count));
				_totalTimes.set_Item(jobIndex, _totalTimes.get_Item(count));
				_passTimes.set_Item(jobIndex, _passTimes.get_Item(count));
				_jobItems.set_Item(jobIndex, _jobItems.get_Item(count));
			}
			_transformAccessArray.RemoveAtSwapBack(jobIndex);
			_jobItems.RemoveAt(count);
		}
	}

	public void ScheduleJob(float deltaTime)
	{
		if (_count != 0)
		{
			_job = new InternalJob
			{
				deltaTime = deltaTime,
				startPositions = _startPositions,
				endPositions = _endPositions,
				totalTimes = _totalTimes,
				passTimes = _passTimes
			};
			_jobHandle = _job.Schedule(_transformAccessArray);
			_jobHandle.Complete();
		}
	}
}
