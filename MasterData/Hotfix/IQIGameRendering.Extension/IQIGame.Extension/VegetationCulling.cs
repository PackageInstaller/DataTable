using System;
using System.Threading;
using IQIGame.Rendering;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

namespace IQIGame.Extension;

public sealed class VegetationCulling : IDisposable
{
	[BurstCompile]
	public struct GridCullingFilterJob : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<Vector4> cullingPlanes;

		[ReadOnly]
		public NativeKeyValueArrays<VegetationGridKey, UnsafeList<float3x3>> gridMap;

		[ReadOnly]
		public NativeHashMap<VegetationGridKey, VegetationBlock.VegetationGridBounds> gridBoundsMap;

		[WriteOnly]
		public NativeArray<int> cullingResult;

		[NativeDisableParallelForRestriction]
		public NativeArray<int> filterCounter;

		public void Execute(int index)
		{
			VegetationGridKey key = gridMap.Keys.get_Item(index);
			if (!gridBoundsMap.TryGetValue(key, out var item))
			{
				AddPoints(index);
			}
			else if (IsBoundsInsideFrustum(item.Min, item.Max))
			{
				AddPoints(index);
			}
			else
			{
				cullingResult.set_Item(index, 0);
			}
		}

		private unsafe void AddPoints(int index)
		{
			int length = gridMap.Values.get_Item(index).Length;
			cullingResult.set_Item(index, length);
			int* unsafePtr = (int*)filterCounter.GetUnsafePtr();
			Interlocked.Add(ref *unsafePtr, length);
		}

		private bool IsBoundsInsideFrustum(float3 min, float3 max)
		{
			for (int i = 0; i < cullingPlanes.Length; i++)
			{
				Vector4 vector = cullingPlanes.get_Item(i);
				float3 x = new float3(vector.x, vector.y, vector.z);
				float3 y = new float3((x.x >= 0f) ? max.x : min.x, (x.y >= 0f) ? max.y : min.y, (x.z >= 0f) ? max.z : min.z);
				if (math.dot(x, y) + vector.w < 0f)
				{
					return false;
				}
			}
			return true;
		}
	}

	private const int MinParallelGridCount = 64;

	private ComputeBuffer pointsBuffer;

	private ComputeBuffer cullingBuffer;

	private ComputeBuffer argsBuffer;

	private NativeArray<int> cachedCullingResult;

	private NativeArray<Vector4> cachedCullingPlanes;

	private NativeArray<int> filterCounter;

	public int GridCulling(Vector4[] cullingPlanes, NativeKeyValueArrays<VegetationGridKey, UnsafeList<float3x3>> gridMap, NativeHashMap<VegetationGridKey, VegetationBlock.VegetationGridBounds> gridBoundsMap, out NativeArray<int> cullingResult)
	{
		EnsureNativeArray(ref cachedCullingResult, gridMap.Length);
		EnsureNativeArray(ref cachedCullingPlanes, cullingPlanes?.Length ?? 0);
		EnsureNativeArray(ref filterCounter, 1);
		for (int i = 0; i < cachedCullingPlanes.Length; i++)
		{
			cachedCullingPlanes.set_Item(i, cullingPlanes[i]);
		}
		filterCounter.set_Item(0, 0);
		cullingResult = cachedCullingResult;
		GridCullingFilterJob jobData = new GridCullingFilterJob
		{
			cullingPlanes = cachedCullingPlanes,
			gridMap = gridMap,
			gridBoundsMap = gridBoundsMap,
			cullingResult = cullingResult,
			filterCounter = filterCounter
		};
		if (gridMap.Length < 64)
		{
			for (int j = 0; j < gridMap.Length; j++)
			{
				jobData.Execute(j);
			}
		}
		else
		{
			jobData.Schedule(gridMap.Length, 64).Complete();
		}
		return filterCounter.get_Item(0);
	}

	private static void EnsureNativeArray<T>(ref NativeArray<T> array, int length) where T : struct
	{
		if (!array.IsCreated || array.Length != length)
		{
			if (array.IsCreated)
			{
				array.Dispose();
			}
			array = new NativeArray<T>(length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		}
	}

	public void Dispose()
	{
		if (cachedCullingResult.IsCreated)
		{
			cachedCullingResult.Dispose();
		}
		if (cachedCullingPlanes.IsCreated)
		{
			cachedCullingPlanes.Dispose();
		}
		if (filterCounter.IsCreated)
		{
			filterCounter.Dispose();
		}
	}

	public void SetupBuffers(ComputeBuffer pBuffer, ComputeBuffer cBuffer, ComputeBuffer aBuffer)
	{
		pointsBuffer = pBuffer;
		cullingBuffer = cBuffer;
		argsBuffer = aBuffer;
	}

	public void Culling(CommandBuffer cmd, ComputeShader cullingCS, Vector4[] cullingPlanes, int dataCount)
	{
		if (cmd != null && !(cullingCS == null))
		{
			int kernelIndex = cullingCS.FindKernel(GameRender.ComputeShaderKeys.CullingMain);
			cmd.SetBufferCounterValue(cullingBuffer, 0u);
			cmd.SetComputeIntParam(cullingCS, GameRender.ComputeShaderKeys.VegetationZCulling, 0);
			cmd.SetComputeIntParam(cullingCS, GameRender.ComputeShaderKeys.VegetationMaxPointsCount, dataCount);
			cmd.SetComputeBufferParam(cullingCS, kernelIndex, GameRender.ComputeShaderKeys.VegetationPointsBuffer, pointsBuffer);
			cmd.SetComputeBufferParam(cullingCS, kernelIndex, GameRender.ComputeShaderKeys.VegetationPointsCulling, cullingBuffer);
			cmd.SetComputeVectorArrayParam(cullingCS, GameRender.ComputeShaderKeys.VegetationCullingPlanes, cullingPlanes);
			int threadGroupsX = Mathf.Max(1, (dataCount + 511) / 512);
			cmd.DispatchCompute(cullingCS, kernelIndex, threadGroupsX, 1, 1);
			cmd.CopyCounterValue(cullingBuffer, argsBuffer, 4u);
		}
	}
}
