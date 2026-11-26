using System;
using System.Runtime.InteropServices;
using Azur;
using Azur.Gameplay.Log;
using AzurEngine.Streaming.AssetsLoader;
using TaggedAlloc;
using Unity.Collections;
using Unity.Mathematics;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Rendering;

namespace AzurEngine.Streaming.BRG.FillAll;

public class BrgRenderer_FillAoi : IBrgAoiRenderer
{
	[StructLayout(LayoutKind.Sequential, Pack = 4)]
	private struct AoiGpuUpdateCommand
	{
		public int fieldMask;

		public int slot;

		public int pad0;

		public int pad1;

		public float4 objectToWorld0;

		public float4 objectToWorld1;

		public float4 objectToWorld2;

		public float4 worldToObject0;

		public float4 worldToObject1;

		public float4 worldToObject2;

		public float4 explosionCenter;

		public float4 extraVelocity;

		public float4 acceleration;

		public float4 rimLightColor;

		public float fadeClip;

		public float explodeTime;

		public float translationalEnergy;

		public float rotationalEnergy;

		public float massInfluence;

		public float shrinkSpeed;

		public float rimLightStrength;

		public float fresnelPow;
	}

	private const int FieldObjectToWorld = 1;

	private const int FieldWorldToObject = 2;

	private const int FieldExplosionCenter = 4;

	private const int FieldExtraVelocity = 8;

	private const int FieldAcceleration = 16;

	private const int FieldFadeClip = 32;

	private const int FieldExplodeTime = 64;

	private const int FieldTranslationalEnergy = 128;

	private const int FieldRotationalEnergy = 256;

	private const int FieldMassInfluence = 512;

	private const int FieldShrinkSpeed = 1024;

	private const int FieldRimLightColor = 2048;

	private const int FieldRimLightStrength = 4096;

	private const int FieldFresnelPow = 8192;

	private const int FieldTransform = 3;

	private const int FieldEffectVectors = 28;

	private const int FieldFractureScalars = 2016;

	private const int FieldRim = 14336;

	private const int FieldAll = 16383;

	private BatchRendererGroup _brg;

	private IBrgDispatcher _dispatcher;

	private int _alignedGPUBufferByteSize;

	private int _maxInstanceCount;

	private GraphicsBuffer _gpuPersistentInstanceData;

	private ComputeBuffer _commandBuffer;

	private ComputeShader _updateShader;

	private int _updateKernel;

	private int _clearKernel;

	private NativeList<AoiGpuUpdateCommand> _pendingAoiCommands;

	private NativeHashMap<int, int> _slotToCommandIndex;

	private int _lastGpuUpdateFrame = -1;

	private BatchID _batchID;

	private NativeHashMap<int, BatchMaterialID> _batchMatIds;

	private NativeHashMap<int, BatchMeshID> _batchMeshIds;

	private int _levelIndex;

	private bool _enable;

	private int _mainCameraId;

	private int _uiCameraId;

	private readonly int _objectToWorldID = Shader.PropertyToID("unity_ObjectToWorld");

	private readonly int _worldToObjectID = Shader.PropertyToID("unity_WorldToObject");

	private readonly int _fracture = Shader.PropertyToID("_Fracture");

	private readonly int _fadeClipID = Shader.PropertyToID("_FadeClip");

	private readonly int _explodeTime = Shader.PropertyToID("_ExplodeTime");

	private readonly int _explosionTranslateEnergy = Shader.PropertyToID("_TranslationalEnergy");

	private readonly int _explosionRotationalEnergy = Shader.PropertyToID("_RotationalEnergy");

	private readonly int _explosionMassInfluence = Shader.PropertyToID("_MassInfluence");

	private readonly int _shrinkSpeed = Shader.PropertyToID("_ShrinkSpeed");

	private readonly int _explosionCenter = Shader.PropertyToID("_ExplosionCenter");

	private readonly int _extraVelocity = Shader.PropertyToID("_ExtraVelocity");

	private readonly int _acceleration = Shader.PropertyToID("_Acceleration");

	private readonly int _rimLightColor = Shader.PropertyToID("_RimLightColor");

	private readonly int _rimLightStrength = Shader.PropertyToID("_RimLightStrength");

	private readonly int _fresnelPow = Shader.PropertyToID("_FresnelPow");

	private NativeParallelMultiHashMap<SubRendererKey, int> _drawingSubRendererToTrsIndexMap;

	private NativeList<SubRendererKey> _drawingSubRendererList;

	private BrgRenderer_Cache _cache;

	private BrgRenderer_Cache _lightCache;

	private BrgAoiCallBack _brgAoiCallBack = new BrgAoiCallBack();

	private static readonly ProfilerMarker AoiGpuUpdateUploadMarker = new ProfilerMarker("[BRG] AoiGpuUpdateUpload");

	private static readonly ProfilerMarker AoiGpuUpdateDispatchMarker = new ProfilerMarker("[BRG] AoiGpuUpdateDispatch");

	private NativeArray<PackedMatrix> _aoiTrsArr;

	public void SetEnable(bool enable)
	{
		_enable = enable;
		_brgAoiCallBack.Enable = enable;
	}

	public void Update()
	{
		_dispatcher.UpdateAoiDatas();
	}

	public void RegisterDefaultAssets()
	{
		_batchMatIds.set_Item(-1, _brg.RegisterMaterial(Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get().defaultMat));
		_batchMeshIds.set_Item(-1, _brg.RegisterMesh(Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get().defaultMesh));
	}

	public void ResgisterMat(int matId, Material mat)
	{
		if (!_batchMatIds.ContainsKey(matId))
		{
			_batchMatIds.set_Item(matId, _brg.RegisterMaterial(mat));
		}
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

	public void InitAoiBrg(IBrgDispatcher dispatcher, int initLength = 1000, ComputeShader updateShader = null)
	{
		_mainCameraId = Camera.main.GetInstanceID();
		GameObject gameObject = GameObject.Find("[UI Camera]");
		if ((bool)gameObject)
		{
			Camera component = gameObject.GetComponent<Camera>();
			if ((bool)component)
			{
				_uiCameraId = component.GetInstanceID();
			}
			else
			{
				_uiCameraId = 0;
			}
		}
		_dispatcher = dispatcher;
		_updateShader = updateShader;
		_brg = new BatchRendererGroup(_brgAoiCallBack.OnPerformCulling, IntPtr.Zero);
		_brg.SetEnabledViewTypes(new BatchCullingViewType[2]
		{
			BatchCullingViewType.Camera,
			BatchCullingViewType.Light
		});
		_batchMatIds = NativeTagFactory.CreateHashMap<int, BatchMaterialID>(0, Allocator.Persistent, "BrgRenderer_FillAoi");
		_batchMeshIds = NativeTagFactory.CreateHashMap<int, BatchMeshID>(0, Allocator.Persistent, "BrgRenderer_FillAoi");
		_brgAoiCallBack.MainCameraId = _mainCameraId;
		_brgAoiCallBack.UICameraId = _uiCameraId;
		_brgAoiCallBack.Dispatcher = _dispatcher;
		_brgAoiCallBack.BatchMatIds = _batchMatIds;
		_brgAoiCallBack.BatchMeshIds = _batchMeshIds;
		_brgAoiCallBack.AzurShellOpenBrg = AzurShell.openBRG;
		RegisterDefaultAssets();
		if (_cache == null)
		{
			_cache = new BrgRenderer_Cache();
			_lightCache = new BrgRenderer_Cache();
		}
		_brgAoiCallBack.Cache = _cache;
		_brgAoiCallBack.LightCache = _lightCache;
	}

	public unsafe void CreateAoiBuffer()
	{
		_maxInstanceCount = 20000;
		Bounds globalBounds = new Bounds(new Vector3(0f, 0f, 0f), new Vector3(1048576f, 1048576f, 1048576f));
		_brg.SetGlobalBounds(globalBounds);
		_alignedGPUBufferByteSize = (_maxInstanceCount * 192 + 15) & -16;
		if (_batchID.value != 0)
		{
			return;
		}
		if (!SystemInfo.supportsComputeShaders)
		{
			MJLog.LogError("[BRG AOI] ComputeShader is not supported on this platform; AOI GPU buffer update is disabled.");
			return;
		}
		if (_updateShader == null)
		{
			MJLog.LogError("[BRG AOI] AoiGpuBufferUpdate ComputeShader was not provided by BrgManager.");
			return;
		}
		_updateKernel = _updateShader.FindKernel("UpdateAoiBuffer");
		_clearKernel = _updateShader.FindKernel("ClearAoiBuffer");
		int num = sizeof(AoiGpuUpdateCommand);
		if (num != 208)
		{
			MJLog.LogError("[BRG AOI] AoiGpuUpdateCommand size mismatch: {0} bytes, expected 208.", num);
			return;
		}
		int count = _alignedGPUBufferByteSize / 4;
		_gpuPersistentInstanceData = new GraphicsBuffer(GraphicsBuffer.Target.Raw, GraphicsBuffer.UsageFlags.None, count, 4);
		_commandBuffer = new ComputeBuffer(_maxInstanceCount, num, ComputeBufferType.Structured);
		_pendingAoiCommands = NativeTagFactory.CreateList<AoiGpuUpdateCommand>(_maxInstanceCount, Allocator.Persistent, NativeTagId.BrgRenderer_FillAoi);
		_slotToCommandIndex = NativeTagFactory.CreateHashMap<int, int>(_maxInstanceCount, Allocator.Persistent, NativeTagId.BrgRenderer_FillAoi);
		_updateShader.SetInt("_MaxInstanceCount", _maxInstanceCount);
		_updateShader.SetBuffer(_clearKernel, "_AoiInstanceBuffer", _gpuPersistentInstanceData);
		int threadGroupsX = (_maxInstanceCount + 63) / 64;
		_updateShader.Dispatch(_clearKernel, threadGroupsX, 1, 1);
		_updateShader.SetBuffer(_updateKernel, "_AoiInstanceBuffer", _gpuPersistentInstanceData);
		_updateShader.SetBuffer(_updateKernel, "_AoiUpdateCommands", _commandBuffer);
		NativeArray<MetadataValue> arr = new NativeArray<MetadataValue>(14, Allocator.Temp, NativeArrayOptions.UninitializedMemory);
		arr.set_Item(0, CreateMetadataValue(_objectToWorldID, 0, isPerInstance: true));
		arr.set_Item(1, CreateMetadataValue(_worldToObjectID, _maxInstanceCount * 3 * 16, isPerInstance: true));
		int num2 = _maxInstanceCount * 48 * 2;
		arr.set_Item(2, CreateMetadataValue(_explosionCenter, num2, isPerInstance: true));
		arr.set_Item(3, CreateMetadataValue(_extraVelocity, num2 + _maxInstanceCount * 16, isPerInstance: true));
		arr.set_Item(4, CreateMetadataValue(_acceleration, num2 + _maxInstanceCount * 32, isPerInstance: true));
		int num3 = _maxInstanceCount * 144;
		arr.set_Item(5, CreateMetadataValue(_fadeClipID, num3, isPerInstance: true));
		arr.set_Item(6, CreateMetadataValue(_explodeTime, num3 + _maxInstanceCount * 4, isPerInstance: true));
		arr.set_Item(7, CreateMetadataValue(_explosionTranslateEnergy, num3 + _maxInstanceCount * 8, isPerInstance: true));
		arr.set_Item(8, CreateMetadataValue(_explosionRotationalEnergy, num3 + _maxInstanceCount * 12, isPerInstance: true));
		arr.set_Item(9, CreateMetadataValue(_explosionMassInfluence, num3 + _maxInstanceCount * 16, isPerInstance: true));
		arr.set_Item(10, CreateMetadataValue(_shrinkSpeed, num3 + _maxInstanceCount * 20, isPerInstance: true));
		int num4 = num3 + _maxInstanceCount * 24;
		arr.set_Item(11, CreateMetadataValue(_rimLightColor, num4, isPerInstance: true));
		arr.set_Item(12, CreateMetadataValue(_rimLightStrength, num4 + _maxInstanceCount * 16, isPerInstance: true));
		arr.set_Item(13, CreateMetadataValue(_fresnelPow, num4 + _maxInstanceCount * 20, isPerInstance: true));
		_batchID = _brg.AddBatch(arr, _gpuPersistentInstanceData.bufferHandle, 0u, 0u);
		_brgAoiCallBack.BatchID = _batchID;
		NativeTaggedDisposeExtensions.DisposeWithStat(ref arr);
	}

	private static MetadataValue CreateMetadataValue(int nameID, int gpuOffset, bool isPerInstance)
	{
		return new MetadataValue
		{
			NameID = nameID,
			Value = (uint)(gpuOffset | (isPerInstance ? int.MinValue : 0))
		};
	}

	public void AddAoiObj(int slot, AoiPrototype aoiObj, PackedMatrix trs, PackedMatrix trsInverse, NativeArray<float> gpuData)
	{
		AddAoiObjNoUpdateData(slot, aoiObj, trs, trsInverse, gpuData);
	}

	public void AddAoiObjNoUpdateData(int slot, AoiPrototype aoiObj, PackedMatrix trs, PackedMatrix trsInverse, NativeArray<float> gpuData)
	{
		EnqueueCommand(slot, new AoiGpuUpdateCommand
		{
			slot = slot,
			fieldMask = 16383,
			objectToWorld0 = new float4(trs.c0x, trs.c0y, trs.c0z, trs.c1x),
			objectToWorld1 = new float4(trs.c1y, trs.c1z, trs.c2x, trs.c2y),
			objectToWorld2 = new float4(trs.c2z, trs.c3x, trs.c3y, trs.c3z),
			worldToObject0 = new float4(trsInverse.c0x, trsInverse.c0y, trsInverse.c0z, trsInverse.c1x),
			worldToObject1 = new float4(trsInverse.c1y, trsInverse.c1z, trsInverse.c2x, trsInverse.c2y),
			worldToObject2 = new float4(trsInverse.c2z, trsInverse.c3x, trsInverse.c3y, trsInverse.c3z),
			explosionCenter = new float4(aoiObj.explosionCenter.x, aoiObj.explosionCenter.y, aoiObj.explosionCenter.z, 0f),
			extraVelocity = new float4(aoiObj.extraVelocity.x, aoiObj.extraVelocity.y, aoiObj.extraVelocity.z, 0f),
			acceleration = new float4(aoiObj.acceleration.x, aoiObj.acceleration.y, aoiObj.acceleration.z, 0f),
			fadeClip = 1f,
			explodeTime = 0f,
			translationalEnergy = aoiObj.explosionTranslateEnergy,
			rotationalEnergy = aoiObj.explosionRotationalEnergy,
			massInfluence = aoiObj.explosionMassInfluence,
			shrinkSpeed = aoiObj.shrinkSpeed,
			rimLightColor = float4.zero,
			rimLightStrength = 0f,
			fresnelPow = 0f
		});
	}

	public void UpdateBuffer()
	{
	}

	public void StartFracture(int slot, float explodeTime, float translationalEnergy, float rotationalEnergy, float massInfluence, float shrinkSpeed, float4 explosionCenter, float4 extraVelocity, float4 acceleration)
	{
		EnqueueCommand(slot, new AoiGpuUpdateCommand
		{
			slot = slot,
			fieldMask = 2044,
			explosionCenter = explosionCenter,
			extraVelocity = extraVelocity,
			acceleration = acceleration,
			fadeClip = 1f,
			explodeTime = explodeTime,
			translationalEnergy = translationalEnergy,
			rotationalEnergy = rotationalEnergy,
			massInfluence = massInfluence,
			shrinkSpeed = shrinkSpeed
		});
	}

	public void UpdateAoiObj(int slot, float progress)
	{
		EnqueueCommand(slot, new AoiGpuUpdateCommand
		{
			slot = slot,
			fieldMask = 64,
			explodeTime = progress
		});
	}

	public void UpdateAoiPos(int slot, PackedMatrix trs, PackedMatrix trsInverse, float4 rimLightColor, float rimLightStrength, float fresnelPow)
	{
		EnqueueCommand(slot, new AoiGpuUpdateCommand
		{
			slot = slot,
			fieldMask = 14339,
			objectToWorld0 = new float4(trs.c0x, trs.c0y, trs.c0z, trs.c1x),
			objectToWorld1 = new float4(trs.c1y, trs.c1z, trs.c2x, trs.c2y),
			objectToWorld2 = new float4(trs.c2z, trs.c3x, trs.c3y, trs.c3z),
			worldToObject0 = new float4(trsInverse.c0x, trsInverse.c0y, trsInverse.c0z, trsInverse.c1x),
			worldToObject1 = new float4(trsInverse.c1y, trsInverse.c1z, trsInverse.c2x, trsInverse.c2y),
			worldToObject2 = new float4(trsInverse.c2z, trsInverse.c3x, trsInverse.c3y, trsInverse.c3z),
			rimLightColor = rimLightColor,
			rimLightStrength = rimLightStrength,
			fresnelPow = fresnelPow
		});
	}

	public void UpdateAoiPos(int slot, PackedMatrix trs, PackedMatrix trsInverse)
	{
		EnqueueCommand(slot, new AoiGpuUpdateCommand
		{
			slot = slot,
			fieldMask = 3,
			objectToWorld0 = new float4(trs.c0x, trs.c0y, trs.c0z, trs.c1x),
			objectToWorld1 = new float4(trs.c1y, trs.c1z, trs.c2x, trs.c2y),
			objectToWorld2 = new float4(trs.c2z, trs.c3x, trs.c3y, trs.c3z),
			worldToObject0 = new float4(trsInverse.c0x, trsInverse.c0y, trsInverse.c0z, trsInverse.c1x),
			worldToObject1 = new float4(trsInverse.c1y, trsInverse.c1z, trsInverse.c2x, trsInverse.c2y),
			worldToObject2 = new float4(trsInverse.c2z, trsInverse.c3x, trsInverse.c3y, trsInverse.c3z)
		});
	}

	public void RemoveAoiObj(int slot)
	{
		EnqueueCommand(slot, new AoiGpuUpdateCommand
		{
			slot = slot,
			fieldMask = 16383,
			fadeClip = 1f
		});
	}

	public void RemoveAoiObjs(NativeList<int> slots)
	{
		for (int i = 0; i < slots.Length; i++)
		{
			RemoveAoiObj(slots.get_Item(i));
		}
	}

	public void FlushAoiGpuUpdates()
	{
		if (_updateShader == null || _commandBuffer == null || !_pendingAoiCommands.IsCreated || _lastGpuUpdateFrame == Time.frameCount)
		{
			return;
		}
		int num = _pendingAoiCommands.Length;
		if (num != 0)
		{
			if (num > _maxInstanceCount)
			{
				MJLog.LogError("[BRG AOI] Pending command count {0} exceeds command buffer capacity {1}.", num, _maxInstanceCount);
				num = _maxInstanceCount;
			}
			using (AoiGpuUpdateUploadMarker.Auto())
			{
				_commandBuffer.SetData(_pendingAoiCommands.AsArray(), 0, 0, num);
			}
			_updateShader.SetInt("_CommandCount", num);
			int threadGroupsX = (num + 63) / 64;
			using (AoiGpuUpdateDispatchMarker.Auto())
			{
				_updateShader.Dispatch(_updateKernel, threadGroupsX, 1, 1);
			}
			_lastGpuUpdateFrame = Time.frameCount;
			_pendingAoiCommands.Clear();
			_slotToCommandIndex.Clear();
		}
	}

	private void EnqueueCommand(int slot, AoiGpuUpdateCommand command)
	{
		if (slot >= 0 && slot < _maxInstanceCount && _pendingAoiCommands.IsCreated && _slotToCommandIndex.IsCreated)
		{
			if (_slotToCommandIndex.TryGetValue(slot, out var item))
			{
				AoiGpuUpdateCommand target = _pendingAoiCommands.get_Item(item);
				MergeCommand(ref target, command);
				_pendingAoiCommands.set_Item(item, target);
			}
			else
			{
				_pendingAoiCommands.Add(in command);
				_slotToCommandIndex.set_Item(slot, _pendingAoiCommands.Length - 1);
			}
		}
	}

	private static void MergeCommand(ref AoiGpuUpdateCommand target, AoiGpuUpdateCommand source)
	{
		int fieldMask = source.fieldMask;
		target.fieldMask |= fieldMask;
		if ((fieldMask & 1) != 0)
		{
			target.objectToWorld0 = source.objectToWorld0;
			target.objectToWorld1 = source.objectToWorld1;
			target.objectToWorld2 = source.objectToWorld2;
		}
		if ((fieldMask & 2) != 0)
		{
			target.worldToObject0 = source.worldToObject0;
			target.worldToObject1 = source.worldToObject1;
			target.worldToObject2 = source.worldToObject2;
		}
		if ((fieldMask & 4) != 0)
		{
			target.explosionCenter = source.explosionCenter;
		}
		if ((fieldMask & 8) != 0)
		{
			target.extraVelocity = source.extraVelocity;
		}
		if ((fieldMask & 0x10) != 0)
		{
			target.acceleration = source.acceleration;
		}
		if ((fieldMask & 0x20) != 0)
		{
			target.fadeClip = source.fadeClip;
		}
		if ((fieldMask & 0x40) != 0)
		{
			target.explodeTime = source.explodeTime;
		}
		if ((fieldMask & 0x80) != 0)
		{
			target.translationalEnergy = source.translationalEnergy;
		}
		if ((fieldMask & 0x100) != 0)
		{
			target.rotationalEnergy = source.rotationalEnergy;
		}
		if ((fieldMask & 0x200) != 0)
		{
			target.massInfluence = source.massInfluence;
		}
		if ((fieldMask & 0x400) != 0)
		{
			target.shrinkSpeed = source.shrinkSpeed;
		}
		if ((fieldMask & 0x800) != 0)
		{
			target.rimLightColor = source.rimLightColor;
		}
		if ((fieldMask & 0x1000) != 0)
		{
			target.rimLightStrength = source.rimLightStrength;
		}
		if ((fieldMask & 0x2000) != 0)
		{
			target.fresnelPow = source.fresnelPow;
		}
	}

	public void Dispose()
	{
		if (_cache != null)
		{
			_cache.Dispose();
			_cache = null;
			_lightCache.Dispose();
			_lightCache = null;
		}
		if (_batchMatIds.IsCreated)
		{
			foreach (KVPair<int, BatchMaterialID> batchMatId in _batchMatIds)
			{
				_brg.UnregisterMaterial(batchMatId.Value);
			}
			_batchMatIds.Clear();
			NativeTaggedDisposeExtensions.DisposeWithStat(ref _batchMatIds);
		}
		if (_batchMeshIds.IsCreated)
		{
			foreach (KVPair<int, BatchMeshID> batchMeshId in _batchMeshIds)
			{
				_brg.UnregisterMesh(batchMeshId.Value);
			}
			_batchMeshIds.Clear();
			NativeTaggedDisposeExtensions.DisposeWithStat(ref _batchMeshIds);
		}
		if (_pendingAoiCommands.IsCreated)
		{
			_pendingAoiCommands.Clear();
			NativeTaggedDisposeExtensions.DisposeWithStat(ref _pendingAoiCommands);
		}
		if (_slotToCommandIndex.IsCreated)
		{
			_slotToCommandIndex.Clear();
			NativeTaggedDisposeExtensions.DisposeWithStat(ref _slotToCommandIndex);
		}
		if (_commandBuffer != null)
		{
			_commandBuffer.Release();
			_commandBuffer = null;
		}
		if (_gpuPersistentInstanceData != null && _gpuPersistentInstanceData.IsValid())
		{
			_gpuPersistentInstanceData.Dispose();
			_gpuPersistentInstanceData = null;
		}
		_brg.RemoveBatch(_batchID);
		_brg.Dispose();
	}
}
