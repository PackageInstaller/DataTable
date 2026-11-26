using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Managers.WorldScene.Container;
using Lens.Gameplay.Managers.WorldScene.Retile;
using Lens.Gameplay.Managers.WorldScene.Utils;
using TaggedAlloc;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Azur;
using WorldPartition;
using YooAsset;

namespace Lens.Gameplay.Managers.WorldScene.Plant;

public class PlantManager : IAzurPlantManagerProxy
{
	public enum PlantQueryShapeType
	{
		CircleXZ,
		SectorXZ,
		RectXZ,
		Capsule3D,
		Box3D
	}

	public enum PlantQueryResultType
	{
		All,
		Ready,
		AlreadyCut,
		NoCutPrefab
	}

	public struct PlantQueryShape
	{
		public PlantQueryShapeType type;

		public Vector3 center;

		public float radius;

		public Vector3 direction;

		public float angle;

		public Vector3 rectCenter;

		public Vector3 rectExtents;

		public Quaternion rectRotation;

		public Vector3 capsuleStart;

		public Vector3 capsuleEnd;

		public float capsuleRadius;

		public Vector3 boxCenter;

		public Vector3 boxExtents;

		public Quaternion boxRotation;
	}

	public struct PlantQueryResult
	{
		public PlantCell cell;

		public int instanceIndex;

		public Vector3 position;

		public PlantInstanceState state;

		public PlantQueryResultType resultType;
	}

	private struct PlantCutStateKey(int2 cullingPos, int groupIndex, int instanceIndex) : IEquatable<PlantCutStateKey>
	{
		public int x = cullingPos.x;

		public int y = cullingPos.y;

		public int groupIndex = groupIndex;

		public int instanceIndex = instanceIndex;

		public bool Equals(PlantCutStateKey other)
		{
			if (x == other.x && y == other.y && groupIndex == other.groupIndex)
			{
				return instanceIndex == other.instanceIndex;
			}
			return false;
		}

		public override bool Equals(object obj)
		{
			if (obj is PlantCutStateKey other)
			{
				return Equals(other);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return (((17 * 31 + x) * 31 + y) * 31 + groupIndex) * 31 + instanceIndex;
		}
	}

	public struct PlantCutGrassOption
	{
		public int minNum;

		public int maxNum;

		public float maxRatio;
	}

	private Dictionary<PlantGroupData, PlantDrawer> m_plantDrawers;

	private PlantGroupData[] groupDatas;

	private AssetOperation[] groupDataHandles;

	private Dictionary<int, AdditionalCellUnit> additionalCellMap = new Dictionary<int, AdditionalCellUnit>();

	private Dictionary<int, AdditionalCullingUnit> additionalCullingMap = new Dictionary<int, AdditionalCullingUnit>();

	private Vector2Int cameraCullingPosition;

	private string assetPath;

	private bool DrawAdditionalGrass = true;

	private bool forceUpdate = true;

	private bool syncLoadTileOnce;

	private bool forceSyncLoad;

	private int cullingBoundsId;

	private bool camChangeLargely;

	private bool isPlayingStory;

	private bool m_HideCells;

	private Vector3 curCamPos = Vector3.zero;

	private Vector3 lastCamPos = Vector3.zero;

	private Vector3 curCamForward = Vector3.forward;

	private Vector3 lastCamForward = Vector3.forward;

	private Vector3 curCamUp = Vector3.up;

	private Vector3 lastCamUp = Vector3.up;

	private Quaternion curCamRot = Quaternion.identity;

	private Quaternion lastCamRot = Quaternion.identity;

	private Transform camTrans;

	private bool forceUpdateCulling;

	private bool boundsDirty = true;

	public NativeParallelHashMap<int, Bounds> allCullingBounds;

	private const float GRID_CELL_SIZE = 10f;

	private Dictionary<long, List<int>> _gridIndexDic;

	public Camera mainCamera;

	public bool stopCulling;

	public int LoadedVersion = -1;

	private bool BeginDispose;

	private bool Updating;

	private static readonly ProfilerMarker prepareMarker = new ProfilerMarker("[Plant] - Prepare");

	private static readonly ProfilerMarker prepareFrustumMarker = new ProfilerMarker("[Plant] - Prepare Frustum");

	private static readonly ProfilerMarker prepareFrustumV4Marker = new ProfilerMarker("[Plant] - Prepare Frustum V4");

	private static readonly ProfilerMarker prepareDrawersMarker = new ProfilerMarker("[Plant] - Prepare Drawers");

	private static readonly ProfilerMarker prepareDrawerMarker = new ProfilerMarker("[Plant] - Prepare Drawer Single");

	private static readonly ProfilerMarker clearMarker = new ProfilerMarker("[Plant] - Clear");

	private static readonly ProfilerMarker cullMarker = new ProfilerMarker("[Plant] - Cull");

	private static readonly ProfilerMarker drawPreZMarker = new ProfilerMarker("[Plant] - PreZ");

	private static readonly ProfilerMarker drawGBufferMarker = new ProfilerMarker("[Plant] - GBuffer");

	private Plane[] m_frustumPlanes = new Plane[6];

	private Vector4[] m_frustumPlanesV4 = new Vector4[6];

	private WSList<int2> activeCullingUnitList;

	private NativeList<int2> waitLoadUnitResult;

	private NativeList<int> waitUnloadUnitResult;

	private int maxLoadCount;

	private readonly Dictionary<PlantCutStateKey, PlantInstanceState> m_runtimeCutStates = new Dictionary<PlantCutStateKey, PlantInstanceState>();

	private readonly Dictionary<PlantGroupData, int> m_groupIndexMap = new Dictionary<PlantGroupData, int>();

	private readonly List<PlantCell> m_queryCellsCache = new List<PlantCell>(256);

	private readonly List<PlantCell> m_cutCandidateCells = new List<PlantCell>(256);

	private readonly HashSet<PlantCell> m_queryCellSet = new HashSet<PlantCell>(256);

	private int m_queryCellsCacheFrame = -1;

	private static readonly ProfilerMarker s_QueryPlantsMarker = new ProfilerMarker("[Plant] - QueryPlants");

	private static readonly ProfilerMarker s_CutGrassMarker = new ProfilerMarker("[Plant] - CutGrass");

	private static readonly ProfilerMarker s_SetPlantStateMarker = new ProfilerMarker("[Plant] - SetPlantState");

	private static readonly ProfilerMarker s_SetPlantStatesMarker = new ProfilerMarker("[Plant] - SetPlantStates");

	private NativeHashMap<int4, byte> m_cutStateCache;

	private NativeList<PlantCutGrassV2CellDesc> m_v2CellDescs;

	private NativeList<int> m_v2DirtyCells;

	private NativeList<int> m_v2CutInstances;

	private NativeList<PlantQueryHitV2> m_v2QueryHits;

	private NativeList<PlantCutHitV2> m_v2CutHits;

	private NativeList<PlantCutCandidateV2> m_v2CutCandidates;

	private NativeHashMap<int2, int2> m_v2BucketCount;

	private NativeList<PlantCutBucketInfo> m_v2BucketInfos;

	private NativeHashSet<int> m_v2DirtyCellSet;

	private static readonly ProfilerMarker s_QueryPlantsV2Marker = new ProfilerMarker("[Plant] - QueryPlantsV2");

	private static readonly ProfilerMarker s_QueryAndCutV2Marker = new ProfilerMarker("[Plant] - QueryAndCutV2");

	private PlantPerfSnapshot m_perfSnapshot;

	private int m_perfMonitorFrameCounter;

	private const int kPerfMonitorSampleInterval = 30;

	private bool useStream;

	private FileStream allBytesStream;

	private BinaryReader allBytesReader;

	private StreamReadScheduler reader;

	private int maxStreamPos = -1;

	private PlantBakeInfo bakeInfo;

	private NativeHashMap<int2, PlantBinaryHead> baseHeadMap;

	private NativeArray<PlantBinaryDataInfo> bakedDataInfos;

	private int rtScale = 1;

	private NativeHashMap<int2, int2> rtTiles;

	private NativeList<PlantBinaryDataInfo> rtDataInfos;

	private NativeList<int2> rtDataStreamIntervals;

	private Dictionary<int2, PlantRTCache> rtCaches = new Dictionary<int2, PlantRTCache>(1000);

	private NativeHashSet<int2> waitingSet;

	private Stack<int2> waitingLoad;

	private static readonly ProfilerMarker OnLoadedMarker = new ProfilerMarker("OnLoadedTile");

	private Dictionary<int, WPPlantCellUnit> wpCellMap = new Dictionary<int, WPPlantCellUnit>();

	public int Layer { get; set; }

	public void InitComponent(PlantMainData data, string path)
	{
		assetPath = path;
		groupDatas = new PlantGroupData[data.groupCount];
		groupDataHandles = new AssetOperation[data.groupCount];
		Layer = 0;
		mainCamera = Camera.main;
		allCullingBounds = NativeTagFactory.CreateParallelHashMap<int, Bounds>(100, Allocator.Persistent, "PlantManager");
		_gridIndexDic = new Dictionary<long, List<int>>();
		CheckUseStream();
		InitNativeArray();
		if (useStream)
		{
			InitStream();
		}
		for (int i = 0; i < groupDataHandles.Length; i++)
		{
			LoadGroup(i);
		}
		RebuildGroupIndexMap();
		m_plantDrawers = new Dictionary<PlantGroupData, PlantDrawer>();
		for (int j = 0; j < groupDatas.Length; j++)
		{
			if (!(groupDatas[j] == null))
			{
				PlantDrawer plantDrawer = new PlantDrawer();
				plantDrawer.Init(groupDatas[j], mainCamera);
				plantDrawer.SetHideNormalCells(m_HideCells);
				m_plantDrawers.Add(groupDatas[j], plantDrawer);
			}
		}
		if (mainCamera != null)
		{
			camTrans = mainCamera.transform;
			Vector2Int cameraPos = PlantLib.ToCullingPos(camTrans.position);
			syncLoadTileOnce = true;
			try
			{
				UpdateCellCullingUnit(cameraPos, force: true, forceLoad: true);
			}
			finally
			{
				syncLoadTileOnce = false;
			}
		}
		if (EventAdapter<EWorldEvent>.instance != null)
		{
			EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.OnStoryStart, OnStoryStart);
			EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.OnStoryEnd, OnStoryEnd);
		}
		AzurPlantManager.Instance.AzurPlantManagerProxy = this;
	}

	public void RequestSyncLoadTileOnce()
	{
		syncLoadTileOnce = true;
	}

	public void SetForceSyncLoad(bool enable)
	{
		forceSyncLoad = enable;
		if (enable)
		{
			forceUpdateCulling = true;
		}
	}

	private bool NeedRender()
	{
		if (EnsureCamera())
		{
			return (mainCamera.cullingMask & 1) != 0;
		}
		return false;
	}

	private void DisposeAddCull()
	{
		foreach (KeyValuePair<int, AdditionalCullingUnit> item in additionalCullingMap)
		{
			if (item.Value.cells == null)
			{
				continue;
			}
			foreach (KeyValuePair<int, PlantCell> cell in item.Value.cells)
			{
				cell.Value.Destroy();
			}
		}
		additionalCullingMap.Clear();
		InvalidateQueryCellsCache();
	}

	private void DisposeGroupData()
	{
		ClearGroupIndexMap();
		if (groupDatas != null)
		{
			for (int i = 0; i < groupDatas.Length; i++)
			{
				groupDatas[i] = null;
			}
			groupDatas = null;
		}
	}

	private void DisposeGroupHandle()
	{
		if (groupDataHandles != null)
		{
			for (int i = 0; i < groupDataHandles.Length; i++)
			{
				groupDataHandles[i].Dispose();
			}
			groupDataHandles = null;
		}
	}

	private void DisposeDrawers()
	{
		if (m_plantDrawers == null)
		{
			return;
		}
		foreach (KeyValuePair<PlantGroupData, PlantDrawer> plantDrawer in m_plantDrawers)
		{
			plantDrawer.Value.Dispose();
		}
		m_plantDrawers.Clear();
	}

	public void Dispose()
	{
		if (Updating)
		{
			MJLog.LogError("{0} [Plant] Dispose while still updating!!!", Time.frameCount, ELogModule.World);
		}
		if (BeginDispose)
		{
			return;
		}
		BeginDispose = true;
		if (AzurPlantManager.Instance.AzurPlantManagerProxy == this)
		{
			AzurPlantManager.Instance.AzurPlantManagerProxy = null;
		}
		if (m_plantDrawers != null)
		{
			foreach (KeyValuePair<PlantGroupData, PlantDrawer> plantDrawer in m_plantDrawers)
			{
				plantDrawer.Value.CompletePendingMatrixCopy();
			}
		}
		DisposeNativeArray();
		DisposeAddCull();
		DisposeGroupData();
		DisposeGroupHandle();
		DisposeWPCells();
		DisposeDrawers();
		DisposeStream();
		RemoveAllCullingBounds();
		if (EventAdapter<EWorldEvent>.instance != null)
		{
			EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnStoryStart, OnStoryStart);
			EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnStoryEnd, OnStoryEnd);
		}
	}

	public int RegisterCullingBounds(Bounds bounds)
	{
		int num = cullingBoundsId++;
		allCullingBounds.Add(num, bounds);
		boundsDirty = true;
		AddBoundsToGrid(num, bounds);
		return num;
	}

	public void UnRegisterCullingBounds(int id)
	{
		if (allCullingBounds.TryGetValue(id, out var item))
		{
			RemoveBoundsFromGrid(id, item);
		}
		allCullingBounds.Remove(id);
		boundsDirty = true;
	}

	public bool IsPositionInCullingBounds(Vector3 position)
	{
		if (!allCullingBounds.IsCreated || allCullingBounds.Count() == 0)
		{
			return false;
		}
		int num = Mathf.FloorToInt(position.x / 10f);
		int num2 = Mathf.FloorToInt(position.z / 10f);
		long key = ((long)num << 32) | (uint)num2;
		if (_gridIndexDic.TryGetValue(key, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				if (allCullingBounds.get_Item(value.get_Item(i)).Contains(position))
				{
					return true;
				}
			}
		}
		return false;
	}

	private void AddBoundsToGrid(int id, Bounds bounds)
	{
		int num = Mathf.FloorToInt(bounds.min.x / 10f);
		int num2 = Mathf.FloorToInt(bounds.max.x / 10f);
		int num3 = Mathf.FloorToInt(bounds.min.z / 10f);
		int num4 = Mathf.FloorToInt(bounds.max.z / 10f);
		for (int i = num; i <= num2; i++)
		{
			for (int j = num3; j <= num4; j++)
			{
				long key = ((long)i << 32) | (uint)j;
				if (!_gridIndexDic.TryGetValue(key, out var value))
				{
					value = new List<int>(4);
					_gridIndexDic.set_Item(key, value);
				}
				value.Add(id);
			}
		}
	}

	private void RemoveBoundsFromGrid(int id, Bounds bounds)
	{
		int num = Mathf.FloorToInt(bounds.min.x / 10f);
		int num2 = Mathf.FloorToInt(bounds.max.x / 10f);
		int num3 = Mathf.FloorToInt(bounds.min.z / 10f);
		int num4 = Mathf.FloorToInt(bounds.max.z / 10f);
		for (int i = num; i <= num2; i++)
		{
			for (int j = num3; j <= num4; j++)
			{
				long key = ((long)i << 32) | (uint)j;
				if (_gridIndexDic.TryGetValue(key, out var value))
				{
					value.Remove(id);
				}
			}
		}
	}

	public void RemoveAllCullingBounds()
	{
		cullingBoundsId = 0;
		if (allCullingBounds.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref allCullingBounds);
		}
		boundsDirty = true;
		_gridIndexDic?.Clear();
	}

	public void SetAdditionalGrass(bool state)
	{
		DrawAdditionalGrass = state;
	}

	public void SetHideNormalCells(bool hide)
	{
		m_HideCells = hide;
		if (m_plantDrawers == null)
		{
			return;
		}
		foreach (KeyValuePair<PlantGroupData, PlantDrawer> plantDrawer in m_plantDrawers)
		{
			plantDrawer.Value.SetHideNormalCells(hide);
		}
	}

	public void RegisterAdditionalCell(int version, int uniqueId, string cellDataPath, List<string> groupDataPaths, Matrix4x4 localToWorldMatrix, bool syncLoad = false, PlantAdditionalSource additionalSource = PlantAdditionalSource.UI)
	{
		if (!additionalCellMap.ContainsKey(uniqueId))
		{
			AdditionalCellUnit value = new AdditionalCellUnit
			{
				groupDatas = new PlantGroupData[groupDataPaths.Count],
				groupHandles = new AssetOperation[groupDataPaths.Count],
				localToWorldMatrix = localToWorldMatrix,
				additionalSource = additionalSource
			};
			additionalCellMap.Add(uniqueId, value);
			LoadAdditionalCellUnit(version, uniqueId, cellDataPath, groupDataPaths, syncLoad).Forget();
		}
	}

	private async UniTaskVoid LoadAdditionalCellUnit(int version, int uniqueId, string cellDataPath, List<string> groupDataPaths, bool syncLoad)
	{
		_ = 1;
		try
		{
			if (!additionalCellMap.ContainsKey(uniqueId) || additionalCellMap.get_Item(uniqueId).cellData != null)
			{
				return;
			}
			AdditionalCellUnit additionalCellUnit = additionalCellMap.get_Item(uniqueId);
			if (syncLoad)
			{
				if (cellDataPath.EndsWith(".bytes"))
				{
					additionalCellUnit.cellHandle = PlantAssetLoader.LoadAssetSync<TextAsset>(cellDataPath, EAssetOperationModule.World);
					additionalCellUnit.cellData = PlantCellData.FromBinary(additionalCellUnit.cellHandle.GetAsset<TextAsset>());
				}
				else
				{
					additionalCellUnit.cellHandle = PlantAssetLoader.LoadAssetSync<PlantCellData>(cellDataPath, EAssetOperationModule.World);
					additionalCellUnit.cellData = additionalCellUnit.cellHandle.GetAsset<PlantCellData>();
				}
				for (int i = 0; i < groupDataPaths.Count; i++)
				{
					additionalCellUnit.groupHandles[i] = PlantAssetLoader.LoadAssetSync<PlantGroupData>(groupDataPaths.get_Item(i), EAssetOperationModule.World);
					additionalCellUnit.groupDatas[i] = additionalCellUnit.groupHandles[i].GetAsset<PlantGroupData>();
				}
				LoadAdditionalCullingUnit(version, uniqueId);
				return;
			}
			additionalCellUnit.cellHandle = PlantAssetLoader.LoadAssetAsync<TextAsset>(cellDataPath, EAssetOperationModule.World, (AssetOperation handle) =>
			{
				TextAsset asset = handle.GetAsset<TextAsset>();
				additionalCellUnit.cellData = PlantCellData.FromBinary(asset);
			});
			for (int num = 0; num < groupDataPaths.Count; num++)
			{
				int index = num;
				additionalCellUnit.groupHandles[num] = PlantAssetLoader.LoadAssetAsync<PlantGroupData>(groupDataPaths.get_Item(num), EAssetOperationModule.World, (AssetOperation operation) =>
				{
					additionalCellUnit.groupDatas[index] = operation.GetAsset<PlantGroupData>();
				});
			}
			while ((object)additionalCellUnit.cellData == null)
			{
				await Task.Yield();
			}
			for (int i2 = 0; i2 < additionalCellUnit.groupDatas.Length; i2++)
			{
				while ((object)additionalCellUnit.groupDatas[i2] == null)
				{
					await Task.Yield();
				}
			}
			LoadAdditionalCullingUnit(version, uniqueId);
		}
		catch (Exception ex)
		{
			MJLog.LogError("[Plant Streaming] LoadAdditionalCellUnit Error: {0}", ex.Message);
			MJLog.LogError(ex.StackTrace);
		}
	}

	private void LoadAdditionalCullingUnit(int version, int uniqueId)
	{
		AdditionalCellUnit additionalCellUnit = additionalCellMap.get_Item(uniqueId);
		Matrix4x4 localToWorldMatrix = additionalCellUnit.localToWorldMatrix;
		PlantCellData cellData = additionalCellUnit.cellData;
		cellData.OnAfterDeserialize();
		foreach (KeyValuePair<Vector2Int, PlantCullingData> plantCullingData in cellData.plantCullingDatas)
		{
			PlantCullingData value = plantCullingData.Value;
			for (int i = 0; i < value.indices.Count; i++)
			{
				UnitBundle unitBundle = value.bundles.get_Item(i);
				PlantGroupData plantGroupData = additionalCellUnit.groupDatas[value.indices.get_Item(i)];
				PlantCell plantCell = new PlantCell(plantGroupData, unitBundle, this, localToWorldMatrix, new int2(-1, -1));
				plantCell.Source = PlantCellSource.Additional;
				plantCell.AdditionalSource = additionalCellUnit.additionalSource;
				plantCell.SetCellPos(new int2(plantCell.GetHashCode(), plantCell.GetHashCode()));
				if (PlantDrawer.Configs.UseCutGrassV2)
				{
					ApplyCachedCutStatesV2(plantCell, GetGroupIndex(plantGroupData));
				}
				else
				{
					ApplyCachedCutStates(plantCell, GetGroupIndex(plantGroupData));
				}
				if (m_plantDrawers.ContainsKey(plantGroupData))
				{
					m_plantDrawers.get_Item(plantGroupData).AddCell(plantCell);
				}
				else
				{
					PlantDrawer plantDrawer = new PlantDrawer();
					plantDrawer.Init(plantGroupData, mainCamera);
					plantDrawer.SetHideNormalCells(m_HideCells);
					m_plantDrawers.Add(plantGroupData, plantDrawer);
					m_plantDrawers.get_Item(plantGroupData).AddCell(plantCell);
				}
				if (!additionalCullingMap.ContainsKey(uniqueId))
				{
					additionalCullingMap.Add(uniqueId, new AdditionalCullingUnit
					{
						cells = new Dictionary<int, PlantCell>()
					});
				}
				Dictionary<int, PlantCell> cells = additionalCullingMap.get_Item(uniqueId).cells;
				if (!cells.TryAdd(cells.Count, plantCell))
				{
					MJLog.LogError("[Plant Streaming] LoadAdditionalCullingUnit Error: Add cell failed");
				}
			}
		}
		InvalidateQueryCellsCache();
	}

	public void UnRegisterAdditionalCell(int uniqueId)
	{
		if (additionalCullingMap.TryGetValue(uniqueId, out var value))
		{
			foreach (PlantCell value3 in value.cells.Values)
			{
				if (m_plantDrawers.ContainsKey(value3.GroupData))
				{
					m_plantDrawers.get_Item(value3.GroupData).RemoveCell(value3);
					if (m_plantDrawers.get_Item(value3.GroupData).CellCount == 0)
					{
						m_plantDrawers.get_Item(value3.GroupData).Dispose();
						m_plantDrawers.Remove(value3.GroupData);
					}
				}
				value3.Destroy();
			}
			value.cells.Clear();
		}
		additionalCullingMap.Remove(uniqueId);
		InvalidateQueryCellsCache();
		if (additionalCellMap.TryGetValue(uniqueId, out var value2))
		{
			value2.cellData?.Dispose();
			value2.cellData = null;
			value2.cellHandle.Dispose();
			if (value2.groupHandles != null)
			{
				for (int i = 0; i < value2.groupHandles.Length; i++)
				{
					value2.groupDatas[i] = null;
					value2.groupHandles[i].Dispose();
				}
			}
		}
		additionalCellMap.Remove(uniqueId);
	}

	private void UpdateData(float deltaTime)
	{
		if (PlantDrawer.Configs.StopUpdate)
		{
			return;
		}
		if (BeginDispose)
		{
			MJLog.LogError("{0} [Plant] already diposed while update !!!", Time.frameCount, ELogModule.World);
		}
		else if (PlantConstants.Enable)
		{
			CheckStopCulling(deltaTime);
			if (useStream)
			{
				UpdateStream();
			}
			Vector2Int vector2Int = PlantLib.ToCullingPos(mainCamera.transform.position - UniversalRenderPipeline.rootNode.position);
			forceUpdate = PlantLib.IsTeleportation(cameraCullingPosition, vector2Int);
			if (PlantLib.IsFullReload(cameraCullingPosition, vector2Int))
			{
				RequestSyncLoadTileOnce();
			}
			try
			{
				UpdateCellCullingUnit(vector2Int, forceUpdate || forceUpdateCulling, forceUpdate);
			}
			finally
			{
				syncLoadTileOnce = false;
			}
			forceUpdateCulling = false;
		}
	}

	public void Tick(float deltaTime)
	{
		if (IsUpdateReady())
		{
			Updating = true;
			try
			{
				UpdateData(deltaTime);
				TickPerfMonitor();
				if (camTrans != null)
				{
					camTrans.hasChanged = false;
				}
			}
			finally
			{
				Updating = false;
			}
		}
		PrepareRenderData();
	}

	private bool IsUpdateReady()
	{
		if (!BeginDispose && groupDatas != null)
		{
			return EnsureCamera();
		}
		return false;
	}

	private bool IsRenderReady()
	{
		if (!BeginDispose && m_plantDrawers != null)
		{
			return EnsureCamera();
		}
		return false;
	}

	private bool EnsureCamera()
	{
		if (mainCamera == null)
		{
			mainCamera = Camera.main;
		}
		if (mainCamera == null)
		{
			return false;
		}
		if (camTrans != mainCamera.transform)
		{
			camTrans = mainCamera.transform;
		}
		return true;
	}

	private void LoadGroup(int index)
	{
		string path = assetPath + "/Group/ast_" + index + ".asset";
		groupDataHandles[index] = PlantAssetLoader.LoadAssetSync<PlantGroupData>(path, EAssetOperationModule.Entity);
		groupDatas[index] = groupDataHandles[index].GetAsset<PlantGroupData>();
		_ = groupDatas[index] == null;
	}

	private bool TryGetGroupData(int groupIndex, out PlantGroupData groupData)
	{
		groupData = null;
		if (groupDatas == null || groupIndex < 0 || groupIndex >= groupDatas.Length)
		{
			return false;
		}
		groupData = groupDatas[groupIndex];
		if (groupData == null)
		{
			return false;
		}
		return true;
	}

	private void CheckStopCulling(float deltaTime)
	{
		lastCamPos = curCamPos;
		lastCamForward = curCamForward;
		lastCamUp = curCamUp;
		lastCamRot = curCamRot;
		curCamPos = camTrans.position;
		curCamForward = camTrans.forward;
		curCamUp = camTrans.up;
		curCamRot = camTrans.rotation;
		camChangeLargely = PlantLib.CameraChangeLargely(lastCamPos, curCamPos, lastCamRot, curCamRot, deltaTime);
		stopCulling = isPlayingStory;
	}

	private void OnStoryStart(EWorldEvent id, VarList args = null)
	{
		isPlayingStory = true;
	}

	private void OnStoryEnd(EWorldEvent id, VarList args = null)
	{
		isPlayingStory = false;
	}

	public void PrePareData(ScriptableRenderContext context, ref RenderingData renderingData, CommandBuffer cmd)
	{
	}

	private void PrepareRenderData()
	{
		if (PlantDrawer.Configs.StopUpdate || !IsRenderReady())
		{
			return;
		}
		GeometryUtility.CalculateFrustumPlanes(mainCamera, m_frustumPlanes);
		for (int i = 0; i < m_frustumPlanesV4.Length; i++)
		{
			m_frustumPlanesV4[i] = new Vector4(m_frustumPlanes[i].normal.x, m_frustumPlanes[i].normal.y, m_frustumPlanes[i].normal.z, m_frustumPlanes[i].distance);
		}
		foreach (KeyValuePair<PlantGroupData, PlantDrawer> plantDrawer in m_plantDrawers)
		{
			plantDrawer.Value.PrePareData(m_frustumPlanes, m_frustumPlanesV4);
		}
	}

	public void ClearCount(ScriptableRenderContext context, ref RenderingData renderingData, CommandBuffer cmd)
	{
		if (PlantDrawer.Configs.StopUpdate || !IsRenderReady())
		{
			return;
		}
		foreach (KeyValuePair<PlantGroupData, PlantDrawer> plantDrawer in m_plantDrawers)
		{
			plantDrawer.Value.ClearCount(cmd);
		}
	}

	public void Cull(ScriptableRenderContext context, ref RenderingData renderingData, CommandBuffer cmd)
	{
		if (PlantDrawer.Configs.StopUpdate || !IsRenderReady() || !NeedRender())
		{
			return;
		}
		foreach (KeyValuePair<PlantGroupData, PlantDrawer> plantDrawer in m_plantDrawers)
		{
			plantDrawer.Value.Cull(cmd, allCullingBounds, boundsDirty);
		}
		boundsDirty = false;
		if (PlantDrawer.Configs.OpenBufferDebug)
		{
			context.ExecuteCommandBuffer(cmd);
			cmd.Clear();
			foreach (KeyValuePair<PlantGroupData, PlantDrawer> plantDrawer2 in m_plantDrawers)
			{
				plantDrawer2.Value.DoDebug();
			}
		}
		if (!PlantDrawer.Configs.OpenBufferForceDebug)
		{
			return;
		}
		context.ExecuteCommandBuffer(cmd);
		cmd.Clear();
		foreach (KeyValuePair<PlantGroupData, PlantDrawer> plantDrawer3 in m_plantDrawers)
		{
			plantDrawer3.Value.DoForceDebug();
		}
	}

	public void DrawPreZ(ScriptableRenderContext context, ref RenderingData renderingData, CommandBuffer cmd)
	{
		if (!IsRenderReady() || !NeedRender())
		{
			return;
		}
		foreach (KeyValuePair<PlantGroupData, PlantDrawer> plantDrawer in m_plantDrawers)
		{
			plantDrawer.Value.DrawPreZ(cmd);
		}
	}

	public void DrawGBuffer(ScriptableRenderContext context, ref RenderingData renderingData, CommandBuffer cmd)
	{
		if (!IsRenderReady() || !NeedRender())
		{
			return;
		}
		foreach (KeyValuePair<PlantGroupData, PlantDrawer> plantDrawer in m_plantDrawers)
		{
			plantDrawer.Value.DrawGBuffer(cmd);
		}
	}

	private void InitNativeArray()
	{
		if (!waitLoadUnitResult.IsCreated)
		{
			int num = PlantConstants.LOAD_RANGE * 2 + 1;
			int num2 = (PlantConstants.LOAD_RANGE + 1) * 2 + 1;
			maxLoadCount = num * num;
			int num3 = num2 * num2;
			activeCullingUnitList = default;
			activeCullingUnitList.Init(num3, Allocator.Persistent, "PlantActiveUnit");
			waitLoadUnitResult = NativeTagFactory.CreateList<int2>(maxLoadCount, Allocator.Persistent, "PlantWaitLoadResult");
			waitUnloadUnitResult = NativeTagFactory.CreateList<int>(num3, Allocator.Persistent, "PlantWaitUnloadResult");
			InitCutGrassV2NativeArrays();
		}
	}

	private void DisposeNativeArray()
	{
		activeCullingUnitList.Dispose();
		activeCullingUnitList = default;
		if (waitLoadUnitResult.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref waitLoadUnitResult);
		}
		if (waitUnloadUnitResult.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref waitUnloadUnitResult);
		}
		DisposeCutGrassV2NativeArrays();
	}

	private bool UpdateCellCullingUnit(Vector2Int cameraPos, bool force = false, bool forceLoad = false)
	{
		if ((cameraCullingPosition != cameraPos) | force)
		{
			cameraCullingPosition = cameraPos;
			waitLoadUnitResult.Clear();
			if (useStream)
			{
				PlantCullingLoadJob2 jobData = new PlantCullingLoadJob2
				{
					cameraCullingPos = cameraPos,
					loadRange = PlantConstants.LOAD_RANGE,
					tileMap = rtTiles,
					activeCullingUnitList = activeCullingUnitList.Set,
					waitLoadUnitResult = waitLoadUnitResult.AsParallelWriter()
				};
				int num = maxLoadCount / 8;
				num = ((num < 1) ? 2 : num);
				IJobParallelForExtensions.Schedule(jobData, maxLoadCount, num).Complete();
			}
			for (int i = 0; i < waitLoadUnitResult.Length; i++)
			{
				int2 unitPos = waitLoadUnitResult.get_Item(i);
				LoadUnit(unitPos, forceLoad || syncLoadTileOnce || forceSyncLoad);
			}
			if (!PlantDrawer.Configs.StopUnload && !isPlayingStory)
			{
				waitUnloadUnitResult.Clear();
				if (waitUnloadUnitResult.Capacity < activeCullingUnitList.List.Length)
				{
					waitUnloadUnitResult.Capacity = activeCullingUnitList.List.Length;
				}
				IJobParallelForExtensions.Schedule(new PlantCullingUnloadJob
				{
					cameraCullingPos = cameraPos,
					unloadRange = PlantConstants.LOAD_RANGE + 1,
					activeCullingUnitList = activeCullingUnitList.List,
					waitUnloadUnitResult = waitUnloadUnitResult.AsParallelWriter()
				}, activeCullingUnitList.Length, 32).Complete();
				waitUnloadUnitResult.Sort();
				for (int num2 = waitUnloadUnitResult.Length - 1; num2 >= 0; num2--)
				{
					int index = waitUnloadUnitResult.get_Item(num2);
					int2 unitPos2 = activeCullingUnitList.List.get_Item(index);
					activeCullingUnitList.RemoveAt(index);
					UnloadUnit(unitPos2);
				}
			}
			return true;
		}
		return false;
	}

	private void LoadUnit(int2 unitPos, bool force)
	{
		LoadBinary(unitPos, force);
	}

	private void UnloadUnit(int2 unitPos)
	{
		UnloadBinary(unitPos);
	}

	public unsafe List<PlantQueryResult> QueryPlants(PlantQueryShape shape, PlantQueryResultType queryType = PlantQueryResultType.Ready)
	{
		using (s_QueryPlantsMarker.Auto())
		{
			List<PlantQueryResult> list = new List<PlantQueryResult>();
			CollectActivePlantCells(m_queryCellsCache);
			int sTRIDE = PlantConstants.STRIDE;
			for (int i = 0; i < m_queryCellsCache.Count; i++)
			{
				PlantCell plantCell = m_queryCellsCache.get_Item(i);
				if (plantCell == null || plantCell.GroupData == null || !ShapeIntersectsBounds(shape, plantCell.Bounds))
				{
					continue;
				}
				bool hasCutModel = plantCell.GroupData.HasCutModel;
				float* unsafeReadOnlyPtr = (float*)plantCell.GetUnsafeReadOnlyPtr();
				for (int j = 0; j < plantCell.Length; j++)
				{
					int num = j * sTRIDE;
					Vector3 position = ((sTRIDE == 16) ? new Vector3(unsafeReadOnlyPtr[num + 12], unsafeReadOnlyPtr[num + 13], unsafeReadOnlyPtr[num + 14]) : new Vector3(unsafeReadOnlyPtr[num], unsafeReadOnlyPtr[num + 1], unsafeReadOnlyPtr[num + 2]));
					if (IsPositionInShape(shape, position))
					{
						PlantInstanceState plantInstanceState = (hasCutModel ? plantCell.GetState(j) : PlantInstanceState.Normal);
						PlantQueryResultType resultType = ((!hasCutModel) ? PlantQueryResultType.NoCutPrefab : ((plantInstanceState == PlantInstanceState.Normal) ? PlantQueryResultType.Ready : PlantQueryResultType.AlreadyCut));
						if (ShouldIncludeQueryResult(queryType, resultType))
						{
							list.Add(new PlantQueryResult
							{
								cell = plantCell,
								instanceIndex = j,
								position = position,
								state = plantInstanceState,
								resultType = resultType
							});
						}
					}
				}
			}
			return list;
		}
	}

	private static bool ShouldIncludeQueryResult(PlantQueryResultType queryType, PlantQueryResultType resultType)
	{
		if (queryType != PlantQueryResultType.All)
		{
			return queryType == resultType;
		}
		return true;
	}

	public unsafe void CutGrass(PlantQueryShape shape)
	{
		using (s_CutGrassMarker.Auto())
		{
			if (!PlantDrawer.Configs.EnableCutGrass)
			{
				return;
			}
			CollectActivePlantCells(m_queryCellsCache);
			m_cutCandidateCells.Clear();
			PlantCutGrassShape shape2 = CreateCutGrassShape(shape);
			int num = 0;
			int sTRIDE = PlantConstants.STRIDE;
			for (int i = 0; i < m_queryCellsCache.Count; i++)
			{
				PlantCell plantCell = m_queryCellsCache.get_Item(i);
				if (plantCell != null && !(plantCell.GroupData == null) && plantCell.GroupData.HasCutModel && plantCell.Length > 0 && plantCell.States.IsCreated && ShapeIntersectsBounds(shape, plantCell.Bounds))
				{
					m_cutCandidateCells.Add(plantCell);
					num += plantCell.Length;
				}
			}
			if (m_cutCandidateCells.Count == 0 || num <= 0)
			{
				return;
			}
			NativeArray<PlantCutGrassCellDesc> cells = new NativeArray<PlantCutGrassCellDesc>(m_cutCandidateCells.Count, Allocator.TempJob);
			NativeArray<int> cutCountPerCell = new NativeArray<int>(m_cutCandidateCells.Count, Allocator.TempJob);
			NativeArray<int> cutInstanceIndices = new NativeArray<int>(num, Allocator.TempJob);
			try
			{
				int num2 = 0;
				for (int j = 0; j < m_cutCandidateCells.Count; j++)
				{
					PlantCell plantCell2 = m_cutCandidateCells.get_Item(j);
					cells.set_Item(j, new PlantCutGrassCellDesc
					{
						unitReadOnlyPtr = (float*)plantCell2.GetUnsafeReadOnlyPtr(),
						statePtr = (uint*)plantCell2.States.GetUnsafePtr(),
						length = plantCell2.Length,
						stride = sTRIDE,
						outputOffset = num2
					});
					num2 += plantCell2.Length;
				}
				IJobParallelForExtensions.Schedule(new PlantCutGrassJob
				{
					cells = cells,
					shape = shape2,
					cutCountPerCell = cutCountPerCell,
					cutInstanceIndices = cutInstanceIndices,
					normalState = 0u,
					cutState = 1u
				}, m_cutCandidateCells.Count, 32).Complete();
				for (int k = 0; k < m_cutCandidateCells.Count; k++)
				{
					int num3 = cutCountPerCell.get_Item(k);
					if (num3 <= 0)
					{
						continue;
					}
					PlantCell plantCell3 = m_cutCandidateCells.get_Item(k);
					MarkCellStateDirty(plantCell3);
					int groupIndex = GetGroupIndex(plantCell3.GroupData);
					if (groupIndex >= 0)
					{
						int outputOffset = cells.get_Item(k).outputOffset;
						for (int l = 0; l < num3; l++)
						{
							CachePlantState(plantCell3, groupIndex, cutInstanceIndices.get_Item(outputOffset + l), PlantInstanceState.Cut);
						}
					}
				}
			}
			finally
			{
				if (cutInstanceIndices.IsCreated)
				{
					cutInstanceIndices.Dispose();
				}
				if (cutCountPerCell.IsCreated)
				{
					cutCountPerCell.Dispose();
				}
				if (cells.IsCreated)
				{
					cells.Dispose();
				}
				m_cutCandidateCells.Clear();
			}
		}
	}

	public void SetPlantState(PlantCell cell, int instanceIndex, PlantInstanceState state)
	{
		using (s_SetPlantStateMarker.Auto())
		{
			if (PlantDrawer.Configs.EnableCutGrass && cell != null && !(cell.GroupData == null) && cell.GroupData.HasCutModel)
			{
				cell.SetState(instanceIndex, state);
				CachePlantState(cell, instanceIndex, state);
				MarkCellStateDirty(cell);
			}
		}
	}

	private void CachePlantState(PlantCell cell, int groupIndex, int instanceIndex, PlantInstanceState state)
	{
		if (groupIndex >= 0)
		{
			PlantCutStateKey key = new PlantCutStateKey(cell.CullingPos, groupIndex, instanceIndex);
			if (state == PlantInstanceState.Normal)
			{
				m_runtimeCutStates.Remove(key);
			}
			else
			{
				m_runtimeCutStates.set_Item(key, state);
			}
		}
	}

	public void SetPlantStates(PlantCell cell, NativeArray<byte> states)
	{
		using (s_SetPlantStatesMarker.Auto())
		{
			if (PlantDrawer.Configs.EnableCutGrass && cell != null && !(cell.GroupData == null) && cell.GroupData.HasCutModel && states.IsCreated)
			{
				int num = Mathf.Min(states.Length, cell.Length);
				for (int i = 0; i < num; i++)
				{
					PlantInstanceState state = (PlantInstanceState)states.get_Item(i);
					cell.SetState(i, state);
					CachePlantState(cell, i, state);
				}
				MarkCellStateDirty(cell);
			}
		}
	}

	private void CachePlantState(PlantCell cell, int instanceIndex, PlantInstanceState state)
	{
		int groupIndex = GetGroupIndex(cell.GroupData);
		CachePlantState(cell, groupIndex, instanceIndex, state);
	}

	private int ApplyCachedCutStates(PlantCell cell, int groupIndex)
	{
		if (!PlantDrawer.Configs.EnableCutGrass)
		{
			return 0;
		}
		if (cell == null || cell.GroupData == null || !cell.GroupData.HasCutModel || groupIndex < 0)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < cell.Length; i++)
		{
			PlantCutStateKey key = new PlantCutStateKey(cell.CullingPos, groupIndex, i);
			if (m_runtimeCutStates.TryGetValue(key, out var value))
			{
				cell.SetState(i, value);
				num++;
			}
		}
		if (num > 0)
		{
			MarkCellStateDirty(cell);
		}
		return num;
	}

	private int GetGroupIndex(PlantGroupData groupData)
	{
		if (groupData == null || m_groupIndexMap == null)
		{
			return -1;
		}
		if (!m_groupIndexMap.TryGetValue(groupData, out var value))
		{
			return -1;
		}
		return value;
	}

	private void RebuildGroupIndexMap()
	{
		m_groupIndexMap.Clear();
		if (groupDatas == null)
		{
			return;
		}
		for (int i = 0; i < groupDatas.Length; i++)
		{
			PlantGroupData plantGroupData = groupDatas[i];
			if (plantGroupData != null && !m_groupIndexMap.ContainsKey(plantGroupData))
			{
				m_groupIndexMap.Add(plantGroupData, i);
			}
		}
	}

	private void ClearGroupIndexMap()
	{
		m_groupIndexMap.Clear();
	}

	private void MarkCellStateDirty(PlantCell cell)
	{
		if (cell != null && cell.GroupData != null && m_plantDrawers != null && m_plantDrawers.TryGetValue(cell.GroupData, out var value))
		{
			value.MarkStateDirty(cell);
		}
	}

	private void InvalidateQueryCellsCache()
	{
		m_queryCellsCacheFrame = -1;
	}

	private void CollectActivePlantCells(List<PlantCell> cells)
	{
		if (m_queryCellsCacheFrame == Time.frameCount)
		{
			return;
		}
		cells.Clear();
		m_queryCellSet.Clear();
		foreach (PlantRTCache value in rtCaches.Values)
		{
			if (value?.Cells != null)
			{
				AddCells(value.Cells, cells);
			}
		}
		if (additionalCullingMap != null)
		{
			foreach (AdditionalCullingUnit value2 in additionalCullingMap.Values)
			{
				if (value2?.cells != null)
				{
					AddCells(value2.cells.Values, cells);
				}
			}
		}
		m_queryCellsCacheFrame = Time.frameCount;
	}

	private void AddCells(List<PlantCell> source, List<PlantCell> cells)
	{
		for (int i = 0; i < source.Count; i++)
		{
			PlantCell plantCell = source.get_Item(i);
			if (plantCell != null && m_queryCellSet.Add(plantCell))
			{
				cells.Add(plantCell);
			}
		}
	}

	private void AddCells(Dictionary<int, PlantCell>.ValueCollection source, List<PlantCell> cells)
	{
		foreach (PlantCell item in source)
		{
			if (item != null && m_queryCellSet.Add(item))
			{
				cells.Add(item);
			}
		}
	}

	private static bool ShapeIntersectsBounds(PlantQueryShape shape, Bounds bounds)
	{
		return shape.type switch
		{
			PlantQueryShapeType.CircleXZ => SqrDistanceXZ(bounds.ClosestPoint(shape.center), shape.center) <= shape.radius * shape.radius, 
			PlantQueryShapeType.SectorXZ => SqrDistanceXZ(bounds.ClosestPoint(shape.center), shape.center) <= shape.radius * shape.radius, 
			PlantQueryShapeType.RectXZ => OrientedExtentsIntersectsBoundsXZ(shape.rectCenter, shape.rectExtents, shape.rectRotation, bounds), 
			PlantQueryShapeType.Capsule3D => CapsuleIntersectsBoundsConservative(shape.capsuleStart, shape.capsuleEnd, shape.capsuleRadius, bounds), 
			PlantQueryShapeType.Box3D => OrientedBoxIntersectsBoundsConservative(shape.boxCenter, shape.boxExtents, shape.boxRotation, bounds), 
			_ => true, 
		};
	}

	private static PlantCutGrassShape CreateCutGrassShape(PlantQueryShape shape)
	{
		Vector3 value = shape.direction;
		value.y = 0f;
		if (value.sqrMagnitude <= 0.0001f)
		{
			value = Vector3.forward;
		}
		value.Normalize();
		float cosHalfAngle = ((shape.angle < 0f) ? 2f : math.cos(math.radians(math.min(shape.angle * 0.5f, 180f))));
		quaternion quaternion2 = ToInverseQuaternion(shape.rectRotation);
		quaternion quaternion3 = ToInverseQuaternion(shape.boxRotation);
		float3 rectExtents = ToFloat3(shape.rectExtents);
		float3 boxExtents = ToFloat3(shape.boxExtents);
		float3 float5 = ToFloat3(shape.boxCenter);
		float3 float6 = ToFloat3(shape.capsuleStart);
		float3 float7 = ToFloat3(shape.capsuleEnd);
		quaternion q = math.conjugate(quaternion2);
		float3 float8 = math.mul(q, new float3(1f, 0f, 0f));
		float3 float9 = math.mul(q, new float3(0f, 0f, 1f));
		float num = math.abs(float8.x) * rectExtents.x + math.abs(float9.x) * rectExtents.z;
		float num2 = math.abs(float8.z) * rectExtents.x + math.abs(float9.z) * rectExtents.z;
		float num3 = shape.capsuleRadius * shape.capsuleRadius;
		float num4 = math.sqrt(num3);
		float3 float10 = new float3(num4, num4, num4);
		float3 capsuleAabbMin = math.min(float6, float7) - float10;
		float3 capsuleAabbMax = math.max(float6, float7) + float10;
		quaternion q2 = math.conjugate(quaternion3);
		float3 float11 = math.mul(q2, new float3(1f, 0f, 0f));
		float3 float12 = math.mul(q2, new float3(0f, 1f, 0f));
		float3 float13 = math.mul(q2, new float3(0f, 0f, 1f));
		float3 float14 = new float3(math.abs(float11.x) * boxExtents.x + math.abs(float12.x) * boxExtents.y + math.abs(float13.x) * boxExtents.z, math.abs(float11.y) * boxExtents.x + math.abs(float12.y) * boxExtents.y + math.abs(float13.y) * boxExtents.z, math.abs(float11.z) * boxExtents.x + math.abs(float12.z) * boxExtents.y + math.abs(float13.z) * boxExtents.z);
		float3 boxAabbMin = float5 - float14;
		float3 boxAabbMax = float5 + float14;
		float num5 = math.abs(shape.radius);
		float2 float15;
		switch ((int)shape.type)
		{
		case 0:
		case 1:
			float15 = new float2(2f * num5, 2f * num5);
			break;
		case 2:
			float15 = new float2(2f * num, 2f * num2);
			break;
		case 3:
			float15 = new float2(capsuleAabbMax.x - capsuleAabbMin.x, capsuleAabbMax.z - capsuleAabbMin.z);
			break;
		case 4:
			float15 = new float2(boxAabbMax.x - boxAabbMin.x, boxAabbMax.z - boxAabbMin.z);
			break;
		default:
			float15 = new float2(2f * num5, 2f * num5);
			break;
		}
		float2 bucketSize = math.max(float15 / 4f, new float2(0.5f, 0.5f));
		return new PlantCutGrassShape
		{
			type = (int)shape.type,
			center = ToFloat3(shape.center),
			radiusSq = shape.radius * shape.radius,
			dirXZNorm = ToFloat3(value),
			cosHalfAngle = cosHalfAngle,
			rectCenter = ToFloat3(shape.rectCenter),
			invRectRotation = quaternion2,
			rectExtents = rectExtents,
			capsuleStart = float6,
			capsuleEnd = float7,
			capsuleRadiusSq = num3,
			boxCenter = float5,
			invBoxRotation = quaternion3,
			boxExtents = boxExtents,
			rectRadiusX = num,
			rectRadiusZ = num2,
			capsuleAabbMin = capsuleAabbMin,
			capsuleAabbMax = capsuleAabbMax,
			boxAabbMin = boxAabbMin,
			boxAabbMax = boxAabbMax,
			bucketSize = bucketSize
		};
	}

	private static float3 ToFloat3(Vector3 value)
	{
		return new float3(value.x, value.y, value.z);
	}

	private static quaternion ToInverseQuaternion(Quaternion value)
	{
		Quaternion quaternion2 = Quaternion.Inverse(value);
		return new quaternion(quaternion2.x, quaternion2.y, quaternion2.z, quaternion2.w);
	}

	private static Bounds BuildBoundsFromPoints(Vector3 firstPoint, Vector3 secondPoint)
	{
		Bounds result = new Bounds(firstPoint, Vector3.zero);
		result.Encapsulate(secondPoint);
		return result;
	}

	private static bool BoundsIntersectsXZ(Bounds a, Bounds b)
	{
		if (a.min.x <= b.max.x && a.max.x >= b.min.x && a.min.z <= b.max.z)
		{
			return a.max.z >= b.min.z;
		}
		return false;
	}

	private static bool OrientedExtentsIntersectsBoundsXZ(Vector3 center, Vector3 extents, Quaternion rotation, Bounds bounds)
	{
		Vector3 vector = rotation * Vector3.right;
		Vector3 vector2 = rotation * Vector3.forward;
		float num = Mathf.Abs(vector.x) * extents.x + Mathf.Abs(vector2.x) * extents.z;
		float num2 = Mathf.Abs(vector.z) * extents.x + Mathf.Abs(vector2.z) * extents.z;
		return BoundsIntersectsXZ(new Bounds(center, new Vector3(num * 2f, 0f, num2 * 2f)), bounds);
	}

	private static bool CapsuleIntersectsBoundsConservative(Vector3 start, Vector3 end, float radius, Bounds bounds)
	{
		Bounds bounds2 = BuildBoundsFromPoints(start, end);
		Vector3 vector = new Vector3(radius, radius, radius);
		bounds2.Expand(vector * 2f);
		return bounds2.Intersects(bounds);
	}

	private static bool OrientedBoxIntersectsBoundsConservative(Vector3 center, Vector3 extents, Quaternion rotation, Bounds bounds)
	{
		Vector3 vector = rotation * Vector3.right;
		Vector3 vector2 = rotation * Vector3.up;
		Vector3 vector3 = rotation * Vector3.forward;
		Vector3 vector4 = new Vector3(Mathf.Abs(vector.x) * extents.x + Mathf.Abs(vector2.x) * extents.y + Mathf.Abs(vector3.x) * extents.z, Mathf.Abs(vector.y) * extents.x + Mathf.Abs(vector2.y) * extents.y + Mathf.Abs(vector3.y) * extents.z, Mathf.Abs(vector.z) * extents.x + Mathf.Abs(vector2.z) * extents.y + Mathf.Abs(vector3.z) * extents.z);
		return new Bounds(center, vector4 * 2f).Intersects(bounds);
	}

	private static float SqrDistanceXZ(Vector3 a, Vector3 b)
	{
		float num = a.x - b.x;
		float num2 = a.z - b.z;
		return num * num + num2 * num2;
	}

	private static bool IsPositionInShape(PlantQueryShape shape, Vector3 position)
	{
		switch (shape.type)
		{
		case PlantQueryShapeType.CircleXZ:
			return SqrDistanceXZ(position, shape.center) <= shape.radius * shape.radius;
		case PlantQueryShapeType.SectorXZ:
		{
			Vector3 vector2 = position - shape.center;
			vector2.y = 0f;
			if (vector2.sqrMagnitude > shape.radius * shape.radius)
			{
				return false;
			}
			if (vector2.sqrMagnitude <= 0.0001f)
			{
				return true;
			}
			Vector3 vector3 = ((shape.direction.sqrMagnitude > 0.0001f) ? shape.direction.normalized : Vector3.forward);
			vector3.y = 0f;
			if (vector3.sqrMagnitude <= 0.0001f)
			{
				vector3 = Vector3.forward;
			}
			return Vector3.Angle(vector3.normalized, vector2.normalized) <= shape.angle * 0.5f;
		}
		case PlantQueryShapeType.RectXZ:
		{
			Vector3 vector4 = Quaternion.Inverse(shape.rectRotation) * (position - shape.rectCenter);
			if (Mathf.Abs(vector4.x) <= shape.rectExtents.x)
			{
				return Mathf.Abs(vector4.z) <= shape.rectExtents.z;
			}
			return false;
		}
		case PlantQueryShapeType.Capsule3D:
			return SqrDistanceToSegment(position, shape.capsuleStart, shape.capsuleEnd) <= shape.capsuleRadius * shape.capsuleRadius;
		case PlantQueryShapeType.Box3D:
		{
			Vector3 vector = Quaternion.Inverse(shape.boxRotation) * (position - shape.boxCenter);
			if (Mathf.Abs(vector.x) <= shape.boxExtents.x && Mathf.Abs(vector.y) <= shape.boxExtents.y)
			{
				return Mathf.Abs(vector.z) <= shape.boxExtents.z;
			}
			return false;
		}
		default:
			return false;
		}
	}

	private static float SqrDistanceToSegment(Vector3 point, Vector3 start, Vector3 end)
	{
		Vector3 vector = end - start;
		float sqrMagnitude = vector.sqrMagnitude;
		if (sqrMagnitude <= 0.0001f)
		{
			return (point - start).sqrMagnitude;
		}
		float num = Mathf.Clamp01(Vector3.Dot(point - start, vector) / sqrMagnitude);
		Vector3 vector2 = start + vector * num;
		return (point - vector2).sqrMagnitude;
	}

	private void InitCutGrassV2NativeArrays()
	{
		m_cutStateCache = NativeTagFactory.CreateHashMap<int4, byte>(4096, Allocator.Persistent, "PlantCutGrassV2");
		m_v2CellDescs = NativeTagFactory.CreateList<PlantCutGrassV2CellDesc>(128, Allocator.Persistent, "PlantCutGrassV2");
		m_v2DirtyCells = NativeTagFactory.CreateList<int>(128, Allocator.Persistent, "PlantCutGrassV2");
		m_v2CutInstances = NativeTagFactory.CreateList<int>(4096, Allocator.Persistent, "PlantCutGrassV2");
		m_v2QueryHits = NativeTagFactory.CreateList<PlantQueryHitV2>(4096, Allocator.Persistent, "PlantCutGrassV2");
		m_v2CutHits = NativeTagFactory.CreateList<PlantCutHitV2>(4096, Allocator.Persistent, "PlantCutGrassV2");
		m_v2CutCandidates = NativeTagFactory.CreateList<PlantCutCandidateV2>(4096, Allocator.Persistent, "PlantCutGrassV2");
		m_v2BucketCount = NativeTagFactory.CreateHashMap<int2, int2>(1024, Allocator.Persistent, "PlantCutGrassV2");
		m_v2BucketInfos = NativeTagFactory.CreateList<PlantCutBucketInfo>(4096, Allocator.Persistent, "PlantCutGrassV2");
		m_v2DirtyCellSet = NativeTagFactory.CreateHashSet<int>(256, Allocator.Persistent, "PlantCutGrassV2");
	}

	private void DisposeCutGrassV2NativeArrays()
	{
		if (m_cutStateCache.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref m_cutStateCache);
		}
		if (m_v2CellDescs.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref m_v2CellDescs);
		}
		if (m_v2DirtyCells.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref m_v2DirtyCells);
		}
		if (m_v2CutInstances.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref m_v2CutInstances);
		}
		if (m_v2QueryHits.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref m_v2QueryHits);
		}
		if (m_v2CutHits.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref m_v2CutHits);
		}
		if (m_v2CutCandidates.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref m_v2CutCandidates);
		}
		if (m_v2BucketCount.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref m_v2BucketCount);
		}
		if (m_v2BucketInfos.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref m_v2BucketInfos);
		}
		if (m_v2DirtyCellSet.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref m_v2DirtyCellSet);
		}
	}

	public unsafe NativeList<PlantCutHitV2> QueryAndCutV2(PlantQueryShape shape, PlantCutGrassOption option = default(PlantCutGrassOption))
	{
		using (s_QueryAndCutV2Marker.Auto())
		{
			m_v2CutHits.Clear();
			if (!PlantDrawer.Configs.EnableCutGrass)
			{
				return m_v2CutHits;
			}
			CollectActivePlantCells(m_queryCellsCache);
			m_cutCandidateCells.Clear();
			m_v2CellDescs.Clear();
			m_v2DirtyCells.Clear();
			m_v2CutInstances.Clear();
			m_v2CutCandidates.Clear();
			m_v2BucketCount.Clear();
			m_v2BucketInfos.Clear();
			m_v2DirtyCellSet.Clear();
			PlantCutGrassShape shape2 = CreateCutGrassShape(shape);
			new Vector2(shape2.bucketSize.x, shape2.bucketSize.y);
			int sTRIDE = PlantConstants.STRIDE;
			for (int i = 0; i < m_queryCellsCache.Count; i++)
			{
				PlantCell plantCell = m_queryCellsCache.get_Item(i);
				if (plantCell != null && !(plantCell.GroupData == null) && plantCell.GroupData.HasCutModel && plantCell.Length > 0 && plantCell.States.IsCreated)
				{
					Bounds bounds = plantCell.Bounds;
					if (PlantCutGrassV2Util.ShapeIntersectsBounds(shape2, new float3(bounds.min.x, bounds.min.y, bounds.min.z), new float3(bounds.max.x, bounds.max.y, bounds.max.z)))
					{
						int groupIndex = GetGroupIndex(plantCell.GroupData);
						m_cutCandidateCells.Add(plantCell);
						ref NativeList<PlantCutGrassV2CellDesc> v2CellDescs = ref m_v2CellDescs;
						PlantCutGrassV2CellDesc value = new PlantCutGrassV2CellDesc
						{
							unitReadOnlyPtr = (float*)plantCell.GetUnsafeReadOnlyPtr(),
							statePtr = (uint*)plantCell.States.GetUnsafePtr(),
							length = plantCell.Length,
							groupIndex = groupIndex,
							hasCutModel = 1,
							cullingPos = plantCell.CullingPos,
							boundsMin = new float3(bounds.min.x, bounds.min.y, bounds.min.z),
							boundsMax = new float3(bounds.max.x, bounds.max.y, bounds.max.z)
						};
						v2CellDescs.Add(in value);
					}
				}
			}
			if (m_v2CellDescs.Length <= 0)
			{
				return m_v2CutHits;
			}
			new PlantCutGrassV2Job
			{
				cells = m_v2CellDescs.AsArray(),
				shape = shape2,
				normalState = 0u,
				cutState = 1u,
				stride = sTRIDE,
				cutCache = m_cutStateCache,
				dirtyCellIndices = m_v2DirtyCells,
				cutInstanceIndices = m_v2CutInstances,
				cutHits = m_v2CutHits,
				minNum = option.minNum,
				maxNum = option.maxNum,
				maxRatio = option.maxRatio,
				cutCandidates = m_v2CutCandidates,
				bucketCount = m_v2BucketCount,
				bucketInfos = m_v2BucketInfos,
				dirtyCellSet = m_v2DirtyCellSet,
				frameSeed = (uint)Time.frameCount
			}.Run();
			for (int j = 0; j < m_v2DirtyCells.Length; j++)
			{
				int index = m_v2DirtyCells.get_Item(j);
				PlantCell cell = m_cutCandidateCells.get_Item(index);
				MarkCellStateDirty(cell);
			}
			return m_v2CutHits;
		}
	}

	public unsafe NativeList<PlantQueryHitV2> QueryPlantsV2(PlantQueryShape shape, PlantQueryResultType queryType = PlantQueryResultType.Ready)
	{
		using (s_QueryPlantsV2Marker.Auto())
		{
			CollectActivePlantCells(m_queryCellsCache);
			m_cutCandidateCells.Clear();
			m_v2CellDescs.Clear();
			m_v2QueryHits.Clear();
			PlantCutGrassShape shape2 = CreateCutGrassShape(shape);
			int sTRIDE = PlantConstants.STRIDE;
			for (int i = 0; i < m_queryCellsCache.Count; i++)
			{
				PlantCell plantCell = m_queryCellsCache.get_Item(i);
				if (plantCell != null && !(plantCell.GroupData == null) && plantCell.Length > 0)
				{
					Bounds bounds = plantCell.Bounds;
					if (PlantCutGrassV2Util.ShapeIntersectsBounds(shape2, new float3(bounds.min.x, bounds.min.y, bounds.min.z), new float3(bounds.max.x, bounds.max.y, bounds.max.z)))
					{
						bool hasCutModel = plantCell.GroupData.HasCutModel;
						int groupIndex = GetGroupIndex(plantCell.GroupData);
						m_cutCandidateCells.Add(plantCell);
						ref NativeList<PlantCutGrassV2CellDesc> v2CellDescs = ref m_v2CellDescs;
						PlantCutGrassV2CellDesc value = new PlantCutGrassV2CellDesc
						{
							unitReadOnlyPtr = (float*)plantCell.GetUnsafeReadOnlyPtr(),
							statePtr = (uint*)((hasCutModel && plantCell.States.IsCreated) ? plantCell.States.GetUnsafePtr() : null),
							length = plantCell.Length,
							groupIndex = groupIndex,
							hasCutModel = (hasCutModel ? 1 : 0),
							cullingPos = plantCell.CullingPos,
							boundsMin = new float3(bounds.min.x, bounds.min.y, bounds.min.z),
							boundsMax = new float3(bounds.max.x, bounds.max.y, bounds.max.z)
						};
						v2CellDescs.Add(in value);
					}
				}
			}
			if (m_v2CellDescs.Length <= 0)
			{
				return m_v2QueryHits;
			}
			new PlantQueryV2Job
			{
				cells = m_v2CellDescs.AsArray(),
				shape = shape2,
				queryType = (int)queryType,
				normalState = 0u,
				stride = sTRIDE,
				hits = m_v2QueryHits
			}.Run();
			return m_v2QueryHits;
		}
	}

	public PlantCell GetQueryCellV2(int cellIndex)
	{
		if (cellIndex < 0 || cellIndex >= m_cutCandidateCells.Count)
		{
			return null;
		}
		return m_cutCandidateCells.get_Item(cellIndex);
	}

	private int ApplyCachedCutStatesV2(PlantCell cell, int groupIndex)
	{
		if (!PlantDrawer.Configs.EnableCutGrass)
		{
			return 0;
		}
		if (cell == null || cell.GroupData == null || !cell.GroupData.HasCutModel || groupIndex < 0)
		{
			return 0;
		}
		if (!m_cutStateCache.IsCreated)
		{
			return 0;
		}
		int num = 0;
		int2 cullingPos = cell.CullingPos;
		for (int i = 0; i < cell.Length; i++)
		{
			int4 key = new int4(cullingPos.x, cullingPos.y, groupIndex, i);
			if (m_cutStateCache.TryGetValue(key, out var item))
			{
				cell.SetState(i, (PlantInstanceState)item);
				num++;
			}
		}
		if (num > 0)
		{
			MarkCellStateDirty(cell);
		}
		return num;
	}

	private void TickPerfMonitor()
	{
		if (!PlantDrawer.Configs.EnablePerfMonitor)
		{
			m_perfSnapshot.monitorEnabled = false;
			return;
		}
		m_perfSnapshot.monitorEnabled = true;
		if (m_plantDrawers == null)
		{
			return;
		}
		m_perfSnapshot.groupCount = m_plantDrawers.Count;
		int num = 0;
		int num2 = 0;
		foreach (KeyValuePair<PlantGroupData, PlantDrawer> plantDrawer in m_plantDrawers)
		{
			PlantDrawer value = plantDrawer.Value;
			if (value != null)
			{
				num += value.InputCount;
				num2 += value.CellCount;
			}
		}
		m_perfSnapshot.totalInput = num;
		m_perfSnapshot.totalCells = num2;
		m_perfMonitorFrameCounter++;
		if (m_perfMonitorFrameCounter < 30)
		{
			return;
		}
		m_perfMonitorFrameCounter = 0;
		uint num3 = 0u;
		long num4 = 0L;
		foreach (KeyValuePair<PlantGroupData, PlantDrawer> plantDrawer2 in m_plantDrawers)
		{
			PlantDrawer value2 = plantDrawer2.Value;
			if (value2 != null)
			{
				uint num5 = value2.ReadVisibleInstanceCount();
				num3 += num5;
				num4 += num5 * value2.MeshFaceCount;
			}
		}
		m_perfSnapshot.totalVisible = num3;
		m_perfSnapshot.totalFaces = num4 * 2;
	}

	public PlantPerfSnapshot GetPerfSnapshot()
	{
		return m_perfSnapshot;
	}

	public void FillEmptyConfig(RetileConfigs config)
	{
		if (useStream)
		{
			if (config.Plant == null)
			{
				config.Plant = new CommonRetileConfig
				{
					Name = "Plant"
				};
			}
			config.Plant.LoadRange = 2;
			config.Plant.TileSize = (PlantConstants.USE_SIMPLE ? PlantConstants.CULLING_SIZE_Mobile : PlantConstants.CULLING_SIZE_PC);
		}
	}

	public bool RetileByGlobalConfig(bool unloadAll)
	{
		if (!useStream)
		{
			return false;
		}
		RetileConfigs config = RetileGlobalConfig.Config;
		if (config != null && config.Plant != null && config.Plant.IsValid)
		{
			Retile(config.Plant.TileSize, config.Plant.LoadRange, unloadAll);
			return true;
		}
		return false;
	}

	public bool RetileWithFallback(bool unloadAll)
	{
		if (!useStream)
		{
			return false;
		}
		Retile(PlantConstants.CULLING_SIZE, PlantConstants.CULLING_RANGE, unloadAll);
		return true;
	}

	public void Retile(int size, int range, bool unloadAll = true)
	{
		PlantConstants.CELL_SIZE = (PlantConstants.CULLING_SIZE = size);
		PlantConstants.LOAD_RANGE = (PlantConstants.CULLING_RANGE = range);
		rtScale = (PlantConstants.CULLING_SIZE + bakeInfo.BaseTileSize - 1) / bakeInfo.BaseTileSize;
		rtScale = ((rtScale < 1) ? 1 : rtScale);
		if (unloadAll)
		{
			DisposeRuntime();
			InitRuntime();
			UnloadAll();
		}
		range = range * 2 + 1;
		maxLoadCount = range * range;
		if (waitLoadUnitResult.Capacity < maxLoadCount)
		{
			waitLoadUnitResult.SetCapacity(maxLoadCount);
		}
		if (waitingSet.Capacity < maxLoadCount)
		{
			waitingSet.Capacity = maxLoadCount;
		}
		int num = range + 1;
		int num2 = num * num;
		if (activeCullingUnitList.Capacity < num2)
		{
			activeCullingUnitList.SetCapacity(num2);
		}
		if (waitUnloadUnitResult.Capacity < num2)
		{
			waitUnloadUnitResult.SetCapacity(num2);
		}
		RetileAll();
		forceUpdateCulling = true;
	}

	private void UnloadAll()
	{
		if (m_plantDrawers != null)
		{
			foreach (KeyValuePair<PlantGroupData, PlantDrawer> plantDrawer in m_plantDrawers)
			{
				plantDrawer.Value.RemoveAll();
			}
		}
		foreach (KeyValuePair<int2, PlantRTCache> rtCache in rtCaches)
		{
			for (int i = 0; i < rtCache.Value.Cells.Count; i++)
			{
				rtCache.Value.Cells.get_Item(i).Destroy();
			}
			NativeTaggedDisposeExtensions.DisposeWithStat(ref rtCache.Value.Units);
		}
		rtCaches.Clear();
		InvalidateQueryCellsCache();
		if (waitingSet.IsCreated)
		{
			waitingSet.Clear();
		}
		waitingLoad?.Clear();
		activeCullingUnitList.Clear();
	}

	private void UpdateStream()
	{
		int num = 0;
		while (waitingLoad.Count > 0 && (forceSyncLoad || num < PlantConstants.TILE_PER_FRAME))
		{
			int2 int5 = waitingLoad.Pop();
			waitingSet.Remove(int5);
			if (Mathf.Abs(cameraCullingPosition.x - int5.x) <= PlantConstants.LOAD_RANGE && Mathf.Abs(cameraCullingPosition.y - int5.y) <= PlantConstants.LOAD_RANGE && LoadRTTile(int5, forceSyncLoad))
			{
				num++;
			}
		}
	}

	private void CheckUseStream()
	{
		useStream = InitByteFile();
	}

	private void InitStream()
	{
		InitRuntime();
		waitingSet = NativeTagFactory.CreateHashSet<int2>(maxLoadCount, Allocator.Persistent, "PlantManager");
		waitingLoad = new Stack<int2>(maxLoadCount);
		if (!RetileByGlobalConfig(unloadAll: false))
		{
			Retile(PlantConstants.CULLING_SIZE, PlantConstants.CULLING_RANGE, unloadAll: false);
		}
	}

	private void DisposeStream()
	{
		if (useStream)
		{
			UnloadAll();
			allBytesReader?.Close();
			allBytesReader = null;
			allBytesStream?.Close();
			allBytesStream = null;
			reader?.Dispose();
			reader = null;
			maxStreamPos = -1;
			if (waitingSet.IsCreated)
			{
				NativeTaggedDisposeExtensions.DisposeWithStat(ref waitingSet);
				waitingSet = default;
			}
			waitingLoad?.Clear();
			waitingLoad = null;
			DisposeHead();
			DisposeRuntime();
		}
	}

	private bool InitByteFile()
	{
		string text = assetPath + "/Binary/all.b";
		if (!PlantAssetLoader.CheckRawLocationValid(text))
		{
			return false;
		}
		RawFileHandle rawFileHandle = AzurAssets.LoadRawFileSync(text);
		if (rawFileHandle == null)
		{
			return false;
		}
		string rawFilePath = rawFileHandle.GetRawFilePath();
		rawFileHandle?.Release();
		try
		{
			allBytesStream = File.OpenRead(rawFilePath);
			allBytesReader = new BinaryReader(allBytesStream);
			bakeInfo = SerializeUtils.ReadStructUnsafe<PlantBakeInfo>(allBytesReader);
			LoadedVersion = bakeInfo.Version;
			PlantConstants.LOADED_VERSION = LoadedVersion;
			if (bakeInfo.Version >= 2 && PlantConstants.USE_SIMPLE)
			{
				PlantConstants.STRIDE = 5;
			}
			maxStreamPos = (int)allBytesStream.Length;
			reader = new StreamReadScheduler(rawFilePath);
			if (!PlantConstants.SKIP_READER_WARMUP)
			{
				reader.PrewarmBufferPool();
			}
			return allBytesStream != null && allBytesReader != null;
		}
		catch (Exception)
		{
			reader?.Dispose();
			reader = null;
			allBytesReader?.Close();
			allBytesReader = null;
			allBytesStream?.Close();
			allBytesStream = null;
			return false;
		}
	}

	private void InitHead()
	{
		if (baseHeadMap.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref baseHeadMap);
		}
		allBytesStream.Seek(bakeInfo.HeadPostion, SeekOrigin.Begin);
		NativeArray<PlantBinaryHead> arr = SerializeUtils.ReadToNativeArray<PlantBinaryHead>(allBytesReader, Allocator.Temp, "PlantBinaryHead");
		baseHeadMap = NativeTagFactory.CreateHashMap<int2, PlantBinaryHead>(arr.Length, Allocator.TempJob, "PlantBinaryHead");
		for (int i = 0; i < arr.Length; i++)
		{
			PlantBinaryHead value = arr.get_Item(i);
			baseHeadMap.set_Item(value.Pos, value);
		}
		NativeTaggedDisposeExtensions.DisposeWithStat(ref arr);
		if (bakedDataInfos.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref bakedDataInfos);
		}
		bakedDataInfos = SerializeUtils.ReadToNativeArray<PlantBinaryDataInfo>(allBytesReader, Allocator.TempJob, "PlantBinaryHead");
	}

	private void DisposeHead()
	{
		if (baseHeadMap.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref baseHeadMap);
		}
		if (bakedDataInfos.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref bakedDataInfos);
		}
	}

	private void InitRuntime()
	{
		int num = 16;
		rtTiles = NativeTagFactory.CreateHashMap<int2, int2>(num, Allocator.Persistent, "PlantRuntimeData");
		rtDataInfos = NativeTagFactory.CreateList<PlantBinaryDataInfo>(num, Allocator.Persistent, "PlantRuntimeData");
		rtDataStreamIntervals = NativeTagFactory.CreateList<int2>(rtDataInfos.Capacity, Allocator.Persistent, "PlantRuntimeData");
	}

	private void DisposeRuntime()
	{
		if (rtTiles.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref rtTiles);
		}
		if (rtDataInfos.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref rtDataInfos);
		}
		if (rtDataStreamIntervals.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref rtDataStreamIntervals);
		}
	}

	private void LoadBinary(int2 pos, bool force)
	{
		if (!isPlayingStory && !force && !forceSyncLoad && waitingSet.Count < 10)
		{
			if (waitingSet.Add(pos))
			{
				waitingLoad.Push(pos);
			}
		}
		else
		{
			LoadRTTile(pos, syncLoadTileOnce || forceSyncLoad);
		}
	}

	private void UnloadBinary(int2 pos)
	{
		UnloadRTTile(pos);
	}

	private bool LoadRTTile(int2 pos, bool syncLoad = false)
	{
		bool flag = false;
		if (syncLoad || isPlayingStory)
		{
			return LoadMergedTile(pos);
		}
		return LoadMergedTileAsync(pos);
	}

	private void RetileAll()
	{
		if (!baseHeadMap.IsCreated)
		{
			InitHead();
		}
		MergeTile();
		DisposeHead();
	}

	private void UnloadRTTile(int2 pos)
	{
		if (!rtTiles.IsCreated)
		{
			Debug.LogError("[Plant] tiles is not inited.");
		}
		else
		{
			if (!rtCaches.TryGetValue(pos, out var value))
			{
				return;
			}
			for (int i = 0; i < value.Cells.Count; i++)
			{
				PlantCell plantCell = value.Cells.get_Item(i);
				m_plantDrawers.get_Item(plantCell.GroupData).RemoveCell(plantCell);
				plantCell.Destroy();
			}
			rtCaches.Remove(pos);
			InvalidateQueryCellsCache();
			NativeTaggedDisposeExtensions.DisposeWithStat(ref value.Units);
			if (rtTiles.TryGetValue(pos, out var item))
			{
				for (int j = 0; j < item.y; j++)
				{
					int index = item.x + j;
					PlantBinaryDataInfo plantBinaryDataInfo = rtDataInfos.get_Item(index);
					reader.Cancel(pos, plantBinaryDataInfo.GroupIndex);
				}
			}
		}
	}

	private void MergeTile()
	{
		_ = rtScale;
		_ = 1;
		new PlantMergeTileJob
		{
			scale = rtScale,
			baseHeadMap = baseHeadMap,
			bakedDataInfos = bakedDataInfos,
			rtTiles = rtTiles,
			rtDataInfos = rtDataInfos,
			rtDataStreamIntervals = rtDataStreamIntervals
		}.Run();
	}

	private unsafe bool LoadMergedTile(int2 pos)
	{
		if (!rtTiles.TryGetValue(pos, out var item) || item.y <= 0)
		{
			return false;
		}
		if (rtCaches.ContainsKey(pos))
		{
			return false;
		}
		PlantBinaryDataInfo plantBinaryDataInfo = rtDataInfos.get_Item(item.x + item.y - 1);
		int num = plantBinaryDataInfo.GroupInterval.x + plantBinaryDataInfo.GroupInterval.y;
		NativeArray<float> nativeArray = NativeTagFactory.CreateArray<float>(num, Allocator.Persistent, "PlantBinaryUnit");
		int num2 = 4;
		Span<byte> span = new Span<byte>(nativeArray.GetUnsafePtr(), num * num2);
		PlantRTCache plantRTCache = new PlantRTCache();
		plantRTCache.Cells = new List<PlantCell>(item.y);
		plantRTCache.Units = nativeArray;
		rtCaches.set_Item(pos, plantRTCache);
		InvalidateQueryCellsCache();
		int num3 = 0;
		for (int i = 0; i < item.y; i++)
		{
			int index = item.x + i;
			PlantBinaryDataInfo dataInfo = rtDataInfos.get_Item(index);
			for (int j = 0; j < dataInfo.StreamInterval.y; j++)
			{
				int index2 = j + dataInfo.StreamInterval.x;
				int2 int5 = rtDataStreamIntervals.get_Item(index2);
				SerializeUtils.ReadToSpan(allBytesStream, int5.x, int5.y, span, num3);
				num3 += int5.y;
			}
			OnLoadedTile(pos, dataInfo, nativeArray, plantRTCache);
		}
		return true;
	}

	private bool LoadMergedTileAsync(int2 pos)
	{
		if (!rtTiles.TryGetValue(pos, out var item))
		{
			return false;
		}
		if (item.y <= 0)
		{
			return false;
		}
		if (rtCaches.ContainsKey(pos))
		{
			return false;
		}
		PlantBinaryDataInfo plantBinaryDataInfo = rtDataInfos.get_Item(item.x + item.y - 1);
		NativeArray<float> units = NativeTagFactory.CreateArray<float>(plantBinaryDataInfo.GroupInterval.x + plantBinaryDataInfo.GroupInterval.y, Allocator.Persistent, "PlantBinaryUnit");
		PlantRTCache plantRTCache = new PlantRTCache();
		plantRTCache.Cells = new List<PlantCell>(item.y);
		plantRTCache.Units = units;
		rtCaches.set_Item(pos, plantRTCache);
		InvalidateQueryCellsCache();
		int num = 0;
		for (int i = 0; i < item.y; i++)
		{
			int num2 = item.x + i;
			int num3 = num;
			PlantBinaryDataInfo plantBinaryDataInfo2 = rtDataInfos.get_Item(num2);
			(int, int)[] array = new (int, int)[plantBinaryDataInfo2.StreamInterval.y];
			for (int j = 0; j < plantBinaryDataInfo2.StreamInterval.y; j++)
			{
				int index = j + plantBinaryDataInfo2.StreamInterval.x;
				int2 int5 = rtDataStreamIntervals.get_Item(index);
				array[j] = (int5.x, int5.y);
				num += int5.y;
			}
			reader.ReadBatch(array, pos, new int4(plantBinaryDataInfo2.GroupIndex, num2, num3, num - num3), OnLoadedTile);
		}
		return true;
	}

	private void OnLoadedTile(int2 pos, PlantBinaryDataInfo dataInfo, NativeArray<float> units, PlantRTCache cache)
	{
		forceUpdateCulling = true;
		activeCullingUnitList.Add(pos);
		int groupIndex = dataInfo.GroupIndex;
		if (TryGetGroupData(groupIndex, out var groupData))
		{
			PlantCell plantCell = new PlantCell(pos, groupData, dataInfo, units);
			plantCell.Source = PlantCellSource.Stream;
			if (!PlantDrawer.Configs.UseCutGrassV2)
			{
				ApplyCachedCutStates(plantCell, groupIndex);
			}
			else
			{
				ApplyCachedCutStatesV2(plantCell, groupIndex);
			}
			m_plantDrawers.get_Item(groupData).AddCell(plantCell, forceUpdate: true);
			cache.Cells.Add(plantCell);
		}
	}

	private unsafe void OnLoadedTile(int2 pos, int4 group, byte[] bytes)
	{
		using (OnLoadedMarker.Auto())
		{
			if (!rtCaches.TryGetValue(pos, out var value) || !value.Units.IsCreated)
			{
				return;
			}
			int num = math.min(bytes.Length, group.w);
			int num2 = num + group.z;
			if (num2 > value.Units.Length * 4)
			{
				Debug.LogError($"[Plant] {pos} {group} max: {num2}, limit: {value.Units.Length * 4}");
				return;
			}
			byte* unsafePtr = (byte*)value.Units.GetUnsafePtr();
			unsafePtr += group.z;
			fixed (byte* source = &bytes[0])
			{
				UnsafeUtility.MemCpy(unsafePtr, source, num);
			}
			if (TryGetGroupData(group.x, out var groupData))
			{
				PlantCell plantCell = new PlantCell(pos, groupData, rtDataInfos.get_Item(group.y), value.Units);
				plantCell.Source = PlantCellSource.Stream;
				if (!PlantDrawer.Configs.UseCutGrassV2)
				{
					ApplyCachedCutStates(plantCell, group.x);
				}
				else
				{
					ApplyCachedCutStatesV2(plantCell, group.x);
				}
				m_plantDrawers.get_Item(groupData).AddCell(plantCell, forceUpdate: true);
				value.Cells.Add(plantCell);
				forceUpdateCulling = true;
				activeCullingUnitList.Add(pos);
			}
		}
	}

	public void LoadWPCell(int cellIndex, WPPlantCellData cellData, Dictionary<int, PlantGroupData> groupDatas)
	{
		if (wpCellMap.ContainsKey(cellIndex))
		{
			return;
		}
		List<PlantCell> list = new List<PlantCell>();
		if (cellData.groups != null)
		{
			foreach (WPCellGroupEntry group in cellData.groups)
			{
				if (groupDatas.TryGetValue(group.groupIndex, out var value) && !(value == null))
				{
					PlantCell plantCell = new PlantCell(value, group.bundle, this, Matrix4x4.identity, new int2(cellIndex, 0));
					plantCell.Source = PlantCellSource.WorldPartition;
					list.Add(plantCell);
				}
			}
		}
		wpCellMap.set_Item(cellIndex, new WPPlantCellUnit
		{
			CellIndex = cellIndex,
			CellData = cellData,
			PlantCells = list,
			Status = CellStatus.Loaded
		});
	}

	public void ActivateWPCell(int cellIndex)
	{
		if (!wpCellMap.TryGetValue(cellIndex, out var value) || value.Status != CellStatus.Loaded)
		{
			return;
		}
		foreach (PlantCell plantCell in value.PlantCells)
		{
			if (m_plantDrawers.ContainsKey(plantCell.GroupData))
			{
				m_plantDrawers.get_Item(plantCell.GroupData).AddCell(plantCell);
				continue;
			}
			PlantDrawer plantDrawer = new PlantDrawer();
			plantDrawer.Init(plantCell.GroupData, mainCamera);
			plantDrawer.SetHideNormalCells(m_HideCells);
			m_plantDrawers.Add(plantCell.GroupData, plantDrawer);
			m_plantDrawers.get_Item(plantCell.GroupData).AddCell(plantCell);
		}
		value.Status = CellStatus.Activated;
		forceUpdateCulling = true;
	}

	public void DeactivateWPCell(int cellIndex)
	{
		if (!wpCellMap.TryGetValue(cellIndex, out var value) || value.Status != CellStatus.Activated)
		{
			return;
		}
		foreach (PlantCell plantCell in value.PlantCells)
		{
			if (m_plantDrawers.ContainsKey(plantCell.GroupData))
			{
				m_plantDrawers.get_Item(plantCell.GroupData).RemoveCell(plantCell);
				if (m_plantDrawers.get_Item(plantCell.GroupData).CellCount == 0)
				{
					m_plantDrawers.get_Item(plantCell.GroupData).Dispose();
					m_plantDrawers.Remove(plantCell.GroupData);
				}
			}
		}
		value.Status = CellStatus.Loaded;
		forceUpdateCulling = true;
	}

	public void UnloadWPCell(int cellIndex)
	{
		if (!wpCellMap.TryGetValue(cellIndex, out var value))
		{
			return;
		}
		if (value.Status == CellStatus.Activated)
		{
			foreach (PlantCell plantCell in value.PlantCells)
			{
				if (m_plantDrawers.ContainsKey(plantCell.GroupData))
				{
					m_plantDrawers.get_Item(plantCell.GroupData).RemoveCell(plantCell);
					if (m_plantDrawers.get_Item(plantCell.GroupData).CellCount == 0)
					{
						m_plantDrawers.get_Item(plantCell.GroupData).Dispose();
						m_plantDrawers.Remove(plantCell.GroupData);
					}
				}
			}
		}
		foreach (PlantCell plantCell2 in value.PlantCells)
		{
			plantCell2.Destroy();
		}
		wpCellMap.Remove(cellIndex);
	}

	public CellStatus GetWPCellStatus(int cellIndex)
	{
		if (wpCellMap.TryGetValue(cellIndex, out var value))
		{
			return value.Status;
		}
		return CellStatus.Unloaded;
	}

	private void DisposeWPCells()
	{
		foreach (KeyValuePair<int, WPPlantCellUnit> item in wpCellMap)
		{
			WPPlantCellUnit value = item.Value;
			if (value.Status == CellStatus.Activated)
			{
				foreach (PlantCell plantCell in value.PlantCells)
				{
					if (m_plantDrawers.ContainsKey(plantCell.GroupData))
					{
						m_plantDrawers.get_Item(plantCell.GroupData).RemoveCell(plantCell);
						if (m_plantDrawers.get_Item(plantCell.GroupData).CellCount == 0)
						{
							m_plantDrawers.get_Item(plantCell.GroupData).Dispose();
							m_plantDrawers.Remove(plantCell.GroupData);
						}
					}
				}
			}
			foreach (PlantCell plantCell2 in value.PlantCells)
			{
				plantCell2.Destroy();
			}
		}
		wpCellMap.Clear();
	}
}
