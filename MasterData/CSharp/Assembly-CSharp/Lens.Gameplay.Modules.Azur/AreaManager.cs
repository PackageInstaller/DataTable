using System;
using System.Collections.Generic;
using System.Threading;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units;
using Azur.Gameplay.Units.World;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config.Base;
using Lens.Gameplay.UI;
using Protocal.Cs;
using Runtime.Collision;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class AreaManager : BasePlay<WorldAreaEventDefine>
{
	private AreaStateInfo curAreaState;

	private Vector3 cachePos;

	private bool hadCalc;

	private const float POSITION_THRESHOLD = 0.010000001f;

	private List<int> curSceneNoMainAreaIds = new List<int>();

	private Dictionary<int, List<int>> allSceneNoMainAreaIds = new Dictionary<int, List<int>>();

	private List<int> inAreaIdLists = new List<int>();

	private AzurPlayCommonDegradeItem m_actionDegradeItem;

	private AzurPlayCommonDegradeItem m_detectDegradeItem;

	private Dictionary<int, ulong> m_AreaUnitByCfgId = new Dictionary<int, ulong>();

	private uint m_Uid;

	private Dictionary<uint, AreaCheckInfo> m_allAreaCheckInfo = new Dictionary<uint, AreaCheckInfo>();

	private Dictionary<uint, AreaCheckCb> m_allAreaCheckCb = new Dictionary<uint, AreaCheckCb>();

	private Dictionary<uint, bool> m_NeedUpdatePosArea = new Dictionary<uint, bool>();

	private List<uint> m_waitRemoveAreaCheckInfo;

	private List<(uint, AreaCheckCreateInfo)> m_waitAddAreaCheckInfo;

	private readonly List<AreaCallbackCmd> m_pendingOutCmds = new List<AreaCallbackCmd>();

	private readonly List<AreaCallbackCmd> m_pendingInCmds = new List<AreaCallbackCmd>();

	private readonly List<AreaCallbackCmd> m_pendingStayCmds = new List<AreaCallbackCmd>();

	private readonly List<uint> m_waitRealRemoveAreaCheckInfo = new List<uint>();

	private bool hadAreaNeedCheck;

	private int state = 1;

	private Dictionary<IAreaUint, bool> m_diff = new Dictionary<IAreaUint, bool>();

	private int2 cacheMainControlChange = new int2(-1, -1);

	private bool canClearCache;

	public List<IAreaUint> commonPlayerChange = new List<IAreaUint> { null };

	private const float C_AREA_CHECK_INTERVAL = 0.032f;

	private Thread m_areaCheckThread;

	private CancellationTokenSource m_areaCheckCts;

	private static readonly HashSet<ICollisionField> s_TmpHit = new HashSet<ICollisionField>();

	public bool DebugSwitch;

	private Dictionary<uint, AreaUnitDebugMono> m_DebugUnits;

	private Dictionary<uint, IAreaUint> m_AllAreaUnit = new Dictionary<uint, IAreaUint>();

	private Dictionary<IAreaUint, uint> m_AreaUnit2Uid = new Dictionary<IAreaUint, uint>();

	private List<(uint, Vector3)> m_allCheckAreaUnit_threadUse = new List<(uint, Vector3)>();

	private uint m_checkUnituid;

	protected override void OnCreate()
	{
		curAreaState = new AreaStateInfo();
		cachePos = Vector3.negativeInfinity;
		hadCalc = false;
		curSceneNoMainAreaIds?.Clear();
		ClearAllAreaManagerData();
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.AOITaskStart, AoiTaskReady);
		EventManager.AddEvent(EEventType.SwitchHeroEntityStart, OnPlayerChangeCharacter);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.MultiPlayerCityChange, OnMultiPlayerCityChange);
		StartAreaCheckThread();
		RegisterWorldBattleDegradeItems();
	}

	protected override void OnDispose()
	{
		UnregisterWorldBattleDegradeItems();
		StopAreaCheckThread();
		EventManager.RemoveEvent(EEventType.SwitchHeroEntityStart, OnPlayerChangeCharacter);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.AOITaskStart, AoiTaskReady);
		curAreaState = null;
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.MultiPlayerCityChange, OnMultiPlayerCityChange);
		ClearAllWorldAreaUnit();
		curSceneNoMainAreaIds?.Clear();
		allSceneNoMainAreaIds.Clear();
		inAreaIdLists.Clear();
		ClearAllAreaManagerData();
	}

	private void AoiTaskReady(EGameFlowEvent evt, VarList var)
	{
	}

	private bool NeedCalcRefresh(Vector3 CurPos)
	{
		return (CurPos - cachePos).sqrMagnitude > 0.010000001f;
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_actionDegradeItem != null)
		{
			if (!m_actionDegradeItem.TryGetUpdateDeltaTime(deltaTime, out var updateDeltaTime))
			{
				return;
			}
			deltaTime = updateDeltaTime;
		}
		UpdateActionStep(deltaTime);
	}

	protected override void OnWorldUpdate(float deltaTime)
	{
		if (m_detectDegradeItem != null)
		{
			if (!m_detectDegradeItem.TryGetUpdateDeltaTime(deltaTime, out var updateDeltaTime))
			{
				return;
			}
			deltaTime = updateDeltaTime;
		}
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity?.entity?.data != null)
		{
			WorldUpdateAreaInOutMainThread();
			Vector3 position = controllingHeroEntity.entity.data.GetPosition();
			if (!hadCalc || NeedCalcRefresh(position))
			{
				RefreshArea(position);
			}
		}
	}

	private bool CheckCurStateVaild()
	{
		return curAreaState != null;
	}

	public int GetAreaId()
	{
		if (CheckCurStateVaild())
		{
			return curAreaState.CurAreaId;
		}
		return -1;
	}

	public int GetMapAreaId()
	{
		if (CheckCurStateVaild())
		{
			return curAreaState.CurMapAreaId;
		}
		return -1;
	}

	public bool BMapAreaIdValid()
	{
		if (CheckCurStateVaild())
		{
			return curAreaState.BMapAreaIdValid();
		}
		return false;
	}

	public int GetMapSceneId()
	{
		if (CheckCurStateVaild())
		{
			return curAreaState.SceneId;
		}
		return -1;
	}

	public int GetSubAreaId()
	{
		if (CheckCurStateVaild())
		{
			return curAreaState.CurSubAreaId;
		}
		return -1;
	}

	public int GetSubSubAreaId()
	{
		if (CheckCurStateVaild())
		{
			return curAreaState.CurSubSubAreaId;
		}
		return -1;
	}

	public void RspSwicthScene(int mapId)
	{
		SwitchScene(mapId);
	}

	public void RefreshArea(Vector3 pos)
	{
		if (curSceneNoMainAreaIds == null || curSceneNoMainAreaIds.Count < 1)
		{
			return;
		}
		hadCalc = true;
		cachePos = pos;
		GetAllInAreaIds(pos, curSceneNoMainAreaIds);
		int num = QueryAreaId();
		_ = -1;
		if (num != -1 && curAreaState.CurAreaId != num)
		{
			int curAreaId = curAreaState.CurAreaId;
			curAreaState.CurAreaId = num;
			AzurWorld.MultiPlayerCityMgr.TryEnterMultiPlayerCity(isManualChange: false);
			AzurWorld.MultiPlayerCityMgr.GetAreaId();
			AzurWorld.MultiPlayerCityMgr.IsInMultiPlayerCity();
			AzurWorld.MultiPlayerCityMgr.IsReqEnterMulityPlayerCity();
			Dispatch(WorldAreaEventDefine.AreaChanged, VarList.Get() < num < curAreaId);
		}
		int num2 = QueryMapAreaId();
		_ = -1;
		if (num2 != -1 && curAreaState.CurMapAreaId != num2)
		{
			int curMapAreaId = curAreaState.CurMapAreaId;
			curAreaState.CurMapAreaId = num2;
			Dispatch(WorldAreaEventDefine.MapAreaChanged, VarList.Get() < num2 < curMapAreaId);
			UpdateSelfMark(num2);
		}
		int curAreaId2 = curAreaState.CurAreaId;
		int num3 = ((curAreaId2 > 0) ? QuerySubAreaId(curAreaState.SceneId, curAreaId2, pos, needHeightCheck: true) : (-1));
		bool flag = num3 != -1 && curAreaState.CurSubAreaId != num3;
		int curSubAreaId = curAreaState.CurSubAreaId;
		if (flag)
		{
			curAreaState.CurSubAreaId = num3;
			Dispatch(WorldAreaEventDefine.SubAreaChanged, VarList.Get() < num3 < curSubAreaId);
		}
		int num4 = ((curAreaId2 > 0) ? QuerySubSubAreaId(curAreaState.SceneId, curAreaId2, pos, needHeightCheck: true) : (-1));
		bool flag2 = num4 != -1 && curAreaState.CurSubSubAreaId != num4;
		_ = curAreaState.CurSubSubAreaId;
		if (flag2)
		{
			curAreaState.CurSubSubAreaId = num4;
		}
		if (!AzurWorld.MultiPlayerCityMgr.IsInMultiPlayerCity() && !AzurWorld.MultiPlayerCityMgr.IsReqEnterMulityPlayerCity())
		{
			if (flag && TDWorldAreaTable.IsPOI(num3))
			{
				AzurWorld.FlymsgManager.Enqueue("area_flyMsg", 1, isChangeSceneClear: true);
			}
			int num5 = ((curAreaId2 > 0) ? TDWorldAreaTable.QuerySecondLevelSubAreaIdForFlymsg(curAreaState.SceneId, curAreaId2, pos, needHeightCheck: true) : (-1));
			if (flag2 && num5 != -1 && TDWorldAreaTable.IsPOI(num5))
			{
				AzurWorld.FlymsgManager.Enqueue("area_flyMsg", 2, isChangeSceneClear: true);
			}
		}
	}

	public void UpdateSelfMark(int mapAreaId)
	{
		MapStore store = StoreManager.GetStore<MapStore>();
		if (store?.m_markInfoDic == null || store.m_markInfoDic.Count < 1)
		{
			return;
		}
		WorldMapMarkUpdate worldMapMarkUpdate = ProtoFactory.Get<WorldMapMarkUpdate>();
		bool flag = false;
		foreach (Dictionary<uint, MapPointItem> value in store.m_markInfoDic.Values)
		{
			foreach (MapPointItem value2 in value.Values)
			{
				TDWorldArea areaData = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData((int)value2.mapId);
				if (areaData == null || (areaData.sceneId != AzurWorld.Instance.CurWorldId && value2.isSetPosY))
				{
					continue;
				}
				float areaHeight = TDWorldAreaTable.GetAreaHeight(in areaData);
				if (!NavMeshManager.VerticalSamplePositionNavmesh(new Vector3(value2.posX, 0f, value2.posZ), areaHeight, out var hitPosition))
				{
					continue;
				}
				int num = Mathf.RoundToInt(hitPosition.y);
				if (!value2.isSetPosY || value2.posY != num)
				{
					MapMarkInfo mapMarkInfo = ProtoFactory.Get<MapMarkInfo>();
					mapMarkInfo.guid = value2.guid;
					mapMarkInfo.mapId = value2.mapId;
					mapMarkInfo.markId = value2.markId;
					mapMarkInfo.posX = value2.posX;
					mapMarkInfo.posY = Mathf.RoundToInt(hitPosition.y);
					mapMarkInfo.posZ = value2.posZ;
					mapMarkInfo.notes = value2.notes;
					mapMarkInfo.isSetPosY = true;
					value2.posY = num;
					value2.isSetPosY = true;
					if (store.GetTracing(value2.guid))
					{
						flag = true;
					}
					worldMapMarkUpdate.infos.Add(mapMarkInfo);
				}
			}
		}
		if (worldMapMarkUpdate.infos.Count >= 1)
		{
			EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.setMapMark, VarList.Get() < value: false);
			if (flag)
			{
				EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshTracing);
			}
			store.ReqUpdateWorldMapMark(worldMapMarkUpdate, (WorldMapMarkUpdate update) =>
			{
				MJLog.LogError("更新地图标记点y轴失败");
				UpdateSelfMark(mapAreaId);
			});
		}
	}

	private void GetAllInAreaIds(Vector3 checkPos, List<int> areaIds)
	{
		inAreaIdLists.Clear();
		if (areaIds == null)
		{
			return;
		}
		int i = 0;
		for (int count = areaIds.Count; i < count; i++)
		{
			int num = areaIds.get_Item(i);
			if (TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(num).IsInArea(checkPos, needHeightCheck: true))
			{
				inAreaIdLists.Add(num);
			}
		}
	}

	public int QueryAreaId()
	{
		int count = inAreaIdLists.Count;
		if (count > 0)
		{
			return inAreaIdLists.get_Item(count - 1);
		}
		return -1;
	}

	public int QueryAreaId(int sceneId, float x, float y, float z)
	{
		if (!allSceneNoMainAreaIds.TryGetValue(sceneId, out var value))
		{
			value = TDWorldAreaTable.GetAllAreaNoMainArea(sceneId);
		}
		GetAllInAreaIds(new Vector3(x, y, z), value);
		return QueryAreaId();
	}

	public int QueryAreaId(float x, float y, float z)
	{
		GetAllInAreaIds(new Vector3(x, y, z), curSceneNoMainAreaIds);
		return QueryAreaId();
	}

	public int QueryMapAreaId()
	{
		for (int num = inAreaIdLists.Count - 1; num >= 0; num--)
		{
			int num2 = inAreaIdLists.get_Item(num);
			if (MatchMap(num2))
			{
				return num2;
			}
		}
		return -1;
	}

	public int QuerySubAreaId(Vector3 pos, bool needHeightCheck = false)
	{
		return QuerySubAreaId(GetMapSceneId(), GetAreaId(), pos, needHeightCheck);
	}

	public int QuerySubAreaId(float x, float y, float z, bool needHeightCheck = false)
	{
		return QuerySubAreaId(new Vector3(x, y, z), needHeightCheck);
	}

	public int QuerySubAreaId(int sceneId, int mainAreaId, Vector3 pos, bool needHeightCheck = false)
	{
		return TDWorldAreaTable.QueryFirstLevelSubAreaId(sceneId, mainAreaId, pos, needHeightCheck);
	}

	public int QuerySubSubAreaId(int sceneId, int mainAreaId, Vector3 pos, bool needHeightCheck = false)
	{
		return TDWorldAreaTable.QuerySecondLevelSubAreaId(sceneId, mainAreaId, pos, needHeightCheck);
	}

	private void SwitchScene(int sceneId)
	{
		if (curAreaState.SceneId != sceneId)
		{
			curAreaState.SceneId = sceneId;
			Clear();
			build(sceneId);
			Dispatch(WorldAreaEventDefine.SceneChanged, VarList.Get() > sceneId);
		}
	}

	private void Clear()
	{
		curAreaState.CurAreaId = -1;
		curAreaState.CurMapAreaId = -1;
		curAreaState.CurSubAreaId = -1;
		curAreaState.CurSubSubAreaId = -1;
		hadCalc = false;
		cachePos = Vector3.negativeInfinity;
	}

	private void build(int sceneId)
	{
		if (!allSceneNoMainAreaIds.TryGetValue(sceneId, out curSceneNoMainAreaIds))
		{
			List<int> allAreaNoMainArea = TDWorldAreaTable.GetAllAreaNoMainArea(sceneId);
			if (allAreaNoMainArea != null)
			{
				curSceneNoMainAreaIds = new List<int>(allAreaNoMainArea);
				allSceneNoMainAreaIds.Add(sceneId, curSceneNoMainAreaIds);
			}
		}
	}

	private bool MatchMap(int worldAreaId)
	{
		TDWorldArea areaData = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(worldAreaId);
		bool useMap = TDWorldAreaTable.GetUseMap(in areaData);
		bool hasMainArea = TDWorldAreaTable.GetHasMainArea(in areaData);
		if (useMap)
		{
			return !hasMainArea;
		}
		return false;
	}

	private void RegisterWorldBattleDegradeItems()
	{
		m_actionDegradeItem = new AzurPlayCommonDegradeItem("AreaManager.OnUpdate", Macro.EWorldDegradeSlot.AreaManagerAction);
		m_detectDegradeItem = new AzurPlayCommonDegradeItem("AreaManager.OnWorldUpdate", Macro.EWorldDegradeSlot.AreaManagerDetect);
		WorldBattleDegradeManager instance = Singleton<WorldBattleDegradeManager>.GetInstance();
		instance.RegisterItem(m_actionDegradeItem);
		instance.RegisterItem(m_detectDegradeItem);
	}

	private void UnregisterWorldBattleDegradeItems()
	{
		if (Singleton<WorldBattleDegradeManager>.isInstanced)
		{
			WorldBattleDegradeManager instance = Singleton<WorldBattleDegradeManager>.Instance;
			instance.UnregisterItem(m_actionDegradeItem);
			instance.UnregisterItem(m_detectDegradeItem);
		}
		else
		{
			m_actionDegradeItem?.ExitDegrade();
			m_detectDegradeItem?.ExitDegrade();
		}
		m_actionDegradeItem = null;
		m_detectDegradeItem = null;
	}

	private void SetState(int value)
	{
		Interlocked.Exchange(ref state, value);
	}

	public void CreateWorldAreaUnit(int cfgId)
	{
		if (cfgId <= 0 || m_AreaUnitByCfgId.ContainsKey(cfgId))
		{
			return;
		}
		TDWorldAreaUnitDefine data = TDBaseTable<TDWorldAreaUnitDefineTable, TDWorldAreaUnitDefine, int>.GetData(cfgId);
		if (!(data == null))
		{
			WorldUnitCreateData worldUnitCreateData = WorldUnitCreateData.Get();
			worldUnitCreateData.worldmapId = 0;
			worldUnitCreateData.spawnerId = 40117;
			worldUnitCreateData.expandId = cfgId;
			worldUnitCreateData.pos = data.GetAreaPos().ToVec3();
			WorldUnit worldUnit = AzurWorld.worldUnitMgr.CreateWorldUnit(worldUnitCreateData);
			if (worldUnit != null)
			{
				m_AreaUnitByCfgId.set_Item(cfgId, worldUnit.id);
			}
		}
	}

	public bool HasWorldAreaUnit(int cfgId)
	{
		return m_AreaUnitByCfgId.ContainsKey(cfgId);
	}

	private void ClearAllAreaManagerData()
	{
		ClearAllDebugUnits();
		m_Uid = 0u;
		foreach (KeyValuePair<uint, AreaCheckInfo> item in m_allAreaCheckInfo)
		{
			AreaCheckInfo value = item.Value;
			if (value != null)
			{
				if (value.collisionField != null)
				{
					value.collisionField.UnRegister();
					value.collisionField = null;
				}
				value.OnReset();
				PoolManager.Instance.FastRecycle(value);
			}
		}
		m_allAreaCheckInfo.Clear();
		m_allAreaCheckCb.Clear();
		m_NeedUpdatePosArea.Clear();
		m_waitRemoveAreaCheckInfo?.Clear();
		m_waitAddAreaCheckInfo?.Clear();
		m_waitRealRemoveAreaCheckInfo.Clear();
		m_pendingOutCmds.Clear();
		m_pendingInCmds.Clear();
		m_pendingStayCmds.Clear();
		m_AllAreaUnit.Clear();
		m_AreaUnit2Uid.Clear();
		m_allCheckAreaUnit_threadUse.Clear();
		m_checkUnituid = 0u;
		m_AreaUnitByCfgId.Clear();
	}

	public void RemoveWorldAreaUnit(int cfgId)
	{
		if (!m_AreaUnitByCfgId.TryGetValue(cfgId, out var value))
		{
			_ = AzurWorld.IsExiting;
			return;
		}
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(value);
		if (worldUnit != null)
		{
			AzurWorld.worldUnitMgr.DestroyWorldUnit(worldUnit, immediately: true);
		}
		m_AreaUnitByCfgId.Remove(cfgId);
	}

	private void ClearAllWorldAreaUnit()
	{
		if (m_AreaUnitByCfgId.Count < 1)
		{
			return;
		}
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		foreach (KeyValuePair<int, ulong> item in m_AreaUnitByCfgId)
		{
			list.Add(item.Key);
		}
		foreach (int item2 in list)
		{
			RemoveWorldAreaUnit(item2);
		}
		AzurCollectionPool<List<int>, int>.Release(list);
	}

	private bool GetUid()
	{
		if (m_Uid >= uint.MaxValue)
		{
			MJLog.LogError("GetUid 自增失败，当前数量已达最高值: {0}", m_Uid, ELogModule.WorldAreaCheck);
			return false;
		}
		m_Uid++;
		return true;
	}

	private void UpdateNeedCheck()
	{
		hadAreaNeedCheck = m_allAreaCheckInfo.Count > 0;
	}

	public bool AddAreaCheck(int cfgId, out uint uid, Action<IAreaUint, bool> incall = null, Action<IAreaUint, bool> outcall = null, Action<List<IAreaUint>> allEntityscb = null)
	{
		if (!GetUid())
		{
			uid = 0u;
			return false;
		}
		uid = m_Uid;
		if (m_allAreaCheckInfo.ContainsKey(uid) || m_allAreaCheckCb.ContainsKey(uid))
		{
			MJLog.LogError("已存在该 uid 的区域信息: {0}", m_Uid, ELogModule.WorldAreaCheck);
			return false;
		}
		if (m_waitAddAreaCheckInfo == null)
		{
			m_waitAddAreaCheckInfo = new List<(uint, AreaCheckCreateInfo)>();
		}
		AreaCheckCreateInfo item = new AreaCheckCreateInfo
		{
			checkType = AreaCheckType.WorldAreaUnitCfgType,
			arg = 
			{
				cfgId = cfgId
			}
		};
		m_waitAddAreaCheckInfo.Add((uid, item));
		if (incall != null || outcall != null || allEntityscb != null)
		{
			m_allAreaCheckCb.TryAdd(uid, new AreaCheckCb(incall, outcall, allEntityscb));
		}
		return true;
	}

	public bool AddDynamicAreaCheck(int cfgId, IDynamicAreaUpdatePos updatePos, Vector3 pos, out uint uid, Action<IAreaUint, bool> incall = null, Action<IAreaUint, bool> outcall = null, Action<List<IAreaUint>> allEntityscb = null, int overrideTriggerActionId = 0)
	{
		if (!GetUid())
		{
			uid = 0u;
			return false;
		}
		uid = m_Uid;
		if (m_allAreaCheckInfo.ContainsKey(uid) || m_allAreaCheckCb.ContainsKey(uid))
		{
			MJLog.LogError("已存在该 uid 的区域信息: {0}", m_Uid, ELogModule.WorldAreaCheck);
			return false;
		}
		if (m_waitAddAreaCheckInfo == null)
		{
			m_waitAddAreaCheckInfo = new List<(uint, AreaCheckCreateInfo)>();
		}
		AreaCheckCreateInfo item = new AreaCheckCreateInfo
		{
			checkType = AreaCheckType.DynamicAreaUintCfgType,
			arg = 
			{
				dyArg = 
				{
					cfgId = cfgId,
					IUpdatePos = updatePos,
					areaPos = pos,
					overrideAreaTriggerId = overrideTriggerActionId
				}
			}
		};
		m_waitAddAreaCheckInfo.Add((uid, item));
		if (incall != null || outcall != null || allEntityscb != null)
		{
			m_allAreaCheckCb.TryAdd(uid, new AreaCheckCb(incall, outcall, allEntityscb));
		}
		return true;
	}

	public bool AddCustomAreaCheck(CustomShapeArg customArg, out uint uid, Action<IAreaUint, bool> incall = null, Action<IAreaUint, bool> outcall = null)
	{
		if (!GetUid())
		{
			uid = 0u;
			return false;
		}
		uid = m_Uid;
		if (m_allAreaCheckInfo.ContainsKey(uid) || m_allAreaCheckCb.ContainsKey(uid))
		{
			MJLog.LogError("已存在该 uid 的区域信息: {0}", m_Uid, ELogModule.WorldAreaCheck);
			return false;
		}
		if (m_waitAddAreaCheckInfo == null)
		{
			m_waitAddAreaCheckInfo = new List<(uint, AreaCheckCreateInfo)>();
		}
		AreaCheckCreateInfo item = new AreaCheckCreateInfo
		{
			checkType = AreaCheckType.CustomShapeType,
			customShapeArg = customArg
		};
		m_waitAddAreaCheckInfo.Add((uid, item));
		if (incall != null || outcall != null)
		{
			m_allAreaCheckCb.TryAdd(uid, new AreaCheckCb(incall, outcall, null));
		}
		return true;
	}

	private void UpdateActionStep(float deltaTime)
	{
		if (m_allAreaCheckInfo == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, AreaCheckInfo> item in m_allAreaCheckInfo)
		{
			item.Value.UpdateActionStep(deltaTime);
		}
	}

	public bool TryGetAreaCb(uint uid, out AreaCheckCb cb)
	{
		return m_allAreaCheckCb.TryGetValue(uid, out cb);
	}

	private void AddAreaCheckMainThread()
	{
		if (m_waitAddAreaCheckInfo == null || m_waitAddAreaCheckInfo.Count < 1)
		{
			return;
		}
		for (int num = m_waitAddAreaCheckInfo.Count - 1; num >= 0; num--)
		{
			(uint, AreaCheckCreateInfo) tuple = m_waitAddAreaCheckInfo.get_Item(num);
			m_waitAddAreaCheckInfo.RemoveAt(num);
			var (num2, _) = tuple;
			if (!m_allAreaCheckInfo.ContainsKey(num2))
			{
				AreaCheckCreateInfo checkInfo = tuple.Item2;
				IAreaCheck createAreaCheck = GetCreateAreaCheck(in checkInfo);
				if (createAreaCheck != null)
				{
					if (createAreaCheck.GetAreaUnitActionCfgId(out var cgfId))
					{
						AzurWorld.AreaTriggerActionMgr.EnSureAssestCreate(cgfId);
					}
					AreaCheckInfo areaCheckInfo = PoolManager.Instance.FastGet<AreaCheckInfo>();
					areaCheckInfo.areaCheck = createAreaCheck;
					areaCheckInfo.inAreaUnits = AzurCollectionPool<List<IAreaUint>, IAreaUint>.Get();
					areaCheckInfo.tmpAreaUnitUids = AzurCollectionPool<List<uint>, uint>.Get();
					areaCheckInfo.tmpAreaUnits = AzurCollectionPool<List<IAreaUint>, IAreaUint>.Get();
					m_allAreaCheckInfo.Add(num2, areaCheckInfo);
					if (createAreaCheck is AreaCheckWorldAreaUnitCfg areaCheck)
					{
						WorldAreaUnitField worldAreaUnitField = new WorldAreaUnitField(areaCheck);
						worldAreaUnitField.OwnerInfo = areaCheckInfo;
						worldAreaUnitField.Register();
						areaCheckInfo.collisionField = worldAreaUnitField;
					}
					if (checkInfo.checkType == AreaCheckType.DynamicAreaUintCfgType && checkInfo.arg.dyArg.IUpdatePos != null)
					{
						m_NeedUpdatePosArea.Add(num2, value: true);
					}
					UpdateNeedCheck();
					TryHandleHierachyUnit(isAdd: true, num2);
				}
			}
		}
	}

	private IAreaCheck GetCreateAreaCheck(in AreaCheckCreateInfo checkInfo)
	{
		switch (checkInfo.checkType)
		{
		case AreaCheckType.WorldAreaUnitCfgType:
		{
			AreaCheckWorldAreaUnitCfg areaCheckWorldAreaUnitCfg = new AreaCheckWorldAreaUnitCfg();
			areaCheckWorldAreaUnitCfg.InitData(checkInfo.arg.cfgId);
			return areaCheckWorldAreaUnitCfg;
		}
		case AreaCheckType.DynamicAreaUintCfgType:
		{
			DynamicAreaCheckWorldAreaUnitCfgEntity dynamicAreaCheckWorldAreaUnitCfgEntity = new DynamicAreaCheckWorldAreaUnitCfgEntity();
			dynamicAreaCheckWorldAreaUnitCfgEntity.InitData(checkInfo.arg);
			return dynamicAreaCheckWorldAreaUnitCfgEntity;
		}
		case AreaCheckType.CustomShapeType:
		{
			AreaCheckCustomShape areaCheckCustomShape = new AreaCheckCustomShape();
			areaCheckCustomShape.InitCustom(checkInfo.customShapeArg);
			return areaCheckCustomShape;
		}
		default:
			return null;
		}
	}

	private void WorldUpdateAreaInOutMainThread()
	{
		RealRemoveAreaCheckInMainThread();
		AddAreaCheckMainThread();
		if (hadAreaNeedCheck)
		{
			if (!canClearCache && cacheMainControlChange.x != -1)
			{
				canClearCache = true;
			}
			UpdateAreaPos();
			UpdateAreaInOut();
			UpdateAreaDiff();
			ExecutePendingCallbacks();
			RealRecycleRemovedAreaCheck();
		}
	}

	public void RemoveAreaCheck(uint uid)
	{
		if (m_waitAddAreaCheckInfo != null)
		{
			for (int num = m_waitAddAreaCheckInfo.Count - 1; num >= 0; num--)
			{
				if (m_waitAddAreaCheckInfo.get_Item(num).Item1 == uid)
				{
					m_waitAddAreaCheckInfo.RemoveAtSwapBack(num);
					if (m_allAreaCheckCb.ContainsKey(uid))
					{
						m_allAreaCheckCb.Remove(uid);
					}
					return;
				}
			}
		}
		if (!m_allAreaCheckInfo.TryGetValue(uid, out var _))
		{
			MJLog.LogError("不存在该 uid 的区域信息: {0}", uid, ELogModule.WorldAreaCheck);
			return;
		}
		if (m_waitRemoveAreaCheckInfo == null)
		{
			m_waitRemoveAreaCheckInfo = new List<uint>();
		}
		m_waitRemoveAreaCheckInfo.Add(uid);
	}

	private void RealRemoveAreaCheckInMainThread()
	{
		if (m_waitRemoveAreaCheckInfo == null || m_waitRemoveAreaCheckInfo.Count <= 0)
		{
			return;
		}
		for (int num = m_waitRemoveAreaCheckInfo.Count - 1; num >= 0; num--)
		{
			uint num2 = m_waitRemoveAreaCheckInfo.get_Item(num);
			m_waitRemoveAreaCheckInfo.RemoveAt(num);
			if (m_allAreaCheckInfo.TryGetValue(num2, out var value))
			{
				value.isPendingRemove = true;
				m_waitRealRemoveAreaCheckInfo.Add(num2);
				if (value.collisionField != null)
				{
					value.collisionField.UnRegister();
					value.collisionField = null;
				}
			}
		}
	}

	private void RealRecycleRemovedAreaCheck()
	{
		if (m_waitRealRemoveAreaCheckInfo.Count < 1)
		{
			return;
		}
		for (int num = m_waitRealRemoveAreaCheckInfo.Count - 1; num >= 0; num--)
		{
			uint num2 = m_waitRealRemoveAreaCheckInfo.get_Item(num);
			m_waitRealRemoveAreaCheckInfo.RemoveAt(num);
			if (m_allAreaCheckInfo.TryGetValue(num2, out var value))
			{
				value.OnReset();
				PoolManager.Instance.FastRecycle(value);
				m_allAreaCheckInfo.Remove(num2);
				if (m_NeedUpdatePosArea.ContainsKey(num2))
				{
					m_NeedUpdatePosArea.Remove(num2);
				}
				if (m_allAreaCheckCb.ContainsKey(num2))
				{
					m_allAreaCheckCb.Remove(num2);
				}
				UpdateNeedCheck();
				TryHandleHierachyUnit(isAdd: false, num2);
			}
		}
	}

	public bool TryGetAreaCheckInfo(uint uid, out AreaCheckInfo info)
	{
		return m_allAreaCheckInfo.TryGetValue(uid, out info);
	}

	private void UpdateAreaInOut()
	{
		foreach (KeyValuePair<uint, AreaCheckInfo> item in m_allAreaCheckInfo)
		{
			AreaCheckInfo value = item.Value;
			if (value.areaCheck != null)
			{
				value.checkFrameCounter++;
			}
		}
		foreach (KeyValuePair<uint, IAreaUint> item2 in m_AllAreaUnit)
		{
			uint key = item2.Key;
			IAreaUint value2 = item2.Value;
			if (value2 == null || !value2.CanCheckAreaPre())
			{
				continue;
			}
			CollisionDispatcher.QueryFields(ECollisionMask.WorldAreaUnit, value2.GetPosition(), s_TmpHit);
			foreach (ICollisionField item3 in s_TmpHit)
			{
				if (item3 is WorldAreaUnitField { OwnerInfo: { } ownerInfo } && ownerInfo.IsAreaUnitCanCheck_thread(key))
				{
					ownerInfo.tmpAreaUnitUids.Add(key);
				}
			}
		}
	}

	public void UpdateAreaInOut_thread()
	{
	}

	private void UpdateAreaDiff()
	{
		bool flag = cacheMainControlChange.x != -1 && canClearCache;
		foreach (KeyValuePair<uint, AreaCheckInfo> item in m_allAreaCheckInfo)
		{
			uint key = item.Key;
			AreaCheckInfo value = item.Value;
			if (value.areaCheck == null)
			{
				continue;
			}
			if (value.isPendingRemove)
			{
				if (TryGetAreaCb(key, out var cb) && cb.outCall != null)
				{
					int i = 0;
					for (int count = value.inAreaUnits.Count; i < count; i++)
					{
						IAreaUint areaUint = value.inAreaUnits.get_Item(i);
						if (areaUint != null)
						{
							cb.outCall(areaUint, arg2: false);
						}
					}
				}
				if (value.inAreaUnits != null && value.inAreaUnits.Count > 0 && value.areaCheck.GetAreaUnitActionCfgId(out var cgfId))
				{
					List<IAreaUint> list = AzurCollectionPool<List<IAreaUint>, IAreaUint>.Get();
					list.AddRange(value.inAreaUnits);
					m_pendingOutCmds.Add(new AreaCallbackCmd
					{
						areaInfo = value,
						unitList = list,
						state = AreaUnitDiffState.Out,
						worldAreaTriggerCfgId = cgfId,
						isMainPlayerChangeFire = false,
						priority = value.areaCheck.GetCallbackPriority()
					});
				}
			}
			else
			{
				value.UpdateDiffDeferred(m_diff, key, cacheMainControlChange, canClearCache, commonPlayerChange, m_pendingOutCmds, m_pendingInCmds, m_pendingStayCmds);
			}
		}
		if (flag && canClearCache)
		{
			cacheMainControlChange.x = -1;
			cacheMainControlChange.y = -1;
			canClearCache = false;
		}
	}

	private int GetCurState()
	{
		return Interlocked.CompareExchange(ref state, state, state);
	}

	private void GetAllCheckEntity()
	{
	}

	private void UpdateAreaPos()
	{
		foreach (KeyValuePair<uint, bool> item in m_NeedUpdatePosArea)
		{
			uint key = item.Key;
			if (m_allAreaCheckInfo.TryGetValue(key, out var value))
			{
				value.areaCheck.UpdateAreaPos();
			}
		}
	}

	private void StartAreaCheckThread()
	{
	}

	private void StopAreaCheckThread()
	{
	}

	private void AreaCheckThreadLoop(object obj)
	{
	}

	private void OnPlayerChangeCharacter(EEventType eventType, BaseEventArgs args)
	{
		if (args is CommonTwoIntEventArgs { int1Arg: var int1Arg, int2Arg: var int2Arg })
		{
			cacheMainControlChange.x = int2Arg;
			cacheMainControlChange.y = int1Arg;
			canClearCache = false;
		}
	}

	private void OnMultiPlayerCityChange(EWorldEvent id, VarList data)
	{
		bool flag = data.GetBool(0);
		bool flag2 = data.GetBool(3);
		if (flag && !flag2 && TDWorldAreaTable.IsPOI(data.GetInt(1)))
		{
			AzurWorld.FlymsgManager.Enqueue("mainCity_flyMsg", null, isChangeSceneClear: true);
		}
	}

	private void ExecutePendingCallbacks()
	{
		m_pendingOutCmds.Sort((AreaCallbackCmd a, AreaCallbackCmd b) => b.priority.CompareTo(a.priority));
		foreach (AreaCallbackCmd pendingOutCmd in m_pendingOutCmds)
		{
			pendingOutCmd.areaInfo.AreaUnitDiffPlayAction(pendingOutCmd.unitList, pendingOutCmd.state, pendingOutCmd.worldAreaTriggerCfgId, pendingOutCmd.isMainPlayerChangeFire);
			AzurCollectionPool<List<IAreaUint>, IAreaUint>.Release(pendingOutCmd.unitList);
		}
		m_pendingOutCmds.Clear();
		m_pendingInCmds.Sort((AreaCallbackCmd a, AreaCallbackCmd b) => a.priority.CompareTo(b.priority));
		foreach (AreaCallbackCmd pendingInCmd in m_pendingInCmds)
		{
			pendingInCmd.areaInfo.AreaUnitDiffPlayAction(pendingInCmd.unitList, pendingInCmd.state, pendingInCmd.worldAreaTriggerCfgId, pendingInCmd.isMainPlayerChangeFire);
			AzurCollectionPool<List<IAreaUint>, IAreaUint>.Release(pendingInCmd.unitList);
		}
		m_pendingInCmds.Clear();
		m_pendingStayCmds.Sort((AreaCallbackCmd a, AreaCallbackCmd b) => a.priority.CompareTo(b.priority));
		foreach (AreaCallbackCmd pendingStayCmd in m_pendingStayCmds)
		{
			pendingStayCmd.areaInfo.AreaUnitDiffPlayAction(pendingStayCmd.unitList, pendingStayCmd.state, pendingStayCmd.worldAreaTriggerCfgId, pendingStayCmd.isMainPlayerChangeFire);
			AzurCollectionPool<List<IAreaUint>, IAreaUint>.Release(pendingStayCmd.unitList);
		}
		m_pendingStayCmds.Clear();
	}

	private void TryHandleHierachyUnit(bool isAdd, uint uid)
	{
		_ = DebugSwitch;
	}

	private void TryAddAreaUnitDebug(uint uid)
	{
		if (m_DebugUnits.ContainsKey(uid))
		{
			MJLog.LogError("TryAddAreaUnitDebug 已存在该 uid 的区域信息: {0}", uid, ELogModule.WorldAreaCheck);
			return;
		}
		if (!TryGetAreaCheckInfo(uid, out var info))
		{
			MJLog.LogError("TryAddAreaUnitDebug TryGetAreaCheckInfo 不存在该 uid 的区域信息: {0}", uid, ELogModule.WorldAreaCheck);
			return;
		}
		IAreaCheck areaCheck = info.areaCheck;
		GameObject gameObject = new GameObject(StringTool.Format("area_uid:{0}_{1}", uid, areaCheck.GetUnitHierachyName()));
		AzurWorld.Instance.SetGameObjectAttachToNode(gameObject, "[Node-WorldArea]");
		Vector3 areaCenterPos = areaCheck.GetAreaCenterPos();
		gameObject.transform.SetPositionAndRotation(areaCenterPos, Quaternion.identity);
		AreaUnitDebugMono areaUnitDebugMono = gameObject.AddComponent<AreaUnitDebugMono>();
		areaUnitDebugMono.SetUid(uid);
		m_DebugUnits.Add(uid, areaUnitDebugMono);
	}

	private void TryRemoveAreaUnitDebug(uint uid)
	{
		if (!m_DebugUnits.ContainsKey(uid))
		{
			MJLog.LogError("TryRemoveAreaUnitDebug 不存在该 uid 的区域信息: {0}", uid, ELogModule.WorldAreaCheck);
			return;
		}
		uid.ToString();
		AreaUnitDebugMono areaUnitDebugMono = m_DebugUnits.get_Item(uid);
		if (areaUnitDebugMono != null)
		{
			_ = areaUnitDebugMono.gameObject.name;
			AzurWorld.Instance.SetGameobjectDeattach(areaUnitDebugMono.gameObject, "[Node-WorldArea]");
			UnityEngine.Object.Destroy(areaUnitDebugMono.gameObject);
		}
		m_DebugUnits.Remove(uid);
	}

	private void ClearAllDebugUnits()
	{
	}

	private bool GetUnitUid()
	{
		if (m_checkUnituid == uint.MaxValue)
		{
			return false;
		}
		m_checkUnituid++;
		return true;
	}

	public void RegisterAreaUint(IAreaUint unit)
	{
		if (!m_AreaUnit2Uid.ContainsKey(unit) && GetUnitUid())
		{
			m_AllAreaUnit.Add(m_checkUnituid, unit);
			m_AreaUnit2Uid.Add(unit, m_checkUnituid);
		}
	}

	public void UnregisterAreaUint(IAreaUint unit, bool isNullDel = false)
	{
		if (!m_AreaUnit2Uid.TryGetValue(unit, out var value))
		{
			return;
		}
		m_AllAreaUnit.Remove(value);
		m_AreaUnit2Uid.Remove(unit);
		foreach (AreaCheckInfo value2 in m_allAreaCheckInfo.Values)
		{
			value2.inAreaUnits.Remove(unit);
		}
	}

	private void ReaddyDataAllCheckUnit()
	{
		m_allCheckAreaUnit_threadUse.Clear();
		List<IAreaUint> list = null;
		foreach (KeyValuePair<uint, IAreaUint> item in m_AllAreaUnit)
		{
			uint key = item.Key;
			IAreaUint value = item.Value;
			if (value == null)
			{
				if (list == null)
				{
					list = new List<IAreaUint>();
				}
				list.Add(value);
			}
			else if (value.CanCheckAreaPre())
			{
				m_allCheckAreaUnit_threadUse.Add((key, value.GetPosition()));
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (IAreaUint item2 in list)
		{
			UnregisterAreaUint(item2, isNullDel: true);
		}
	}

	public bool CheckPassGamePlayTagCheck(uint uid, string tag)
	{
		if (!m_AllAreaUnit.TryGetValue(uid, out var value))
		{
			return false;
		}
		return value?.CheckPassGamePlayTagCheck(tag) ?? false;
	}

	public bool CheckUnitIsVaildByUid(uint unitUid, out IAreaUint iAreaUnit)
	{
		if (m_AllAreaUnit.TryGetValue(unitUid, out iAreaUnit) && iAreaUnit != null)
		{
			return true;
		}
		return false;
	}

	public void NeedResetAllCheckUnit()
	{
		m_AllAreaUnit.Clear();
		m_AreaUnit2Uid.Clear();
		m_checkUnituid = 0u;
	}
}
