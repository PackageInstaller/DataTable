using System.Collections.Generic;
using CSnap.Core;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

namespace CSnap.Client.Job;

public class BulletSpeedUpdateSystem : Singleton<BulletSpeedUpdateSystem>
{
	[BurstCompile]
	private struct InternalJob : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<float> startPointSpeedSamples;

		[ReadOnly]
		public NativeArray<float> endPointSpeedSamples;

		[ReadOnly]
		public NativeArray<float> targetDistances;

		[ReadOnly]
		public NativeArray<float> totalTimes;

		[ReadOnly]
		public NativeArray<float3> directions;

		[ReadOnly]
		public NativeArray<int> updateFlags;

		[ReadOnly]
		public float deltaTime;

		public NativeArray<float> passTimes;

		public NativeArray<float> curStartPointDistances;

		public NativeArray<float> curEndPointDistances;

		public NativeArray<float3> curStartPointPositions;

		public NativeArray<float3> curEndPointPositions;

		public NativeArray<bool> completeFlags;

		public void Execute(int index)
		{
			if (completeFlags.get_Item(index))
			{
				return;
			}
			float num = ((passTimes.get_Item(index) + deltaTime > totalTimes.get_Item(index)) ? (totalTimes.get_Item(index) - passTimes.get_Item(index)) : deltaTime);
			passTimes.get_Item(index) += num;
			float num2 = (math.clamp(passTimes.get_Item(index) / totalTimes.get_Item(index), 0f, 1f) + (float)index) * 15f;
			int num3 = (int)num2;
			float num4 = num2 - (float)num3;
			bool flag = true;
			bool flag2 = true;
			if ((updateFlags.get_Item(index) & 1) != 0)
			{
				float num5 = startPointSpeedSamples.get_Item(index);
				if (index < startPointSpeedSamples.Length - 1 && num4 > 0f)
				{
					num5 = math.lerp(startPointSpeedSamples.get_Item(index), startPointSpeedSamples.get_Item(index + 1), num4);
				}
				float num6 = curStartPointDistances.get_Item(index);
				float num7 = targetDistances.get_Item(index);
				float3 float5 = directions.get_Item(index);
				float num8 = math.min(num5 * num, num7 - num6);
				curStartPointDistances.get_Item(index) += num8;
				curStartPointPositions.get_Item(index) += float5 * num8;
				flag = curStartPointDistances.get_Item(index) >= targetDistances.get_Item(index);
			}
			if ((updateFlags.get_Item(index) & 2) != 0)
			{
				float num9 = endPointSpeedSamples.get_Item(index);
				if (index < endPointSpeedSamples.Length - 1 && num4 > 0f)
				{
					num9 = math.lerp(endPointSpeedSamples.get_Item(index), endPointSpeedSamples.get_Item(index + 1), num4);
				}
				float num10 = curEndPointDistances.get_Item(index);
				float num11 = targetDistances.get_Item(index);
				float3 float6 = directions.get_Item(index);
				float num12 = math.min(num9 * num, num11 - num10);
				curEndPointDistances.get_Item(index) += num12;
				curEndPointPositions.get_Item(index) += float6 * num12;
				flag2 = curEndPointDistances.get_Item(index) >= targetDistances.get_Item(index);
			}
			if (passTimes.get_Item(index) >= totalTimes.get_Item(index) || (flag & flag2))
			{
				completeFlags.set_Item(index, true);
			}
		}
	}

	private const int SAMPLES_PER_CURVE = 15;

	private InternalJob _job;

	private JobHandle _jobHandle;

	private int _count;

	private int _curCapacity = 128;

	private NativeArray<float> _startPointSpeedSamples;

	private NativeArray<float> _endPointSpeedSamples;

	private NativeArray<float> _targetDistances;

	private NativeArray<float> _totalTimes;

	private NativeArray<float3> _directions;

	private NativeArray<float> _passTimes;

	private NativeArray<float> _curStartPointDistances;

	private NativeArray<float> _curEndPointDistances;

	private NativeArray<float3> _curStartPointPositions;

	private NativeArray<float3> _curEndPointPositions;

	private NativeArray<int> _updateFlags;

	private NativeArray<bool> _completeFlags;

	private List<LineRenderer> _lineRenderers;

	private List<IVFXJobItem> _jobItems;

	public void Init()
	{
		_startPointSpeedSamples = new NativeArray<float>(_curCapacity * 15, Allocator.Persistent);
		_endPointSpeedSamples = new NativeArray<float>(_curCapacity * 15, Allocator.Persistent);
		_targetDistances = new NativeArray<float>(_curCapacity, Allocator.Persistent);
		_totalTimes = new NativeArray<float>(_curCapacity, Allocator.Persistent);
		_directions = new NativeArray<float3>(_curCapacity, Allocator.Persistent);
		_passTimes = new NativeArray<float>(_curCapacity, Allocator.Persistent);
		_curStartPointDistances = new NativeArray<float>(_curCapacity, Allocator.Persistent);
		_curEndPointDistances = new NativeArray<float>(_curCapacity, Allocator.Persistent);
		_curStartPointPositions = new NativeArray<float3>(_curCapacity, Allocator.Persistent);
		_curEndPointPositions = new NativeArray<float3>(_curCapacity, Allocator.Persistent);
		_completeFlags = new NativeArray<bool>(_curCapacity, Allocator.Persistent);
		_updateFlags = new NativeArray<int>(_curCapacity, Allocator.Persistent);
		_lineRenderers = new List<LineRenderer>(_curCapacity);
		_jobItems = new List<IVFXJobItem>(_curCapacity);
	}

	public void Dispose()
	{
		_jobHandle.Complete();
		if (_startPointSpeedSamples.IsCreated)
		{
			_startPointSpeedSamples.Dispose();
		}
		if (_endPointSpeedSamples.IsCreated)
		{
			_endPointSpeedSamples.Dispose();
		}
		if (_targetDistances.IsCreated)
		{
			_targetDistances.Dispose();
		}
		if (_totalTimes.IsCreated)
		{
			_totalTimes.Dispose();
		}
		if (_directions.IsCreated)
		{
			_directions.Dispose();
		}
		if (_passTimes.IsCreated)
		{
			_passTimes.Dispose();
		}
		if (_curStartPointDistances.IsCreated)
		{
			_curStartPointDistances.Dispose();
		}
		if (_curEndPointDistances.IsCreated)
		{
			_curEndPointDistances.Dispose();
		}
		if (_curStartPointPositions.IsCreated)
		{
			_curStartPointPositions.Dispose();
		}
		if (_curEndPointPositions.IsCreated)
		{
			_curEndPointPositions.Dispose();
		}
		if (_updateFlags.IsCreated)
		{
			_updateFlags.Dispose();
		}
		if (_completeFlags.IsCreated)
		{
			_completeFlags.Dispose();
		}
	}

	public void Register(IVFXJobItem item, LineRenderer targetLineRenderer, int updateFlag, float3 position, AnimationCurve startPointAnimCurve, float startPointMultiplier, AnimationCurve endPointAnimCurve, float endPointMultiplier, float targetDistance, float totalTime, float3 direction)
	{
		if (item.JobIndex >= 0)
		{
			return;
		}
		NativeArray<float> startPointAnimCurveSamples = new NativeArray<float>(15, Allocator.Temp);
		NativeArray<float> endPointAnimCurveSamples = new NativeArray<float>(15, Allocator.Temp);
		for (int i = 0; i < 15; i++)
		{
			float time = (float)i * (1f / 15f);
			if ((updateFlag & 1) != 0)
			{
				startPointAnimCurveSamples.set_Item(i, startPointAnimCurve.Evaluate(time) * startPointMultiplier);
			}
			if ((updateFlag & 2) != 0)
			{
				endPointAnimCurveSamples.set_Item(i, endPointAnimCurve.Evaluate(time) * endPointMultiplier);
			}
		}
		Register(item, targetLineRenderer, updateFlag, position, startPointAnimCurveSamples, endPointAnimCurveSamples, targetDistance, totalTime, direction);
	}

	private void Register(IVFXJobItem item, LineRenderer targetLineRenderer, int updateFlag, float3 position, NativeArray<float> startPointAnimCurveSamples, NativeArray<float> endPointAnimCurveSamples, float targetDistance, float totalTime, float3 direction)
	{
		if (item.JobIndex < 0)
		{
			Debug.Log($"Register BulletSpeedUpdateSystem count: {_count}");
			if (_count >= _curCapacity)
			{
				_curCapacity = (int)((float)_curCapacity * 1.5f);
				ArrayExtensions.ResizeArray(ref _startPointSpeedSamples, _curCapacity * 15);
				ArrayExtensions.ResizeArray(ref _endPointSpeedSamples, _curCapacity * 15);
				ArrayExtensions.ResizeArray(ref _curStartPointDistances, _curCapacity);
				ArrayExtensions.ResizeArray(ref _curEndPointDistances, _curCapacity);
				ArrayExtensions.ResizeArray(ref _curStartPointPositions, _curCapacity);
				ArrayExtensions.ResizeArray(ref _curEndPointPositions, _curCapacity);
				ArrayExtensions.ResizeArray(ref _targetDistances, _curCapacity);
				ArrayExtensions.ResizeArray(ref _totalTimes, _curCapacity);
				ArrayExtensions.ResizeArray(ref _directions, _curCapacity);
				ArrayExtensions.ResizeArray(ref _passTimes, _curCapacity);
				ArrayExtensions.ResizeArray(ref _updateFlags, _curCapacity);
				ArrayExtensions.ResizeArray(ref _completeFlags, _curCapacity);
				Debug.LogWarning($"Resize capacity: {_curCapacity}");
			}
			int num = (item.JobIndex = _count++);
			_jobItems.Add(item);
			_lineRenderers.Add(targetLineRenderer);
			if ((updateFlag & 1) != 0)
			{
				NativeArray<float>.Copy(startPointAnimCurveSamples, 0, _startPointSpeedSamples, num * 15, 15);
			}
			if ((updateFlag & 2) != 0)
			{
				NativeArray<float>.Copy(endPointAnimCurveSamples, 0, _endPointSpeedSamples, num * 15, 15);
			}
			_targetDistances.set_Item(num, targetDistance);
			_totalTimes.set_Item(num, totalTime);
			_directions.set_Item(num, direction);
			_curStartPointDistances.set_Item(num, 0f);
			_curEndPointDistances.set_Item(num, 0f);
			_curStartPointPositions.set_Item(num, position);
			_curEndPointPositions.set_Item(num, position);
			_passTimes.set_Item(num, 0f);
			_updateFlags.set_Item(num, updateFlag);
			_completeFlags.set_Item(num, false);
		}
	}

	public void Unregister(IVFXJobItem item)
	{
		if (item.JobIndex < 0)
		{
			return;
		}
		_count--;
		int count = _count;
		int jobIndex = item.JobIndex;
		item.JobIndex = -1;
		if (jobIndex != count)
		{
			_lineRenderers.set_Item(jobIndex, _lineRenderers.get_Item(count));
			_jobItems.set_Item(jobIndex, _jobItems.get_Item(count));
			_jobItems.get_Item(jobIndex).JobIndex = jobIndex;
			int num = _updateFlags.get_Item(jobIndex);
			if ((num & 1) != 0)
			{
				NativeArray<float>.Copy(_startPointSpeedSamples, count * 15, _startPointSpeedSamples, jobIndex * 15, 15);
			}
			if ((num & 2) != 0)
			{
				NativeArray<float>.Copy(_endPointSpeedSamples, count * 15, _endPointSpeedSamples, jobIndex * 15, 15);
			}
			_targetDistances.set_Item(jobIndex, _targetDistances.get_Item(count));
			_curStartPointDistances.set_Item(jobIndex, _curStartPointDistances.get_Item(count));
			_curEndPointDistances.set_Item(jobIndex, _curEndPointDistances.get_Item(count));
			_curStartPointPositions.set_Item(jobIndex, _curStartPointPositions.get_Item(count));
			_curEndPointPositions.set_Item(jobIndex, _curEndPointPositions.get_Item(count));
			_totalTimes.set_Item(jobIndex, _totalTimes.get_Item(count));
			_directions.set_Item(jobIndex, _directions.get_Item(count));
			_passTimes.set_Item(jobIndex, _passTimes.get_Item(count));
			_updateFlags.set_Item(jobIndex, _updateFlags.get_Item(count));
			_completeFlags.set_Item(jobIndex, _completeFlags.get_Item(count));
		}
		_lineRenderers.RemoveAt(count);
		_jobItems.RemoveAt(count);
	}

	public void ScheduleJob(float deltaTime)
	{
		if (_count != 0)
		{
			_job = new InternalJob
			{
				startPointSpeedSamples = _startPointSpeedSamples,
				endPointSpeedSamples = _endPointSpeedSamples,
				curStartPointDistances = _curStartPointDistances,
				curEndPointDistances = _curEndPointDistances,
				curStartPointPositions = _curStartPointPositions,
				curEndPointPositions = _curEndPointPositions,
				targetDistances = _targetDistances,
				totalTimes = _totalTimes,
				directions = _directions,
				passTimes = _passTimes,
				updateFlags = _updateFlags,
				completeFlags = _completeFlags,
				deltaTime = deltaTime
			};
			_jobHandle = _job.Schedule(_count, 8);
			_jobHandle.Complete();
			PostProcess();
		}
	}

	private void PostProcess()
	{
		for (int num = _count - 1; num >= 0; num--)
		{
			if (_completeFlags.get_Item(num))
			{
				Unregister(_jobItems.get_Item(num));
			}
			else
			{
				LineRenderer lineRenderer = _lineRenderers.get_Item(num);
				float3 float5 = _curStartPointPositions.get_Item(num);
				float3 float6 = _curEndPointPositions.get_Item(num);
				lineRenderer.SetPosition(0, float5);
				lineRenderer.SetPosition(1, float6);
			}
		}
	}
}
