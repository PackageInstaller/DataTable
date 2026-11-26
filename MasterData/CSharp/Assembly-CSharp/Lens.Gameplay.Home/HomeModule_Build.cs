using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.World.Service.Map;
using Lens.Framework.UI.Utility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Lens.Gameplay.Home;

public class HomeModule_Build : BaseHomeModule
{
	private const int MAX_UPDATES_PER_FRAME = 1;

	private HashSet<uint> m_CanEditGridIds;

	private const int BREAKABLE_OCCUPY_GRID_SIZE = 2;

	private HashSet<uint> m_BreakableBlockedGridIds;

	private Dictionary<uint, int> m_BreakableBlockedGridRefCounts;

	private Dictionary<ulong, HashSet<uint>> m_BreakableUnit2BlockedGridIds;

	private HashSet<ulong> m_DirtyBreakableUnitIds;

	private bool m_IsBreakableBlockedGridDirty;

	private Dictionary<ulong, WorldUnit> m_BreakableWatchUnits;

	private Dictionary<ulong, Action<bool, int, int>> m_BreakableStateCompleteHandlers;

	private Dictionary<ulong, Action<ObjectServerData>> m_BreakableSyncRefreshHandlers;

	private Dictionary<int, ulong> m_BreakableWorldMapId2UnitId;

	private bool m_BreakableServerDataSyncRegistered;

	private FrameUpdaterCollect<BaseHomeBuild> m_BuildUpdate;

	private Dictionary<uint, BaseHomeBuild> m_BuildList = new Dictionary<uint, BaseHomeBuild>(20);

	private Dictionary<uint, uint> m_GridId2Build;

	private Dictionary<uint, uint> m_GridId2Block;

	private Dictionary<int, uint> m_EntityId2BuildGuid;

	protected override string MODULE_NAME => "Build";

	protected override void OnInitialize()
	{
	}

	protected override void OnInitHomeScene()
	{
		m_BuildUpdate = new FrameUpdaterCollect<BaseHomeBuild>();
		InitBreakableBlockedGridCache();
		OnComputeBlockGrid();
		RefreshBuildObjects(init: true);
		RefreshAllBreakableBlockedGridCache();
	}

	protected override void OnEnterHomeScene()
	{
		AzurWorld.HomeMgr.GroupAOIModule.OnForceRefreshByGroupType(EAOIGroupType.Building);
	}

	protected override void OnExitHomeScene()
	{
		OnDelAllBuild();
		m_BuildUpdate.OnClear();
		ClearBreakableBlockedGridCache();
		foreach (KeyValuePair<uint, BaseHomeBuild> build in m_BuildList)
		{
			BaseHomeBuild value = build.Value;
			AzurWorld.HomeMgr.Dispatch(EHomeEvents.BeforeBaseHomeBuildRemoved, VarList.Get() < value);
			value.Dispose();
		}
		m_BuildList.Clear();
		m_GridId2Build = null;
		m_GridId2Block = null;
		m_CanEditGridIds = null;
		m_EntityId2BuildGuid = null;
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (InHomeScene)
		{
			m_BuildUpdate.OnUpdate();
		}
	}

	protected override void OnDispose()
	{
		OnUnregisterSceneEvents();
		ClearBreakableBlockedGridCache();
	}

	protected override void OnRegisterSceneEvents()
	{
		AzurWorld.HomeMgr.RegisterEvent(EHomeEvents.HomeLevelChange, OnEventMessageHomeLevelChange);
		EventAdapter<EHomeStoreEvent>.instance.RegisterEvent(EHomeStoreEvent.HomeBuildSync, OnEventMessageBuildSync);
		EventAdapter<EHomeStoreEvent>.instance.RegisterEvent(EHomeStoreEvent.BuildPosChange, OnHomeBuildPosChange);
		EventAdapter<EHomeStoreEvent>.instance.RegisterEvent(EHomeStoreEvent.HomeBuildDel, OnEventMessageBuildDel);
		EventAdapter<EHomeStoreEvent>.instance.RegisterEvent(EHomeStoreEvent.HomeBuildAdd, OnEventMessageBuildAdd);
		EventAdapter<EHomeStoreEvent>.instance.RegisterEvent(EHomeStoreEvent.HomeHomeCollectRefreshCollection, OnEventHomeCollectRefresh);
		EventAdapter<EWorldObjectEvent>.instance.RegisterEvent(EWorldObjectEvent.WorldUnitGameObjectChange, OnBreakableWorldUnitChange);
		EventAdapter<EWorldObjectEvent>.instance.RegisterEvent(EWorldObjectEvent.WorldUnitActiveStateChange, OnBreakableWorldUnitChange);
	}

	protected override void OnUnregisterSceneEvents()
	{
		AzurWorld.HomeMgr.UnregisterEvent(EHomeEvents.HomeLevelChange, OnEventMessageHomeLevelChange);
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.HomeBuildSync, OnEventMessageBuildSync);
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.BuildPosChange, OnHomeBuildPosChange);
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.HomeBuildDel, OnEventMessageBuildDel);
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.HomeBuildAdd, OnEventMessageBuildAdd);
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.HomeHomeCollectRefreshCollection, OnEventHomeCollectRefresh);
		EventAdapter<EWorldObjectEvent>.instance.UnregisterEvent(EWorldObjectEvent.WorldUnitGameObjectChange, OnBreakableWorldUnitChange);
		EventAdapter<EWorldObjectEvent>.instance.UnregisterEvent(EWorldObjectEvent.WorldUnitActiveStateChange, OnBreakableWorldUnitChange);
		if (m_BreakableServerDataSyncRegistered)
		{
			EventAdapter<EWorldObjectEvent>.instance.UnregisterEvent(EWorldObjectEvent.ServerDataSync, OnBreakableMapObjectServerDataSync);
			m_BreakableServerDataSyncRegistered = false;
		}
	}

	private void OnEventMessageHomeLevelChange(EHomeEvents id, VarList args = null)
	{
		OnRefreshAllBuildBlock();
		OnComputeBlockGrid();
	}

	private void OnBreakableWorldUnitChange(EWorldObjectEvent id, VarList args)
	{
		if (args == null)
		{
			return;
		}
		ulong num = args.GetUlong(0);
		if (num != 0L)
		{
			WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(num);
			if (IsBreakableUnit(worldUnit))
			{
				RegisterBreakableUnitCallbacks(worldUnit);
				MarkBreakableUnitDirty(num);
			}
			else if (m_BreakableUnit2BlockedGridIds != null && m_BreakableUnit2BlockedGridIds.ContainsKey(num))
			{
				MarkBreakableUnitDirty(num);
			}
		}
	}

	private void OnBreakableMapObjectServerDataSync(EWorldObjectEvent id, VarList args)
	{
		if (!InHomeScene || m_BreakableBlockedGridIds == null || args == null)
		{
			return;
		}
		int num = args.GetInt(0);
		if (num <= 0)
		{
			return;
		}
		if (m_BreakableWorldMapId2UnitId != null && m_BreakableWorldMapId2UnitId.TryGetValue(num, out var value))
		{
			MarkBreakableUnitDirty(value);
			return;
		}
		WorldUnit worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit(num);
		if (IsBreakableUnit(worldMapUnit))
		{
			RegisterBreakableUnitCallbacks(worldMapUnit);
			MarkBreakableUnitDirty(worldMapUnit.id);
		}
	}

	private void OnEventMessageBuildSync(EHomeStoreEvent eHomeStoreEvent, VarList varList)
	{
		foreach (uint item in varList?.GetObject(0) as List<uint>)
		{
			GetHomeBuild(item)?.RefreshBuildFromData();
		}
		List<uint> list = varList?.GetObject(0) as List<uint>;
		OnDispatchEvent(EHomeEvents.HomeBuildBlockBaseHomeBuildRefreshComplete, VarList.Get() < list);
	}

	private void OnEventHomeCollectRefresh(EHomeStoreEvent eHomeStoreEvent, VarList varList)
	{
		if (varList != null && varList.count != 0)
		{
			uint guid = varList.GetUint(0);
			GetHomeBuild(guid)?.RefreshBuildFromData();
		}
	}

	private void OnEventMessageBuildDel(EHomeStoreEvent eHomeStoreEvent, VarList varList)
	{
		foreach (uint item in varList?.GetObject(0) as List<uint>)
		{
			BaseHomeBuild homeBuild = GetHomeBuild(item);
			if (homeBuild != null)
			{
				m_BuildUpdate.OnRemoveItem(homeBuild);
			}
			OnDelBuild(item);
		}
		m_BuildUpdate.OnResetMaxNum(Mathf.FloorToInt((float)m_BuildList.Count / 30f));
	}

	private void OnEventMessageBuildAdd(EHomeStoreEvent eHomeStoreEvent, VarList varList)
	{
		List<uint> obj = varList?.GetObject(0) as List<uint>;
		HomeStore store = StoreManager.GetStore<HomeStore>();
		foreach (uint item2 in obj)
		{
			HomeBuildData buildData = store.GetBuildData(item2);
			if (buildData != null)
			{
				uint buildId = buildData.buildId;
				uint groupType = buildData.groupType;
				uint blockId = buildData.blockId;
				BaseHomeBuild item = OnAddBuild(item2, buildId, groupType, blockId, isInit: false, isNewAdd: true);
				m_BuildUpdate.OnAddItem(item);
			}
		}
		m_BuildUpdate.OnResetMaxNum(Mathf.FloorToInt((float)m_BuildList.Count / 30f));
	}

	private void OnHomeBuildPosChange(EHomeStoreEvent id, VarList args)
	{
		uint buildGuid = args.GetUint(0);
		uint newGridId = args.GetUint(1);
		uint lastGridId = args.GetUint(2);
		uint lastRotId = args.GetUint(3);
		uint newRotId = args.GetUint(4);
		OnChangeBuildPosGrid(buildGuid, newGridId, lastGridId, lastRotId, newRotId);
	}

	private void OnComputeBlockGrid()
	{
		List<uint> list = ListPool2<uint>.Get();
		List<HomeBuildBlockConfig.BlockLayer> list2 = AzurWorld.HomeMgr.BlockModule.OnGetBlockLayerList(HomeBlockType.Build);
		int num = 0;
		int num2 = 0;
		Dictionary<uint, bool> dictionary = new Dictionary<uint, bool>(4);
		Dictionary<uint, int> dictionary2 = new Dictionary<uint, int>(4);
		foreach (HomeBuildBlockConfig.BlockLayer item2 in list2)
		{
			uint blockId = (uint)item2.BlockId;
			bool flag = AzurWorld.HomeMgr.BlockModule.OnIsUnLockByBlockId(blockId);
			dictionary.Add(blockId, flag);
			dictionary2.Add(blockId, TDBaseTable<TDHomeBlockTable, TDHomeBlock, int>.GetData((int)blockId).level);
			int num3 = Mathf.Abs(item2.EndPos.x - item2.StartPos.x);
			int num4 = Mathf.Abs(item2.EndPos.y - item2.StartPos.y);
			if (flag)
			{
				foreach (HomeBuildBlockConfig.GridInfo gridInfo in item2.GridInfos)
				{
					uint item = HomeUtil.Pos2GridId(gridInfo.GridX, gridInfo.GridY);
					if (!list.Contains(item))
					{
						list.Add(item);
					}
				}
				num += num3 * num4;
			}
			num2 += num3 * num4;
		}
		if (m_CanEditGridIds == null)
		{
			m_CanEditGridIds = new HashSet<uint>(num);
		}
		m_CanEditGridIds.Clear();
		if (m_GridId2Block == null)
		{
			m_GridId2Block = new Dictionary<uint, uint>(num2);
		}
		m_GridId2Block.Clear();
		foreach (HomeBuildBlockConfig.BlockLayer item3 in list2)
		{
			uint blockId2 = (uint)item3.BlockId;
			bool flag2 = dictionary.get_Item(blockId2);
			int num5 = Mathf.Min(item3.StartPos.x, item3.EndPos.x);
			int num6 = Mathf.Max(item3.StartPos.x, item3.EndPos.x);
			int num7 = Mathf.Min(item3.StartPos.y, item3.EndPos.y);
			int num8 = Mathf.Max(item3.StartPos.y, item3.EndPos.y);
			for (int i = num5; i < num6; i++)
			{
				for (int j = num7; j < num8; j++)
				{
					uint num9 = HomeUtil.Pos2GridId(i, j);
					if (flag2 && !list.Contains(num9))
					{
						m_CanEditGridIds.Add(num9);
					}
					if (m_GridId2Block.TryGetValue(num9, out var value))
					{
						bool flag3 = dictionary.get_Item(value);
						if (flag2 != flag3)
						{
							m_GridId2Block.set_Item(num9, flag2 ? blockId2 : value);
							continue;
						}
						int num10 = dictionary2.get_Item(blockId2);
						int num11 = dictionary2.get_Item(value);
						if (flag2)
						{
							m_GridId2Block.set_Item(num9, (num10 > num11) ? blockId2 : value);
						}
						else
						{
							m_GridId2Block.set_Item(num9, (num10 < num11) ? blockId2 : value);
						}
					}
					else
					{
						m_GridId2Block.Add(num9, blockId2);
					}
				}
			}
		}
		ListPool2<uint>.Release(list);
		MarkAllBreakableBlockedGridDirty();
	}

	public bool OnCheckIsCanEditGrid(uint gridId)
	{
		FlushDirtyBreakableUnitsIfNeeded();
		if (m_CanEditGridIds != null && m_CanEditGridIds.Contains(gridId) && (m_BreakableBlockedGridIds == null || !m_BreakableBlockedGridIds.Contains(gridId)))
		{
			return true;
		}
		return false;
	}

	public bool OnCheckIsCanEditGrid(Vector2 gridPos)
	{
		uint gridId = HomeUtil.Pos2GridId(gridPos);
		return OnCheckIsCanEditGrid(gridId);
	}

	public bool OnCheckHasMine(uint gridId)
	{
		FlushDirtyBreakableUnitsIfNeeded();
		if (m_BreakableBlockedGridIds == null || !m_BreakableBlockedGridIds.Contains(gridId))
		{
			return false;
		}
		return true;
	}

	private void InitBreakableBlockedGridCache()
	{
		if (m_BreakableBlockedGridIds == null)
		{
			m_BreakableBlockedGridIds = new HashSet<uint>(32);
		}
		if (m_BreakableBlockedGridRefCounts == null)
		{
			m_BreakableBlockedGridRefCounts = new Dictionary<uint, int>(32);
		}
		if (m_BreakableUnit2BlockedGridIds == null)
		{
			m_BreakableUnit2BlockedGridIds = new Dictionary<ulong, HashSet<uint>>(16);
		}
		if (m_DirtyBreakableUnitIds == null)
		{
			m_DirtyBreakableUnitIds = new HashSet<ulong>();
		}
		if (m_BreakableWatchUnits == null)
		{
			m_BreakableWatchUnits = new Dictionary<ulong, WorldUnit>(16);
		}
		if (m_BreakableStateCompleteHandlers == null)
		{
			m_BreakableStateCompleteHandlers = new Dictionary<ulong, Action<bool, int, int>>(16);
		}
		if (m_BreakableSyncRefreshHandlers == null)
		{
			m_BreakableSyncRefreshHandlers = new Dictionary<ulong, Action<ObjectServerData>>(16);
		}
		if (m_BreakableWorldMapId2UnitId == null)
		{
			m_BreakableWorldMapId2UnitId = new Dictionary<int, ulong>(16);
		}
	}

	private void ClearBreakableBlockedGridCache()
	{
		if (m_BreakableBlockedGridIds != null)
		{
			ResetBreakableBlockedGridCacheData();
			m_BreakableBlockedGridIds = null;
			m_BreakableBlockedGridRefCounts = null;
			m_BreakableUnit2BlockedGridIds = null;
			m_DirtyBreakableUnitIds = null;
			m_BreakableWatchUnits = null;
			m_BreakableStateCompleteHandlers = null;
			m_BreakableSyncRefreshHandlers = null;
			m_BreakableWorldMapId2UnitId = null;
			m_BreakableServerDataSyncRegistered = false;
		}
	}

	private void ResetBreakableBlockedGridCacheData()
	{
		InitBreakableBlockedGridCache();
		UnregisterAllBreakableUnitCallbacks();
		m_BreakableBlockedGridIds.Clear();
		m_BreakableBlockedGridRefCounts.Clear();
		foreach (HashSet<uint> value in m_BreakableUnit2BlockedGridIds.Values)
		{
			value.Clear();
		}
		m_BreakableUnit2BlockedGridIds.Clear();
		m_DirtyBreakableUnitIds.Clear();
		m_BreakableWorldMapId2UnitId?.Clear();
		m_IsBreakableBlockedGridDirty = false;
	}

	private void RefreshAllBreakableBlockedGridCache()
	{
		InitBreakableBlockedGridCache();
		ResetBreakableBlockedGridCacheData();
		List<AzurUnit> list = AzurWorld.worldUnitMgr?.GetAllUnits();
		if (list != null)
		{
			foreach (AzurUnit item in list)
			{
				if (item is WorldUnit unit && IsBreakableUnit(unit))
				{
					RefreshSingleBreakableBlockedGridCache(unit);
				}
			}
		}
		m_DirtyBreakableUnitIds.Clear();
		m_IsBreakableBlockedGridDirty = false;
	}

	private void FlushDirtyBreakableUnitsIfNeeded()
	{
		if (m_IsBreakableBlockedGridDirty)
		{
			RefreshAllBreakableBlockedGridCache();
		}
		else
		{
			if (m_DirtyBreakableUnitIds == null || m_DirtyBreakableUnitIds.Count == 0)
			{
				return;
			}
			List<ulong> list = m_DirtyBreakableUnitIds.ToList();
			m_DirtyBreakableUnitIds.Clear();
			foreach (ulong item in list)
			{
				WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(item);
				if (worldUnit == null)
				{
					RemoveBreakableBlockedGrids(item);
					UnregisterBreakableUnitCallbacks(item);
				}
				else if (!IsBreakableUnit(worldUnit))
				{
					RemoveBreakableBlockedGrids(item);
					UnregisterBreakableUnitCallbacks(item, worldUnit);
				}
				else
				{
					RefreshSingleBreakableBlockedGridCache(worldUnit);
				}
			}
		}
	}

	private void RefreshSingleBreakableBlockedGridCache(WorldUnit unit)
	{
		if (unit != null)
		{
			RegisterBreakableUnitCallbacks(unit);
			RemoveBreakableBlockedGrids(unit.id);
			if (ShouldBlockBuildByBreakable(unit))
			{
				GetBreakableBlockedGridRange(unit, out var startX, out var endX, out var startY, out var endY);
				HashSet<uint> blockedGridIds = new HashSet<uint>(Mathf.Max(1, (endX - startX + 1) * (endY - startY + 1)));
				CollectBreakableBlockedGridIds(unit, blockedGridIds);
				AddBreakableBlockedGrids(unit.id, blockedGridIds);
			}
		}
	}

	private void RegisterBreakableUnitCallbacks(WorldUnit unit)
	{
		if (!IsBreakableUnit(unit))
		{
			return;
		}
		InitBreakableBlockedGridCache();
		if (m_BreakableWatchUnits.TryGetValue(unit.id, out var value) && value != unit)
		{
			UnregisterBreakableUnitCallbacks(unit.id, value);
		}
		m_BreakableWatchUnits.set_Item(unit.id, unit);
		if (unit.WorldMapId > 0)
		{
			m_BreakableWorldMapId2UnitId.set_Item(unit.WorldMapId, unit.id);
		}
		if (!m_BreakableServerDataSyncRegistered)
		{
			EventAdapter<EWorldObjectEvent>.instance.RegisterEvent(EWorldObjectEvent.ServerDataSync, OnBreakableMapObjectServerDataSync);
			m_BreakableServerDataSyncRegistered = true;
		}
		WorldUnitStateComponent component = unit.GetComponent<WorldUnitStateComponent>();
		if (component != null && !m_BreakableStateCompleteHandlers.ContainsKey(unit.id))
		{
			Action<bool, int, int> value2 = (bool _, int _, int _) =>
			{
				MarkBreakableUnitDirty(unit.id);
			};
			m_BreakableStateCompleteHandlers.Add(unit.id, value2);
			component.EventOnStateCompleteChange += value2;
		}
		MapObjSyncComponent component2 = unit.GetComponent<MapObjSyncComponent>();
		if (component2 != null && !m_BreakableSyncRefreshHandlers.ContainsKey(unit.id))
		{
			Action<ObjectServerData> action = (ObjectServerData _) =>
			{
				MarkBreakableUnitDirty(unit.id);
			};
			m_BreakableSyncRefreshHandlers.Add(unit.id, action);
			component2.onRefresh = (Action<ObjectServerData>)Delegate.Combine(component2.onRefresh, action);
		}
	}

	private void UnregisterAllBreakableUnitCallbacks()
	{
		if (m_BreakableWatchUnits == null || m_BreakableWatchUnits.Count == 0)
		{
			return;
		}
		foreach (ulong item in m_BreakableWatchUnits.Keys.ToList())
		{
			if (m_BreakableWatchUnits.TryGetValue(item, out var value))
			{
				UnregisterBreakableUnitCallbacks(item, value);
			}
		}
	}

	private void UnregisterBreakableUnitCallbacks(ulong unitId, WorldUnit unit = null)
	{
		if (m_BreakableWatchUnits == null)
		{
			return;
		}
		if (unit == null)
		{
			m_BreakableWatchUnits.TryGetValue(unitId, out unit);
		}
		if (unit != null)
		{
			WorldUnitStateComponent component = unit.GetComponent<WorldUnitStateComponent>();
			if (component != null && m_BreakableStateCompleteHandlers != null && m_BreakableStateCompleteHandlers.TryGetValue(unitId, out var value))
			{
				component.EventOnStateCompleteChange -= value;
			}
			MapObjSyncComponent component2 = unit.GetComponent<MapObjSyncComponent>();
			if (component2 != null && m_BreakableSyncRefreshHandlers != null && m_BreakableSyncRefreshHandlers.TryGetValue(unitId, out var value2))
			{
				component2.onRefresh = (Action<ObjectServerData>)Delegate.Remove(component2.onRefresh, value2);
			}
		}
		if (unit != null && unit.WorldMapId > 0)
		{
			m_BreakableWorldMapId2UnitId?.Remove(unit.WorldMapId);
		}
		m_BreakableWatchUnits.Remove(unitId);
		m_BreakableStateCompleteHandlers?.Remove(unitId);
		m_BreakableSyncRefreshHandlers?.Remove(unitId);
	}

	private void MarkBreakableUnitDirty(ulong unitId)
	{
		if (unitId != 0L)
		{
			InitBreakableBlockedGridCache();
			m_DirtyBreakableUnitIds.Add(unitId);
		}
	}

	private void MarkAllBreakableBlockedGridDirty()
	{
		if (m_BreakableBlockedGridIds != null)
		{
			m_IsBreakableBlockedGridDirty = true;
		}
	}

	private bool IsBreakableUnit(WorldUnit unit)
	{
		if (unit != null)
		{
			return unit.ObjectType == EWorldObjectType.BreakableItem;
		}
		return false;
	}

	private bool ShouldBlockBuildByBreakable(WorldUnit unit)
	{
		if (!IsBreakableUnit(unit))
		{
			return false;
		}
		if (!AzurWorld.HomeMgr.SceneModule.ShouldShowHomeSceneBreakable(unit))
		{
			return false;
		}
		WorldUnitStateComponent component = unit.GetComponent<WorldUnitStateComponent>();
		if (component != null && component.StateComplete)
		{
			return false;
		}
		if (unit.WorldMapId > 0 && AzurWorld.service.map.IsObjectComplete(unit.WorldMapId))
		{
			return false;
		}
		if (unit.WorldMapId > 0 && !AzurWorld.service.map.IsObjectActive(unit.WorldMapId))
		{
			return false;
		}
		return true;
	}

	private bool TryGetBreakableAABB(WorldUnit unit, out Vector3 aabbCenter, out Vector3 aabbSize)
	{
		aabbCenter = Vector3.zero;
		aabbSize = Vector3.zero;
		if (unit == null)
		{
			return false;
		}
		TDWorldItem data = TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetData(TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(unit.SpawnerId).resourceId);
		if (!data.IsHasAABBData())
		{
			return false;
		}
		aabbCenter = data.GetWorldItemAABBCenter();
		aabbSize = data.GetWorldItemAABBSize();
		if (aabbSize.x > 0f)
		{
			return aabbSize.z > 0f;
		}
		return false;
	}

	private void GetBreakableBlockedGridRange(WorldUnit unit, out int startX, out int endX, out int startY, out int endY)
	{
		Vector3 currentPos = unit.GetCurrentPos();
		if (!TryGetBreakableAABB(unit, out var aabbCenter, out var aabbSize))
		{
			aabbCenter = Vector3.zero;
			aabbSize = new Vector3(2f, 0f, 2f);
		}
		Vector3 vector = currentPos + new Vector3(aabbCenter.x, 0f, aabbCenter.z);
		float num = aabbSize.x * 0.5f;
		float num2 = aabbSize.z * 0.5f;
		float f = vector.x - num;
		float f2 = vector.x + num;
		float f3 = vector.z - num2;
		float f4 = vector.z + num2;
		startX = Mathf.FloorToInt(f);
		endX = Mathf.CeilToInt(f2) - 1;
		startY = Mathf.FloorToInt(f3);
		endY = Mathf.CeilToInt(f4) - 1;
	}

	private void CollectBreakableBlockedGridIds(WorldUnit unit, HashSet<uint> blockedGridIds)
	{
		GetBreakableBlockedGridRange(unit, out var startX, out var endX, out var startY, out var endY);
		for (int i = startX; i <= endX; i++)
		{
			for (int j = startY; j <= endY; j++)
			{
				uint num = HomeUtil.Pos2GridId(i, j);
				if (IsGridInBuildBlockArea(num))
				{
					blockedGridIds.Add(num);
				}
			}
		}
	}

	private bool IsGridInBuildBlockArea(uint gridId)
	{
		if (m_GridId2Block != null)
		{
			return m_GridId2Block.ContainsKey(gridId);
		}
		return false;
	}

	private void AddBreakableBlockedGrids(ulong unitId, HashSet<uint> blockedGridIds)
	{
		if (blockedGridIds.Count == 0)
		{
			return;
		}
		m_BreakableUnit2BlockedGridIds.set_Item(unitId, blockedGridIds);
		foreach (uint blockedGridId in blockedGridIds)
		{
			if (m_BreakableBlockedGridRefCounts.TryGetValue(blockedGridId, out var value))
			{
				m_BreakableBlockedGridRefCounts.set_Item(blockedGridId, value + 1);
				continue;
			}
			m_BreakableBlockedGridRefCounts.Add(blockedGridId, 1);
			m_BreakableBlockedGridIds.Add(blockedGridId);
		}
	}

	private void RemoveBreakableBlockedGrids(ulong unitId)
	{
		if (m_BreakableUnit2BlockedGridIds == null || !m_BreakableUnit2BlockedGridIds.TryGetValue(unitId, out var value))
		{
			return;
		}
		foreach (uint item in value)
		{
			if (!m_BreakableBlockedGridRefCounts.TryGetValue(item, out var value2))
			{
				m_BreakableBlockedGridIds.Remove(item);
			}
			else if (value2 <= 1)
			{
				m_BreakableBlockedGridRefCounts.Remove(item);
				m_BreakableBlockedGridIds.Remove(item);
			}
			else
			{
				m_BreakableBlockedGridRefCounts.set_Item(item, value2 - 1);
			}
		}
		value.Clear();
		m_BreakableUnit2BlockedGridIds.Remove(unitId);
	}

	public int RefreshBuildObjects(bool init = false)
	{
		if (m_GridId2Build == null)
		{
			m_GridId2Build = new Dictionary<uint, uint>(3600);
		}
		m_GridId2Build.Clear();
		int num = 0;
		List<uint> list = AzurCollectionPool<List<uint>, uint>.Get();
		foreach (KeyValuePair<uint, BaseHomeBuild> build in m_BuildList)
		{
			if (StoreManager.GetStore<HomeStore>().GetBuildData(build.Key) == null)
			{
				list.Add(build.Key);
			}
		}
		foreach (uint item in list)
		{
			OnDelBuild(item);
		}
		AzurCollectionPool<List<uint>, uint>.Release(list);
		foreach (KeyValuePair<uint, HomeBuildData> buildData in StoreManager.GetStore<HomeStore>().GetBuildDatas())
		{
			uint guid = buildData.Value.guid;
			uint buildId = buildData.Value.buildId;
			uint groupType = buildData.Value.groupType;
			uint blockId = buildData.Value.blockId;
			BaseHomeBuild baseHomeBuild = OnGetBuild(guid, needLog: false);
			if (baseHomeBuild == null)
			{
				baseHomeBuild = OnAddBuild(guid, buildId, groupType, blockId, init, isNewAdd: false);
				num++;
			}
			else
			{
				baseHomeBuild.RefreshBuildFromData();
			}
		}
		m_BuildUpdate.OnClear();
		foreach (BaseHomeBuild value in m_BuildList.Values)
		{
			m_BuildUpdate.OnAddItem(value);
			if (init & (value.HomeBuildGroupType == EHomeBuildGroupType.DRY_FARMLAND))
			{
				value.RefreshBuildFromData();
			}
		}
		m_BuildUpdate.OnResetMaxNum(Mathf.FloorToInt((float)m_BuildList.Count / 30f));
		AzurWorld.HomeMgr.GroupAOIModule.OnForceRefreshByGroupType(EAOIGroupType.Building);
		return num;
	}

	private BaseHomeBuild OnGetBuild(uint buildGuid, bool needLog = true)
	{
		if (m_BuildList.TryGetValue(buildGuid, out var value))
		{
			return value;
		}
		return null;
	}

	private BaseHomeBuild OnAddBuild(uint buildGuid, uint buildId, uint groupType, uint blockId, bool isInit, bool isNewAdd)
	{
		BaseHomeBuild baseHomeBuild = OnNewBuildObject(HomeUtil.GetBuildTypeByBuildId(buildId), groupType, blockId);
		baseHomeBuild.guid = buildGuid;
		baseHomeBuild.needSmoke = !isInit;
		baseHomeBuild.Init();
		baseHomeBuild.RefreshBuildFromData();
		baseHomeBuild.OnAddBuild();
		m_BuildList.Add(buildGuid, baseHomeBuild);
		baseHomeBuild.OnInitLoad();
		AzurWorld.HomeMgr.Dispatch(EHomeEvents.BaseHomeBuildCreated, VarList.Get() < baseHomeBuild);
		List<uint> list = ListPool2<uint>.Get();
		list.Clear();
		baseHomeBuild.GetGridIdList(ref list);
		foreach (uint item in list)
		{
			m_GridId2Build.TryAdd(item, buildGuid);
		}
		ListPool2<uint>.Release(list);
		AzurWorld.HomeMgr.GroupAOIModule.RegisterObject(baseHomeBuild);
		if (baseHomeBuild is HomeCropBuild)
		{
			List<uint> buildList = AzurCollectionPool<List<uint>, uint>.Get();
			buildList.Clear();
			OnGetFarmLandNearListBuild(ref buildList, buildGuid);
			OnUpdateFarmLandDataByBuildList(buildList);
			AzurCollectionPool<List<uint>, uint>.Release(buildList);
		}
		if (isNewAdd)
		{
			AzurWorld.HomeMgr.GroupAOIModule.OnForceRefreshByGroupType(EAOIGroupType.Building);
		}
		return baseHomeBuild;
	}

	private void OnDelBuild(uint buildGuid)
	{
		if (!m_BuildList.TryGetValue(buildGuid, out var value))
		{
			return;
		}
		HomeBuildData buildDataWithDel = StoreManager.GetStore<HomeStore>().GetBuildDataWithDel(buildGuid);
		if (buildDataWithDel == null)
		{
			return;
		}
		List<uint> buildList = null;
		if (buildDataWithDel.IsFieldBuild())
		{
			buildList = AzurCollectionPool<List<uint>, uint>.Get();
			buildList.Clear();
			OnGetFarmLandNearListBuild(ref buildList, buildGuid);
		}
		List<uint> list = ListPool2<uint>.Get();
		list.Clear();
		value.GetGridIdList(ref list, value.gridId, value.rotId);
		foreach (uint item in list)
		{
			if (!m_GridId2Build.TryGetValue(item, out var value2) || value2 == buildGuid)
			{
				m_GridId2Build.Remove(item);
			}
		}
		ListPool2<uint>.Release(list);
		m_BuildList.Remove(buildGuid);
		value.OnDelBuild(needDelay: true);
		if (buildList != null && buildList.Count > 0)
		{
			OnUpdateFarmLandDataByBuildList(buildList);
			AzurCollectionPool<List<uint>, uint>.Release(buildList);
		}
		AzurWorld.HomeMgr.GroupAOIModule.UnregisterObject(value, needExitAOI: false);
	}

	private void OnDelAllBuild()
	{
		if (m_BuildList == null || m_BuildList.Count == 0)
		{
			return;
		}
		foreach (uint item in m_BuildList.Keys.ToList())
		{
			BaseHomeBuild baseHomeBuild = m_BuildList.get_Item(item);
			m_BuildList.Remove(item);
			baseHomeBuild.OnDelBuild();
			AzurWorld.HomeMgr.GroupAOIModule.UnregisterObject(baseHomeBuild, needExitAOI: false);
		}
	}

	private void OnChangeBuildPosGrid(uint buildGuid, uint newGridId, uint lastGridId, uint lastRotId, uint newRotId)
	{
		if (!m_BuildList.TryGetValue(buildGuid, out var value))
		{
			return;
		}
		List<uint> list = ListPool2<uint>.Get();
		list.Clear();
		value.GetGridIdList(ref list, lastGridId, lastRotId);
		foreach (uint item in list)
		{
			if (!m_GridId2Build.TryGetValue(item, out var value2) || value2 == buildGuid)
			{
				m_GridId2Build.Remove(item);
			}
		}
		list.Clear();
		value.GetGridIdList(ref list, newGridId, newRotId);
		foreach (uint item2 in list)
		{
			if (!m_GridId2Build.TryGetValue(item2, out var value3) || value3 == buildGuid)
			{
				m_GridId2Build.TryAdd(item2, buildGuid);
			}
		}
		list.Clear();
		ListPool2<uint>.Release(list);
	}

	private BaseHomeBuild OnNewBuildObject(WorldMapBuildType buildType, uint groupType, uint blockId)
	{
		switch (buildType)
		{
		case WorldMapBuildType.WmbtPetShow:
			return new HomeShowPetBuild(groupType, blockId);
		case WorldMapBuildType.WmbtHatch:
			return new HomeHatchBuild(groupType, blockId);
		case WorldMapBuildType.WmbtPetCanteen:
			return new HomeCanteenBuild(groupType, blockId);
		case WorldMapBuildType.WmbtFieldNew:
		case WorldMapBuildType.WmbtFieldNew2:
			return new HomeCropBuild(groupType, blockId);
		case WorldMapBuildType.WmbtParticleStore:
			return new HomeParticleStoreBuild(groupType, blockId);
		case WorldMapBuildType.WmbtWorldGameplay:
			return new HomeWorldGamePlayBuild(groupType, blockId);
		default:
			return new BaseHomeBuild(groupType, blockId);
		}
	}

	private void OnRefreshAllBuildBlock()
	{
		foreach (KeyValuePair<uint, BaseHomeBuild> build in m_BuildList)
		{
			build.Value.OnRefreshBuildBlock();
		}
	}

	public BaseHomeBuild OnGetBuildByGridId(uint gridId)
	{
		if (m_GridId2Build != null && m_GridId2Build.TryGetValue(gridId, out var value))
		{
			return OnGetBuild(value);
		}
		return null;
	}

	public uint OnGetBuildGuidByGridId(uint gridId)
	{
		if (m_GridId2Build != null && m_GridId2Build.TryGetValue(gridId, out var value))
		{
			return value;
		}
		return 0u;
	}

	public bool OnIsHadBuildByGridId(uint gridId, uint excludeBuildGuid = 0u, List<uint> excludeBuildGuidList = null)
	{
		if (m_GridId2Build != null && m_GridId2Build.TryGetValue(gridId, out var value))
		{
			if (excludeBuildGuid != value)
			{
				if (excludeBuildGuidList == null)
				{
					return true;
				}
				return !excludeBuildGuidList.Contains(value);
			}
			return false;
		}
		return false;
	}

	public List<BaseHomeBuild> GetHomeBuildsByType(WorldMapBuildType buildType)
	{
		HomeConst.homeTempListBuild.Clear();
		HomeStore store = StoreManager.GetStore<HomeStore>();
		foreach (KeyValuePair<uint, BaseHomeBuild> build in m_BuildList)
		{
			HomeBuildData buildData = store.GetBuildData(build.Value.guid);
			if (buildData != null && buildData.GetBuildType() == buildType)
			{
				HomeConst.homeTempListBuild.Add(build.Value);
			}
		}
		return HomeConst.homeTempListBuild;
	}

	public List<HomeCropBuild> GetHomeCropBuildList()
	{
		List<HomeCropBuild> list = new List<HomeCropBuild>();
		foreach (KeyValuePair<uint, BaseHomeBuild> build in m_BuildList)
		{
			if (build.Value is HomeCropBuild item)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public BaseHomeBuild GetCanteenHomeBuild()
	{
		HomeStore store = StoreManager.GetStore<HomeStore>();
		foreach (KeyValuePair<uint, BaseHomeBuild> build in m_BuildList)
		{
			BaseHomeBuild value = build.Value;
			HomeBuildData buildData = store.GetBuildData(value.guid);
			if (buildData != null && buildData.GetBuildType() == WorldMapBuildType.WmbtPetCanteen)
			{
				return value;
			}
		}
		return null;
	}

	public BaseHomeBuild GetHomeBuild(uint guid)
	{
		if (m_BuildList.TryGetValue(guid, out var value))
		{
			return value;
		}
		_ = 0;
		return null;
	}

	public BaseHomeBuild GetMaxLevelHomeBuildByGroup(int group)
	{
		HomeStore store = StoreManager.GetStore<HomeStore>();
		BaseHomeBuild result = null;
		int num = -1;
		foreach (KeyValuePair<uint, BaseHomeBuild> build in m_BuildList)
		{
			HomeBuildData buildData = store.GetBuildData(build.Value.guid);
			if (buildData != null)
			{
				TDHomeBuilding buildConfig = buildData.GetBuildConfig();
				if (buildConfig.groupId == group && buildConfig.level > num)
				{
					num = buildConfig.level;
					result = build.Value;
				}
			}
		}
		return result;
	}

	public void FocusBuild(uint guid, out float dis, out Transform focusTrans, out Transform centerTrans, out Transform mainUIFocusTrans)
	{
		dis = 0f;
		focusTrans = null;
		centerTrans = null;
		mainUIFocusTrans = null;
		BaseHomeBuild homeBuild = GetHomeBuild(guid);
		if (homeBuild != null)
		{
			TDHomeObject tdObjConfig = homeBuild.TdObjConfig;
			if (tdObjConfig != null)
			{
				List<float> lensParams = tdObjConfig.GetLensParams();
				dis = ((lensParams.Count > 0) ? lensParams.get_Item(3) : 2f);
			}
			focusTrans = homeBuild.followUpgradeNode;
			centerTrans = homeBuild.followCenterNode;
			mainUIFocusTrans = homeBuild.followMainUINode;
		}
	}

	public List<BaseHomeBuild> OnGetBuildList()
	{
		return m_BuildUpdate?.OnGetList();
	}

	public Vector3 GetWorldPosByGridId(uint gridId, uint blockId)
	{
		Vector2 vector = HomeUtil.GridId2Pos(gridId);
		HomeBuildBlockConfig.BlockLayer blockLayer = AzurWorld.HomeMgr.BlockModule.OnGetBlockLayer((int)blockId);
		return new Vector3(vector.x, blockLayer.BirthPos.y, vector.y);
	}

	public Vector3 GetWorldPosByGridPos(Vector2 gridPos, uint blockId)
	{
		HomeBuildBlockConfig.BlockLayer blockLayer = AzurWorld.HomeMgr.BlockModule.OnGetBlockLayer((int)blockId);
		return new Vector3(gridPos.x, blockLayer.BirthPos.y, gridPos.y);
	}

	public uint OnGeBlockIdByGridPos(Vector2 gridPos)
	{
		uint key = HomeUtil.Pos2GridId(gridPos);
		if (m_GridId2Block != null && m_GridId2Block.TryGetValue(key, out var value))
		{
			return value;
		}
		return 0u;
	}

	public uint OnGeBlockIdByGridId(uint gridId)
	{
		if (m_GridId2Block != null && m_GridId2Block.TryGetValue(gridId, out var value))
		{
			return value;
		}
		return 0u;
	}

	public void OnInvokeRetireFarmland(uint buildGuid)
	{
		SCFieldCloseReq data = new SCFieldCloseReq
		{
			fieldId = buildGuid
		};
		NetManager.SendMessage(CSProtoIDType.CSProtoFieldClose, data, HomeUtil.OnHandleShowHomeReward);
	}

	public void OnGetFarmLandNearListBuild(ref List<uint> buildList, uint targetGuid)
	{
		BaseHomeBuild homeBuild = GetHomeBuild(targetGuid);
		if (!(homeBuild is HomeCropBuild))
		{
			return;
		}
		List<uint> list = AzurCollectionPool<List<uint>, uint>.Get();
		list.Clear();
		homeBuild.GetNearGridIdList(ref list);
		foreach (uint item in list)
		{
			BaseHomeBuild baseHomeBuild = OnGetBuildByGridId(item);
			if (baseHomeBuild is HomeCropBuild && !buildList.Contains(baseHomeBuild.guid))
			{
				buildList.Add(baseHomeBuild.guid);
			}
		}
		AzurCollectionPool<List<uint>, uint>.Release(list);
	}

	public void OnUpdateFarmLandDataByBuildList(List<uint> buildList)
	{
		foreach (uint build in buildList)
		{
			BaseHomeBuild baseHomeBuild = OnGetBuild(build);
			if (baseHomeBuild is HomeCropBuild)
			{
				baseHomeBuild.RefreshBuildFromData();
			}
		}
	}

	public void OnAddEntityIdWithBuildGuid(int entityId, uint buildGuid)
	{
		if (entityId >= 0 && buildGuid != 0)
		{
			if (m_EntityId2BuildGuid == null)
			{
				m_EntityId2BuildGuid = new Dictionary<int, uint>(300);
			}
			m_EntityId2BuildGuid.TryAdd(entityId, buildGuid);
		}
	}

	public void OnDelEntityId(int entityId)
	{
		if (entityId >= 0)
		{
			m_EntityId2BuildGuid?.Remove(entityId);
		}
	}

	public uint OnGetBuildGuidByEntityId(int entityId)
	{
		if (entityId < 0 || m_EntityId2BuildGuid == null)
		{
			return 0u;
		}
		return m_EntityId2BuildGuid.GetValueOrDefault(entityId, 0u);
	}

	public BaseHomeBuild OnGetBuildDataByEntityId(int entityId)
	{
		uint num = OnGetBuildGuidByEntityId(entityId);
		if (num == 0)
		{
			return null;
		}
		return OnGetBuild(num);
	}

	public bool OnCheckIsCropPlant(int entityId)
	{
		uint num = OnGetBuildGuidByEntityId(entityId);
		if (num == 0)
		{
			return false;
		}
		return OnGetBuild(num).IsFieldBuild();
	}

	public void OnSetAllBuildVisible(bool visible, EEntityHideSource hideSource = EEntityHideSource.HomeScene)
	{
		Dictionary<uint, BaseHomeBuild> buildList = m_BuildList;
		if (buildList != null && buildList.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<uint, BaseHomeBuild> build in m_BuildList)
		{
			build.Value.OnSetHomeEntityVisible(visible, hideSource, immediately: false);
		}
	}

	public void OnRefreshAllBuildEffect()
	{
		Dictionary<uint, BaseHomeBuild> buildList = m_BuildList;
		if (buildList != null && buildList.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<uint, BaseHomeBuild> build in m_BuildList)
		{
			build.Value.OnRefreshEffect();
		}
	}
}
