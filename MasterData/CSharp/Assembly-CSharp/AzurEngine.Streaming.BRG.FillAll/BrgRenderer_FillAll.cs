using System;
using System.Collections.Generic;
using AzurEngine.Internal.BRG;
using AzurEngine.Internal.BRG.Static;
using AzurEngine.Streaming.AssetsLoader;
using AzurEngine.Streaming.Utils;
using TaggedAlloc;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

namespace AzurEngine.Streaming.BRG.FillAll;

public class BrgRenderer_FillAll : IBrgRenderer
{
	public enum GpuBufferModeType
	{
		Single,
		Triple
	}

	public enum BatchType
	{
		Static,
		Aoi
	}

	private struct StaticPropertyValueBuffer
	{
		public NativeArray<float> Values;

		public int ComponentCount;
	}

	public static GpuBufferModeType GpuBufferMode = GpuBufferModeType.Triple;

	private BatchRendererGroup _brg;

	private IBrgDispatcher _dispatcher;

	private int _alignedGPUBufferByteSize;

	private int _maxInstanceCount;

	private GraphicsBuffer _gpuPersistentInstanceData;

	private bool _useMultiBufferData;

	private GraphicsBuffer[] _gpuPersistentInstanceDatas;

	private int _currentGpuDataIndex = -1;

	private bool _gpuPersistentInstanceDataEnable;

	private NativeArray<float4> _sysMemBufferArr;

	private BatchID _batchID;

	private NativeHashMap<int, BatchMaterialID> _batchMatIds;

	private NativeHashMap<int, BatchMeshID> _batchMeshIds;

	private bool _enable;

	private int _mainCameraId;

	private int _uiCameraId;

	private int _planarReflectionCameraId;

	private NativeArray<InstObjTransform> _instObjTransform;

	private NativeArray<InstBufferIndex> _instBufferIndices;

	private readonly int _objectToWorldID = Shader.PropertyToID("unity_ObjectToWorld");

	private readonly int _worldToObjectID = Shader.PropertyToID("unity_WorldToObject");

	private readonly int _fadeClipID = Shader.PropertyToID("_FadeClip");

	private CullingId _mainCameraCullingId;

	private Camera _mainCamera;

	private NativeArray<Plane> _planesArr;

	private readonly Plane[] _planes = new Plane[6];

	private BrgRenderer_Cache _cache;

	private BrgRenderer_Cache _lightCache;

	public NativeList<PropertyInfo> staticProperties;

	private readonly Dictionary<int, StaticPropertyValueBuffer> _staticPropertyValueBuffers = new Dictionary<int, StaticPropertyValueBuffer>();

	private BrgCallBack _brgCallBack = new BrgCallBack();

	private bool _needToSetBuffer;

	public bool bufferIsLocking;

	private NativeArray<float> _lockedGpuBuffer;

	private bool _gpuBufferLocked;

	private int _lastFlushFrame = -1;

	private NativeList<int> _sceneViewCameraIds = NativeTagFactory.CreateList<int>(Allocator.Persistent, "BrgRenderer_FillAll");

	public static bool UseDoubleCacheForGPUData => GpuBufferMode != GpuBufferModeType.Single;

	public void InitBrg(IBrgDispatcher dispatcher, NativeArray<InstObjTransform> instObjTransform)
	{
		AddPropertyLayout();
		_mainCamera = Camera.main;
		_mainCameraId = _mainCamera.GetInstanceID();
		if (!_planesArr.IsCreated)
		{
			_planesArr = NativeTagFactory.CreateArray<Plane>(6, Allocator.Persistent, "BrgRenderer_FillAll");
		}
		_brgCallBack.PlanesArr = _planesArr;
		GameObject gameObject = GameObject.Find("[UI Camera]");
		if ((bool)gameObject)
		{
			Camera component = gameObject.GetComponent<Camera>();
			_uiCameraId = (component ? component.GetInstanceID() : 0);
		}
		_dispatcher = dispatcher;
		_instObjTransform = instObjTransform;
		_batchMatIds = NativeTagFactory.CreateHashMap<int, BatchMaterialID>(0, Allocator.Persistent, "BrgRenderer_FillAll");
		_batchMeshIds = NativeTagFactory.CreateHashMap<int, BatchMeshID>(0, Allocator.Persistent, "BrgRenderer_FillAll");
		_brgCallBack.BatchMatIds = _batchMatIds;
		_brgCallBack.BatchMeshIds = _batchMeshIds;
		_brgCallBack.MainCamera = _mainCamera;
		_brgCallBack.MainCameraId = _mainCameraId;
		_brgCallBack.UiCameraId = _uiCameraId;
		_brgCallBack.Dispatcher = _dispatcher;
		_brgCallBack.BrgRenderer = this;
		_brg = new BatchRendererGroup(_brgCallBack.OnPerformCulling, IntPtr.Zero);
		_brg.SetEnabledViewTypes(new BatchCullingViewType[2]
		{
			BatchCullingViewType.Camera,
			BatchCullingViewType.Light
		});
		Bounds globalBounds = new Bounds(new Vector3(0f, 0f, 0f), new Vector3(1048576f, 1048576f, 1048576f));
		_brg.SetGlobalBounds(globalBounds);
		if (_cache == null)
		{
			_cache = new BrgRenderer_Cache();
			_lightCache = new BrgRenderer_Cache();
		}
		_brgCallBack.Cache = _cache;
		_brgCallBack.LightCache = _lightCache;
		_useMultiBufferData = GpuBufferMode != GpuBufferModeType.Single;
		if (_useMultiBufferData)
		{
			int num = ((GpuBufferMode == GpuBufferModeType.Triple) ? 3 : 2);
			_gpuPersistentInstanceDatas = new GraphicsBuffer[num];
		}
	}

	private void AddPropertyLayout()
	{
		staticProperties = NativeTagFactory.CreateList<PropertyInfo>(Allocator.Persistent, "BrgRenderer_FillAll");
		PropertyInfo value = new PropertyInfo
		{
			propertyID = _objectToWorldID,
			floatCount = 12,
			size = 48,
			propertyValueType = PropertyValueType.TRS
		};
		staticProperties.Add(in value);
		value = new PropertyInfo
		{
			propertyID = _worldToObjectID,
			floatCount = 12,
			size = 48,
			propertyValueType = PropertyValueType.TRS
		};
		staticProperties.Add(in value);
		value = new PropertyInfo
		{
			propertyID = _fadeClipID,
			floatCount = 1,
			size = 4,
			propertyValueType = PropertyValueType.Float
		};
		staticProperties.Add(in value);
	}

	public void SetReflectionCameraId(int cameraId)
	{
		_planarReflectionCameraId = cameraId;
		_brgCallBack.PlanarReflectionCameraId = cameraId;
	}

	public JobHandle RefreshBrgGPUDataNew(NativeArray<InstBufferIndex> instBufferIndices, int validInstanceCount, int maxInstanceCount, JobHandle preHandle, bool regen)
	{
		_instBufferIndices = instBufferIndices;
		_maxInstanceCount = math.max(validInstanceCount, 0);
		if (_maxInstanceCount == 0)
		{
			_needToSetBuffer = false;
			return default;
		}
		using (ProfilerHelper.UpdateBufferLayout.Auto())
		{
			UpdateBufferLayout();
		}
		using (ProfilerHelper.CreateBufferContainer.Auto())
		{
			CreateBufferContainerNew(GetAlignedSize(maxInstanceCount), regen);
		}
		using (ProfilerHelper.CreateBrgAndMetaData.Auto())
		{
			CreateBrgAndMetadata();
		}
		using (ProfilerHelper.SetBufferData.Auto())
		{
			return SetBufferData(preHandle);
		}
	}

	public void SetStaticPropertyValues(int propertyId, NativeArray<float> values, int componentCount)
	{
		_staticPropertyValueBuffers.set_Item(propertyId, new StaticPropertyValueBuffer
		{
			Values = values,
			ComponentCount = componentCount
		});
	}

	public void RemoveStaticPropertyValues(int propertyId)
	{
		_staticPropertyValueBuffers.Remove(propertyId);
	}

	private void UpdateBufferLayout()
	{
		_alignedGPUBufferByteSize = 0;
		for (int i = 0; i < staticProperties.Length; i++)
		{
			PropertyInfo value = staticProperties.get_Item(i);
			value.offSetInBytes = _alignedGPUBufferByteSize;
			staticProperties.set_Item(i, value);
			_alignedGPUBufferByteSize += (value.size * _maxInstanceCount + 15) & -16;
		}
	}

	private int GetAlignedSize(int count)
	{
		int num = 0;
		for (int i = 0; i < staticProperties.Length; i++)
		{
			num += (staticProperties.get_Item(i).size * count + 15) & -16;
		}
		return num;
	}

	private void GetGPUData(int capacity, bool regen)
	{
		if (!_useMultiBufferData)
		{
			if (capacity <= 0 || _gpuPersistentInstanceData == null || _gpuPersistentInstanceData.count < capacity)
			{
				if (capacity <= 0)
				{
					capacity = _alignedGPUBufferByteSize / 4;
				}
				if (_gpuPersistentInstanceData != null)
				{
					_gpuPersistentInstanceData.Dispose();
				}
				_gpuPersistentInstanceData = new GraphicsBuffer(GraphicsBuffer.Target.Raw, GraphicsBuffer.UsageFlags.LockBufferForWrite, capacity, 4);
			}
			return;
		}
		if (capacity <= 0)
		{
			capacity = _alignedGPUBufferByteSize / 4;
		}
		int num = _gpuPersistentInstanceDatas.Length;
		_currentGpuDataIndex = (_currentGpuDataIndex + 1) % num;
		if (regen || _gpuPersistentInstanceDatas[_currentGpuDataIndex] == null || _gpuPersistentInstanceDatas[_currentGpuDataIndex].count < capacity)
		{
			if (_gpuPersistentInstanceDatas[_currentGpuDataIndex] != null)
			{
				_gpuPersistentInstanceDatas[_currentGpuDataIndex].Dispose();
			}
			_gpuPersistentInstanceDatas[_currentGpuDataIndex] = new GraphicsBuffer(GraphicsBuffer.Target.Raw, GraphicsBuffer.UsageFlags.LockBufferForWrite, capacity, 4);
		}
		_gpuPersistentInstanceData = _gpuPersistentInstanceDatas[_currentGpuDataIndex];
	}

	private void CreateBufferContainer(bool regen)
	{
		_gpuPersistentInstanceDataEnable = true;
		if (_useMultiBufferData)
		{
			GetGPUData(-1, regen);
		}
		else
		{
			if (_gpuPersistentInstanceData != null)
			{
				_gpuPersistentInstanceData.Dispose();
			}
			_gpuPersistentInstanceData = new GraphicsBuffer(GraphicsBuffer.Target.Raw, GraphicsBuffer.UsageFlags.LockBufferForWrite, _alignedGPUBufferByteSize / 4, 4);
		}
		if (_sysMemBufferArr.IsCreated)
		{
			_sysMemBufferArr.Dispose();
		}
		_sysMemBufferArr = new NativeArray<float4>(_alignedGPUBufferByteSize / 16, Allocator.Persistent);
	}

	private void CreateBufferContainerNew(int capacity, bool regen)
	{
		_gpuPersistentInstanceDataEnable = true;
		GetGPUData(capacity / 4, regen);
		if (!regen && _sysMemBufferArr.IsCreated && _sysMemBufferArr.Length >= capacity / 16)
		{
			ClearFadeClipRegion();
			return;
		}
		if (_sysMemBufferArr.IsCreated)
		{
			_sysMemBufferArr.Dispose();
		}
		_sysMemBufferArr = new NativeArray<float4>(capacity / 16, Allocator.Persistent);
	}

	private unsafe void ClearFadeClipRegion()
	{
		if (!_sysMemBufferArr.IsCreated)
		{
			return;
		}
		for (int i = 0; i < staticProperties.Length; i++)
		{
			PropertyInfo propertyInfo = staticProperties.get_Item(i);
			if (propertyInfo.propertyID == _fadeClipID)
			{
				int num = propertyInfo.offSetInBytes / 4;
				int x = ((propertyInfo.size * _maxInstanceCount + 15) & -16) / 4;
				x = math.min(x, _sysMemBufferArr.Length * 4 - num);
				float num2 = 1f;
				UnsafeUtility.MemCpyReplicate((byte*)_sysMemBufferArr.GetUnsafePtr() + num * 4, &num2, 4, x);
				break;
			}
		}
	}

	private void CreateBrgAndMetadata()
	{
		if (_batchID.value != 0)
		{
			_brg.RemoveBatch(_batchID);
			_batchID = default;
		}
		NativeArray<MetadataValue> arr = new NativeArray<MetadataValue>(3, Allocator.Temp, NativeArrayOptions.UninitializedMemory);
		for (int i = 0; i < staticProperties.Length; i++)
		{
			arr.set_Item(i, BRGUtility.CreateMetadataValue(staticProperties.get_Item(i).propertyID, staticProperties.get_Item(i).offSetInBytes, isPerInstance: true));
		}
		_batchID = _brg.AddBatch(arr, _gpuPersistentInstanceData.bufferHandle, 0u, 0u);
		_brgCallBack.BatchID = _batchID;
		NativeTaggedDisposeExtensions.DisposeWithStat(ref arr);
	}

	private JobHandle SetBufferData(JobHandle preHandle)
	{
		if (!_sysMemBufferArr.IsCreated || _maxInstanceCount <= 0 || staticProperties.Length == 0)
		{
			return default;
		}
		NativeArray<float> floatBuffer = _sysMemBufferArr.Reinterpret<float>(16);
		JobHandle jobHandle = preHandle;
		for (int i = 0; i < staticProperties.Length; i++)
		{
			PropertyInfo propertyInfo = staticProperties.get_Item(i);
			switch (propertyInfo.propertyValueType)
			{
			case PropertyValueType.TRS:
			{
				bool flag = propertyInfo.propertyID == _objectToWorldID;
				bool flag2 = propertyInfo.propertyID == _worldToObjectID;
				if (!flag && !flag2)
				{
					ClearPropertyBlock(propertyInfo.offSetInBytes / 4, propertyInfo.floatCount * _maxInstanceCount, floatBuffer);
					break;
				}
				FillTrsJob jobData = new FillTrsJob
				{
					instObjTransform = _instObjTransform,
					instBufferIndices = _instBufferIndices,
					BaseFloat4Offset = propertyInfo.offSetInBytes / 16,
					WriteInverse = flag2,
					SysMemFloat4 = _sysMemBufferArr
				};
				jobHandle = IJobParallelForExtensions.ScheduleByRef(ref jobData, _maxInstanceCount, 64, jobHandle);
				break;
			}
			case PropertyValueType.Float:
			case PropertyValueType.Float2:
			case PropertyValueType.Float3:
			case PropertyValueType.Float4:
			{
				int propertyFloatOffset = propertyInfo.offSetInBytes / 4;
				int num = propertyInfo.size / 4;
				int arrayLength = num * _maxInstanceCount;
				jobHandle = IJobParallelForExtensions.Schedule(new ClearPropertyBlockJob
				{
					FloatBuffer = floatBuffer,
					PropertyFloatOffset = propertyFloatOffset
				}, arrayLength, 64, jobHandle);
				if (_staticPropertyValueBuffers.TryGetValue(propertyInfo.propertyID, out var value) && value.Values.IsCreated && value.ComponentCount == propertyInfo.floatCount && value.Values.Length >= _maxInstanceCount * value.ComponentCount)
				{
					jobHandle = IJobParallelForExtensions.Schedule(new FillStaticPropertyJob
					{
						FloatBuffer = floatBuffer,
						SourceValues = value.Values,
						PropertyFloatOffset = propertyFloatOffset,
						PerInstanceFloatStride = num,
						ComponentCount = value.ComponentCount
					}, _maxInstanceCount, 64, jobHandle);
				}
				break;
			}
			}
		}
		_needToSetBuffer = true;
		_lastFlushFrame = -1;
		return jobHandle;
	}

	private unsafe void ClearPropertyBlock(int propertyOffsetInFloat, int totalFloatCount, NativeArray<float> floatBuffer)
	{
		UnsafeUtility.MemClear((byte*)floatBuffer.GetUnsafePtr() + propertyOffsetInFloat * 4, totalFloatCount * 4);
	}

	public NativeArray<float> LockBufferForFadeWrite()
	{
		using (ProfilerHelper.LockMarker.Auto())
		{
			NativeArray<float> result = _gpuPersistentInstanceData.LockBufferForWrite<float>(_maxInstanceCount * 24, _maxInstanceCount);
			bufferIsLocking = true;
			return result;
		}
	}

	public void UnlockBufferAfterFadeWrite()
	{
		using (ProfilerHelper.UnlockMarker.Auto())
		{
			if (bufferIsLocking)
			{
				_gpuPersistentInstanceData.UnlockBufferAfterWrite<float>(_maxInstanceCount);
			}
			bufferIsLocking = false;
		}
	}

	public void UpdateFadeClip()
	{
		NativeArray<float> array = _gpuPersistentInstanceData.LockBufferForWrite<float>(0, _alignedGPUBufferByteSize / 4);
		_sysMemBufferArr.Reinterpret<float>(16).CopyTo(array);
		_gpuPersistentInstanceData.UnlockBufferAfterWrite<float>(_alignedGPUBufferByteSize / 4);
	}

	public NativeSlice<float> GetFadeBufferSlice()
	{
		NativeArray<float> thisArray = _sysMemBufferArr.Reinterpret<float>(16);
		for (int i = 0; i < staticProperties.Length; i++)
		{
			PropertyInfo propertyInfo = staticProperties.get_Item(i);
			if (propertyInfo.propertyID == _fadeClipID)
			{
				int start = propertyInfo.offSetInBytes / 4;
				int length = ((propertyInfo.size * _maxInstanceCount + 15) & -16) / 4;
				return thisArray.Slice(start, length);
			}
		}
		return default;
	}

	public void UpdateFadeBufferSlice()
	{
	}

	public NativeSlice<float> BeginFlushGpuBuffer()
	{
		if (_gpuPersistentInstanceData == null || !_gpuPersistentInstanceData.IsValid())
		{
			return default;
		}
		if (_lastFlushFrame == Time.frameCount)
		{
			return default;
		}
		_lastFlushFrame = Time.frameCount;
		int num = _alignedGPUBufferByteSize / 4;
		_lockedGpuBuffer = _gpuPersistentInstanceData.LockBufferForWrite<float>(0, num);
		_gpuBufferLocked = true;
		if (_needToSetBuffer)
		{
			NativeArray<float>.Copy(_sysMemBufferArr.Reinterpret<float>(16), 0, _lockedGpuBuffer, 0, num);
			_needToSetBuffer = false;
		}
		for (int i = 0; i < staticProperties.Length; i++)
		{
			if (staticProperties.get_Item(i).propertyID == _fadeClipID)
			{
				int start = staticProperties.get_Item(i).offSetInBytes / 4;
				int length = ((staticProperties.get_Item(i).size * _maxInstanceCount + 15) & -16) / 4;
				return new NativeSlice<float>(_lockedGpuBuffer, start, length);
			}
		}
		return default;
	}

	public void EndFlushGpuBuffer()
	{
		if (_gpuBufferLocked)
		{
			_gpuPersistentInstanceData.UnlockBufferAfterWrite<float>(_alignedGPUBufferByteSize / 4);
			_gpuBufferLocked = false;
			_lockedGpuBuffer = default;
		}
	}

	public void FlushGpuBuffer()
	{
		if (_lastFlushFrame != Time.frameCount && _needToSetBuffer)
		{
			BeginFlushGpuBuffer();
			EndFlushGpuBuffer();
		}
	}

	public void MarkFadeBufferDirty()
	{
		_needToSetBuffer = true;
	}

	public void SetEnable(bool enable)
	{
		_enable = enable;
		_brgCallBack.Enable = enable;
	}

	public void ResgisterMat(int matId, Material mat)
	{
		_batchMatIds.set_Item(matId, _brg.RegisterMaterial(mat));
	}

	public void ResgisterMesh(int meshId, Mesh mesh)
	{
		_batchMeshIds.set_Item(meshId, _brg.RegisterMesh(mesh));
	}

	public void UnregisterMat(int matId)
	{
		if (_batchMatIds.ContainsKey(matId))
		{
			_brg.UnregisterMaterial(_batchMatIds.get_Item(matId));
			_batchMatIds.Remove(matId);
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

	public void RemappingMatsShaders()
	{
		NativeArray<int> keyArray = _batchMatIds.GetKeyArray(Allocator.Temp);
		try
		{
			foreach (int item in keyArray)
			{
				BatchMaterialID batchMaterialID = Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get().RemappingMatsShaders(_brg, item, _batchMatIds.get_Item(item));
				if (batchMaterialID != default(BatchMaterialID))
				{
					_batchMatIds.set_Item(item, batchMaterialID);
				}
			}
		}
		finally
		{
			keyArray.Dispose();
		}
	}

	public void RemappingMatsSimpleShader()
	{
		NativeArray<int> keyArray = _batchMatIds.GetKeyArray(Allocator.Temp);
		try
		{
			foreach (int item in keyArray)
			{
				_batchMatIds.set_Item(item, _batchMatIds.get_Item(-1));
			}
		}
		finally
		{
			keyArray.Dispose();
		}
	}

	public void RegisterDefaultMat(Material mat)
	{
		if (_batchMatIds.ContainsKey(-1))
		{
			_brg.UnregisterMaterial(_batchMatIds.get_Item(-1));
		}
		_batchMatIds.set_Item(-1, _brg.RegisterMaterial(mat));
	}

	public void RegisterLodDebugMat(int matId, Material mat)
	{
		if (_batchMatIds.ContainsKey(matId))
		{
			_brg.UnregisterMaterial(_batchMatIds.get_Item(matId));
		}
		_batchMatIds.set_Item(matId, _brg.RegisterMaterial(mat));
	}

	public NativeArray<int> RegisterMipmapInfo(Material mat, NativeArray<MipmapStreamingInfoValue> batchData)
	{
		return _brg.RegisterMipmapStreamingInfo(mat, batchData);
	}

	public void UnRegisterMipmapInfo(NativeArray<int> streamingInfoIndices)
	{
		foreach (int item in streamingInfoIndices)
		{
			_brg.UnRegisterMipmapStreamingInfo(item);
		}
	}

	public void ReserveMipmapStreamingCapacity(int capacity)
	{
	}

	public void Dispose()
	{
		DisposeCache();
		DisposeBatchResources();
		DisposeGraphicsResources();
		DisposeBrgResources();
		DisposeNativeContainers();
	}

	private void DisposeBatchResources()
	{
		if (_batchMatIds.IsCreated)
		{
			try
			{
				foreach (KVPair<int, BatchMaterialID> batchMatId in _batchMatIds)
				{
					_brg?.UnregisterMaterial(batchMatId.Value);
				}
			}
			catch (Exception)
			{
			}
			_batchMatIds.Clear();
		}
		UnityContainerUtils.SafeDispose(ref _batchMatIds);
		if (_batchMeshIds.IsCreated)
		{
			try
			{
				foreach (KVPair<int, BatchMeshID> batchMeshId in _batchMeshIds)
				{
					_brg?.UnregisterMesh(batchMeshId.Value);
				}
			}
			catch (Exception)
			{
			}
			_batchMeshIds.Clear();
		}
		UnityContainerUtils.SafeDispose(ref _batchMeshIds);
	}

	private static void DisposeGraphicsData(ref GraphicsBuffer buffer)
	{
		if (buffer != null && buffer.IsValid())
		{
			try
			{
				buffer.Dispose();
			}
			catch (Exception)
			{
			}
		}
		buffer = null;
	}

	private void DisposeGraphicsResources()
	{
		if (_gpuPersistentInstanceDatas != null)
		{
			for (int i = 0; i < _gpuPersistentInstanceDatas.Length; i++)
			{
				DisposeGraphicsData(ref _gpuPersistentInstanceDatas[i]);
			}
			_gpuPersistentInstanceData = null;
		}
		if (_gpuPersistentInstanceData != null && _gpuPersistentInstanceData.IsValid())
		{
			try
			{
				_gpuPersistentInstanceData.Dispose();
			}
			catch (Exception)
			{
			}
			_gpuPersistentInstanceData = null;
		}
		UnityContainerUtils.SafeDispose(ref _sysMemBufferArr);
	}

	private void DisposeBrgResources()
	{
		if (_brg == null)
		{
			return;
		}
		try
		{
			if (_batchID.value != 0)
			{
				_brg.RemoveBatch(_batchID);
			}
		}
		catch (Exception)
		{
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

	private void DisposeNativeContainers()
	{
		UnityContainerUtils.SafeDispose(ref _planesArr);
		UnityContainerUtils.SafeDispose(ref staticProperties);
		staticProperties = default;
		UnityContainerUtils.SafeDispose(ref _sceneViewCameraIds);
		_staticPropertyValueBuffers.Clear();
	}

	private void DisposeCache()
	{
		if (_cache != null)
		{
			_cache.Dispose();
			_cache = null;
			_lightCache.Dispose();
			_lightCache = null;
		}
	}
}
