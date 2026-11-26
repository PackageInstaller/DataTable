using System;
using AzurEngine.Streaming.Utils;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

namespace AzurEngine.Streaming.BRG.WP;

public class CellBrgRenderer : IDisposable
{
	private BatchRendererGroup _brg;

	private BatchID _batchId;

	private CellBrgDispatcher _dispatcher;

	private GraphicsBuffer _gpuBuffer;

	private NativeArray<float4> _sysMemBuffer;

	private int _maxInstanceCount;

	private int _alignedGpuBufferByteSize;

	private bool _gpuBufferValid;

	private NativeArray<int> _persistentBufferSlots;

	private int _persistentTotalInstCount;

	private NativeHashMap<int, BatchMeshID> _batchMeshIds;

	private NativeHashMap<int, BatchMaterialID> _batchMatIds;

	private readonly int _objectToWorldID = Shader.PropertyToID("unity_ObjectToWorld");

	private readonly int _worldToObjectID = Shader.PropertyToID("unity_WorldToObject");

	private const int kPackedMatrixSize = 48;

	private bool _enable;

	private bool _initialized;

	public void Init(CellBrgDispatcher dispatcher)
	{
		_dispatcher = dispatcher;
		_brg = new BatchRendererGroup(OnPerformCulling, IntPtr.Zero);
		_brg.SetEnabledViewTypes(new BatchCullingViewType[2]
		{
			BatchCullingViewType.Camera,
			BatchCullingViewType.Light
		});
		_brg.SetGlobalBounds(new Bounds(Vector3.zero, new Vector3(1048576f, 1048576f, 1048576f)));
		_batchMeshIds = new NativeHashMap<int, BatchMeshID>(64, Allocator.Persistent);
		_batchMatIds = new NativeHashMap<int, BatchMaterialID>(64, Allocator.Persistent);
		_enable = true;
		_initialized = true;
	}

	public void SetEnable(bool enable)
	{
		_enable = enable;
	}

	public void Dispose()
	{
		if (!_initialized)
		{
			return;
		}
		_initialized = false;
		if (_batchMatIds.IsCreated)
		{
			foreach (KVPair<int, BatchMaterialID> batchMatId in _batchMatIds)
			{
				try
				{
					_brg?.UnregisterMaterial(batchMatId.Value);
				}
				catch (Exception)
				{
				}
			}
			_batchMatIds.Dispose();
		}
		if (_batchMeshIds.IsCreated)
		{
			foreach (KVPair<int, BatchMeshID> batchMeshId in _batchMeshIds)
			{
				try
				{
					_brg?.UnregisterMesh(batchMeshId.Value);
				}
				catch (Exception)
				{
				}
			}
			_batchMeshIds.Dispose();
		}
		if (_brg != null)
		{
			if (_batchId.value != 0)
			{
				try
				{
					_brg.RemoveBatch(_batchId);
				}
				catch (Exception)
				{
				}
			}
			try
			{
				_brg.Dispose();
			}
			catch (Exception)
			{
			}
			_brg = null;
		}
		if (_gpuBuffer != null && _gpuBuffer.IsValid())
		{
			_gpuBuffer.Dispose();
			_gpuBuffer = null;
		}
		if (_sysMemBuffer.IsCreated)
		{
			_sysMemBuffer.Dispose();
		}
		UnityContainerUtils.SafeDispose(ref _persistentBufferSlots);
		_gpuBufferValid = false;
	}

	public void RegisterMesh(int meshId, Mesh mesh)
	{
		if (!_batchMeshIds.ContainsKey(meshId))
		{
			_batchMeshIds.set_Item(meshId, _brg.RegisterMesh(mesh));
		}
	}

	public void RegisterMat(int matId, Material mat)
	{
		if (!_batchMatIds.ContainsKey(matId))
		{
			_batchMatIds.set_Item(matId, _brg.RegisterMaterial(mat));
		}
	}

	public void UnregisterMesh(int meshId)
	{
		if (_batchMeshIds.ContainsKey(meshId))
		{
			_brg.UnregisterMesh(_batchMeshIds.get_Item(meshId));
			_batchMeshIds.Remove(meshId);
		}
	}

	public void UnregisterMat(int matId)
	{
		if (_batchMatIds.ContainsKey(matId))
		{
			_brg.UnregisterMaterial(_batchMatIds.get_Item(matId));
			_batchMatIds.Remove(matId);
		}
	}

	private void EnsureBufferCapacity(int instanceCount)
	{
		if (instanceCount > 0 && (instanceCount > _maxInstanceCount || !_gpuBufferValid))
		{
			_maxInstanceCount = instanceCount;
			int num = (48 * _maxInstanceCount + 15) & -16;
			int num2 = (48 * _maxInstanceCount + 15) & -16;
			_alignedGpuBufferByteSize = num + num2;
			if (_batchId.value != 0)
			{
				_brg.RemoveBatch(_batchId);
				_batchId = default;
			}
			if (_gpuBuffer != null && _gpuBuffer.IsValid())
			{
				_gpuBuffer.Dispose();
			}
			if (_sysMemBuffer.IsCreated)
			{
				_sysMemBuffer.Dispose();
			}
			int count = _alignedGpuBufferByteSize / 4;
			_gpuBuffer = new GraphicsBuffer(GraphicsBuffer.Target.Raw, GraphicsBuffer.UsageFlags.LockBufferForWrite, count, 4);
			_sysMemBuffer = new NativeArray<float4>(_alignedGpuBufferByteSize / 16, Allocator.Persistent);
			NativeArray<MetadataValue> batchMetadata = new NativeArray<MetadataValue>(2, Allocator.Temp, NativeArrayOptions.UninitializedMemory);
			batchMetadata.set_Item(0, BRGUtility.CreateMetadataValue(_objectToWorldID, 0, isPerInstance: true));
			batchMetadata.set_Item(1, BRGUtility.CreateMetadataValue(_worldToObjectID, num, isPerInstance: true));
			_batchId = _brg.AddBatch(batchMetadata, _gpuBuffer.bufferHandle, 0u, 0u);
			batchMetadata.Dispose();
			_gpuBufferValid = true;
		}
	}

	public void RebuildBufferAndSlots(NativeArray<InstObjTransform> flatTransform, int totalInstCount)
	{
		_persistentTotalInstCount = totalInstCount;
		if (totalInstCount == 0)
		{
			UnityContainerUtils.SafeDispose(ref _persistentBufferSlots);
			return;
		}
		EnsureBufferCapacity(totalInstCount);
		UnityContainerUtils.SafeDispose(ref _persistentBufferSlots);
		_persistentBufferSlots = new NativeArray<int>(totalInstCount, Allocator.Persistent);
		for (int i = 0; i < totalInstCount; i++)
		{
			_persistentBufferSlots.set_Item(i, i);
		}
		int num = ((48 * _maxInstanceCount + 15) & -16) / 16;
		for (int j = 0; j < totalInstCount; j++)
		{
			PackedMatrix trs = flatTransform.get_Item(j).trs;
			int num2 = j;
			_sysMemBuffer.set_Item(num2 * 3, new float4(trs.c0x, trs.c0y, trs.c0z, trs.c1x));
			_sysMemBuffer.set_Item(num2 * 3 + 1, new float4(trs.c1y, trs.c1z, trs.c2x, trs.c2y));
			_sysMemBuffer.set_Item(num2 * 3 + 2, new float4(trs.c2z, trs.c3x, trs.c3y, trs.c3z));
			PackedMatrix inverse = trs.GetInverse();
			_sysMemBuffer.set_Item(num + num2 * 3, new float4(inverse.c0x, inverse.c0y, inverse.c0z, inverse.c1x));
			_sysMemBuffer.set_Item(num + num2 * 3 + 1, new float4(inverse.c1y, inverse.c1z, inverse.c2x, inverse.c2y));
			_sysMemBuffer.set_Item(num + num2 * 3 + 2, new float4(inverse.c2z, inverse.c3x, inverse.c3y, inverse.c3z));
		}
		int num3 = _alignedGpuBufferByteSize / 4;
		NativeArray<float> dst = _gpuBuffer.LockBufferForWrite<float>(0, num3);
		NativeArray<float> src = _sysMemBuffer.Reinterpret<float>(16);
		NativeArray<float>.Copy(src, 0, dst, 0, math.min(src.Length, num3));
		_gpuBuffer.UnlockBufferAfterWrite<float>(num3);
	}

	private JobHandle OnPerformCulling(BatchRendererGroup rendererGroup, BatchCullingContext cullingContext, BatchCullingOutput cullingOutput, IntPtr userContext)
	{
		if (!_enable || _dispatcher == null)
		{
			return default;
		}
		bool flag = cullingContext.viewType == BatchCullingViewType.Light;
		if (flag && !LoaderConfigs.BrgShadow)
		{
			return default;
		}
		_dispatcher.GetPersistentRenderData(out var culling, out var lod, out var meta, out var _, out var currentLod, out var lodData, out var lodIdx, out var subRen, out var subRenIdx, out var totalInstCount);
		if (totalInstCount == 0 || !culling.IsCreated)
		{
			return default;
		}
		if (!_persistentBufferSlots.IsCreated || _persistentTotalInstCount == 0)
		{
			return default;
		}
		int num = ((!flag) ? 1 : cullingContext.cullingSplits.Length);
		NativeArray<int> splitCounts = new NativeArray<int>(math.max(num, 1), Allocator.TempJob);
		if (flag)
		{
			if (num > 0)
			{
				for (int i = 0; i < num; i++)
				{
					splitCounts.set_Item(i, cullingContext.cullingSplits.get_Item(i).cullingPlaneCount);
				}
			}
			else
			{
				splitCounts.set_Item(0, cullingContext.cullingPlanes.Length);
			}
		}
		NativeList<CellVisibleInstance> visibleInstances = new NativeList<CellVisibleInstance>(totalInstCount, Allocator.TempJob);
		JobHandle dependsOn = IJobParallelForExtensions.Schedule(new CellFrustumCullJob
		{
			culling = culling,
			currentLod = currentLod,
			frustumPlanes = cullingContext.cullingPlanes,
			splitCounts = splitCounts,
			light = flag,
			visibleInstancesWriter = visibleInstances.AsParallelWriter()
		}, totalInstCount, 64);
		NativeHashMap<int, int> registeredMeshIds = new NativeHashMap<int, int>(_batchMeshIds.Count, Allocator.TempJob);
		NativeHashMap<int, int> registeredMatIds = new NativeHashMap<int, int>(_batchMatIds.Count, Allocator.TempJob);
		foreach (KVPair<int, BatchMeshID> batchMeshId in _batchMeshIds)
		{
			registeredMeshIds.set_Item(batchMeshId.Key, 0);
		}
		foreach (KVPair<int, BatchMaterialID> batchMatId in _batchMatIds)
		{
			registeredMatIds.set_Item(batchMatId.Key, 0);
		}
		NativeList<CellDrawGroupKey> drawKeys = new NativeList<CellDrawGroupKey>(64, Allocator.TempJob);
		NativeList<int> drawGroupVisibleStart = new NativeList<int>(64, Allocator.TempJob);
		NativeList<int> drawGroupVisibleCount = new NativeList<int>(64, Allocator.TempJob);
		NativeList<int> nativeList = new NativeList<int>(totalInstCount, Allocator.TempJob);
		JobHandle dependsOn2 = new CellBuildDrawCommandsJob
		{
			visibleInstances = visibleInstances,
			culling = culling,
			lod = lod,
			meta = meta,
			currentLod = currentLod,
			lodDataList = lodData,
			lodDataIndexer = lodIdx,
			subRendererDataList = subRen,
			subRendererDataIndexer = subRenIdx,
			registeredMeshIds = registeredMeshIds,
			registeredMatIds = registeredMatIds,
			flatToBufferSlot = _persistentBufferSlots,
			drawKeys = drawKeys,
			drawGroupVisibleStart = drawGroupVisibleStart,
			drawGroupVisibleCount = drawGroupVisibleCount,
			visibleIndicesOutput = nativeList
		}.Schedule(dependsOn);
		JobHandle jobHandle = new CellCullingOutputJob
		{
			drawKeys = drawKeys,
			drawGroupVisibleStart = drawGroupVisibleStart,
			drawGroupVisibleCount = drawGroupVisibleCount,
			visibleInstances = nativeList,
			batchMeshIds = _batchMeshIds,
			batchMatIds = _batchMatIds,
			batchID = _batchId,
			cullingOutput = cullingOutput
		}.Schedule(dependsOn2);
		visibleInstances.Dispose(jobHandle);
		splitCounts.Dispose(jobHandle);
		registeredMeshIds.Dispose(jobHandle);
		registeredMatIds.Dispose(jobHandle);
		drawKeys.Dispose(jobHandle);
		drawGroupVisibleStart.Dispose(jobHandle);
		drawGroupVisibleCount.Dispose(jobHandle);
		nativeList.Dispose(jobHandle);
		return jobHandle;
	}
}
