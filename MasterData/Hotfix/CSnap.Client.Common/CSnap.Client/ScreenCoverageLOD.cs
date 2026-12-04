using System;
using System.Collections.Generic;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace CSnap.Client;

public class ScreenCoverageLOD : IDisposable
{
	[BurstCompile]
	private struct ComputeScreenCoverageJob : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<float3> positions;

		[ReadOnly]
		public NativeArray<float> radii;

		[ReadOnly]
		public float3 cameraPosition;

		[ReadOnly]
		public float3 cameraRight;

		[ReadOnly]
		public float4x4 worldToViewportMatrix;

		[ReadOnly]
		public float screenHeight;

		[WriteOnly]
		public NativeArray<float> coverages;

		public void Execute(int index)
		{
			float3 float5 = positions.get_Item(index);
			float num = radii.get_Item(index);
			for (int i = 0; i < 6; i++)
			{
				float4 frustumPlane = GetFrustumPlane(worldToViewportMatrix, i);
				if (math.dot(frustumPlane.xyz, float5) + frustumPlane.w < 0f - num)
				{
					coverages.set_Item(index, 0f);
					return;
				}
			}
			float4 float6 = math.mul(worldToViewportMatrix, new float4(float5, 1f));
			float6 /= float6.w;
			float3 xyz = float5 + cameraRight * num;
			float4 float7 = math.mul(worldToViewportMatrix, new float4(xyz, 1f));
			float7 /= float7.w;
			float value = math.clamp(math.distance(float6.xy, float7.xy) * 2f / screenHeight, 0f, 1f);
			coverages.set_Item(index, value);
		}

		private float4 GetFrustumPlane(float4x4 m, int side)
		{
			float4 x;
			switch (side)
			{
			case 0:
				x = m.c3 + m.c0;
				break;
			case 1:
				x = m.c3 - m.c0;
				break;
			case 2:
				x = m.c3 + m.c1;
				break;
			case 3:
				x = m.c3 - m.c1;
				break;
			case 4:
				x = m.c3 + m.c2;
				break;
			case 5:
				x = m.c3 - m.c2;
				break;
			default:
				return float4.zero;
			}
			return math.normalize(x);
		}
	}

	private NativeArray<float3> _positions;

	private NativeArray<float> _radii;

	private NativeArray<float> _coverages;

	private Dictionary<int, ICullingGroup> _id2Element;

	private Dictionary<int, int> _nativeIndex2Element;

	private Dictionary<int, int> _elementId2NativeIndex;

	private int _nativeCount;

	private List<int> _unInitList;

	private HashSet<int> _unInitLookup;

	private Dictionary<CullingGroupType, CullingGroupManager.CullingGroupConfig> _configs;

	public static NativeArray<T> Resize<T>(NativeArray<T> array, int newSize, Allocator allocator) where T : struct
	{
		NativeArray<T> nativeArray = new NativeArray<T>(newSize, allocator, NativeArrayOptions.UninitializedMemory);
		NativeArray<T>.Copy(array, nativeArray, math.min(array.Length, newSize));
		array.Dispose();
		return nativeArray;
	}

	public ScreenCoverageLOD(Dictionary<CullingGroupType, CullingGroupManager.CullingGroupConfig> configs, int nativeArrayLength = 64)
	{
		_configs = configs;
		_unInitList = new List<int>();
		_unInitLookup = new HashSet<int>();
		_id2Element = new Dictionary<int, ICullingGroup>(nativeArrayLength);
		_nativeIndex2Element = new Dictionary<int, int>(nativeArrayLength);
		_elementId2NativeIndex = new Dictionary<int, int>(nativeArrayLength);
		_positions = new NativeArray<float3>(nativeArrayLength, Allocator.Persistent);
		_radii = new NativeArray<float>(nativeArrayLength, Allocator.Persistent);
		_coverages = new NativeArray<float>(nativeArrayLength, Allocator.Persistent);
	}

	public void Dispose()
	{
		Cleanup();
		if (_positions.IsCreated)
		{
			_positions.Dispose();
		}
		if (_radii.IsCreated)
		{
			_radii.Dispose();
		}
		if (_coverages.IsCreated)
		{
			_coverages.Dispose();
		}
	}

	private void Cleanup()
	{
		_configs = null;
		_nativeCount = 0;
		_id2Element.Clear();
		_nativeIndex2Element.Clear();
		_elementId2NativeIndex.Clear();
		_unInitList.Clear();
		_unInitLookup.Clear();
	}

	public bool HasElement(int elementId)
	{
		return _id2Element.ContainsKey(elementId);
	}

	public void AddElement(ICullingGroup element)
	{
		int iD = element.ID;
		if (!_id2Element.ContainsKey(iD))
		{
			_id2Element.Add(iD, element);
			if (element.IsInitBoundingSphere)
			{
				AddInitElement(element);
			}
			else if (!_unInitLookup.Contains(iD))
			{
				_unInitList.Add(iD);
				_unInitLookup.Add(iD);
			}
		}
	}

	private void AddInitElement(ICullingGroup element)
	{
		if (element.BoundingSphereRadius > 0f)
		{
			if (_nativeCount > _positions.Length)
			{
				int newSize = _positions.Length * 2;
				_positions = Resize(_positions, newSize, Allocator.Persistent);
				_radii = Resize(_radii, newSize, Allocator.Persistent);
				_coverages = Resize(_coverages, newSize, Allocator.Persistent);
			}
			int num = _nativeCount++;
			_positions.set_Item(num, (float3)element.BoundingSpherePosition);
			_radii.set_Item(num, element.BoundingSphereRadius);
			int iD = element.ID;
			_nativeIndex2Element.Add(num, iD);
			_elementId2NativeIndex.Add(iD, num);
		}
	}

	public void RemoveElement(int elementId)
	{
		if (_nativeCount == 0 || !_id2Element.ContainsKey(elementId))
		{
			return;
		}
		_id2Element.Remove(elementId);
		int value;
		if (_unInitLookup.Contains(elementId))
		{
			_unInitList.Remove(elementId);
			_unInitLookup.Remove(elementId);
		}
		else if (_elementId2NativeIndex.TryGetValue(elementId, out value))
		{
			int num = _nativeCount - 1;
			if (num == value)
			{
				_elementId2NativeIndex.Remove(elementId);
				_nativeIndex2Element.Remove(value);
			}
			else
			{
				float3 value2 = _positions.get_Item(num);
				float value3 = _radii.get_Item(num);
				int num2 = _nativeIndex2Element.get_Item(num);
				_elementId2NativeIndex.set_Item(num2, value);
				_nativeIndex2Element.set_Item(value, num2);
				_elementId2NativeIndex.Remove(elementId);
				_nativeIndex2Element.Remove(num);
				_positions.set_Item(value, value2);
				_radii.set_Item(value, value3);
			}
			_nativeCount = Mathf.Max(0, _nativeCount - 1);
		}
	}

	public void OnUpdate()
	{
		PreProcess();
		Process(Camera.main);
		PostProcess();
	}

	private void PreProcess()
	{
		for (int num = _unInitList.Count - 1; num >= 0; num--)
		{
			int num2 = _unInitList.get_Item(num);
			if (_id2Element.TryGetValue(num2, out var value) && value.IsInitBoundingSphere)
			{
				_unInitList.RemoveAt(num);
				_unInitLookup.Remove(num2);
				AddInitElement(value);
			}
		}
		for (int i = 0; i < _nativeCount; i++)
		{
			if (_nativeIndex2Element.TryGetValue(i, out var value2) && _id2Element.TryGetValue(value2, out var value3) && value3 != null)
			{
				_positions.set_Item(i, (float3)value3.BoundingSpherePosition);
			}
		}
	}

	private void Process(Camera cam)
	{
		if (_nativeCount != 0)
		{
			new ComputeScreenCoverageJob
			{
				positions = _positions,
				radii = _radii,
				worldToViewportMatrix = cam.worldToCameraMatrix * cam.projectionMatrix,
				cameraPosition = cam.transform.position,
				cameraRight = cam.transform.right,
				screenHeight = Screen.height,
				coverages = _coverages
			}.Schedule(_nativeCount, 64).Complete();
		}
	}

	private void PostProcess()
	{
		for (int i = 0; i < _nativeCount; i++)
		{
			if (!_nativeIndex2Element.TryGetValue(i, out var value) || !_id2Element.TryGetValue(value, out var value2))
			{
				continue;
			}
			value2.CoverageRatio = _coverages.get_Item(i);
			if (_coverages.get_Item(i) == 0f)
			{
				value2.CullingGroupVisible = false;
				continue;
			}
			value2.CullingGroupVisible = true;
			if (!_configs.TryGetValue(value2.CullingGroupType, out var value3))
			{
				continue;
			}
			for (int j = 0; j < value3.screenFillRatios.Length; j++)
			{
				if (_coverages.get_Item(i) >= value3.screenFillRatios[j])
				{
					value2.CullingGroupLOD = j;
					break;
				}
			}
		}
	}
}
