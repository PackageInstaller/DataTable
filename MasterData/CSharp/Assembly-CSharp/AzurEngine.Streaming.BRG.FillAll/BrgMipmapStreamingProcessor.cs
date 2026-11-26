using AzurEngine.States;
using AzurEngine.Streaming.AssetsLoader;
using AzurEngine.Streaming.Utils;
using TaggedAlloc;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

namespace AzurEngine.Streaming.BRG.FillAll;

public class BrgMipmapStreamingProcessor
{
	private struct LodTsRetryEntry
	{
		public int instArrayIndex;

		public int lodIndex;

		public int matIndex;

		public MipmapStreamingInfoValue msiv;
	}

	private BrgRenderer_FillAll _renderer;

	private BrgDataMgr _dataMgr;

	private NativeParallelMultiHashMap<ulong, int> _lodRegisteredIndexMap;

	private NativeList<int2> _lodPendingRegisters;

	private NativeList<int2> _lodPendingUnregisters;

	private NativeList<LodTsRetryEntry> _lodMaterialRetryEntries;

	private NativeParallelHashSet<TileBaseInfo> _registeredTileSet;

	private NativeParallelMultiHashMap<TileBaseInfo, int2> _tileIndicesRangeMap;

	private NativeList<int> _allRegisteredIndices;

	private NativeList<TileBaseInfo> _pendingRegisterTiles;

	private NativeParallelMultiHashMap<TileBaseInfo, TsMipmapEntry> _tsMipmapEntryBuffer;

	private NativeList<TsMipmapEntry> _materialRetryEntries;

	private NativeList<TsMipmapEntry> _collectBuffer;

	private NativeList<MipmapStreamingInfoValue> _batchBuffer;

	private NativeList<int> _unregisterBuffer;

	private NativeList<TileBaseInfo> _keysToRemove;

	private NativeParallelMultiHashMap<int, TsMipmapEntry> _tileRetryGroupBuffer;

	private NativeParallelMultiHashMap<ulong, LodTsRetryEntry> _lodRetryGroupBuffer;

	private NativeList<TileBaseInfo> _tileRunKeys;

	private NativeList<int2> _tileRunSpans;

	private NativeList<LodTsRetryEntry> _lodRetryCollectBuffer;

	public static int LodRegistrationsPerFrame = 4;

	public static int TileRegistrationsPerFrame = 2;

	private NativeParallelHashSet<uint> _tsDisabledLevelSet;

	private bool _enableBoundsFilter;

	private float _boundsThresholdSq;

	private static bool s_hasSetTSParameters = false;

	public void Init(BrgRenderer_FillAll renderer, BrgDataMgr dataMgr, NativeParallelHashSet<TileBaseInfo> registeredTileSet, NativeParallelMultiHashMap<TileBaseInfo, int2> tileIndicesRangeMap, NativeList<int> allRegisteredIndices, NativeParallelMultiHashMap<TileBaseInfo, TsMipmapEntry> tsMipmapEntryBuffer)
	{
		_renderer = renderer;
		_dataMgr = dataMgr;
		_registeredTileSet = registeredTileSet;
		_tileIndicesRangeMap = tileIndicesRangeMap;
		_allRegisteredIndices = allRegisteredIndices;
		_tsMipmapEntryBuffer = tsMipmapEntryBuffer;
		_tsDisabledLevelSet = dataMgr.tsDisabledLevelSet;
		_enableBoundsFilter = dataMgr.enableBoundsFilter;
		_boundsThresholdSq = dataMgr.boundsThresholdSq;
		_pendingRegisterTiles = NativeTagFactory.CreateList<TileBaseInfo>(256, Allocator.Persistent, NativeTagId.BrgMipmapStreamingProcessor_Init);
		_materialRetryEntries = NativeTagFactory.CreateList<TsMipmapEntry>(256, Allocator.Persistent, NativeTagId.BrgMipmapStreamingProcessor_Init);
		_collectBuffer = NativeTagFactory.CreateList<TsMipmapEntry>(1024, Allocator.Persistent, NativeTagId.BrgMipmapStreamingProcessor_Init);
		_batchBuffer = NativeTagFactory.CreateList<MipmapStreamingInfoValue>(256, Allocator.Persistent, NativeTagId.BrgMipmapStreamingProcessor_Init);
		_unregisterBuffer = NativeTagFactory.CreateList<int>(256, Allocator.Persistent, NativeTagId.BrgMipmapStreamingProcessor_Init);
		_keysToRemove = NativeTagFactory.CreateList<TileBaseInfo>(256, Allocator.Persistent, NativeTagId.BrgMipmapStreamingProcessor_Init);
		_tileRetryGroupBuffer = NativeTagFactory.CreateParallelMultiHashMap<int, TsMipmapEntry>(256, Allocator.Persistent, NativeTagId.BrgMipmapStreamingProcessor_Init);
		_lodRetryGroupBuffer = NativeTagFactory.CreateParallelMultiHashMap<ulong, LodTsRetryEntry>(256, Allocator.Persistent, NativeTagId.BrgMipmapStreamingProcessor_Init);
		_tileRunKeys = NativeTagFactory.CreateList<TileBaseInfo>(64, Allocator.Persistent, NativeTagId.BrgMipmapStreamingProcessor_Init);
		_tileRunSpans = NativeTagFactory.CreateList<int2>(64, Allocator.Persistent, NativeTagId.BrgMipmapStreamingProcessor_Init);
		_lodRetryCollectBuffer = NativeTagFactory.CreateList<LodTsRetryEntry>(64, Allocator.Persistent, NativeTagId.BrgMipmapStreamingProcessor_Init);
		int capacity = math.clamp(_dataMgr.subRendererDataList.Length, 1024, 65536);
		_renderer.ReserveMipmapStreamingCapacity(capacity);
		_lodRegisteredIndexMap = NativeTagFactory.CreateParallelMultiHashMap<ulong, int>(512, Allocator.Persistent, NativeTagId.BrgMipmapStreamingProcessor_Init);
		_lodPendingRegisters = NativeTagFactory.CreateList<int2>(256, Allocator.Persistent, NativeTagId.BrgMipmapStreamingProcessor_Init);
		_lodPendingUnregisters = NativeTagFactory.CreateList<int2>(64, Allocator.Persistent, NativeTagId.BrgMipmapStreamingProcessor_Init);
		_lodMaterialRetryEntries = NativeTagFactory.CreateList<LodTsRetryEntry>(256, Allocator.Persistent, NativeTagId.BrgMipmapStreamingProcessor_Init);
		SetupDefaultTSParameters();
	}

	public void BindMipmapBuffer(NativeParallelMultiHashMap<TileBaseInfo, TsMipmapEntry> tsMipmapEntryBuffer)
	{
		_tsMipmapEntryBuffer = tsMipmapEntryBuffer;
	}

	private void SetupDefaultTSParameters()
	{
		if (!s_hasSetTSParameters)
		{
			s_hasSetTSParameters = true;
		}
	}

	public void OnTileSwitch(NativeList<RuntimeTileBaseInfo> activeTiles, NativeParallelHashSet<RuntimeTileBaseInfo> removedTiles)
	{
		_pendingRegisterTiles.Clear();
		int length = _materialRetryEntries.Length;
		if (length > 0 && removedTiles.Count() > 0)
		{
			NativeArray<bool> keepFlags = new NativeArray<bool>(length, Allocator.TempJob);
			MarkRemovedRetryEntriesJob jobData = new MarkRemovedRetryEntriesJob
			{
				entries = _materialRetryEntries,
				removedTiles = removedTiles,
				keepFlags = keepFlags
			};
			if (length < 128)
			{
				jobData.Run(length);
			}
			else
			{
				IJobParallelForExtensions.Schedule(jobData, length, 64).Complete();
			}
			new CompactRetryEntriesJob
			{
				entries = _materialRetryEntries,
				keepFlags = keepFlags
			}.Run();
			keepFlags.Dispose();
		}
		_unregisterBuffer.Clear();
		_keysToRemove.Clear();
		new CollectUnregisterIndicesJob
		{
			RemovedTiles = removedTiles,
			RangeMap = _tileIndicesRangeMap,
			AllIndices = _allRegisteredIndices,
			UnregisterOutput = _unregisterBuffer,
			KeysToRemove = _keysToRemove
		}.Run();
		if (_unregisterBuffer.Length > 0)
		{
			_renderer.UnRegisterMipmapInfo(_unregisterBuffer.AsArray());
		}
		for (int i = 0; i < _keysToRemove.Length; i++)
		{
			_tileIndicesRangeMap.Remove(_keysToRemove.get_Item(i));
			_registeredTileSet.Remove(_keysToRemove.get_Item(i));
		}
		_pendingRegisterTiles.Clear();
		if (_pendingRegisterTiles.Capacity < activeTiles.Length)
		{
			_pendingRegisterTiles.Capacity = activeTiles.Length;
		}
		IJobParallelForExtensions.Schedule(new BuildPendingTilesJob
		{
			ActiveTiles = activeTiles,
			RegisteredSet = _registeredTileSet,
			TsDisabledLevelSet = _tsDisabledLevelSet,
			PendingOutput = _pendingRegisterTiles.AsParallelWriter()
		}, activeTiles.Length, 64).Complete();
	}

	public void ProcessFrame()
	{
		ProcessLodRetryEntries();
		ProcessTileRetryEntries();
		ProcessLodUnregisters();
		ProcessLodRegister();
		int num = TileRegistrationsPerFrame;
		while (num > 0 && _pendingRegisterTiles.Length > 0)
		{
			int index = _pendingRegisterTiles.Length - 1;
			TileBaseInfo tileKey = _pendingRegisterTiles.get_Item(index);
			_pendingRegisterTiles.RemoveAtSwapBack(index);
			using (ProfilerHelper.ProcessTileRegistration.Auto())
			{
				ProcessTileRegistration(tileKey);
			}
			num--;
		}
	}

	public void OnLodResidencyChange(int instArrayIndex, int oldLodIndex, int newLodIndex)
	{
		if (!EngineFeatureManager.IsEnabled(EngineFeature.BrgTexStreaming) || (uint)instArrayIndex >= (uint)_dataMgr.instObjSoA.lod.Length)
		{
			return;
		}
		InstObjLod instObjLod = _dataMgr.instObjSoA.lod.get_Item(instArrayIndex);
		InstObjCulling instObjCulling = _dataMgr.instObjSoA.culling.get_Item(instArrayIndex);
		if (instObjLod.lodDataCount <= 0)
		{
			return;
		}
		if (_enableBoundsFilter && _boundsThresholdSq > 0f)
		{
			float3 size = instObjCulling.aabb.Size;
			if (math.dot(size, size) > _boundsThresholdSq)
			{
				return;
			}
		}
		if (oldLodIndex >= 0)
		{
			_lodPendingUnregisters.Add(new int2(instArrayIndex, oldLodIndex));
		}
		if (newLodIndex >= 0 && newLodIndex < instObjLod.lodDataCount)
		{
			_lodPendingRegisters.Add(new int2(instArrayIndex, newLodIndex));
		}
	}

	private void ProcessTileRetryEntries()
	{
		AzurEngine.Streaming.AssetsLoader.AssetsLoader assetsLoader = Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get();
		NativeArray<AssetBridge> matBridges = assetsLoader.matBridges;
		for (int num = _materialRetryEntries.Length - 1; num >= 0; num--)
		{
			int matIndex = _materialRetryEntries.get_Item(num).matIndex;
			if ((uint)matIndex < (uint)matBridges.Length && matBridges.get_Item(matIndex).requestCount <= 0)
			{
				_materialRetryEntries.RemoveAtSwapBack(num);
			}
		}
		int length = _materialRetryEntries.Length;
		if (length == 0)
		{
			return;
		}
		_tileRetryGroupBuffer.Clear();
		int length2 = 0;
		for (int i = 0; i < length; i++)
		{
			TsMipmapEntry tsMipmapEntry = _materialRetryEntries.get_Item(i);
			var (flag, material) = assetsLoader.GetMat(tsMipmapEntry.matIndex);
			if (flag && material != null)
			{
				_tileRetryGroupBuffer.Add(tsMipmapEntry.matIndex, tsMipmapEntry);
			}
			else
			{
				_materialRetryEntries.set_Item(length2++, tsMipmapEntry);
			}
		}
		_materialRetryEntries.ResizeUninitialized(length2);
		if (_tileRetryGroupBuffer.Count() == 0)
		{
			return;
		}
		(NativeArray<int>, int) uniqueKeyArray = _tileRetryGroupBuffer.GetUniqueKeyArray(Allocator.Temp);
		NativeArray<int> item = uniqueKeyArray.Item1;
		int item2 = uniqueKeyArray.Item2;
		for (int j = 0; j < item2; j++)
		{
			int num2 = item.get_Item(j);
			var (flag2, material2) = assetsLoader.GetMat(num2);
			if (!flag2 || material2 == null)
			{
				continue;
			}
			_batchBuffer.Clear();
			_tileRunKeys.Clear();
			_tileRunSpans.Clear();
			if (_tileRetryGroupBuffer.TryGetFirstValue(num2, out var item3, out var it))
			{
				TileBaseInfo value = item3.baseInfo;
				int num3 = 0;
				do
				{
					if (!item3.baseInfo.Equals(value))
					{
						_tileRunKeys.Add(in value);
						_tileRunSpans.Add(new int2(num3, _batchBuffer.Length - num3));
						value = item3.baseInfo;
						num3 = _batchBuffer.Length;
					}
					_batchBuffer.Add(in item3.msiv);
				}
				while (_tileRetryGroupBuffer.TryGetNextValue(out item3, ref it));
				_tileRunKeys.Add(in value);
				_tileRunSpans.Add(new int2(num3, _batchBuffer.Length - num3));
			}
			if (_batchBuffer.Length == 0)
			{
				continue;
			}
			NativeArray<int> array = _renderer.RegisterMipmapInfo(material2, _batchBuffer.AsArray());
			int length3 = _allRegisteredIndices.Length;
			_allRegisteredIndices.AddRange(array);
			if (array.Length > 0)
			{
				for (int k = 0; k < _tileRunKeys.Length; k++)
				{
					int2 int5 = _tileRunSpans.get_Item(k);
					_tileIndicesRangeMap.Add(_tileRunKeys.get_Item(k), new int2(length3 + int5.x, int5.y));
					_registeredTileSet.Add(_tileRunKeys.get_Item(k));
				}
			}
		}
		item.Dispose();
	}

	private void ProcessLodRetryEntries()
	{
		AzurEngine.Streaming.AssetsLoader.AssetsLoader assetsLoader = Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get();
		NativeArray<AssetBridge> matBridges = assetsLoader.matBridges;
		if (matBridges.IsCreated)
		{
			for (int num = _lodMaterialRetryEntries.Length - 1; num >= 0; num--)
			{
				int matIndex = _lodMaterialRetryEntries.get_Item(num).matIndex;
				if ((uint)matIndex < (uint)matBridges.Length && matBridges.get_Item(matIndex).requestCount <= 0)
				{
					_lodMaterialRetryEntries.RemoveAtSwapBack(num);
				}
			}
		}
		int length = _lodMaterialRetryEntries.Length;
		if (length == 0)
		{
			return;
		}
		_lodRetryGroupBuffer.Clear();
		int length2 = 0;
		for (int i = 0; i < length; i++)
		{
			LodTsRetryEntry lodTsRetryEntry = _lodMaterialRetryEntries.get_Item(i);
			ulong key = PackLodKey(lodTsRetryEntry.instArrayIndex, lodTsRetryEntry.lodIndex);
			if (!_lodRegisteredIndexMap.TryGetFirstValue(key, out var _, out var _))
			{
				var (flag, material) = assetsLoader.GetMat(lodTsRetryEntry.matIndex);
				if (flag && material != null)
				{
					_lodRetryGroupBuffer.Add(key, lodTsRetryEntry);
				}
				else
				{
					_lodMaterialRetryEntries.set_Item(length2++, lodTsRetryEntry);
				}
			}
		}
		_lodMaterialRetryEntries.ResizeUninitialized(length2);
		if (_lodRetryGroupBuffer.Count() == 0)
		{
			return;
		}
		(NativeArray<ulong>, int) uniqueKeyArray = _lodRetryGroupBuffer.GetUniqueKeyArray(Allocator.Temp);
		NativeArray<ulong> item2 = uniqueKeyArray.Item1;
		int item3 = uniqueKeyArray.Item2;
		for (int j = 0; j < item3; j++)
		{
			ulong key2 = item2.get_Item(j);
			_lodRetryCollectBuffer.Clear();
			if (_lodRetryGroupBuffer.TryGetFirstValue(key2, out var item4, out var it2))
			{
				do
				{
					_lodRetryCollectBuffer.Add(in item4);
				}
				while (_lodRetryGroupBuffer.TryGetNextValue(out item4, ref it2));
			}
			if (_lodRetryCollectBuffer.Length == 0)
			{
				continue;
			}
			int length3 = _lodRetryCollectBuffer.Length;
			for (int k = 1; k < length3; k++)
			{
				LodTsRetryEntry value = _lodRetryCollectBuffer.get_Item(k);
				int num2 = k - 1;
				while (num2 >= 0 && _lodRetryCollectBuffer.get_Item(num2).matIndex > value.matIndex)
				{
					_lodRetryCollectBuffer.set_Item(num2 + 1, _lodRetryCollectBuffer.get_Item(num2));
					num2--;
				}
				_lodRetryCollectBuffer.set_Item(num2 + 1, value);
			}
			bool flag2 = false;
			int num3 = 0;
			while (num3 < length3)
			{
				int matIndex2 = _lodRetryCollectBuffer.get_Item(num3).matIndex;
				_batchBuffer.Clear();
				int l;
				for (l = num3; l < length3 && _lodRetryCollectBuffer.get_Item(l).matIndex == matIndex2; l++)
				{
					ref NativeList<MipmapStreamingInfoValue> batchBuffer = ref _batchBuffer;
					LodTsRetryEntry lodTsRetryEntry2 = _lodRetryCollectBuffer.get_Item(l);
					batchBuffer.Add(in lodTsRetryEntry2.msiv);
				}
				if (!flag2 && _batchBuffer.Length > 0)
				{
					var (flag3, material2) = assetsLoader.GetMat(matIndex2);
					if (flag3 && material2 != null)
					{
						NativeArray<int> array = _renderer.RegisterMipmapInfo(material2, _batchBuffer.AsArray());
						int length4 = _allRegisteredIndices.Length;
						_allRegisteredIndices.AddRange(array);
						for (int m = 0; m < array.Length; m++)
						{
							_lodRegisteredIndexMap.Add(key2, length4 + m);
						}
						flag2 = true;
					}
					else
					{
						for (int n = num3; n < l; n++)
						{
							_lodMaterialRetryEntries.Add(_lodRetryCollectBuffer.get_Item(n));
						}
					}
				}
				num3 = l;
			}
		}
		item2.Dispose();
	}

	private void ProcessLodUnregisters()
	{
		if (!EngineFeatureManager.IsEnabled(EngineFeature.BrgTexStreamingUnreg))
		{
			_lodPendingUnregisters.Clear();
			return;
		}
		_unregisterBuffer.Clear();
		for (int i = 0; i < _lodPendingUnregisters.Length; i++)
		{
			int2 int5 = _lodPendingUnregisters.get_Item(i);
			ulong key = PackLodKey(int5.x, int5.y);
			if (!_lodRegisteredIndexMap.TryGetFirstValue(key, out var item, out var it))
			{
				continue;
			}
			do
			{
				if ((uint)item < (uint)_allRegisteredIndices.Length)
				{
					_unregisterBuffer.Add(_allRegisteredIndices.get_Item(item));
				}
			}
			while (_lodRegisteredIndexMap.TryGetNextValue(out item, ref it));
			_lodRegisteredIndexMap.Remove(key);
		}
		if (_unregisterBuffer.Length > 0)
		{
			_renderer.UnRegisterMipmapInfo(_unregisterBuffer.AsArray());
		}
		_lodPendingUnregisters.Clear();
	}

	private void ProcessLodRegister()
	{
		int num = LodRegistrationsPerFrame;
		while (num > 0 && _lodPendingRegisters.Length > 0)
		{
			int index = _lodPendingRegisters.Length - 1;
			int2 int5 = _lodPendingRegisters.get_Item(index);
			_lodPendingRegisters.RemoveAtSwapBack(index);
			ProcessLodRegistration(int5.x, int5.y);
			num--;
		}
	}

	private void ProcessLodRegistration(int instArrayIndex, int lodIndex)
	{
		if ((uint)instArrayIndex >= (uint)_dataMgr.instObjSoA.lod.Length)
		{
			return;
		}
		InstObjLod instObjLod = _dataMgr.instObjSoA.lod.get_Item(instArrayIndex);
		InstObjMeta instObjMeta = _dataMgr.instObjSoA.meta.get_Item(instArrayIndex);
		InstObjCulling instObjCulling = _dataMgr.instObjSoA.culling.get_Item(instArrayIndex);
		if (lodIndex < 0 || lodIndex >= instObjLod.lodDataCount)
		{
			return;
		}
		ulong key = PackLodKey(instArrayIndex, lodIndex);
		if (_lodRegisteredIndexMap.TryGetFirstValue(key, out var _, out var _))
		{
			return;
		}
		int num = instObjLod.lodDataIdsStartIndex + lodIndex;
		if ((uint)num >= (uint)_dataMgr.lodDataIndexer.Length)
		{
			return;
		}
		int num2 = _dataMgr.lodDataIndexer.get_Item(num);
		if ((uint)num2 >= (uint)_dataMgr.lodDataList.Length)
		{
			return;
		}
		LodData lodData = _dataMgr.lodDataList.get_Item(num2);
		AzurEngine.Streaming.AssetsLoader.AssetsLoader assetsLoader = Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get();
		NativeParallelMultiHashMap<int, MipmapStreamingInfoValue> container = new NativeParallelMultiHashMap<int, MipmapStreamingInfoValue>(16, Allocator.Temp);
		for (int i = 0; i < lodData.rendererCount; i++)
		{
			int num3 = (int)lodData.rendererIdsStartIndex + i;
			if ((uint)num3 < (uint)_dataMgr.subRendererDataIndexer.Length)
			{
				int num4 = _dataMgr.subRendererDataIndexer.get_Item(num3);
				if ((uint)num4 < (uint)_dataMgr.subRendererDataList.Length)
				{
					SubRendererData subRendererData = _dataMgr.subRendererDataList.get_Item(num4);
					MipmapStreamingInfoValue item2 = new MipmapStreamingInfoValue
					{
						vertexAreaScale = instObjMeta.areaScale,
						meshMetric = subRendererData.meshMetric,
						worldBounds = new Bounds(instObjCulling.aabb.Center, instObjCulling.aabb.Extents * 2f)
					};
					container.Add(subRendererData.matIndex, item2);
				}
			}
		}
		if (container.Count() == 0)
		{
			container.Dispose();
			return;
		}
		(NativeArray<int>, int) uniqueKeyArray = container.GetUniqueKeyArray(Allocator.Temp);
		NativeArray<int> item3 = uniqueKeyArray.Item1;
		int item4 = uniqueKeyArray.Item2;
		for (int j = 0; j < item4; j++)
		{
			int num5 = item3.get_Item(j);
			var (flag, material) = assetsLoader.GetMat(num5);
			_batchBuffer.Clear();
			if (container.TryGetFirstValue(num5, out var item5, out var it2))
			{
				do
				{
					_batchBuffer.Add(in item5);
				}
				while (container.TryGetNextValue(out item5, ref it2));
			}
			if (flag && material != null && _batchBuffer.Length > 0)
			{
				NativeArray<int> array = _renderer.RegisterMipmapInfo(material, _batchBuffer.AsArray());
				int length = _allRegisteredIndices.Length;
				_allRegisteredIndices.AddRange(array);
				for (int k = 0; k < array.Length; k++)
				{
					_lodRegisteredIndexMap.Add(key, length + k);
				}
				continue;
			}
			for (int l = 0; l < _batchBuffer.Length; l++)
			{
				_lodMaterialRetryEntries.Add(new LodTsRetryEntry
				{
					instArrayIndex = instArrayIndex,
					lodIndex = lodIndex,
					matIndex = num5,
					msiv = _batchBuffer.get_Item(l)
				});
			}
		}
		item3.Dispose();
		container.Dispose();
	}

	private static ulong PackLodKey(int instArrayIndex, int lodIndex)
	{
		return ((ulong)(uint)instArrayIndex << 32) | (uint)lodIndex;
	}

	private void ProcessTileRegistration(TileBaseInfo tileKey)
	{
		NativeParallelMultiHashMap<int, MipmapStreamingInfoValue> container = new NativeParallelMultiHashMap<int, MipmapStreamingInfoValue>(128, Allocator.Temp);
		bool flag = false;
		if (_tsMipmapEntryBuffer.TryGetFirstValue(tileKey, out var item, out var it))
		{
			flag = true;
			do
			{
				container.Add(item.matIndex, item.msiv);
			}
			while (_tsMipmapEntryBuffer.TryGetNextValue(out item, ref it));
		}
		if (!flag)
		{
			if (!_dataMgr.tileCoordDict.TryGetValue(tileKey, out var item2))
			{
				container.Dispose();
				return;
			}
			Tile tile = _dataMgr.tileSoA.get_Item(item2);
			if (tile.instObjCount <= 0)
			{
				container.Dispose();
				return;
			}
			_collectBuffer.Clear();
			if (_collectBuffer.Capacity < tile.lod0SubRendererCount)
			{
				_collectBuffer.Capacity = tile.lod0SubRendererCount;
			}
			IJobParallelForExtensions.Schedule(new CollectTileMipmapEntriesJob
			{
				InstObjCulling = _dataMgr.instObjSoA.culling,
				InstObjLod = _dataMgr.instObjSoA.lod,
				InstObjMeta = _dataMgr.instObjSoA.meta,
				InstObjIndexer = _dataMgr.instObjIndexer,
				LodDataList = _dataMgr.lodDataList,
				LodDataIndexer = _dataMgr.lodDataIndexer,
				SubRendererDataList = _dataMgr.subRendererDataSoA,
				SubRendererDataIndexer = _dataMgr.subRendererDataIndexer,
				InstObjStartIndex = tile.instObjStartIndex,
				TileKey = tileKey,
				EnableBoundsFilter = _enableBoundsFilter,
				BoundsThresholdSq = _boundsThresholdSq,
				Output = _collectBuffer.AsParallelWriter()
			}, tile.instObjCount, 64).Complete();
			for (int i = 0; i < _collectBuffer.Length; i++)
			{
				container.Add(_collectBuffer.get_Item(i).matIndex, _collectBuffer.get_Item(i).msiv);
			}
		}
		if (container.Count() == 0)
		{
			container.Dispose();
			return;
		}
		using (ProfilerHelper.CollectBuffer3.Auto())
		{
			(NativeArray<int>, int) uniqueKeyArray = container.GetUniqueKeyArray(Allocator.Temp);
			NativeArray<int> item3 = uniqueKeyArray.Item1;
			int item4 = uniqueKeyArray.Item2;
			int length = _allRegisteredIndices.Length;
			for (int j = 0; j < item4; j++)
			{
				int num = item3.get_Item(j);
				var (flag2, material) = Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get().GetMat(num);
				_batchBuffer.Clear();
				if (container.TryGetFirstValue(num, out var item5, out var it2))
				{
					do
					{
						_batchBuffer.Add(in item5);
					}
					while (container.TryGetNextValue(out item5, ref it2));
				}
				if (flag2 && material != null)
				{
					NativeArray<int> array = _renderer.RegisterMipmapInfo(material, _batchBuffer.AsArray());
					_allRegisteredIndices.AddRange(array);
					continue;
				}
				using (ProfilerHelper.AddMaterialRetryEntries.Auto())
				{
					for (int k = 0; k < _batchBuffer.Length; k++)
					{
						_materialRetryEntries.Add(new TsMipmapEntry
						{
							matIndex = num,
							baseInfo = tileKey,
							msiv = _batchBuffer.get_Item(k)
						});
					}
				}
			}
			item3.Dispose();
			int num2 = _allRegisteredIndices.Length - length;
			if (num2 > 0)
			{
				_tileIndicesRangeMap.Add(tileKey, new int2(length, num2));
				_registeredTileSet.Add(tileKey);
			}
		}
		container.Dispose();
	}

	public void Dispose()
	{
		if (_tileIndicesRangeMap.IsCreated && _allRegisteredIndices.IsCreated && _unregisterBuffer.IsCreated)
		{
			_unregisterBuffer.Clear();
			NativeParallelMultiHashMap<TileBaseInfo, int2>.KeyValueEnumerator enumerator = _tileIndicesRangeMap.GetEnumerator();
			while (enumerator.MoveNext())
			{
				int2 value = enumerator.Current.Value;
				for (int i = 0; i < value.y && value.x + i < _allRegisteredIndices.Length; i++)
				{
					_unregisterBuffer.Add(_allRegisteredIndices.get_Item(value.x + i));
				}
			}
			enumerator.Dispose();
			if (_unregisterBuffer.Length > 0)
			{
				_renderer.UnRegisterMipmapInfo(_unregisterBuffer.AsArray());
			}
		}
		if (_lodRegisteredIndexMap.IsCreated && _allRegisteredIndices.IsCreated && _unregisterBuffer.IsCreated)
		{
			_unregisterBuffer.Clear();
			NativeParallelMultiHashMap<ulong, int>.KeyValueEnumerator enumerator2 = _lodRegisteredIndexMap.GetEnumerator();
			while (enumerator2.MoveNext())
			{
				int value2 = enumerator2.Current.Value;
				if ((uint)value2 < (uint)_allRegisteredIndices.Length)
				{
					_unregisterBuffer.Add(_allRegisteredIndices.get_Item(value2));
				}
			}
			enumerator2.Dispose();
			if (_unregisterBuffer.Length > 0)
			{
				_renderer.UnRegisterMipmapInfo(_unregisterBuffer.AsArray());
			}
		}
		UnityContainerUtils.SafeDispose(ref _pendingRegisterTiles);
		UnityContainerUtils.SafeDispose(ref _materialRetryEntries);
		UnityContainerUtils.SafeDispose(ref _collectBuffer);
		UnityContainerUtils.SafeDispose(ref _batchBuffer);
		UnityContainerUtils.SafeDispose(ref _unregisterBuffer);
		UnityContainerUtils.SafeDispose(ref _keysToRemove);
		UnityContainerUtils.SafeDispose(ref _lodRegisteredIndexMap);
		UnityContainerUtils.SafeDispose(ref _lodPendingRegisters);
		UnityContainerUtils.SafeDispose(ref _lodPendingUnregisters);
		UnityContainerUtils.SafeDispose(ref _lodMaterialRetryEntries);
		UnityContainerUtils.SafeDispose(ref _tileRetryGroupBuffer);
		UnityContainerUtils.SafeDispose(ref _lodRetryGroupBuffer);
		UnityContainerUtils.SafeDispose(ref _tileRunKeys);
		UnityContainerUtils.SafeDispose(ref _tileRunSpans);
		UnityContainerUtils.SafeDispose(ref _lodRetryCollectBuffer);
	}
}
