using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using AzurEngine.Events;
using AzurEngine.Internal.BRG;
using AzurEngine.Streaming.BRG.BrgData;
using AzurEngine.Streaming.BRG.Tool;
using AzurEngine.Streaming.Utils;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using TaggedAlloc;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using YooAsset;

namespace AzurEngine.Streaming.BRG.FillAll;

public class BrgDataMgr
{
	private readonly struct OriginalTileEntry(TileBaseInfo info, Tile tile)
	{
		public readonly TileBaseInfo Info = info;

		public readonly Tile Tile = tile;
	}

	private readonly struct RangeFilterTileKey(int x, int z) : IEquatable<RangeFilterTileKey>
	{
		public readonly int X = x;

		public readonly int Z = z;

		public bool Equals(RangeFilterTileKey other)
		{
			if (X == other.X)
			{
				return Z == other.Z;
			}
			return false;
		}

		public override bool Equals(object obj)
		{
			if (obj is RangeFilterTileKey other)
			{
				return Equals(other);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return (X * 397) ^ Z;
		}
	}

	private class CombinedTileData
	{
		public Bounds Bounds;

		public readonly List<int> InstIndices = new List<int>();

		private readonly HashSet<int> _instSet = new HashSet<int>();

		private int _rawSubRendererCount;

		private int _rawLod0SubRendererCount;

		public int SubRendererCount;

		public int Lod0SubRendererCount;

		public CombinedTileData(Bounds bounds)
		{
			Bounds = bounds;
		}

		public void ExpandBounds(Bounds bounds)
		{
			Bounds.Encapsulate(bounds);
		}

		public void AccumulateRawRendererCounts(int subRendererCount, int lod0SubRendererCount)
		{
			_rawSubRendererCount += subRendererCount;
			_rawLod0SubRendererCount += lod0SubRendererCount;
		}

		public void AddInstance(int instIndex)
		{
			if (_instSet.Add(instIndex))
			{
				InstIndices.Add(instIndex);
			}
		}

		public void SortInstances()
		{
			if (InstIndices.Count > 1)
			{
				InstIndices.Sort();
			}
		}

		public void ComputeRendererCounts(NativeArray<InstObjMeta> instObjMetas)
		{
			if (!instObjMetas.IsCreated || instObjMetas.Length == 0)
			{
				SubRendererCount = _rawSubRendererCount;
				Lod0SubRendererCount = _rawLod0SubRendererCount;
				return;
			}
			SubRendererCount = 0;
			Lod0SubRendererCount = 0;
			foreach (int instIndex in InstIndices)
			{
				if ((uint)instIndex < (uint)instObjMetas.Length)
				{
					InstObjMeta instObjMeta = instObjMetas.get_Item(instIndex);
					SubRendererCount += instObjMeta.subRendererCount;
					Lod0SubRendererCount += instObjMeta.lod0SubRendererCount;
				}
			}
		}
	}

	private static BrgDataMgr _instance;

	public static HashSet<string> globalTsDisabledLevelNames = new HashSet<string>();

	private RetileType _retileType;

	public SceneLevels sceneLevels;

	private AssetHandle _sceneLevelsHandle;

	public NativeHashMap<uint, BrgHlodInfo> hlodInfos;

	public NativeArray<BrgHlod1Info> hlod1Infos;

	public NativeArray<BrgHlod0Info> hlod0Infos;

	public NativeArray<int> hlodObjIds;

	public NativeArray<int> hlodEdgeObjIds;

	public NativeArray<Level> levelList;

	public NativeArray<int> levelStatus;

	public NativeArray<int> levelDebugEnableStatus;

	public NativeArray<Tile> tileArr;

	public TileSoA tileSoA;

	public NativeHashMap<TileBaseInfo, int> tileCoordDict;

	public NativeArray<InstObj> instIdObjList;

	public InstObjSoA instObjSoA;

	public NativeArray<int> instObjIndexer;

	public NativeArray<SubRendererData> shadowProxyList;

	public SubRendererDataSoA shadowProxySoA;

	public NativeArray<int> shadowProxyIndexer;

	public NativeArray<LodData> lodDataList;

	public NativeArray<int> lodDataIndexer;

	public NativeArray<SubRendererData> subRendererDataList;

	public SubRendererDataSoA subRendererDataSoA;

	public NativeArray<int> subRendererDataIndexer;

	public NativeArray<RangeFilter> rangeFilterList;

	public NativeArray<int> rangeFilterIndexer;

	public NativeArray<int> tileMeshIndexer;

	public NativeArray<int> tileMatIndexer;

	public NativeHashMap<uint, LoadPriority> levelPriorityMap;

	public NativeParallelHashSet<uint> tsDisabledLevelSet;

	public bool enableBoundsFilter;

	public float boundsThresholdSq;

	public RetileType RetileType
	{
		get
		{
			return _retileType;
		}
		set
		{
			_retileType = value;
		}
	}

	public int dataVersion => sceneLevels?.dataVersion ?? 0;

	public static BrgDataMgr Get()
	{
		return _instance ?? (_instance = new BrgDataMgr());
	}

	public void LoadSceneData(string platform, string sceneName, RunMode runMode)
	{
		bool independentMode = runMode != RunMode.Runtime;
		string sceneLevelsPath = StreamingDataPath.SceneLevelsPath(platform, sceneName, independentMode);
		EssentialDataProvider.CheckPathAndLoad(sceneLevelsPath, () =>
		{
			if (runMode != RunMode.DebugWithAssets)
			{
				_sceneLevelsHandle = AzurAssets.LoadAssetSync<SceneLevels>(sceneLevelsPath);
				sceneLevels = _sceneLevelsHandle.AssetObject as SceneLevels;
			}
		});
		if (sceneLevels == null)
		{
			MJLog.LogError("[BRG] SceneLevels could not be loaded: {0}", sceneLevelsPath);
			throw new InvalidDataException($"SceneLevels could not be loaded: {sceneLevelsPath}");
		}
		if (sceneLevels.dataVersion != 3)
		{
			MJLog.LogError("[BRG] Unsupported baked data version: {0}, expected: {1}. Run the BRG baked-data upgrade tool or rebake the scene.", sceneLevels.dataVersion, 3);
			throw new InvalidDataException($"Unsupported BRG baked data version {sceneLevels.dataVersion}; expected {3}.");
		}
		string hlodInfosPath = StreamingDataPath.HlodInfosPath(platform, sceneName, independentMode);
		EssentialDataProvider.CheckPathAndLoad(hlodInfosPath, () =>
		{
			hlodInfos = BrgDataDeserializer.Deserialize<uint, BrgHlodInfo>(hlodInfosPath, Allocator.Persistent, independentMode);
		});
		string hlod1InfosPath = StreamingDataPath.Hlod1InfosPath(platform, sceneName, independentMode);
		EssentialDataProvider.CheckPathAndLoad(hlod1InfosPath, () =>
		{
			hlod1Infos = BrgDataDeserializer.DeserializeArr<BrgHlod1Info>(hlod1InfosPath, Allocator.Persistent, independentMode);
		});
		string hlod0InfosPath = StreamingDataPath.Hlod0InfosPath(platform, sceneName, independentMode);
		EssentialDataProvider.CheckPathAndLoad(hlod0InfosPath, () =>
		{
			hlod0Infos = BrgDataDeserializer.DeserializeArr<BrgHlod0Info>(hlod0InfosPath, Allocator.Persistent, independentMode);
		});
		string hlodObjIdsPath = StreamingDataPath.HlodObjIdsPath(platform, sceneName, independentMode);
		EssentialDataProvider.CheckPathAndLoad(hlodObjIdsPath, () =>
		{
			hlodObjIds = BrgDataDeserializer.DeserializeArr<int>(hlodObjIdsPath, Allocator.Persistent, independentMode);
		});
		string hlodEdgeObjIdsPath = StreamingDataPath.HlodEdgeObjIdsPath(platform, sceneName, independentMode);
		EssentialDataProvider.CheckPathAndLoad(hlodEdgeObjIdsPath, () =>
		{
			hlodEdgeObjIds = BrgDataDeserializer.DeserializeArr<int>(hlodEdgeObjIdsPath, Allocator.Persistent, independentMode);
		});
		string levelListPath = StreamingDataPath.LevelListPath(platform, sceneName, independentMode);
		EssentialDataProvider.CheckPathAndLoad(levelListPath, () =>
		{
			levelList = BrgDataDeserializer.DeserializeArr<Level>(levelListPath, Allocator.Persistent, independentMode);
			if (levelList.IsCreated)
			{
				levelStatus = NativeTagFactory.CreateArray<int>(levelList.Length, Allocator.Persistent, NativeTagId.BrgDispatcher_Data);
				levelDebugEnableStatus = NativeTagFactory.CreateArray<int>(levelList.Length, Allocator.Persistent, NativeTagId.BrgDispatcher_Data);
				levelPriorityMap = NativeTagFactory.CreateHashMap<uint, LoadPriority>(levelList.Length, Allocator.Persistent, NativeTagId.BrgDispatcher_Data);
			}
			if (sceneLevels.levelBaseInfos != null)
			{
				tsDisabledLevelSet = new NativeParallelHashSet<uint>(sceneLevels.levelBaseInfos.Count, Allocator.Persistent);
				foreach (SceneLevels.LevelBaseInfo levelBaseInfo in sceneLevels.levelBaseInfos)
				{
					if (!levelBaseInfo.enableTextureStreaming)
					{
						tsDisabledLevelSet.Add(levelBaseInfo.levelId);
					}
				}
			}
			else
			{
				tsDisabledLevelSet = new NativeParallelHashSet<uint>(0, Allocator.Persistent);
			}
			if (globalTsDisabledLevelNames.Count > 0 && sceneLevels.levelBaseInfos != null)
			{
				foreach (SceneLevels.LevelBaseInfo levelBaseInfo2 in sceneLevels.levelBaseInfos)
				{
					if (globalTsDisabledLevelNames.Contains(levelBaseInfo2.levelName))
					{
						tsDisabledLevelSet.Add(levelBaseInfo2.levelId);
					}
				}
			}
			enableBoundsFilter = sceneLevels.enableBoundsFilter;
			boundsThresholdSq = sceneLevels.boundsThresholdSq;
		});
		string tileListPath = StreamingDataPath.TileListPath(platform, sceneName, independentMode);
		EssentialDataProvider.CheckPathAndLoad(tileListPath, () =>
		{
			tileArr = BrgDataDeserializer.DeserializeArr<Tile>(tileListPath, Allocator.Persistent, independentMode);
		});
		ConvertTileArrToSoA();
		string tileCoordDictPath = StreamingDataPath.TileCoordDictPath(platform, sceneName, independentMode);
		EssentialDataProvider.CheckPathAndLoad(tileCoordDictPath, () =>
		{
			tileCoordDict = BrgDataDeserializer.Deserialize<TileBaseInfo, int>(tileCoordDictPath, Allocator.Persistent, independentMode);
		});
		string instObjListPath = StreamingDataPath.InstObjListPath2(platform, sceneName, independentMode);
		EssentialDataProvider.CheckPathAndLoad(instObjListPath, () =>
		{
			instIdObjList = BrgDataDeserializer.DeserializeArr<InstObj>(instObjListPath, Allocator.Persistent, independentMode);
		});
		if (instIdObjList.IsCreated && instIdObjList.Length > 0)
		{
			int length = instIdObjList.Length;
			instObjSoA.Allocate(length, Allocator.Persistent, NativeTagId.BRGSceneRuntimeDatas);
			IJobParallelForExtensions.Schedule(new InstObjAoSToSoAJob
			{
				src = instIdObjList,
				culling = instObjSoA.culling,
				lod = instObjSoA.lod,
				meta = instObjSoA.meta,
				transform = instObjSoA.transform
			}, length, math.max(1, length / 16)).Complete();
			UnityContainerUtils.SafeDispose(ref instIdObjList);
		}
		string instObjIndexerPath = StreamingDataPath.InstObjIndexerPath(platform, sceneName, independentMode);
		EssentialDataProvider.CheckPathAndLoad(instObjIndexerPath, () =>
		{
			instObjIndexer = BrgDataDeserializer.DeserializeArr<int>(instObjIndexerPath, Allocator.Persistent, independentMode);
		});
		string shadowProxyListPath = StreamingDataPath.ShadowProxyListPath(platform, sceneName, independentMode);
		EssentialDataProvider.CheckPathAndLoad(shadowProxyListPath, () =>
		{
			shadowProxyList = BrgDataDeserializer.DeserializeArr<SubRendererData>(shadowProxyListPath, Allocator.Persistent, independentMode);
		});
		ConvertSubRendererDataToSoA(shadowProxyList, ref shadowProxySoA);
		string shadowProxyIndexerPath = StreamingDataPath.ShadowProxyIndexerPath(platform, sceneName, independentMode);
		EssentialDataProvider.CheckPathAndLoad(shadowProxyIndexerPath, () =>
		{
			shadowProxyIndexer = BrgDataDeserializer.DeserializeArr<int>(shadowProxyIndexerPath, Allocator.Persistent, independentMode);
		});
		string lodDataListPath = StreamingDataPath.LodDataListPath(platform, sceneName, independentMode);
		EssentialDataProvider.CheckPathAndLoad(lodDataListPath, () =>
		{
			lodDataList = BrgDataDeserializer.DeserializeArr<LodData>(lodDataListPath, Allocator.Persistent, independentMode);
		});
		string lodDataIndexerPath = StreamingDataPath.LodDataIndexerPath(platform, sceneName, independentMode);
		EssentialDataProvider.CheckPathAndLoad(lodDataIndexerPath, () =>
		{
			lodDataIndexer = BrgDataDeserializer.DeserializeArr<int>(lodDataIndexerPath, Allocator.Persistent, independentMode);
		});
		string subRendererDataListPath = StreamingDataPath.SubRendererDataListPath(platform, sceneName, independentMode);
		EssentialDataProvider.CheckPathAndLoad(subRendererDataListPath, () =>
		{
			subRendererDataList = BrgDataDeserializer.DeserializeArr<SubRendererData>(subRendererDataListPath, Allocator.Persistent, independentMode);
		});
		ConvertSubRendererDataToSoA(subRendererDataList, ref subRendererDataSoA);
		string subRendererDataIndexerPath = StreamingDataPath.SubRendererDataIndexerPath(platform, sceneName, independentMode);
		EssentialDataProvider.CheckPathAndLoad(subRendererDataIndexerPath, () =>
		{
			subRendererDataIndexer = BrgDataDeserializer.DeserializeArr<int>(subRendererDataIndexerPath, Allocator.Persistent, independentMode);
		});
		string rangeFilterListPath = StreamingDataPath.RangeFilterListPath(platform, sceneName, independentMode);
		EssentialDataProvider.CheckPathAndLoad(rangeFilterListPath, () =>
		{
			rangeFilterList = BrgDataDeserializer.DeserializeArr<RangeFilter>(rangeFilterListPath, Allocator.Persistent, independentMode);
		});
		string rangeFilterIndexerPath = StreamingDataPath.RangeFilterIndexerPath(platform, sceneName, independentMode);
		EssentialDataProvider.CheckPathAndLoad(rangeFilterIndexerPath, () =>
		{
			rangeFilterIndexer = BrgDataDeserializer.DeserializeArr<int>(rangeFilterIndexerPath, Allocator.Persistent, independentMode);
		});
		string tileMeshIndexerPath = StreamingDataPath.TileMeshIndexerPath(platform, sceneName, independentMode);
		EssentialDataProvider.CheckPathAndLoad(tileMeshIndexerPath, () =>
		{
			tileMeshIndexer = BrgDataDeserializer.DeserializeArr<int>(tileMeshIndexerPath, Allocator.Persistent, independentMode);
		});
		string tileMatIndexerPath = StreamingDataPath.TileMatIndexerPath(platform, sceneName, independentMode);
		EssentialDataProvider.CheckPathAndLoad(tileMatIndexerPath, () =>
		{
			tileMatIndexer = BrgDataDeserializer.DeserializeArr<int>(tileMatIndexerPath, Allocator.Persistent, independentMode);
		});
		SortLevels();
		InitLevelStatus();
		SetLoadingPriority();
	}

	private void ConvertTileArrToSoA()
	{
		tileSoA.Dispose();
		if (tileArr.IsCreated && tileArr.Length > 0)
		{
			int length = tileArr.Length;
			tileSoA.Allocate(length, Allocator.Persistent, NativeTagId.BRGSceneRuntimeDatas);
			IJobParallelForExtensions.Schedule(new TileAoSToSoAJob
			{
				src = tileArr,
				xIndices = tileSoA.xIndices,
				zIndices = tileSoA.zIndices,
				tileBounds = tileSoA.tileBounds,
				instObjStartIndices = tileSoA.instObjStartIndices,
				instObjCounts = tileSoA.instObjCounts,
				subRendererCounts = tileSoA.subRendererCounts,
				lod0SubRendererCounts = tileSoA.lod0SubRendererCounts,
				isHlod = tileSoA.isHlod,
				tileMeshStartIndices = tileSoA.tileMeshStartIndices,
				tileMeshCounts = tileSoA.tileMeshCounts,
				tileMatStartIndices = tileSoA.tileMatStartIndices,
				tileMatCounts = tileSoA.tileMatCounts
			}, length, math.max(1, length / 16)).Complete();
		}
	}

	private static void ConvertSubRendererDataToSoA(NativeArray<SubRendererData> source, ref SubRendererDataSoA target)
	{
		target.Dispose();
		if (source.IsCreated && source.Length > 0)
		{
			int length = source.Length;
			target.Allocate(length, Allocator.Persistent, NativeTagId.BRGSceneRuntimeDatas);
			IJobParallelForExtensions.Schedule(new SubRendererDataAoSToSoAJob
			{
				src = source,
				meshIds = target.meshIds,
				matIndices = target.matIndices,
				subMeshIndices = target.subMeshIndices,
				negScales = target.negScales,
				meshMetrics = target.meshMetrics
			}, length, math.max(1, length / 16)).Complete();
		}
	}

	public void RetileDataConditions(string sceneName, RunMode runMode = RunMode.Runtime, Func<bool> ReRetileSetting = null)
	{
		if (RetileType == RetileType.Global)
		{
			SceneInfo sceneInfo = BrgConfigMgr.Get().GetSceneInfo(sceneName);
			if (sceneInfo != null)
			{
				LoaderConfigs.CombineTileCounts = new int[sceneInfo.newRetileRanges.Count];
				for (int i = 0; i < sceneInfo.newRetileRanges.Count; i++)
				{
					int combineTileCount = sceneInfo.newRetileRanges.get_Item(i);
					SetLevelCombineCount(i, combineTileCount);
				}
				RetileData(LoaderConfigs.CombineTileCount, LoaderConfigs.CombineTileCounts);
			}
		}
		else if (RetileType == RetileType.Default)
		{
			if (runMode == RunMode.DebugWithAssets && ReRetileSetting != null)
			{
				LoaderConfigs.CombineTileCounts = new int[levelList.Length];
				if (!ReRetileSetting())
				{
					for (int j = 0; j < levelList.Length; j++)
					{
						for (int k = 0; k < sceneLevels.levelBaseInfos.Count; k++)
						{
							SceneLevels.LevelBaseInfo levelBaseInfo = sceneLevels.levelBaseInfos.get_Item(k);
							if (levelBaseInfo.levelId.Equals(levelList.get_Item(j).id))
							{
								LoaderConfigs.CombineTileCounts[j] = levelBaseInfo.retileRange;
							}
						}
					}
				}
			}
			else
			{
				LoaderConfigs.CombineTileCounts = new int[levelList.Length];
				for (int l = 0; l < levelList.Length; l++)
				{
					for (int m = 0; m < sceneLevels.levelBaseInfos.Count; m++)
					{
						SceneLevels.LevelBaseInfo levelBaseInfo2 = sceneLevels.levelBaseInfos.get_Item(m);
						if (levelBaseInfo2.levelId.Equals(levelList.get_Item(l).id))
						{
							LoaderConfigs.CombineTileCounts[l] = levelBaseInfo2.retileRange;
						}
					}
				}
			}
			RetileData(LoaderConfigs.CombineTileCount, LoaderConfigs.CombineTileCounts);
		}
		else if (RetileType == RetileType.Setting)
		{
			LoaderConfigs.CombineTileCounts = new int[levelList.Length];
			DeviceGradingManager.ApplyQualityRetileParams(sceneName);
			RetileData(LoaderConfigs.CombineTileCount, LoaderConfigs.CombineTileCounts);
		}
		else
		{
			RetileData(LoaderConfigs.CombineTileCount, LoaderConfigs.CombineTileCounts);
		}
		ValidateTileInstancePartition(sceneName);
		RebuildTileShadowProxyCounts();
	}

	private void ValidateTileInstancePartition(string sceneName)
	{
		if (!tileArr.IsCreated || !instObjIndexer.IsCreated || !instObjSoA.meta.IsCreated)
		{
			throw new InvalidDataException("Invalid BRG Tile instance partition for '" + sceneName + "': required data is missing.");
		}
		int length = instObjSoA.Length;
		if (instObjSoA.meta.Length != length || instObjIndexer.Length > length)
		{
			throw new InvalidDataException("Invalid BRG Tile instance partition for '" + sceneName + "': instance array lengths do not match.");
		}
		int num = 0;
		for (int i = 0; i < tileArr.Length; i++)
		{
			Tile tile = tileArr.get_Item(i);
			if (tile.instObjStartIndex != num || tile.instObjCount < 0 || tile.instObjCount > instObjIndexer.Length - num)
			{
				throw new InvalidDataException($"Invalid BRG Tile instance partition for '{sceneName}': Tile {i} has a non-contiguous instance span.");
			}
			num += tile.instObjCount;
		}
		if (num != instObjIndexer.Length)
		{
			throw new InvalidDataException("Invalid BRG Tile instance partition for '" + sceneName + "': Tile spans do not cover the instance indexer.");
		}
		NativeArray<byte> nativeArray = new NativeArray<byte>(length, Allocator.Temp);
		try
		{
			for (int j = 0; j < length; j++)
			{
				if (instObjSoA.meta.get_Item(j).objIndex != j)
				{
					throw new InvalidDataException("Invalid BRG Tile instance partition for '" + sceneName + "': InstObj IDs are not dense SoA indices.");
				}
			}
			for (int k = 0; k < instObjIndexer.Length; k++)
			{
				int num2 = instObjIndexer.get_Item(k);
				if ((uint)num2 >= (uint)length || nativeArray.get_Item(num2) != 0)
				{
					throw new InvalidDataException($"Invalid BRG Tile instance partition for '{sceneName}': InstObj {num2} has invalid or duplicate Tile ownership.");
				}
				nativeArray.set_Item(num2, (byte)1);
			}
		}
		finally
		{
			nativeArray.Dispose();
		}
	}

	private void RebuildTileShadowProxyCounts()
	{
		if (tileSoA.Length != 0)
		{
			IJobParallelForExtensions.Schedule(new TileShadowProxyCountJob
			{
				instObjStartIndices = tileSoA.instObjStartIndices,
				instObjCounts = tileSoA.instObjCounts,
				instObjIndexer = instObjIndexer,
				instObjMeta = instObjSoA.meta,
				shadowProxyCounts = tileSoA.shadowProxyCounts
			}, tileSoA.Length, math.max(1, tileSoA.Length / 16)).Complete();
		}
	}

	public void SetLevelCombineCount(int levelIndex, int combineTileCount)
	{
		SceneLevels.LevelBaseInfo levelBaseInfo = sceneLevels.levelBaseInfos.get_Item(levelIndex);
		for (int i = 0; i < levelList.Length; i++)
		{
			if (levelBaseInfo.levelId.Equals(levelList.get_Item(i).id))
			{
				LoaderConfigs.CombineTileCounts[i] = combineTileCount;
			}
		}
	}

	public int GetLevelCombineCount(int levelIndex)
	{
		SceneLevels.LevelBaseInfo levelBaseInfo = sceneLevels.levelBaseInfos.get_Item(levelIndex);
		for (int i = 0; i < levelList.Length; i++)
		{
			if (levelBaseInfo.levelId.Equals(levelList.get_Item(i).id))
			{
				return LoaderConfigs.CombineTileCounts[i];
			}
		}
		return -1;
	}

	public void UnloadSceneData()
	{
		try
		{
			_sceneLevelsHandle?.Release();
			sceneLevels = null;
		}
		catch (Exception)
		{
		}
		UnityContainerUtils.SafeDispose(ref hlodInfos);
		UnityContainerUtils.SafeDispose(ref hlod1Infos);
		UnityContainerUtils.SafeDispose(ref hlod0Infos);
		UnityContainerUtils.SafeDispose(ref hlodObjIds);
		UnityContainerUtils.SafeDispose(ref hlodEdgeObjIds);
		UnityContainerUtils.SafeDispose(ref levelList);
		UnityContainerUtils.SafeDispose(ref levelPriorityMap);
		UnityContainerUtils.SafeDispose(ref tsDisabledLevelSet);
		UnityContainerUtils.SafeDispose(ref levelStatus);
		UnityContainerUtils.SafeDispose(ref levelDebugEnableStatus);
		UnityContainerUtils.SafeDispose(ref tileArr);
		tileSoA.Dispose();
		UnityContainerUtils.SafeDispose(ref tileCoordDict);
		UnityContainerUtils.SafeDispose(ref instIdObjList);
		instObjSoA.Dispose();
		UnityContainerUtils.SafeDispose(ref instObjIndexer);
		UnityContainerUtils.SafeDispose(ref shadowProxyList);
		shadowProxySoA.Dispose();
		UnityContainerUtils.SafeDispose(ref shadowProxyIndexer);
		UnityContainerUtils.SafeDispose(ref lodDataList);
		UnityContainerUtils.SafeDispose(ref lodDataIndexer);
		UnityContainerUtils.SafeDispose(ref subRendererDataList);
		subRendererDataSoA.Dispose();
		UnityContainerUtils.SafeDispose(ref subRendererDataIndexer);
		UnityContainerUtils.SafeDispose(ref rangeFilterList);
		UnityContainerUtils.SafeDispose(ref rangeFilterIndexer);
		UnityContainerUtils.SafeDispose(ref tileMeshIndexer);
		UnityContainerUtils.SafeDispose(ref tileMatIndexer);
	}

	private void SortLevels()
	{
		if (sceneLevels == null || sceneLevels.levelBaseInfos == null || sceneLevels.levelBaseInfos.Count == 0 || !levelList.IsCreated || levelList.Length == 0)
		{
			return;
		}
		int length = levelList.Length;
		int count = sceneLevels.levelBaseInfos.Count;
		NativeHashMap<uint, int> nativeHashMap = new NativeHashMap<uint, int>(count, Allocator.Temp);
		NativeArray<int> nativeArray = new NativeArray<int>(length, Allocator.Temp);
		NativeArray<int> nativeArray2 = new NativeArray<int>(length, Allocator.Temp);
		NativeArray<Level> src = new NativeArray<Level>(length, Allocator.Temp);
		try
		{
			for (int i = 0; i < count; i++)
			{
				uint levelId = sceneLevels.levelBaseInfos.get_Item(i).levelId;
				nativeHashMap.TryAdd(levelId, i);
			}
			for (int j = 0; j < length; j++)
			{
				nativeArray.set_Item(j, j);
				nativeArray2.set_Item(j, nativeHashMap.TryGetValue(levelList.get_Item(j).id, out var item) ? item : int.MaxValue);
			}
			for (int k = 1; k < length; k++)
			{
				int num = nativeArray2.get_Item(k);
				int value = nativeArray.get_Item(k);
				int num2 = k - 1;
				while (num2 >= 0 && nativeArray2.get_Item(num2) > num)
				{
					nativeArray2.set_Item(num2 + 1, nativeArray2.get_Item(num2));
					nativeArray.set_Item(num2 + 1, nativeArray.get_Item(num2));
					num2--;
				}
				nativeArray2.set_Item(num2 + 1, num);
				nativeArray.set_Item(num2 + 1, value);
			}
			for (int l = 0; l < length; l++)
			{
				src.set_Item(l, levelList.get_Item(nativeArray.get_Item(l)));
			}
			NativeArray<Level>.Copy(src, levelList);
		}
		finally
		{
			nativeHashMap.Dispose();
			nativeArray.Dispose();
			nativeArray2.Dispose();
			src.Dispose();
		}
	}

	private void InitLevelStatus()
	{
		if (!levelList.IsCreated || !levelStatus.IsCreated || !levelDebugEnableStatus.IsCreated)
		{
			return;
		}
		for (int i = 0; i < levelList.Length; i++)
		{
			bool flag = true;
			if (sceneLevels?.levelBaseInfos != null)
			{
				foreach (SceneLevels.LevelBaseInfo levelBaseInfo in sceneLevels.levelBaseInfos)
				{
					if (levelBaseInfo.levelId == levelList.get_Item(i).id)
					{
						flag = levelBaseInfo.defaultEnable;
						break;
					}
				}
			}
			levelStatus.set_Item(i, flag ? 1 : 0);
			levelDebugEnableStatus.set_Item(i, 0);
		}
	}

	private void SetLoadingPriority()
	{
		foreach (SceneLevels.LevelBaseInfo levelBaseInfo in sceneLevels.levelBaseInfos)
		{
			if (levelBaseInfo.levelName == "建筑")
			{
				levelPriorityMap.Add(levelBaseInfo.levelId, AssetLoadPriority.GetPriority("Scene_Building"));
			}
			if (levelBaseInfo.levelName == "常驻")
			{
				levelPriorityMap.Add(levelBaseInfo.levelId, AssetLoadPriority.GetPriority("Scene_Stable"));
			}
			else if (levelBaseInfo.levelName == "雾效")
			{
				levelPriorityMap.Add(levelBaseInfo.levelId, AssetLoadPriority.GetPriority("Scene_Fog"));
			}
			else if (levelBaseInfo.levelName == "山石")
			{
				levelPriorityMap.Add(levelBaseInfo.levelId, AssetLoadPriority.GetPriority("Scene_Rock"));
			}
			else if (levelBaseInfo.levelName == "树")
			{
				levelPriorityMap.Add(levelBaseInfo.levelId, AssetLoadPriority.GetPriority("Scene_Tree"));
			}
		}
		levelPriorityMap.Add(0u, AssetLoadPriority.GetPriority("Scene_Size"));
		levelPriorityMap.Add(1u, AssetLoadPriority.GetPriority("Scene_Hlod"));
	}

	public void RegisterAutoProfiler()
	{
		BrgAutoTestRegistry instance = BrgAutoTestRegistry.Instance;
		for (int i = 0; i < sceneLevels.levelBaseInfos.Count; i++)
		{
			int i2 = i;
			SceneLevels.LevelBaseInfo levelBaseInfo = sceneLevels.levelBaseInfos.get_Item(i);
			instance.RegisterAutoTestStep(levelBaseInfo.levelName, () =>
			{
				EngineEventManager.Trigger(new EngineEvents.EnableLevel
				{
					levelIndex = i2,
					enable = false
				});
			}, 10f, 5f, isIndirect: false, () =>
			{
				EngineEventManager.Trigger(new EngineEvents.EnableLevel
				{
					levelIndex = i2,
					enable = true
				});
			}, 30f, isBrg: true);
		}
		instance.RegisterAutoTestStep("BRG AOI", () =>
		{
			LoaderConfigs.AoiBrgOnPerformCulling = false;
		}, 10f, 5f, isIndirect: false, () =>
		{
			LoaderConfigs.AoiBrgOnPerformCulling = true;
		}, 30f, isBrg: true);
		instance.RegisterAutoTestStep("HLOD", () =>
		{
			GameObject.Find("[HLOD]").SetActive(value: false);
		}, 10f, 5f, isIndirect: false, () =>
		{
			GameObject gameObject = GameObject.Find("[HLOD]");
			if (gameObject != null)
			{
				gameObject.SetActive(value: true);
			}
		}, 30f, isBrg: true);
		instance.RegisterAutoTestStep("屏蔽地图AOI", () =>
		{
			if (AzurWorld.AOI != null)
			{
				AzurWorld.AOI.SetAllDisable(disable: true, EAOIDisableType.DisableAll, EAOIDisableReason.GM);
			}
		}, 10f, 5f, isIndirect: false, () =>
		{
			if (AzurWorld.AOI != null)
			{
				AzurWorld.AOI.SetAllDisable(disable: false, EAOIDisableType.DisableAll, EAOIDisableReason.GM);
			}
		}, 30f);
	}

	public void RetileData(int inCombineTileCount, int[] combineTileCounts)
	{
		bool flag = combineTileCounts != null && combineTileCounts.Length > 1;
		if ((!flag && inCombineTileCount <= 1) || !levelList.IsCreated || levelList.Length == 0 || !tileArr.IsCreated || tileArr.Length == 0 || !tileCoordDict.IsCreated)
		{
			return;
		}
		NativeArray<Tile> nativeArray = tileArr;
		NativeArray<int> nativeArray2 = instObjIndexer;
		NativeHashMap<TileBaseInfo, int> nativeHashMap = tileCoordDict;
		NativeArray<int> nativeArray3 = tileMeshIndexer;
		NativeArray<int> nativeArray4 = tileMatIndexer;
		NativeKeyValueArrays<TileBaseInfo, int> keyValueArrays = nativeHashMap.GetKeyValueArrays(Allocator.Temp);
		try
		{
			Dictionary<uint, List<OriginalTileEntry>> dictionary = new Dictionary<uint, List<OriginalTileEntry>>(levelList.Length);
			NativeArray<TileBaseInfo> keys = keyValueArrays.Keys;
			NativeArray<int> values = keyValueArrays.Values;
			for (int i = 0; i < values.Length; i++)
			{
				TileBaseInfo info = keys.get_Item(i);
				int num = values.get_Item(i);
				if ((uint)num < (uint)nativeArray.Length)
				{
					Tile tile = nativeArray.get_Item(num);
					if (!dictionary.TryGetValue(info.levelId, out var value))
					{
						value = new List<OriginalTileEntry>();
						dictionary.Add(info.levelId, value);
					}
					value.Add(new OriginalTileEntry(info, tile));
				}
			}
			List<Tile> newTiles = new List<Tile>(nativeArray.Length);
			List<int> list = new List<int>(nativeArray2.IsCreated ? nativeArray2.Length : 0);
			List<int> list2 = new List<int>(nativeArray3.IsCreated ? nativeArray3.Length : 0);
			List<int> list3 = new List<int>(nativeArray4.IsCreated ? nativeArray4.Length : 0);
			List<TileBaseInfo> list4 = new List<TileBaseInfo>(values.Length);
			List<int> list5 = new List<int>(values.Length);
			for (int j = 0; j < levelList.Length; j++)
			{
				int num2 = ((!flag || j >= combineTileCounts.Length) ? inCombineTileCount : combineTileCounts[j]);
				Level level = levelList.get_Item(j);
				uint id = level.id;
				if (num2 <= 0)
				{
					ResetLevelData(ref level, j);
					continue;
				}
				level.levelTileSize *= num2;
				if (!dictionary.TryGetValue(id, out var value2) || value2.Count == 0)
				{
					ResetLevelData(ref level, j);
					continue;
				}
				Dictionary<RangeFilterTileKey, CombinedTileData> dictionary2 = new Dictionary<RangeFilterTileKey, CombinedTileData>(value2.Count);
				int num3 = int.MaxValue;
				int num4 = int.MinValue;
				int num5 = int.MaxValue;
				int num6 = int.MinValue;
				foreach (OriginalTileEntry item3 in value2)
				{
					int num7 = Mathf.FloorToInt((float)item3.Info.xIndex / (float)num2);
					int num8 = Mathf.FloorToInt((float)item3.Info.zIndex / (float)num2);
					num3 = math.min(num3, num7);
					num4 = math.max(num4, num7);
					num5 = math.min(num5, num8);
					num6 = math.max(num6, num8);
					RangeFilterTileKey key = new RangeFilterTileKey(num7, num8);
					if (!dictionary2.TryGetValue(key, out var value3))
					{
						value3 = new CombinedTileData(item3.Tile.tileBounds);
						dictionary2.Add(key, value3);
					}
					else
					{
						value3.ExpandBounds(item3.Tile.tileBounds);
					}
					value3.AccumulateRawRendererCounts(item3.Tile.subRendererCount, item3.Tile.lod0SubRendererCount);
					if (nativeArray2.IsCreated && item3.Tile.instObjCount > 0)
					{
						int instObjStartIndex = item3.Tile.instObjStartIndex;
						int x = instObjStartIndex + item3.Tile.instObjCount;
						x = math.min(x, nativeArray2.Length);
						for (int k = instObjStartIndex; k < x; k++)
						{
							value3.AddInstance(nativeArray2.get_Item(k));
						}
					}
				}
				int num9 = 0;
				int num10 = 0;
				foreach (CombinedTileData value4 in dictionary2.Values)
				{
					value4.SortInstances();
					value4.ComputeRendererCounts(instObjSoA.meta);
					num9 += value4.SubRendererCount;
					num10 += value4.Lod0SubRendererCount;
				}
				int num11 = num4 - num3 + 1;
				int num12 = num6 - num5 + 1;
				List<RangeFilterTileKey> list6 = new List<RangeFilterTileKey>(dictionary2.Keys);
				list6.Sort((RangeFilterTileKey a, RangeFilterTileKey b) =>
				{
					int z = a.Z;
					int num27 = z.CompareTo(b.Z);
					if (num27 != 0)
					{
						return num27;
					}
					z = a.X;
					return z.CompareTo(b.X);
				});
				int count = newTiles.Count;
				foreach (RangeFilterTileKey item4 in list6)
				{
					CombinedTileData combinedTileData = dictionary2.get_Item(item4);
					int count2 = list.Count;
					int count3 = combinedTileData.InstIndices.Count;
					list.AddRange(combinedTileData.InstIndices);
					HashSet<int> hashSet = new HashSet<int>();
					HashSet<int> hashSet2 = new HashSet<int>();
					if (instObjSoA.Length > 0 && lodDataList.IsCreated && lodDataIndexer.IsCreated && subRendererDataList.IsCreated && subRendererDataIndexer.IsCreated)
					{
						foreach (int instIndex in combinedTileData.InstIndices)
						{
							if ((uint)instIndex >= (uint)instObjSoA.Length)
							{
								continue;
							}
							InstObjLod instObjLod = instObjSoA.lod.get_Item(instIndex);
							InstObjMeta instObjMeta = instObjSoA.meta.get_Item(instIndex);
							for (int num13 = 0; num13 < instObjLod.lodDataCount; num13++)
							{
								int num14 = instObjLod.lodDataIdsStartIndex + num13;
								if ((uint)num14 >= (uint)lodDataIndexer.Length)
								{
									continue;
								}
								int num15 = lodDataIndexer.get_Item(num14);
								if ((uint)num15 >= (uint)lodDataList.Length)
								{
									continue;
								}
								LodData lodData = lodDataList.get_Item(num15);
								for (int num16 = 0; num16 < lodData.subRendererCount; num16++)
								{
									int num17 = (int)lodData.rendererIdsStartIndex + num16;
									if ((uint)num17 < (uint)subRendererDataIndexer.Length)
									{
										int num18 = subRendererDataIndexer.get_Item(num17);
										if ((uint)num18 < (uint)subRendererDataList.Length)
										{
											SubRendererData subRendererData = subRendererDataList.get_Item(num18);
											hashSet.Add(subRendererData.meshId);
											hashSet2.Add(subRendererData.matIndex);
										}
									}
								}
							}
							if (!shadowProxyList.IsCreated || !shadowProxyIndexer.IsCreated)
							{
								continue;
							}
							for (int num19 = 0; num19 < instObjMeta.shadowProxyCount; num19++)
							{
								int num20 = instObjMeta.shadowProxyStartIndex + num19;
								if ((uint)num20 < (uint)shadowProxyIndexer.Length)
								{
									int num21 = shadowProxyIndexer.get_Item(num20);
									if ((uint)num21 < (uint)shadowProxyList.Length)
									{
										SubRendererData subRendererData2 = shadowProxyList.get_Item(num21);
										hashSet.Add(subRendererData2.meshId);
										hashSet2.Add(subRendererData2.matIndex);
									}
								}
							}
						}
					}
					Tile item = new Tile
					{
						xIndex = item4.X,
						zIndex = item4.Z,
						tileBounds = combinedTileData.Bounds,
						instObjStartIndex = count2,
						instObjCount = count3,
						subRendererCount = combinedTileData.SubRendererCount,
						lod0SubRendererCount = combinedTileData.Lod0SubRendererCount,
						isHlod = level.isHlod,
						tileMeshStartIndex = list2.Count,
						tileMeshCount = hashSet.Count,
						tileMatStartIndex = list3.Count,
						tileMatCount = hashSet2.Count
					};
					foreach (int item5 in hashSet)
					{
						list2.Add(item5);
					}
					foreach (int item6 in hashSet2)
					{
						list3.Add(item6);
					}
					int count4 = newTiles.Count;
					newTiles.Add(item);
					TileBaseInfo item2 = new TileBaseInfo
					{
						levelId = id,
						xIndex = item4.X,
						zIndex = item4.Z
					};
					list4.Add(item2);
					list5.Add(count4);
				}
				int sceneTileCount = newTiles.Count - count;
				level.sceneTileStartIndex = count;
				level.sceneTileCount = sceneTileCount;
				level.xCount = (short)num11;
				level.zCount = (short)num12;
				level.minXIndex = (short)num3;
				level.minZIndex = (short)num5;
				level.maxXIndex = (short)num4;
				level.maxZIndex = (short)num6;
				level.subRendererCount = num9;
				level.lod0SubRendererCount = num10;
				level.flag = level.flag;
				level.fade = level.fade;
				level.isHlod = level.isHlod;
				levelList.set_Item(j, level);
			}
			NativeArray<Tile> nativeArray5 = tileArr;
			NativeArray<int> nativeArray6 = instObjIndexer;
			NativeHashMap<TileBaseInfo, int> nativeHashMap2 = tileCoordDict;
			NativeArray<int> nativeArray7 = tileMeshIndexer;
			NativeArray<int> nativeArray8 = tileMatIndexer;
			tileArr = new NativeArray<Tile>(newTiles.Count, Allocator.Persistent);
			for (int num22 = 0; num22 < newTiles.Count; num22++)
			{
				tileArr.set_Item(num22, newTiles.get_Item(num22));
			}
			instObjIndexer = new NativeArray<int>(list.Count, Allocator.Persistent);
			for (int num23 = 0; num23 < list.Count; num23++)
			{
				instObjIndexer.set_Item(num23, list.get_Item(num23));
			}
			tileCoordDict = new NativeHashMap<TileBaseInfo, int>(math.max(1, list4.Count), Allocator.Persistent);
			for (int num24 = 0; num24 < list4.Count; num24++)
			{
				tileCoordDict.TryAdd(list4.get_Item(num24), list5.get_Item(num24));
			}
			tileMeshIndexer = new NativeArray<int>(list2.Count, Allocator.Persistent);
			for (int num25 = 0; num25 < list2.Count; num25++)
			{
				tileMeshIndexer.set_Item(num25, list2.get_Item(num25));
			}
			tileMatIndexer = new NativeArray<int>(list3.Count, Allocator.Persistent);
			for (int num26 = 0; num26 < list3.Count; num26++)
			{
				tileMatIndexer.set_Item(num26, list3.get_Item(num26));
			}
			if (nativeArray5.IsCreated)
			{
				nativeArray5.Dispose();
			}
			if (nativeArray6.IsCreated)
			{
				nativeArray6.Dispose();
			}
			if (nativeHashMap2.IsCreated)
			{
				nativeHashMap2.Dispose();
			}
			if (nativeArray7.IsCreated)
			{
				nativeArray7.Dispose();
			}
			if (nativeArray8.IsCreated)
			{
				nativeArray8.Dispose();
			}
			ConvertTileArrToSoA();
			void ResetLevelData(ref Level reference, int levelIndex)
			{
				reference.sceneTileStartIndex = newTiles.Count;
				reference.sceneTileCount = 0;
				reference.xCount = 0;
				reference.zCount = 0;
				reference.minXIndex = 0;
				reference.minZIndex = 0;
				reference.maxXIndex = 0;
				reference.maxZIndex = 0;
				reference.subRendererCount = 0;
				reference.lod0SubRendererCount = 0;
				levelList.set_Item(levelIndex, reference);
			}
		}
		finally
		{
			keyValueArrays.Dispose();
		}
	}

	public void LogNativeContainerMemoryUsage()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("[BRG] BrgDataMgr NativeContainer memory usage:");
		NativeContainerMemoryLogUtility.AppendNativeHashMap(stringBuilder, "hlodInfos", hlodInfos);
		NativeContainerMemoryLogUtility.AppendNativeArray(stringBuilder, "hlod1Infos", hlod1Infos);
		NativeContainerMemoryLogUtility.AppendNativeArray(stringBuilder, "hlod0Infos", hlod0Infos);
		NativeContainerMemoryLogUtility.AppendNativeArray(stringBuilder, "hlodObjIds", hlodObjIds);
		NativeContainerMemoryLogUtility.AppendNativeArray(stringBuilder, "hlodEdgeObjIds", hlodEdgeObjIds);
		NativeContainerMemoryLogUtility.AppendNativeArray(stringBuilder, "levelList", levelList);
		NativeContainerMemoryLogUtility.AppendNativeArray(stringBuilder, "levelStatus", levelStatus);
		NativeContainerMemoryLogUtility.AppendNativeArray(stringBuilder, "levelDebugEnableStatus", levelDebugEnableStatus);
		NativeContainerMemoryLogUtility.AppendNativeArray(stringBuilder, "tileArr", tileArr);
		NativeContainerMemoryLogUtility.AppendNativeArray(stringBuilder, "tileSoA.instObjStartIndices", tileSoA.instObjStartIndices);
		NativeContainerMemoryLogUtility.AppendNativeArray(stringBuilder, "tileSoA.instObjCounts", tileSoA.instObjCounts);
		NativeContainerMemoryLogUtility.AppendNativeHashMap(stringBuilder, "tileCoordDict", tileCoordDict);
		NativeContainerMemoryLogUtility.AppendNativeArray(stringBuilder, "instObjSoA.culling", instObjSoA.culling);
		NativeContainerMemoryLogUtility.AppendNativeArray(stringBuilder, "instObjSoA.lod", instObjSoA.lod);
		NativeContainerMemoryLogUtility.AppendNativeArray(stringBuilder, "instObjSoA.meta", instObjSoA.meta);
		NativeContainerMemoryLogUtility.AppendNativeArray(stringBuilder, "instObjSoA.transform", instObjSoA.transform);
		NativeContainerMemoryLogUtility.AppendNativeArray(stringBuilder, "instObjIndexer", instObjIndexer);
		NativeContainerMemoryLogUtility.AppendNativeArray(stringBuilder, "shadowProxyList", shadowProxyList);
		NativeContainerMemoryLogUtility.AppendNativeArray(stringBuilder, "shadowProxySoA.meshIds", shadowProxySoA.meshIds);
		NativeContainerMemoryLogUtility.AppendNativeArray(stringBuilder, "shadowProxySoA.matIndices", shadowProxySoA.matIndices);
		NativeContainerMemoryLogUtility.AppendNativeArray(stringBuilder, "shadowProxyIndexer", shadowProxyIndexer);
		NativeContainerMemoryLogUtility.AppendNativeArray(stringBuilder, "lodDataList", lodDataList);
		NativeContainerMemoryLogUtility.AppendNativeArray(stringBuilder, "lodDataIndexer", lodDataIndexer);
		NativeContainerMemoryLogUtility.AppendNativeArray(stringBuilder, "subRendererDataList", subRendererDataList);
		NativeContainerMemoryLogUtility.AppendNativeArray(stringBuilder, "subRendererDataSoA.meshIds", subRendererDataSoA.meshIds);
		NativeContainerMemoryLogUtility.AppendNativeArray(stringBuilder, "subRendererDataSoA.matIndices", subRendererDataSoA.matIndices);
		NativeContainerMemoryLogUtility.AppendNativeArray(stringBuilder, "subRendererDataIndexer", subRendererDataIndexer);
		NativeContainerMemoryLogUtility.AppendNativeArray(stringBuilder, "rangeFilterList", rangeFilterList);
		NativeContainerMemoryLogUtility.AppendNativeArray(stringBuilder, "rangeFilterIndexer", rangeFilterIndexer);
	}

	public void InitPropertyLayout()
	{
	}
}
