using AzurEngine.Streaming.BRG;
using TaggedAlloc;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Test.BrgDebug;

[ExecuteAlways]
public class MonoBrgDebugger : MonoBehaviour
{
	[Header("Original BRG")]
	public bool ShowBRG = true;

	private bool lastShowBRG = true;

	[Header("用哪些对象创建GameObject")]
	public BrgDebugGatherSettings Gather = new BrgDebugGatherSettings();

	[Header("GameObject的显示条件")]
	public BrgDebugFilterSettings Filter = new BrgDebugFilterSettings();

	private BrgDebugFilterSettings lastFilter = new BrgDebugFilterSettings();

	[Header("Root Nodes")]
	public Transform RootNode;

	public Transform AoiRoot;

	[Header("清理和销毁")]
	public bool UnloadAll;

	[Header("Override")]
	public bool OverridePos;

	public Vector3 CmrPos = Vector3.one;

	private BrgDebugRenderer debugRenderer;

	private Camera mainCamera;

	private NativeList<Tile> ValidTiles;

	private NativeList<int> GatheredObjIndices;

	private NativeList<int> RangeFilteredDatas;

	private NativeList<InstObj> AoiObjIndices;

	private NativeList<int> GatheredAoiIndices;

	public bool ShowLoadedAoiGameObjects
	{
		get
		{
			if (AoiRoot != null)
			{
				return AoiRoot.childCount > 0;
			}
			return false;
		}
		set
		{
			if (value)
			{
				Gather.Aoi = true;
			}
			else
			{
				ClearAoi();
			}
		}
	}

	private void Awake()
	{
		GatheredObjIndices = NativeTagFactory.CreateList<int>(Allocator.Persistent, NativeTagId.Unknown);
		ValidTiles = NativeTagFactory.CreateList<Tile>(Allocator.Persistent, NativeTagId.Unknown);
		RangeFilteredDatas = NativeTagFactory.CreateList<int>(Allocator.Persistent, NativeTagId.Unknown);
		AoiObjIndices = NativeTagFactory.CreateList<InstObj>(Allocator.Persistent, NativeTagId.Unknown);
		GatheredAoiIndices = NativeTagFactory.CreateList<int>(Allocator.Persistent, NativeTagId.Unknown);
		mainCamera = Camera.main;
		if (null == RootNode)
		{
			GameObject gameObject = new GameObject("[BRGDebugRoot]");
			RootNode = gameObject.transform;
			RootNode.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
		}
		if (null == AoiRoot)
		{
			GameObject gameObject2 = new GameObject("[AOI]");
			AoiRoot = gameObject2.transform;
			AoiRoot.SetParent(RootNode);
			AoiRoot.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
		}
	}

	private void OnEnable()
	{
		if (debugRenderer == null)
		{
			debugRenderer = new BrgDebugRenderer();
		}
		if (!debugRenderer.IsValid())
		{
			enabled = false;
		}
	}

	private void OnDestroy()
	{
		NativeTaggedDisposeExtensions.DisposeWithStat(ref GatheredObjIndices);
		if (ValidTiles.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref ValidTiles);
			ValidTiles = default;
		}
		if (RangeFilteredDatas.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref RangeFilteredDatas);
			RangeFilteredDatas = default;
		}
		if (AoiObjIndices.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref AoiObjIndices);
			AoiObjIndices = default;
		}
		if (GatheredAoiIndices.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref GatheredAoiIndices);
			GatheredAoiIndices = default;
		}
		ClearAoi();
		debugRenderer?.Clear(includeAsset: true);
		debugRenderer = null;
	}

	private void ClearAoi()
	{
		if (!(null == AoiRoot))
		{
			for (int num = AoiRoot.childCount - 1; num >= 0; num--)
			{
				Object.DestroyImmediate(AoiRoot.GetChild(num).gameObject);
			}
		}
	}

	private void Update()
	{
		UpdateShowBRG();
		UpdateGather();
		UpdateFilter();
		UpdateClear();
	}

	private void UpdateClear()
	{
		if (UnloadAll)
		{
			UnloadAll = false;
			debugRenderer.Clear(includeAsset: true);
			ClearAoi();
		}
	}

	private void UpdateShowBRG()
	{
		if (debugRenderer != null && lastShowBRG != ShowBRG)
		{
			lastShowBRG = ShowBRG;
			debugRenderer.brg.SetBrgAndHlodVisible(ShowBRG);
		}
	}

	private void UpdateGather()
	{
		if (Gather.LoadedTiles)
		{
			Gather.LoadedTiles = false;
			GatherByTile();
		}
		if (Gather.ObjectsInRange)
		{
			Gather.ObjectsInRange = false;
			GatherByRange();
		}
		if (Gather.Aoi)
		{
			Gather.Aoi = false;
			GatherAOIInstObjs();
		}
		if (Gather.RefreshAoiGpu)
		{
			Gather.RefreshAoiGpu = false;
			debugRenderer.aoiDatas.SyncToGPU();
		}
	}

	private void GatherValidTiles()
	{
		debugRenderer.SyncRuntimeDatas();
		ValidTiles.Clear();
		NativeList<RuntimeTileBaseInfo>[] rangeActiveTilesLists = debugRenderer.runtimeDatas._rangeActiveTilesLists;
		foreach (NativeList<RuntimeTileBaseInfo> nativeList in rangeActiveTilesLists)
		{
			foreach (RuntimeTileBaseInfo item in nativeList)
			{
				if (debugRenderer.TryGetTile(item, out var tile))
				{
					ValidTiles.Add(in tile);
				}
			}
		}
	}

	private void RecreateObjs(NativeList<int> indices, NativeList<AoiInstObj> aoiObjs)
	{
		debugRenderer.Clear();
		foreach (int item in indices)
		{
			debugRenderer.InstObjToGobj(item, RootNode);
		}
		if (aoiObjs.IsCreated && !aoiObjs.IsEmpty)
		{
			foreach (AoiInstObj item2 in aoiObjs)
			{
				_ = item2;
			}
		}
		debugRenderer.UpdateFilter();
	}

	private void GatherByTile()
	{
		GatherValidTiles();
		if (GatheredObjIndices.Capacity < debugRenderer.bakedDatas.instObjIndexer.Length)
		{
			GatheredObjIndices.Capacity = debugRenderer.bakedDatas.instObjIndexer.Length;
		}
		GatheredObjIndices.Clear();
		IJobParallelForExtensions.Schedule(new BrgDebugGatherTileObjs
		{
			Tiles = ValidTiles,
			ObjIndexer = debugRenderer.bakedDatas.instObjIndexer,
			filterWriter = GatheredObjIndices.AsParallelWriter()
		}, ValidTiles.Length, 128).Complete();
		RecreateObjs(GatheredObjIndices, default);
	}

	private void GatherByVisibleObjs()
	{
		debugRenderer.SyncRuntimeDatas();
		debugRenderer.Clear();
		debugRenderer.UpdateFilter();
	}

	private void GatherByRange()
	{
		if (GatheredObjIndices.Capacity < debugRenderer.bakedDatas.instObjSoA.Length)
		{
			GatheredObjIndices.Capacity = debugRenderer.bakedDatas.instObjSoA.Length;
		}
		GatheredObjIndices.Clear();
		bool flag = Vector3.Distance(Gather.OverridePosition, Vector3.zero) > 0.001f;
		IJobParallelForExtensions.Schedule(new BrgDebugFilterByObjMeter
		{
			Cullings = debugRenderer.bakedDatas.instObjSoA.culling,
			Transforms = debugRenderer.bakedDatas.instObjSoA.transform,
			Center = (flag ? Gather.OverridePosition : mainCamera.transform.position),
			Range = Gather.Range,
			ObjIndicesWriter = GatheredObjIndices.AsParallelWriter()
		}, debugRenderer.bakedDatas.instObjSoA.Length, 128).Complete();
		RecreateObjs(GatheredObjIndices, default);
	}

	private void GatherAOIInstObjs()
	{
		ClearAoi();
		AoiObjIndices.Clear();
		debugRenderer.SyncAoiDatas();
		NativeList<AoiInstObj> aoiObjs = debugRenderer.aoiDatas._aoiObjs;
		NativeList<AoiPrototype> aoiPrototypes = debugRenderer.aoiDatas._aoiPrototypes;
		int num = 0;
		for (int i = 0; i < aoiObjs.Length; i++)
		{
			AoiInstObj aoiInstObj = aoiObjs.get_Item(i);
			if (aoiInstObj.aoiObjId >= 0 && aoiInstObj.aoiPrototypeId >= 0 && aoiInstObj.aoiPrototypeId < aoiPrototypes.Length && debugRenderer.AoiToGobj(aoiInstObj, aoiPrototypes.get_Item(aoiInstObj.aoiPrototypeId), AoiRoot))
			{
				num++;
			}
		}
	}

	private void UpdateFilter()
	{
		if (!Filter.ByRange && !Filter.ByRay)
		{
			lastFilter.Range = -1f;
			lastFilter.RayRadius = -1f;
			if (debugRenderer.RemoveFilter(RangeFilteredDatas))
			{
				debugRenderer.UpdateFilter();
			}
			return;
		}
		if (Filter.RefreshRay)
		{
			Filter.RefreshRay = false;
			lastFilter.RayRadius = -1f;
			Filter.Origin = mainCamera.transform.position;
			Filter.Direction = mainCamera.transform.forward;
		}
		if ((Filter.ByRange && lastFilter.Range != Filter.Range) || (Filter.ByRay && lastFilter.RayRadius != Filter.RayRadius))
		{
			if (lastFilter.ByRange)
			{
				lastFilter.Range = Filter.Range;
			}
			if (lastFilter.ByRay)
			{
				lastFilter.RayRadius = Filter.RayRadius;
			}
			DoFilters();
		}
	}

	private void DoFilterByRange()
	{
		if (RangeFilteredDatas.Capacity < debugRenderer.bakedDatas.instObjSoA.Length)
		{
			RangeFilteredDatas.Capacity = debugRenderer.bakedDatas.instObjSoA.Length;
		}
		RangeFilteredDatas.Clear();
		IJobParallelForExtensions.Schedule(new BrgDebugFilterByObjIndices
		{
			Indices = GatheredObjIndices,
			Cullings = debugRenderer.bakedDatas.instObjSoA.culling,
			Center = mainCamera.transform.position,
			Range = Filter.Range,
			ObjIndicesWriter = RangeFilteredDatas.AsParallelWriter()
		}, GatheredObjIndices.Length, 128).Complete();
		debugRenderer.AddFilter(RangeFilteredDatas);
		debugRenderer.UpdateFilter();
	}

	private void DoFilters()
	{
		if (RangeFilteredDatas.Capacity < debugRenderer.bakedDatas.instObjSoA.Length)
		{
			RangeFilteredDatas.Capacity = debugRenderer.bakedDatas.instObjSoA.Length;
		}
		RangeFilteredDatas.Clear();
		IJobParallelForExtensions.Schedule(new BrgDebugFilterJob
		{
			Indices = GatheredObjIndices,
			Cullings = debugRenderer.bakedDatas.instObjSoA.culling,
			RangeFilter = Filter.ByRange,
			Center = mainCamera.transform.position,
			Range = Filter.Range,
			RayFilter = Filter.ByRay,
			Origin = Filter.Origin,
			Direction = Filter.Direction,
			RayRadius = Filter.RayRadius,
			ObjIndicesWriter = RangeFilteredDatas.AsParallelWriter()
		}, GatheredObjIndices.Length, 128).Complete();
		debugRenderer.AddFilter(RangeFilteredDatas);
		debugRenderer.UpdateFilter();
	}
}
