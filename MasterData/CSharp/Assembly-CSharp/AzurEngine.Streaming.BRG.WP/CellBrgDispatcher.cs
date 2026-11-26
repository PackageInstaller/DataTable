using System;
using System.Collections.Generic;
using AzurEngine.Streaming.AssetsLoader;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;

namespace AzurEngine.Streaming.BRG.WP;

public class CellBrgDispatcher : IDisposable
{
	private readonly Dictionary<int, CellRuntimeState> _cells = new Dictionary<int, CellRuntimeState>();

	private NativeArray<AssetBridge> _matBridges;

	private NativeArray<AssetBridge> _meshBridges;

	private int _totalMatCount;

	private int _totalMeshCount;

	private CellBrgRenderer _renderer;

	private NativeParallelHashSet<int> _changedMeshIdSet;

	private NativeParallelHashSet<int> _changedMatIdSet;

	private NativeList<int> _changedMeshIdList;

	private NativeList<int> _changedMatIdList;

	private NativeParallelHashSet<int> _pendingPromotionIdSet;

	private NativeList<int> _pendingPromotionList;

	private NativeList<int> _carryOverPending;

	private NativeArray<InstObjCulling> _flatCulling;

	private NativeArray<InstObjLod> _flatLod;

	private NativeArray<InstObjMeta> _flatMeta;

	private NativeArray<InstObjTransform> _flatTransform;

	private NativeArray<LodData> _flatLodData;

	private NativeArray<int> _flatLodIdx;

	private NativeArray<SubRendererData> _flatSubRen;

	private NativeArray<int> _flatSubRenIdx;

	private int _persistentTotalInstCount;

	private NativeArray<byte> _flatCurrentLod;

	private NativeArray<byte> _flatTargetLod;

	private NativeArray<byte> _flatTargetState;

	private bool _cellSetDirty;

	private readonly List<int> _activatedCellKeys = new List<int>();

	private readonly List<int> _activatedCellOffsets = new List<int>();

	private bool _disposed;

	public void Init(int totalMeshCount, int totalMatCount, CellBrgRenderer renderer = null)
	{
		_renderer = renderer;
		_totalMeshCount = totalMeshCount;
		_totalMatCount = totalMatCount;
		_matBridges = new NativeArray<AssetBridge>(totalMatCount, Allocator.Persistent);
		_meshBridges = new NativeArray<AssetBridge>(totalMeshCount, Allocator.Persistent);
		for (int i = 0; i < totalMatCount; i++)
		{
			_matBridges.set_Item(i, new AssetBridge
			{
				assetId = i,
				assetType = AssetType.Mat,
				streamingType = StreamingType.WPCell,
				requestCount = 0,
				fade = false
			});
		}
		for (int j = 0; j < totalMeshCount; j++)
		{
			_meshBridges.set_Item(j, new AssetBridge
			{
				assetId = j,
				assetType = AssetType.Mesh,
				streamingType = StreamingType.WPCell,
				requestCount = 0,
				fade = false
			});
		}
		int num = math.max(math.max(totalMeshCount, totalMatCount), 64);
		_changedMeshIdSet = new NativeParallelHashSet<int>(num, Allocator.Persistent);
		_changedMatIdSet = new NativeParallelHashSet<int>(num, Allocator.Persistent);
		_changedMeshIdList = new NativeList<int>(num, Allocator.Persistent);
		_changedMatIdList = new NativeList<int>(num, Allocator.Persistent);
		_pendingPromotionIdSet = new NativeParallelHashSet<int>(256, Allocator.Persistent);
		_pendingPromotionList = new NativeList<int>(256, Allocator.Persistent);
		_carryOverPending = new NativeList<int>(256, Allocator.Persistent);
	}

	public void RegisterCell(int cellIndex, CellBrgRuntimeData data)
	{
		if (!_cells.ContainsKey(cellIndex))
		{
			CellLodResidency cellLodResidency = new CellLodResidency();
			cellLodResidency.Init(data.InstObjCount);
			CellRuntimeState value = new CellRuntimeState
			{
				BakeData = data,
				Activated = false,
				Residency = cellLodResidency
			};
			_cells.set_Item(cellIndex, value);
		}
	}

	public void UnregisterCell(int cellIndex)
	{
		if (_cells.TryGetValue(cellIndex, out var value))
		{
			bool activated = value.Activated;
			if (value.Activated)
			{
				value.PendingDirtyRelease = true;
				value.Activated = false;
			}
			ReleaseAllCellResidencyMainThread(value);
			value.Dispose();
			_cells.Remove(cellIndex);
			if (activated)
			{
				_cellSetDirty = true;
			}
		}
	}

	public void ActivateCell(int cellIndex)
	{
		if (_cells.TryGetValue(cellIndex, out var value) && !value.Activated)
		{
			value.Activated = true;
			value.PendingDirtyRelease = false;
			_cellSetDirty = true;
		}
	}

	public void DeactivateCell(int cellIndex)
	{
		if (_cells.TryGetValue(cellIndex, out var value) && value.Activated)
		{
			value.Activated = false;
			value.PendingDirtyRelease = true;
			_cellSetDirty = true;
		}
	}

	private void RebuildPersistentData()
	{
		CopyBackResidencyToPerCellArrays();
		DisposePersistentFlatArrays();
		_activatedCellKeys.Clear();
		_activatedCellOffsets.Clear();
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		foreach (KeyValuePair<int, CellRuntimeState> cell in _cells)
		{
			CellRuntimeState value = cell.Value;
			if (value.Activated && value.BakeData.InstObjCount > 0)
			{
				_activatedCellKeys.Add(cell.Key);
				_activatedCellOffsets.Add(num);
				num += value.BakeData.InstObjCount;
				num2 += value.BakeData.LodDataList.Length;
				num3 += value.BakeData.LodDataIndexer.Length;
				num4 += value.BakeData.SubRendererDataList.Length;
				num5 += value.BakeData.SubRendererDataIndexer.Length;
			}
		}
		_persistentTotalInstCount = num;
		if (num == 0)
		{
			_renderer?.RebuildBufferAndSlots(default, 0);
			return;
		}
		_flatCulling = new NativeArray<InstObjCulling>(num, Allocator.Persistent);
		_flatLod = new NativeArray<InstObjLod>(num, Allocator.Persistent);
		_flatMeta = new NativeArray<InstObjMeta>(num, Allocator.Persistent);
		_flatTransform = new NativeArray<InstObjTransform>(num, Allocator.Persistent);
		_flatCurrentLod = new NativeArray<byte>(num, Allocator.Persistent);
		_flatTargetLod = new NativeArray<byte>(num, Allocator.Persistent);
		_flatTargetState = new NativeArray<byte>(num, Allocator.Persistent);
		_flatLodData = new NativeArray<LodData>(num2, Allocator.Persistent);
		_flatLodIdx = new NativeArray<int>(num3, Allocator.Persistent);
		_flatSubRen = new NativeArray<SubRendererData>(num4, Allocator.Persistent);
		_flatSubRenIdx = new NativeArray<int>(num5, Allocator.Persistent);
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
		int num10 = 0;
		for (int i = 0; i < _activatedCellKeys.Count; i++)
		{
			CellRuntimeState cellRuntimeState = _cells.get_Item(_activatedCellKeys.get_Item(i));
			CellBrgRuntimeData bakeData = cellRuntimeState.BakeData;
			int instObjCount = bakeData.InstObjCount;
			NativeArray<InstObjCulling>.Copy(bakeData.InstObjCulling, 0, _flatCulling, num6, instObjCount);
			NativeArray<InstObjMeta>.Copy(bakeData.InstObjMeta, 0, _flatMeta, num6, instObjCount);
			NativeArray<InstObjTransform>.Copy(bakeData.InstObjTransform, 0, _flatTransform, num6, instObjCount);
			for (int j = 0; j < instObjCount; j++)
			{
				InstObjLod instObjLod = bakeData.InstObjLod.get_Item(j);
				_flatLod.set_Item(num6 + j, new InstObjLod
				{
					lodSrths = instObjLod.lodSrths,
					lodDataIdsStartIndex = instObjLod.lodDataIdsStartIndex + num8,
					lodDataCount = instObjLod.lodDataCount,
					_pad0 = instObjLod._pad0
				});
			}
			NativeArray<byte>.Copy(cellRuntimeState.Residency.currentLod, 0, _flatCurrentLod, num6, instObjCount);
			NativeArray<byte>.Copy(cellRuntimeState.Residency.targetLod, 0, _flatTargetLod, num6, instObjCount);
			NativeArray<byte>.Copy(cellRuntimeState.Residency.targetState, 0, _flatTargetState, num6, instObjCount);
			for (int k = 0; k < bakeData.LodDataList.Length; k++)
			{
				LodData lodData = bakeData.LodDataList.get_Item(k);
				_flatLodData.set_Item(num7 + k, new LodData
				{
					rendererIdsStartIndex = lodData.rendererIdsStartIndex + (uint)num10,
					rendererCount = lodData.rendererCount,
					subRendererCount = lodData.subRendererCount
				});
			}
			for (int l = 0; l < bakeData.LodDataIndexer.Length; l++)
			{
				_flatLodIdx.set_Item(num8 + l, bakeData.LodDataIndexer.get_Item(l) + num7);
			}
			NativeArray<SubRendererData>.Copy(bakeData.SubRendererDataList, 0, _flatSubRen, num9, bakeData.SubRendererDataList.Length);
			for (int m = 0; m < bakeData.SubRendererDataIndexer.Length; m++)
			{
				_flatSubRenIdx.set_Item(num10 + m, bakeData.SubRendererDataIndexer.get_Item(m) + num9);
			}
			num6 += instObjCount;
			num7 += bakeData.LodDataList.Length;
			num8 += bakeData.LodDataIndexer.Length;
			num9 += bakeData.SubRendererDataList.Length;
			num10 += bakeData.SubRendererDataIndexer.Length;
		}
		_renderer?.RebuildBufferAndSlots(_flatTransform, num);
		_carryOverPending.Clear();
	}

	private void CopyBackResidencyToPerCellArrays()
	{
		if (_persistentTotalInstCount == 0 || !_flatCurrentLod.IsCreated)
		{
			return;
		}
		for (int i = 0; i < _activatedCellKeys.Count; i++)
		{
			if (_cells.TryGetValue(_activatedCellKeys.get_Item(i), out var value))
			{
				int num = _activatedCellOffsets.get_Item(i);
				int instObjCount = value.BakeData.InstObjCount;
				if (num + instObjCount <= _flatCurrentLod.Length)
				{
					NativeArray<byte>.Copy(_flatCurrentLod, num, value.Residency.currentLod, 0, instObjCount);
					NativeArray<byte>.Copy(_flatTargetLod, num, value.Residency.targetLod, 0, instObjCount);
					NativeArray<byte>.Copy(_flatTargetState, num, value.Residency.targetState, 0, instObjCount);
				}
			}
		}
	}

	private void DisposePersistentFlatArrays()
	{
		UnityContainerUtils.SafeDispose(ref _flatCulling);
		UnityContainerUtils.SafeDispose(ref _flatLod);
		UnityContainerUtils.SafeDispose(ref _flatMeta);
		UnityContainerUtils.SafeDispose(ref _flatTransform);
		UnityContainerUtils.SafeDispose(ref _flatLodData);
		UnityContainerUtils.SafeDispose(ref _flatLodIdx);
		UnityContainerUtils.SafeDispose(ref _flatSubRen);
		UnityContainerUtils.SafeDispose(ref _flatSubRenIdx);
		UnityContainerUtils.SafeDispose(ref _flatCurrentLod);
		UnityContainerUtils.SafeDispose(ref _flatTargetLod);
		UnityContainerUtils.SafeDispose(ref _flatTargetState);
		_persistentTotalInstCount = 0;
	}

	public void GetPersistentRenderData(out NativeArray<InstObjCulling> culling, out NativeArray<InstObjLod> lod, out NativeArray<InstObjMeta> meta, out NativeArray<InstObjTransform> transform, out NativeArray<byte> currentLod, out NativeArray<LodData> lodData, out NativeArray<int> lodIdx, out NativeArray<SubRendererData> subRen, out NativeArray<int> subRenIdx, out int totalInstCount)
	{
		culling = _flatCulling;
		lod = _flatLod;
		meta = _flatMeta;
		transform = _flatTransform;
		currentLod = _flatCurrentLod;
		lodData = _flatLodData;
		lodIdx = _flatLodIdx;
		subRen = _flatSubRen;
		subRenIdx = _flatSubRenIdx;
		totalInstCount = _persistentTotalInstCount;
	}

	public unsafe void Update(float3 cameraPosition)
	{
		if (_disposed)
		{
			return;
		}
		if (_cellSetDirty)
		{
			RebuildPersistentData();
			_cellSetDirty = false;
		}
		_changedMeshIdSet.Clear();
		_changedMatIdSet.Clear();
		_changedMeshIdList.Clear();
		_changedMatIdList.Clear();
		_pendingPromotionIdSet.Clear();
		_pendingPromotionList.Clear();
		if (_changedMeshIdSet.Capacity < _totalMeshCount)
		{
			_changedMeshIdSet.Dispose();
			_changedMeshIdSet = new NativeParallelHashSet<int>(_totalMeshCount, Allocator.Persistent);
		}
		else
		{
			_changedMeshIdSet.Clear();
		}
		if (_changedMatIdSet.Capacity < _totalMatCount)
		{
			_changedMatIdSet.Dispose();
			_changedMatIdSet = new NativeParallelHashSet<int>(_totalMatCount, Allocator.Persistent);
		}
		else
		{
			_changedMatIdSet.Clear();
		}
		if (_pendingPromotionIdSet.Capacity < _persistentTotalInstCount)
		{
			_pendingPromotionIdSet.Dispose();
			_pendingPromotionIdSet = new NativeParallelHashSet<int>(_persistentTotalInstCount, Allocator.Persistent);
		}
		bool flag = _persistentTotalInstCount > 0;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		foreach (KeyValuePair<int, CellRuntimeState> cell in _cells)
		{
			CellRuntimeState value = cell.Value;
			if (value.PendingDirtyRelease && value.BakeData.InstObjCount > 0)
			{
				list.Add(cell.Key);
				list2.Add(num);
				num += value.BakeData.InstObjCount;
				num2 += value.BakeData.LodDataList.Length;
				num3 += value.BakeData.LodDataIndexer.Length;
				num4 += value.BakeData.SubRendererDataList.Length;
				num5 += value.BakeData.SubRendererDataIndexer.Length;
			}
		}
		bool flag2 = num > 0;
		bool flag3 = _carryOverPending.IsCreated && _carryOverPending.Length > 0;
		if (!flag && !flag2 && !flag3)
		{
			return;
		}
		int num6 = math.max(_totalMeshCount, _totalMatCount);
		if (_changedMeshIdList.Capacity < num6)
		{
			_changedMeshIdList.Capacity = num6;
		}
		if (_changedMatIdList.Capacity < num6)
		{
			_changedMatIdList.Capacity = num6;
		}
		if (_pendingPromotionList.Capacity < _persistentTotalInstCount)
		{
			_pendingPromotionList.Capacity = _persistentTotalInstCount;
		}
		NativeArray<InstObjLod> lod = default;
		NativeArray<LodData> lodDataList = default;
		NativeArray<int> lodDataIndexer = default;
		NativeArray<SubRendererData> nativeArray = default;
		NativeArray<int> subRendererDataIndexer = default;
		NativeArray<byte> nativeArray2 = default;
		NativeArray<byte> nativeArray3 = default;
		NativeArray<byte> nativeArray4 = default;
		if (flag2)
		{
			lod = new NativeArray<InstObjLod>(num, Allocator.TempJob);
			nativeArray2 = new NativeArray<byte>(num, Allocator.TempJob);
			nativeArray3 = new NativeArray<byte>(num, Allocator.TempJob);
			nativeArray4 = new NativeArray<byte>(num, Allocator.TempJob);
			lodDataList = new NativeArray<LodData>(num2, Allocator.TempJob);
			lodDataIndexer = new NativeArray<int>(num3, Allocator.TempJob);
			nativeArray = new NativeArray<SubRendererData>(num4, Allocator.TempJob);
			subRendererDataIndexer = new NativeArray<int>(num5, Allocator.TempJob);
			int num7 = 0;
			int num8 = 0;
			int num9 = 0;
			int num10 = 0;
			int num11 = 0;
			for (int i = 0; i < list.Count; i++)
			{
				CellRuntimeState cellRuntimeState = _cells.get_Item(list.get_Item(i));
				CellBrgRuntimeData bakeData = cellRuntimeState.BakeData;
				int instObjCount = bakeData.InstObjCount;
				for (int j = 0; j < instObjCount; j++)
				{
					InstObjLod instObjLod = bakeData.InstObjLod.get_Item(j);
					lod.set_Item(num7 + j, new InstObjLod
					{
						lodSrths = instObjLod.lodSrths,
						lodDataIdsStartIndex = instObjLod.lodDataIdsStartIndex + num9,
						lodDataCount = instObjLod.lodDataCount,
						_pad0 = instObjLod._pad0
					});
				}
				NativeArray<byte>.Copy(cellRuntimeState.Residency.currentLod, 0, nativeArray2, num7, instObjCount);
				NativeArray<byte>.Copy(cellRuntimeState.Residency.targetLod, 0, nativeArray3, num7, instObjCount);
				NativeArray<byte>.Copy(cellRuntimeState.Residency.targetState, 0, nativeArray4, num7, instObjCount);
				for (int k = 0; k < bakeData.LodDataList.Length; k++)
				{
					LodData lodData = bakeData.LodDataList.get_Item(k);
					lodDataList.set_Item(num8 + k, new LodData
					{
						rendererIdsStartIndex = lodData.rendererIdsStartIndex + (uint)num11,
						rendererCount = lodData.rendererCount,
						subRendererCount = lodData.subRendererCount
					});
				}
				for (int l = 0; l < bakeData.LodDataIndexer.Length; l++)
				{
					lodDataIndexer.set_Item(num9 + l, bakeData.LodDataIndexer.get_Item(l) + num8);
				}
				NativeArray<SubRendererData>.Copy(bakeData.SubRendererDataList, 0, nativeArray, num10, bakeData.SubRendererDataList.Length);
				for (int m = 0; m < bakeData.SubRendererDataIndexer.Length; m++)
				{
					subRendererDataIndexer.set_Item(num11 + m, bakeData.SubRendererDataIndexer.get_Item(m) + num10);
				}
				num7 += instObjCount;
				num8 += bakeData.LodDataList.Length;
				num9 += bakeData.LodDataIndexer.Length;
				num10 += bakeData.SubRendererDataList.Length;
				num11 += bakeData.SubRendererDataIndexer.Length;
			}
		}
		JobHandle jobHandle = default;
		if (flag)
		{
			AssetBridge* unsafePtr = (AssetBridge*)_matBridges.GetUnsafePtr();
			AssetBridge* unsafePtr2 = (AssetBridge*)_meshBridges.GetUnsafePtr();
			jobHandle = IJobParallelForExtensions.Schedule(new CellLodRefreshJob
			{
				culling = _flatCulling,
				lod = _flatLod,
				meta = _flatMeta,
				lodDataList = _flatLodData,
				lodDataIndexer = _flatLodIdx,
				subRendererDataList = _flatSubRen,
				subRendererDataIndexer = _flatSubRenIdx,
				cameraPosition = cameraPosition,
				currentLod = _flatCurrentLod,
				targetLod = _flatTargetLod,
				targetState = _flatTargetState,
				matBridgePtr = unsafePtr,
				meshBridgePtr = unsafePtr2,
				changedMeshIdsWriter = _changedMeshIdSet.AsParallelWriter(),
				changedMatIdsWriter = _changedMatIdSet.AsParallelWriter(),
				changedMeshListWriter = _changedMeshIdList.AsParallelWriter(),
				changedMatListWriter = _changedMatIdList.AsParallelWriter(),
				pendingPromotionIdsWriter = _pendingPromotionIdSet.AsParallelWriter(),
				pendingPromotionListWriter = _pendingPromotionList.AsParallelWriter()
			}, _persistentTotalInstCount, 64);
		}
		JobHandle jobHandle2 = jobHandle;
		if (flag2)
		{
			AssetBridge* unsafePtr3 = (AssetBridge*)_matBridges.GetUnsafePtr();
			AssetBridge* unsafePtr4 = (AssetBridge*)_meshBridges.GetUnsafePtr();
			jobHandle2 = new CellLodDirtyReleaseJob
			{
				dirtyInstObjCount = num,
				lod = lod,
				lodDataList = lodDataList,
				lodDataIndexer = lodDataIndexer,
				subRendererDataList = nativeArray,
				subRendererDataIndexer = subRendererDataIndexer,
				currentLod = nativeArray2,
				targetLod = nativeArray3,
				targetState = nativeArray4,
				matBridgePtr = unsafePtr3,
				meshBridgePtr = unsafePtr4,
				changedMeshIdsWriter = _changedMeshIdSet.AsParallelWriter(),
				changedMatIdsWriter = _changedMatIdSet.AsParallelWriter(),
				changedMeshListWriter = _changedMeshIdList.AsParallelWriter(),
				changedMatListWriter = _changedMatIdList.AsParallelWriter()
			}.Schedule(jobHandle);
		}
		jobHandle2.Complete();
		if (flag)
		{
			CopyBackResidencyToPerCellArrays();
		}
		if (flag2)
		{
			for (int n = 0; n < list.Count; n++)
			{
				CellRuntimeState cellRuntimeState2 = _cells.get_Item(list.get_Item(n));
				int srcIndex = list2.get_Item(n);
				int instObjCount2 = cellRuntimeState2.BakeData.InstObjCount;
				NativeArray<byte>.Copy(nativeArray2, srcIndex, cellRuntimeState2.Residency.currentLod, 0, instObjCount2);
				NativeArray<byte>.Copy(nativeArray3, srcIndex, cellRuntimeState2.Residency.targetLod, 0, instObjCount2);
				NativeArray<byte>.Copy(nativeArray4, srcIndex, cellRuntimeState2.Residency.targetState, 0, instObjCount2);
				cellRuntimeState2.PendingDirtyRelease = false;
			}
		}
		if (_changedMeshIdList.Length > 0)
		{
			Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get().PushMeshRequestsWithBridge(StreamingType.WPCell, _changedMeshIdList, _meshBridges);
		}
		if (_changedMatIdList.Length > 0)
		{
			Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get().PushMatRequestsWithBridge(StreamingType.WPCell, _changedMatIdList, _matBridges);
		}
		NativeList<int> pendingInstList = new NativeList<int>(_pendingPromotionList.Length + _carryOverPending.Length, Allocator.TempJob);
		for (int num12 = 0; num12 < _carryOverPending.Length; num12++)
		{
			pendingInstList.Add(_carryOverPending.get_Item(num12));
		}
		for (int num13 = 0; num13 < _pendingPromotionList.Length; num13++)
		{
			pendingInstList.Add(_pendingPromotionList.get_Item(num13));
		}
		NativeList<int> stillPendingOutput = new NativeList<int>(pendingInstList.Length, Allocator.TempJob);
		NativeList<int> promotedOutput = new NativeList<int>(pendingInstList.Length, Allocator.TempJob);
		_changedMeshIdSet.Clear();
		_changedMatIdSet.Clear();
		_changedMeshIdList.Clear();
		_changedMatIdList.Clear();
		if (flag && pendingInstList.Length > 0)
		{
			AzurEngine.Streaming.AssetsLoader.AssetsLoader assetsLoader = Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get();
			AssetBridge* unsafePtr5 = (AssetBridge*)_matBridges.GetUnsafePtr();
			AssetBridge* unsafePtr6 = (AssetBridge*)_meshBridges.GetUnsafePtr();
			new CellPromoteLodTargetsJob
			{
				pendingInstList = pendingInstList,
				currentLod = _flatCurrentLod,
				targetLod = _flatTargetLod,
				targetState = _flatTargetState,
				instObjLod = _flatLod,
				lodDataList = _flatLodData,
				lodDataIndexer = _flatLodIdx,
				subRendererDataList = _flatSubRen,
				subRendererDataIndexer = _flatSubRenIdx,
				meshNativeAssetHandles = assetsLoader.MeshNativeAssetHandles,
				matNativeAssetHandles = assetsLoader.MatNativeAssetHandles,
				matBridgePtr = unsafePtr5,
				meshBridgePtr = unsafePtr6,
				changedMeshIdsWriter = _changedMeshIdSet.AsParallelWriter(),
				changedMatIdsWriter = _changedMatIdSet.AsParallelWriter(),
				changedMeshListWriter = _changedMeshIdList.AsParallelWriter(),
				changedMatListWriter = _changedMatIdList.AsParallelWriter(),
				stillPendingOutput = stillPendingOutput,
				promotedOutput = promotedOutput
			}.Schedule().Complete();
			CopyBackResidencyToPerCellArrays();
			if (_changedMeshIdList.Length > 0)
			{
				assetsLoader.PushMeshRequestsWithBridge(StreamingType.WPCell, _changedMeshIdList, _meshBridges);
			}
			if (_changedMatIdList.Length > 0)
			{
				assetsLoader.PushMatRequestsWithBridge(StreamingType.WPCell, _changedMatIdList, _matBridges);
			}
			if (_renderer != null)
			{
				for (int num14 = 0; num14 < promotedOutput.Length; num14++)
				{
					int num15 = promotedOutput.get_Item(num14);
					byte lodIndex = _flatCurrentLod.get_Item(num15);
					int num16 = -1;
					int index = 0;
					for (int num17 = 0; num17 < _activatedCellKeys.Count; num17++)
					{
						int num18 = _activatedCellOffsets.get_Item(num17);
						int instObjCount3 = _cells.get_Item(_activatedCellKeys.get_Item(num17)).BakeData.InstObjCount;
						if (num15 >= num18 && num15 < num18 + instObjCount3)
						{
							num16 = num17;
							index = num15 - num18;
							break;
						}
					}
					if (num16 >= 0)
					{
						CellRuntimeState cellRuntimeState3 = _cells.get_Item(_activatedCellKeys.get_Item(num16));
						RegisterLodAssetsWithRenderer(cellRuntimeState3.BakeData, cellRuntimeState3.BakeData.InstObjLod.get_Item(index), lodIndex, assetsLoader);
					}
				}
			}
		}
		_carryOverPending.Clear();
		for (int num19 = 0; num19 < stillPendingOutput.Length; num19++)
		{
			_carryOverPending.Add(stillPendingOutput.get_Item(num19));
		}
		if (flag2)
		{
			lod.Dispose();
			lodDataList.Dispose();
			lodDataIndexer.Dispose();
			nativeArray.Dispose();
			subRendererDataIndexer.Dispose();
			nativeArray2.Dispose();
			nativeArray3.Dispose();
			nativeArray4.Dispose();
		}
		pendingInstList.Dispose();
		stillPendingOutput.Dispose();
		promotedOutput.Dispose();
	}

	private void RegisterLodAssetsWithRenderer(CellBrgRuntimeData data, in InstObjLod lodInfo, int lodIndex, AzurEngine.Streaming.AssetsLoader.AssetsLoader assetsLoader)
	{
		if (_renderer == null || lodIndex < 0 || lodIndex >= lodInfo.lodDataCount)
		{
			return;
		}
		int num = lodInfo.lodDataIdsStartIndex + lodIndex;
		if ((uint)num >= (uint)data.LodDataIndexer.Length)
		{
			return;
		}
		int num2 = data.LodDataIndexer.get_Item(num);
		if ((uint)num2 >= (uint)data.LodDataList.Length)
		{
			return;
		}
		LodData lodData = data.LodDataList.get_Item(num2);
		for (int i = 0; i < lodData.rendererCount; i++)
		{
			int num3 = (int)lodData.rendererIdsStartIndex + i;
			if ((uint)num3 >= (uint)data.SubRendererDataIndexer.Length)
			{
				continue;
			}
			int num4 = data.SubRendererDataIndexer.get_Item(num3);
			if ((uint)num4 < (uint)data.SubRendererDataList.Length)
			{
				SubRendererData subRendererData = data.SubRendererDataList.get_Item(num4);
				var (flag, mesh) = assetsLoader.GetMesh(subRendererData.meshId, StreamingType.WPCell);
				if (flag && mesh != null)
				{
					_renderer.RegisterMesh(subRendererData.meshId, mesh);
				}
				var (flag2, material) = assetsLoader.GetMat(subRendererData.matIndex, StreamingType.WPCell);
				if (flag2 && material != null)
				{
					_renderer.RegisterMat(subRendererData.matIndex, material);
				}
			}
		}
	}

	private unsafe void ReleaseAllCellResidencyMainThread(CellRuntimeState state)
	{
		CellBrgRuntimeData bakeData = state.BakeData;
		CellLodResidency residency = state.Residency;
		int instObjCount = bakeData.InstObjCount;
		AssetBridge* unsafePtr = (AssetBridge*)_matBridges.GetUnsafePtr();
		AssetBridge* unsafePtr2 = (AssetBridge*)_meshBridges.GetUnsafePtr();
		for (int i = 0; i < instObjCount; i++)
		{
			InstObjLod lodInfo = bakeData.InstObjLod.get_Item(i);
			byte b = residency.targetLod.get_Item(i);
			byte b2 = residency.currentLod.get_Item(i);
			if (b != byte.MaxValue)
			{
				EmitBridgeDecrementMainThread(bakeData, in lodInfo, b, unsafePtr, unsafePtr2);
				residency.targetLod.set_Item(i, byte.MaxValue);
				residency.targetState.set_Item(i, (byte)0);
			}
			if (b2 != byte.MaxValue && b2 != b)
			{
				EmitBridgeDecrementMainThread(bakeData, in lodInfo, b2, unsafePtr, unsafePtr2);
			}
			residency.currentLod.set_Item(i, byte.MaxValue);
		}
	}

	private unsafe static void EmitBridgeDecrementMainThread(CellBrgRuntimeData data, in InstObjLod lodInfo, int lodIndex, AssetBridge* matBridgePtr, AssetBridge* meshBridgePtr)
	{
		if (lodIndex < 0 || lodIndex >= lodInfo.lodDataCount)
		{
			return;
		}
		int num = lodInfo.lodDataIdsStartIndex + lodIndex;
		if ((uint)num >= (uint)data.LodDataIndexer.Length)
		{
			return;
		}
		int num2 = data.LodDataIndexer.get_Item(num);
		if ((uint)num2 >= (uint)data.LodDataList.Length)
		{
			return;
		}
		LodData lodData = data.LodDataList.get_Item(num2);
		for (int i = 0; i < lodData.rendererCount; i++)
		{
			int num3 = (int)lodData.rendererIdsStartIndex + i;
			if ((uint)num3 < (uint)data.SubRendererDataIndexer.Length)
			{
				int num4 = data.SubRendererDataIndexer.get_Item(num3);
				if ((uint)num4 < (uint)data.SubRendererDataList.Length)
				{
					SubRendererData subRendererData = data.SubRendererDataList.get_Item(num4);
					matBridgePtr[subRendererData.matIndex].requestCount--;
					meshBridgePtr[subRendererData.meshId].requestCount--;
				}
			}
		}
	}

	public void Dispose()
	{
		if (_disposed)
		{
			return;
		}
		_disposed = true;
		foreach (KeyValuePair<int, CellRuntimeState> cell in _cells)
		{
			CellRuntimeState value = cell.Value;
			if (value.Activated)
			{
				ReleaseAllCellResidencyMainThread(value);
			}
			value.Dispose();
		}
		_cells.Clear();
		DisposePersistentFlatArrays();
		UnityContainerUtils.SafeDispose(ref _matBridges);
		UnityContainerUtils.SafeDispose(ref _meshBridges);
		UnityContainerUtils.SafeDispose(ref _changedMeshIdSet);
		UnityContainerUtils.SafeDispose(ref _changedMatIdSet);
		UnityContainerUtils.SafeDispose(ref _changedMeshIdList);
		UnityContainerUtils.SafeDispose(ref _changedMatIdList);
		UnityContainerUtils.SafeDispose(ref _pendingPromotionIdSet);
		UnityContainerUtils.SafeDispose(ref _pendingPromotionList);
		UnityContainerUtils.SafeDispose(ref _carryOverPending);
	}
}
