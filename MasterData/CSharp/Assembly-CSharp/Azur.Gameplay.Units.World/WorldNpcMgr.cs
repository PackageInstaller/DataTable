using System;
using System.Collections.Generic;
using Azur.Gameplay.Condition;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.STP;
using Azur.Gameplay.Table;
using Azur.Gameplay.Task;
using Azur.Gameplay.World;
using Cysharp.Text;
using Gameplay.World.DensityLevelMarker.Runtime;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using XLua;

namespace Azur.Gameplay.Units.World;

public class WorldNpcMgr : BasePlay, IWorldUnitSubTypeManager
{
	private struct QueueableOverrideDensityLevelData(int mapId, int worldMapId, DensityLevelMarkerData.EDensityOverrideSource source)
	{
		public int MapId = mapId;

		public int WorldMapId = worldMapId;

		public DensityLevelMarkerData.EDensityOverrideSource Source = source;
	}

	private const float NPC_BORN_POS_APPROXIMATE_THRESHOLD = 0.5f;

	private Dictionary<int, WorldNpcData> m_NpcDataMap = new Dictionary<int, WorldNpcData>();

	private Dictionary<ulong, WorldNpcData> m_DynamicNpcDataMap = new Dictionary<ulong, WorldNpcData>();

	private Dictionary<ulong, WorldNpcData> m_AllNpcDataMap = new Dictionary<ulong, WorldNpcData>();

	private Dictionary<int, WorldNpcData> m_NpcDataByAOISId = new Dictionary<int, WorldNpcData>();

	private Action<AOIWorldMapCreateData> m_CreateFullNpcCallback;

	private NpcDensityMarkDataManager m_DensityLevelMarkDataMgr = new NpcDensityMarkDataManager();

	private Dictionary<int, Dictionary<int, NpcOverrideDensityLevelData>> m_DensityLevelOverridingData = new Dictionary<int, Dictionary<int, NpcOverrideDensityLevelData>>();

	private List<QueueableOverrideDensityLevelData> m_OverrideDensityLevelWaitingForRemovingScene = new List<QueueableOverrideDensityLevelData>();

	private Dictionary<int, List<QueueableOverrideDensityLevelData>> m_OverrideDensityLevelWaitingForRemovingAOIOut = new Dictionary<int, List<QueueableOverrideDensityLevelData>>();

	private List<QueueableOverrideDensityLevelData> m_OverrideDensityNeed2RemoveImmediately = new List<QueueableOverrideDensityLevelData>();

	private bool m_IsFullReconnectedState;

	private int m_ResumeFullReconnectedStateTimerId;

	private const float RESUME_FULL_RECONNECTED_STATE_TIME = 3f;

	private int m_MobileHumanoidNPCMaxLODLv = int.MinValue;

	private AzurPlayCommonDegradeItem m_degradeItem;

	public const float ENTITY_2_VAT_DELAY = 3f;

	private const bool m_VATNPCLogOn = true;

	private static bool m_UseSimplifiedNpc = true;

	private static bool s_GMMobileVATDefaultOn = true;

	public static float m_changeVATDis = 13f;

	public static float m_VATLodSwitchDis = 25f;

	public static float m_VATLodSwitchMargin = 5f;

	public static float m_VATLodEvaluateInterval = 0.25f;

	private HashSet<int> m_VATNPCInventory;

	private const float POS_APPROXIMATE_RANGE_SQRT = 0.25f;

	public int MobileHumanoidNPCMaxLODLv => m_MobileHumanoidNPCMaxLODLv;

	public static bool UseSimplifiedNpc => m_UseSimplifiedNpc;

	public static bool GMMobileVATDefaultOn => s_GMMobileVATDefaultOn;

	public static bool UseVATKiboNpc { get; private set; } = true;

	public float ChangeVATDis => m_changeVATDis;

	public void LoadNpcConfig(int mapId)
	{
		m_DensityLevelMarkDataMgr.ReadConfigs(mapId);
		ReadVATNPCInventory(mapId);
	}

	protected override void OnCreate()
	{
		RegisterWorldBattleDegradeItems();
		InitForVATNPC();
		InitReconnect();
		m_CreateFullNpcCallback = CreateFullNpcCallback;
		SetGlobalNpcDensityLevel(AzurWorld.AOI.RangeGetter.GetNpcLevel());
		AzurWorld.WorldMapMgr.RegisterWorldUnitSubTypeMgr(EWorldBasicType.NPC, this);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnTimeHourChange, OnAzurWorldTimeChange);
		EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.WorldUnitGameObjectChange, OnNpcInstanceRemove);
	}

	protected override void OnDispose()
	{
		UnregisterWorldBattleDegradeItems();
		DisposeForVATNPC();
		DisposeReconnect();
		m_DensityLevelMarkDataMgr.Clear();
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.DefaultEntityCreated, OnNpcInstanceRemove);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnTimeHourChange, OnAzurWorldTimeChange);
		AzurWorld.WorldMapMgr.DeregisterWorldUnitSubTypeMgr(EWorldBasicType.NPC);
		m_NpcDataMap.Clear();
		m_DynamicNpcDataMap.Clear();
		m_AllNpcDataMap.Clear();
		m_NpcDataByAOISId.Clear();
		foreach (KeyValuePair<int, Dictionary<int, NpcOverrideDensityLevelData>> densityLevelOverridingDatum in m_DensityLevelOverridingData)
		{
			foreach (KeyValuePair<int, NpcOverrideDensityLevelData> item in densityLevelOverridingDatum.Value)
			{
				NpcOverrideDensityLevelData.Release(item.Value);
			}
			AzurCollectionPool<Dictionary<int, NpcOverrideDensityLevelData>, KeyValuePair<int, NpcOverrideDensityLevelData>>.Release(densityLevelOverridingDatum.Value);
			densityLevelOverridingDatum.Value.Clear();
		}
		m_DensityLevelOverridingData.Clear();
		m_OverrideDensityLevelWaitingForRemovingScene.Clear();
		foreach (List<QueueableOverrideDensityLevelData> value in m_OverrideDensityLevelWaitingForRemovingAOIOut.Values)
		{
			value.Clear();
			AzurCollectionPool<List<QueueableOverrideDensityLevelData>, QueueableOverrideDensityLevelData>.Release(value);
		}
		m_OverrideDensityLevelWaitingForRemovingAOIOut.Clear();
		m_OverrideDensityNeed2RemoveImmediately.Clear();
		m_CreateFullNpcCallback = null;
		m_MobileHumanoidNPCMaxLODLv = int.MinValue;
	}

	protected override void OnUpdate(float dt)
	{
		if (m_degradeItem.TryGetUpdateDeltaTime(dt, out dt))
		{
			ExecuteOverrideRemoveImmediately();
		}
	}

	public void ClearUnits()
	{
		foreach (WorldNpcData value in m_NpcDataMap.Values)
		{
			if (value.HasCreatedAOIItem && value.IsBrief)
			{
				AzurWorld.AOI.RemoveItem(value.AOISId);
			}
			if (value.Unit != null)
			{
				AzurWorld.worldUnitMgr.DestroyWorldUnit(value.Unit, immediately: true);
			}
			ReleaseWorldNpcData(value);
		}
		foreach (WorldNpcData value2 in m_DynamicNpcDataMap.Values)
		{
			if (value2.Unit != null)
			{
				AzurWorld.worldUnitMgr.DestroyWorldUnit(value2.Unit, immediately: true);
			}
			ReleaseWorldNpcData(value2);
		}
		m_NpcDataMap.Clear();
		m_DynamicNpcDataMap.Clear();
		m_AllNpcDataMap.Clear();
		m_NpcDataByAOISId.Clear();
		ApplyRemovementOfOverrideDensityLevel();
	}

	private void OnNpcInstanceRemove(EWorldObjectEvent id, VarList vars)
	{
		if (vars.GetBool(2))
		{
			return;
		}
		int num = vars.GetInt(1);
		if (!m_OverrideDensityLevelWaitingForRemovingAOIOut.TryGetValue(num, out var value))
		{
			return;
		}
		for (int num2 = value.Count - 1; num2 >= 0; num2--)
		{
			QueueableOverrideDensityLevelData item = value.get_Item(num2);
			if (item.MapId == AzurWorld.Instance.CurWorldId && item.WorldMapId == num)
			{
				m_OverrideDensityNeed2RemoveImmediately.Add(item);
				value.RemoveAt(num2);
			}
		}
		if (value.Count == 0)
		{
			AzurCollectionPool<List<QueueableOverrideDensityLevelData>, QueueableOverrideDensityLevelData>.Release(value);
			m_OverrideDensityLevelWaitingForRemovingAOIOut.Remove(num);
		}
	}

	private void OnAzurWorldTimeChange(EWorldEvent id, VarList args)
	{
		bool flag = GameTime.IsInTimeSkip();
		foreach (WorldNpcData value in m_NpcDataMap.Values)
		{
			if (!value.IsSTPRelated)
			{
				SetDisappearedOrDisappearingNpcBack2BornPos(value, flag);
			}
			else
			{
				if (!value.HasCreatedAOIItem || !TryGetNpcSTPPose(value.WorldMapId, out var pos, out var rot))
				{
					continue;
				}
				RefreshSpawnPose(value, pos, rot);
				if (value.IsBrief || value.Unit?.WorldInstance == null)
				{
					RefreshAOIPose(value, pos, rot);
				}
				else
				{
					if (!flag)
					{
						continue;
					}
					bool num = !value.Unit.TryGetInstancePos(out var pos2) || !IsVector3Approximate(pos, pos2);
					bool flag2 = Quaternion.Angle(value.Unit.GetCurrentRot(), rot) > 0.1f;
					if (num | flag2)
					{
						if (!value.Unit.TryResetSpawnPoseForTimeSkip(pos, rot))
						{
							value.Unit.TrySetPosition(pos);
							value.Unit.SetCurrentRot(rot);
						}
						value.Unit.TryHideAndWaitCameraShow();
					}
					RefreshAOIPose(value, pos, rot);
				}
			}
		}
	}

	private void SetDisappearedOrDisappearingNpcBack2BornPos(WorldNpcData npcData, bool isTimeSkip)
	{
		if (npcData.Unit != null && (npcData.Unit.IsNpcDisappeared() || (isTimeSkip && npcData.Unit.IsNpcDisappearing())))
		{
			GetNpcSpawnPose(npcData, out var pos, out var rot);
			npcData.Unit.TrySetPosition(pos);
			npcData.Unit.SetCurrentRot(rot);
			RefreshSpawnPose(npcData, pos, rot);
			RefreshAOIPose(npcData, pos, rot);
		}
	}

	private void GetNpcSpawnPose(WorldNpcData npcData, out Vector3 pos, out Quaternion rot)
	{
		rot = npcData.WorldMapRot;
		if (npcData.IsSTPRelated)
		{
			if (TryGetNpcSTPPose(npcData.WorldMapId, out pos, out var rot2))
			{
				rot = rot2;
			}
			else
			{
				pos = npcData.WorldMapPos;
			}
		}
		else
		{
			TryGetNpcRandomSpawnPos(npcData, out pos);
		}
	}

	public bool TryGetNpcSTPPos(int worldMapId, out Vector3 pos)
	{
		Quaternion rot;
		return TryGetNpcSTPPose(worldMapId, out pos, out rot);
	}

	public bool TryGetNpcSTPPose(int worldMapId, out Vector3 pos, out Quaternion rot)
	{
		pos = Vector3.zero;
		rot = Quaternion.identity;
		STPUnit sTPUnit = AzurWorld.STPMgr.FindNpcRelatedStp(worldMapId, AzurWorld.Instance.CurWorldId);
		if (sTPUnit == null)
		{
			return false;
		}
		pos = sTPUnit.Position;
		rot = Quaternion.Euler(sTPUnit.Config.Rotation);
		return true;
	}

	public bool TryGetNpcSTPPos(int worldMapId, int mapId, out Vector3 pos)
	{
		pos = Vector3.zero;
		if (mapId != AzurWorld.Instance.CurWorldId)
		{
			return false;
		}
		return TryGetNpcSTPPos(worldMapId, out pos);
	}

	private bool TryGetNpcRandomSpawnPos(WorldNpcData npcData, out Vector3 pos)
	{
		pos = Vector3.negativeInfinity;
		if (npcData == null)
		{
			return false;
		}
		pos = npcData.WorldMapPos;
		if (!npcData.IsRandomBornPathIdValid)
		{
			return true;
		}
		TDWorldPathNode data = TDBaseTable<TDWorldPathNodeTable, TDWorldPathNode, int>.GetData(npcData.RandomBornPathId);
		if (data == null)
		{
			return true;
		}
		IReadOnlyList<Vector3> pathNodeVector = data.GetPathNodeVector();
		if (pathNodeVector == null || pathNodeVector.Count == 0)
		{
			return true;
		}
		int index = UnityEngine.Random.Range(0, pathNodeVector.Count);
		pos = pathNodeVector.get_Item(index);
		return true;
	}

	private void InitReconnect()
	{
		NetManager.RegisterGameConnectEvent(EGameConnectStatus.FullReconnected, OnReconnected);
	}

	private void DisposeReconnect()
	{
		NetManager.UnregisterGameConnectEvent(EGameConnectStatus.FullReconnected, OnReconnected);
	}

	private void ResetReconnectParams(float dt)
	{
		m_IsFullReconnectedState = false;
		m_ResumeFullReconnectedStateTimerId = 0;
	}

	private void OnReconnected(EGameConnectStatus status, VarList args)
	{
		if (status == EGameConnectStatus.FullReconnected)
		{
			m_IsFullReconnectedState = true;
			m_ResumeFullReconnectedStateTimerId = AzurWorld.Instance.worldTimer.Once(ResetReconnectParams, 3f);
		}
	}

	public void TryCreateBriefItem(int worldMapId, AOIWorldMapOverrideData overrideData)
	{
		int curWorldId = AzurWorld.Instance.CurWorldId;
		TDWorldmap data = TDWorldmapTable.GetData(worldMapId, curWorldId);
		if (!(data == null) && !m_NpcDataMap.TryGetValue(worldMapId, out var _))
		{
			WorldNpcData worldNpcData = CreateWorldNpcData(curWorldId, worldMapId, data);
			m_NpcDataMap.set_Item(worldMapId, worldNpcData);
			DensityLevelMarkerData.EDensityLevel npcDensityLevel = GetNpcDensityLevel(worldMapId);
			worldNpcData.SetFinalDensityLevel(npcDensityLevel);
			if (m_DensityLevelMarkDataMgr.IsDensityLevelPassed(npcDensityLevel))
			{
				CreateNpc(worldNpcData, overrideData, overrideData.directlyCreateUnit);
			}
		}
	}

	private void CreateNpc(WorldNpcData npcData, AOIWorldMapOverrideData overrideData, bool isCreateFull = false)
	{
		if ((npcData.AlwaysShow | isCreateFull) || overrideData.forceAlwaysShow)
		{
			CreateFullNpc(npcData.WorldMapId, overrideData);
			return;
		}
		AOIBaseInfo data = GenerateAOIBaseData(npcData);
		AOIWorldMapCreateData createData = new AOIWorldMapCreateData
		{
			worldMapId = npcData.WorldMapId,
			createCb = m_CreateFullNpcCallback
		};
		int aoiSId = AzurWorld.AOI.CreateBriefItem(data, createData);
		SetAOISId(aoiSId, ref npcData);
		RefreshSpawnPosition(npcData, data.pos);
	}

	private void RemoveNpc(WorldNpcData npcData)
	{
		if (npcData.IsBrief && npcData.HasCreatedAOIItem)
		{
			AzurWorld.AOI.RemoveItem(npcData.AOISId);
		}
		else if (npcData.HasCreateUnit)
		{
			WorldNpc unit = npcData.Unit;
			if (unit != null)
			{
				m_AllNpcDataMap.Remove(unit.id);
				AzurWorld.worldUnitMgr.DestroyWorldUnit(unit);
			}
			npcData.SetUnit(null);
			npcData.SetIsBrief(isBrief: true);
		}
		SetAOISId(-1, ref npcData);
	}

	private void CreateFullNpcCallback(AOIWorldMapCreateData unitCreateData)
	{
		CreateFullNpc(unitCreateData.worldMapId, default);
	}

	private void CreateFullNpc(int worldMapId, AOIWorldMapOverrideData overrideData)
	{
		if (TDWorldmapTable.IsDynamicObject(worldMapId))
		{
			MJLog.LogError(ZString.Format("创建错误, 通过NPCMgr创建了服务器Unit, worldMapId: {0}", worldMapId), ELogModule.NPCMgr);
		}
		else
		{
			if (!AzurWorld.service.map.IsObjectActive(worldMapId) || (m_NpcDataMap.TryGetValue(worldMapId, out var npc) && !npc.IsBrief))
			{
				return;
			}
			int curWorldId = AzurWorld.Instance.CurWorldId;
			TDWorldmap data = TDWorldmapTable.GetData(worldMapId, curWorldId);
			if (data == null)
			{
				return;
			}
			TDWorldSpawner data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnerId);
			if (!(data2 == null))
			{
				if (npc == null)
				{
					npc = CreateWorldNpcData(curWorldId, worldMapId, data);
					m_NpcDataMap.Add(worldMapId, npc);
				}
				WorldUnitCreateData worldUnitCreateData = WorldUnitCreateData.Get();
				worldUnitCreateData.worldmapId = worldMapId;
				worldUnitCreateData.spawnerId = data.spawnerId;
				GetNpcSpawnPose(npc, out worldUnitCreateData.pos, out worldUnitCreateData.rot);
				if (!WorldHelper.SingleEquals(data.scale, 0f))
				{
					worldUnitCreateData.scale = data.Scale;
				}
				worldUnitCreateData.aiId = data.aiTree;
				worldUnitCreateData.fsmId = data.fsm;
				worldUnitCreateData.blueprintId = data.blueprint;
				worldUnitCreateData.alwaysShow = data.AlwaysShow || overrideData.forceAlwaysShow;
				TryCoverMainRoleSpawnerId(worldUnitCreateData, data2);
				WorldUnit worldUnit = AzurWorld.worldUnitMgr.CreateWorldUnit(worldUnitCreateData);
				if (worldUnit == null)
				{
					ReleaseWorldNpcData(npc);
					m_NpcDataMap.Remove(worldMapId);
					return;
				}
				if (!(worldUnit is WorldNpc worldNpc))
				{
					ReleaseWorldNpcData(npc);
					m_NpcDataMap.Remove(worldMapId);
					AzurWorld.worldUnitMgr.DestroyWorldUnit(worldUnit);
					return;
				}
				bool isForcedShowNpc = IsNpcDensityLevelOverriding(worldMapId) || m_IsFullReconnectedState;
				worldNpc.SetIsForcedShowNpc(isForcedShowNpc);
				npc.SetIsBrief(isBrief: false);
				SetAOISId(worldUnit.DefaultAOIContainerId, ref npc);
				RefreshSpawnPose(npc, worldUnitCreateData.pos, worldUnitCreateData.rot);
				npc.SetUnit(worldUnit as WorldNpc);
				RegisterAllNpcDataRef(npc);
				EventAdapter<EWorldObjectEvent>.instance.Dispatch(EWorldObjectEvent.WorldNpcUnitCreate, VarList.Get() < worldUnit.id < worldMapId);
			}
		}
	}

	private AOIBaseInfo GenerateAOIBaseData(WorldNpcData npcData)
	{
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(TDWorldmapTable.GetData(npcData.WorldMapId, AzurWorld.Instance.CurWorldId).spawnerId);
		AOIBaseInfo result = new AOIBaseInfo
		{
			isAlways = npcData.AlwaysShow,
			aoiRange = data.aoiRange,
			ignoreAoiHeightLimit = data.aoiHeight
		};
		GetNpcSpawnPose(npcData, out result.pos, out var rot);
		RefreshSpawnPose(npcData, result.pos, rot);
		return result;
	}

	private WorldNpcData CreateWorldNpcData(int mapId, int worldMapId, TDWorldmap tableData)
	{
		WorldNpcData worldNpcData = ClassManager.Get<WorldNpcData>();
		DensityLevelMarkerData.EDensityLevel configDensityLevel = m_DensityLevelMarkDataMgr.GetConfigDensityLevel(mapId, worldMapId);
		worldNpcData.Init(worldMapId, tableData, configDensityLevel);
		return worldNpcData;
	}

	private void ReleaseWorldNpcData(WorldNpcData data)
	{
		if (data.AOISId != -1)
		{
			m_NpcDataByAOISId.Remove(data.AOISId);
		}
		UnregisterAllNpcDataRef(data);
		ClassManager.Free(data);
	}

	private void RegisterAllNpcDataRef(WorldNpcData npcData)
	{
		WorldNpc worldNpc = npcData?.Unit;
		if (worldNpc != null)
		{
			m_AllNpcDataMap.set_Item(worldNpc.id, npcData);
		}
	}

	private void UnregisterAllNpcDataRef(WorldNpcData npcData)
	{
		WorldNpc worldNpc = npcData?.Unit;
		if (worldNpc != null)
		{
			m_AllNpcDataMap.Remove(worldNpc.id);
		}
	}

	public WorldNpc CreateDynamicNpc(WorldUnitCreateData createData)
	{
		int spawnerId = createData.spawnerId;
		if (spawnerId == 0)
		{
			return null;
		}
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(spawnerId);
		if (data == null)
		{
			return null;
		}
		if (data.basicType != 1)
		{
			MJLog.LogError(ZString.Format("创建动态NPC失败, Spawner类型错误, spawnerId: {0} spawnerBasicType: {1}", spawnerId, data.basicType), ELogModule.NPCMgr);
			return null;
		}
		TryCoverMainRoleSpawnerId(createData, data);
		if (!(AzurWorld.worldUnitMgr.CreateWorldUnit(createData) is WorldNpc worldNpc))
		{
			MJLog.LogError(ZString.Format("创建动态NPC失败, spawnerId: {0}", spawnerId), ELogModule.NPCMgr);
			return null;
		}
		WorldNpcData npc = CreateWorldNpcData(AzurWorld.Instance.CurWorldId, 0, default);
		npc.SetDynamicNpcId(createData.worldmapTemplateId, AzurWorld.Instance.CurWorldId);
		npc.SetUnit(worldNpc);
		SetAOISId(worldNpc.DefaultAOIContainerId, ref npc);
		RefreshAOIPos(npc, createData.pos);
		RefreshSpawnPose(npc, createData.pos, createData.rot);
		npc.SetIsBrief(isBrief: false);
		m_DynamicNpcDataMap.Add(worldNpc.id, npc);
		RegisterAllNpcDataRef(npc);
		EventAdapter<EWorldObjectEvent>.instance.Dispatch(EWorldObjectEvent.WorldNpcUnitCreate, VarList.Get() < worldNpc.id < 0);
		return worldNpc;
	}

	public void RemoveDynamicNpc(WorldNpc npcUnit)
	{
		if (npcUnit != null)
		{
			RemoveDynamicNpc(npcUnit.id);
		}
	}

	public void RemoveDynamicNpc(ulong unitId)
	{
		if (m_DynamicNpcDataMap.TryGetValue(unitId, out var value))
		{
			if (value.Unit != null)
			{
				WorldNpc unit = value.Unit;
				_ = unit.SpawnerId;
				m_AllNpcDataMap.Remove(unit.id);
				AzurWorld.worldUnitMgr.DestroyWorldUnit(unit);
			}
			ReleaseWorldNpcData(value);
			m_DynamicNpcDataMap.Remove(unitId);
		}
	}

	private void TryCoverMainRoleSpawnerId(WorldUnitCreateData createData, TDWorldSpawner spawnerData)
	{
		EPlayerSexType sex = AzurWorld.playerMgr.myPlayerData.baseInfoData.sex;
		int num = 0;
		string expandParam = spawnerData.GetExpandParam("mainRoleFemaleId");
		if (!string.IsNullOrEmpty(expandParam) && sex == EPlayerSexType.Female && int.TryParse(expandParam, out var result))
		{
			num = result;
		}
		string expandParam2 = spawnerData.GetExpandParam("mainRoleMaleId");
		if (!string.IsNullOrEmpty(expandParam2) && sex == EPlayerSexType.Male && int.TryParse(expandParam2, out var result2))
		{
			num = result2;
		}
		if (num != 0 && TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(num) != null)
		{
			createData.spawnerId = num;
		}
	}

	public bool TryGetNpcCurrentPos(int mapId, int worldMapId, out Vector3 pos)
	{
		if (mapId != AzurWorld.Instance.CurWorldId)
		{
			pos = TDWorldmapTable.GetDataNullable(worldMapId, mapId)?.Position ?? Vector3.negativeInfinity;
			return CheckWorldMapNpcCreateNDeleteConditions(mapId, worldMapId);
		}
		pos = Vector3.negativeInfinity;
		if (!m_NpcDataMap.TryGetValue(worldMapId, out var value) || !value.HasCreatedAOIItem)
		{
			pos = value?.SpawnPosition ?? Vector3.negativeInfinity;
			return CheckWorldMapNpcCreateNDeleteConditions(mapId, worldMapId);
		}
		WorldNpc unit = value.Unit;
		if (unit == null || value.IsBrief)
		{
			pos = value.SpawnPosition;
			return CheckWorldMapNpcCreateNDeleteConditions(mapId, worldMapId);
		}
		if (unit.TryGetInstancePos(out pos))
		{
			if (!unit.ViewActive)
			{
				return false;
			}
			WorldEntity instance = unit.GetInstance<WorldEntity>();
			if (instance != null && !AzurWorld.visbleMgr.IsEntityVisible(instance.BindHandle))
			{
				return false;
			}
			return true;
		}
		bool result = CheckWorldMapNpcCreateNDeleteConditions(mapId, worldMapId);
		if (unit.TryGetAOIPosition(out pos))
		{
			return result;
		}
		pos = value.SpawnPosition;
		return result;
	}

	public bool TryGetDynamicNpcCurrentPos(ulong worldUnitUId, out Vector3 pos)
	{
		pos = Vector3.negativeInfinity;
		if (!m_DynamicNpcDataMap.TryGetValue(worldUnitUId, out var value))
		{
			return false;
		}
		if (!value.HasCreatedAOIItem)
		{
			pos = value.SpawnPosition;
			return true;
		}
		WorldNpc unit = value.Unit;
		if (unit == null || value.IsBrief)
		{
			pos = value.SpawnPosition;
			return true;
		}
		if (unit.TryGetInstancePos(out pos))
		{
			if (!unit.ViewActive)
			{
				return false;
			}
			WorldEntity instance = unit.GetInstance<WorldEntity>();
			if (instance != null && !AzurWorld.visbleMgr.IsEntityVisible(instance.BindHandle))
			{
				return false;
			}
			return true;
		}
		if (unit.TryGetAOIPosition(out pos))
		{
			return true;
		}
		pos = value.SpawnPosition;
		return true;
	}

	public bool TryGetEntity(int worldMapId, out EntityHandle entityHandle)
	{
		entityHandle = null;
		if (!m_NpcDataMap.TryGetValue(worldMapId, out var value) || value.Unit == null)
		{
			return false;
		}
		entityHandle = value.Unit.GetInstance<WorldEntity>()?.BindHandle;
		return entityHandle != null;
	}

	public void TryRemove(int worldMapId)
	{
		if (!m_NpcDataMap.TryGetValue(worldMapId, out var value))
		{
			return;
		}
		if (value.IsBrief)
		{
			AzurWorld.AOI.RemoveItem(value.AOISId);
		}
		else
		{
			WorldNpc unit = value.Unit;
			if (unit != null)
			{
				m_AllNpcDataMap.Remove(unit.id);
				AzurWorld.worldUnitMgr.DestroyWorldUnit(unit);
			}
			value.SetUnit(null);
			value.SetIsBrief(isBrief: true);
		}
		m_NpcDataByAOISId.Remove(value.AOISId);
		m_NpcDataMap.Remove(worldMapId);
	}

	public bool TryGetUnit(int worldMapId, out WorldUnit npcUnit)
	{
		npcUnit = null;
		if (!m_NpcDataMap.TryGetValue(worldMapId, out var value))
		{
			return false;
		}
		npcUnit = value.Unit;
		return npcUnit != null;
	}

	public bool IsWorldMapExist(int worldMapId)
	{
		return m_NpcDataMap.ContainsKey(worldMapId);
	}

	public bool IsNpcImportant(int aoiSId)
	{
		if (!m_NpcDataByAOISId.TryGetValue(aoiSId, out var value))
		{
			return false;
		}
		if (value.WorldMapId == 0)
		{
			return true;
		}
		return GetNpcDensityLevel(value.WorldMapId) == DensityLevelMarkerData.EDensityLevel.XHighPriority;
	}

	public bool IsNpcImportant(int worldMapId, bool isDynamic = false)
	{
		if (isDynamic)
		{
			return true;
		}
		if (worldMapId == 0)
		{
			return false;
		}
		return GetNpcDensityLevel(worldMapId) == DensityLevelMarkerData.EDensityLevel.XHighPriority;
	}

	public Vector3 GetSpawnPos(int mapId, int worldMapId)
	{
		Vector3 result = Vector3.negativeInfinity;
		if (mapId != AzurWorld.Instance.CurWorldId)
		{
			result = TDWorldmapTable.GetDataNullable(worldMapId, mapId)?.Position ?? Vector3.negativeInfinity;
		}
		if (m_NpcDataMap.TryGetValue(worldMapId, out var value))
		{
			result = value.SpawnPosition;
		}
		return result;
	}

	public bool TryGetNPCCurrentSTPId(int worldMapId, out int stpId)
	{
		stpId = 0;
		if (!m_NpcDataMap.TryGetValue(worldMapId, out var value))
		{
			return false;
		}
		stpId = value.Unit?.GetCurrentSTPId() ?? 0;
		return true;
	}

	public bool TryPreCheckNPCFirstSpecialIdleSTP(int worldMapId, Vector3 createPos, out int stpId)
	{
		stpId = 0;
		if (!m_NpcDataMap.TryGetValue(worldMapId, out var value))
		{
			return false;
		}
		if (value.Unit == null)
		{
			return false;
		}
		return value.Unit.PreCheckFirstSpecialIdleSTP(createPos, out stpId);
	}

	public void ResetBornPosAtOnce(int worldMapId)
	{
		if (!m_NpcDataMap.TryGetValue(worldMapId, out var value))
		{
			return;
		}
		if (!TryGetNpcSTPPose(worldMapId, out var pos, out var rot))
		{
			if (value.IsSTPRelated)
			{
				return;
			}
			WorldNpc unit = value.Unit;
			if (unit == null || !unit.IsNpcDisappeared())
			{
				return;
			}
			GetNpcSpawnPose(value, out pos, out rot);
		}
		value.Unit?.TrySetPosition(pos);
		value.Unit?.SetCurrentRot(rot);
		RefreshAOIPose(value, pos, rot);
		RefreshSpawnPose(value, pos, rot);
	}

	public WorldNpcData GetWorldNpcData(ulong worldUnitUId)
	{
		if (m_AllNpcDataMap != null && m_AllNpcDataMap.TryGetValue(worldUnitUId, out var value))
		{
			return value;
		}
		return null;
	}

	public void SetNpcTurnToDir(ulong worldUnitUId, Vector3 targetDir)
	{
		WorldNpc worldNpc = null;
		worldNpc = ((!m_AllNpcDataMap.TryGetValue(worldUnitUId, out var value)) ? (AzurWorld.worldUnitMgr.GetWorldUnit(worldUnitUId) as WorldNpc) : value.Unit);
		if (worldNpc == null)
		{
			return;
		}
		STPStateComponent component = worldNpc.GetComponent<STPStateComponent>();
		if (component != null && component.IsSitting)
		{
			return;
		}
		Vector3 vector = Vector3.ClampMagnitude(targetDir.normalized, 1f);
		if (component == null || !component.IsSTPSet)
		{
			WorldEntity instance = worldNpc.GetInstance<WorldEntity>();
			if (instance != null && !instance.worldData.IsSTPSitting)
			{
				using (CommonArgs commonArgs = ClassManager.Get<CommonArgs>())
				{
					commonArgs.SetValue("TargetDirection", vector);
					instance.Transmit(ETransmitType.Turn, commonArgs);
				}
			}
		}
		else
		{
			component.SetRotationDir(vector);
		}
	}

	public void SetAllNpcVisiable(bool visiable)
	{
		foreach (KeyValuePair<ulong, WorldNpcData> item in m_AllNpcDataMap)
		{
			WorldNpcData value = item.Value;
			WorldUnit worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit(value.WorldMapId);
			if (worldMapUnit != null)
			{
				AzurWorld.visbleMgr.SetWorldUnitVisibleByWorldUnitUId(visiable, worldMapUnit.id, EEntityHideSource.PlayableNpcInBattle);
			}
		}
	}

	private void RefreshAOIPos(WorldNpcData npcData, Vector3 newPos)
	{
		AzurWorld.AOI.SetPos(npcData.AOISId, newPos);
		npcData.Unit?.SetCachedPosition(newPos);
	}

	private void RefreshSpawnPose(WorldNpcData npcData, Vector3 pos, Quaternion rot)
	{
		RefreshSpawnPosition(npcData, pos);
		npcData.SetSpawnRotation(rot);
	}

	private void RefreshAOIPose(WorldNpcData npcData, Vector3 pos, Quaternion rot)
	{
		RefreshAOIPos(npcData, pos);
		npcData.Unit?.SetCachedSpawnRotation(rot);
		AzurWorld.AOI.SetNpcSpawnRotation(npcData.AOISId, rot);
	}

	private void RefreshSpawnPosition(WorldNpcData npcData, Vector3 newPos)
	{
		npcData.SetSpawnPosition(newPos);
	}

	public void AddDensityLevelOverride(int mapId, int worldMapId, DensityLevelMarkerData.EDensityOverrideSource source)
	{
		if (!m_DensityLevelOverridingData.ContainsKey(mapId))
		{
			m_DensityLevelOverridingData.set_Item(mapId, AzurCollectionPool<Dictionary<int, NpcOverrideDensityLevelData>, KeyValuePair<int, NpcOverrideDensityLevelData>>.Get());
		}
		if (!m_DensityLevelOverridingData.get_Item(mapId).ContainsKey(worldMapId))
		{
			m_DensityLevelOverridingData.get_Item(mapId).set_Item(worldMapId, NpcOverrideDensityLevelData.Create());
		}
		int firstIndexFromWaitingRemovingList = GetFirstIndexFromWaitingRemovingList(mapId, worldMapId, source);
		if (firstIndexFromWaitingRemovingList > 0)
		{
			RemoveFromWaitingRemovingList(firstIndexFromWaitingRemovingList);
			return;
		}
		if (!m_NpcDataMap.TryGetValue(worldMapId, out var value))
		{
			m_DensityLevelOverridingData.get_Item(mapId).get_Item(worldMapId).AddSource(source);
			return;
		}
		DensityLevelMarkerData.EDensityLevel finalDensityLevel = value.FinalDensityLevel;
		m_DensityLevelOverridingData.get_Item(mapId).get_Item(worldMapId).AddSource(source);
		DensityLevelMarkerData.EDensityLevel npcDensityLevel = GetNpcDensityLevel(worldMapId);
		if (finalDensityLevel != npcDensityLevel)
		{
			value.SetFinalDensityLevel(npcDensityLevel);
			OnNpcDensityLevelChange(value, isCreateFull: true);
		}
		value.Unit?.SetIsForcedShowNpc(value: true);
	}

	public void RemoveDensityLevelOverrideNextScene(int mapId, int worldMapId, DensityLevelMarkerData.EDensityOverrideSource source)
	{
		if (mapId != AzurWorld.Instance.CurWorldId)
		{
			RemoveDensityLevelOverrideImmediately(mapId, worldMapId, source);
			return;
		}
		QueueableOverrideDensityLevelData item = new QueueableOverrideDensityLevelData(mapId, worldMapId, source);
		m_OverrideDensityLevelWaitingForRemovingScene.Add(item);
	}

	public void RemoveDensityLevelOverrideAfterAOIOut(int mapId, int worldMapId, DensityLevelMarkerData.EDensityOverrideSource source)
	{
		if (mapId != AzurWorld.Instance.CurWorldId)
		{
			RemoveDensityLevelOverrideImmediately(mapId, worldMapId, source);
			return;
		}
		QueueableOverrideDensityLevelData item = new QueueableOverrideDensityLevelData(mapId, worldMapId, source);
		if (!m_OverrideDensityLevelWaitingForRemovingAOIOut.TryGetValue(worldMapId, out var value))
		{
			value = AzurCollectionPool<List<QueueableOverrideDensityLevelData>, QueueableOverrideDensityLevelData>.Get();
			m_OverrideDensityLevelWaitingForRemovingAOIOut.set_Item(worldMapId, value);
		}
		value.Add(item);
	}

	public bool hasNormalStaticNpc(int spawnerId, out int worldMapId, int sceneId = -1)
	{
		if (sceneId == -1)
		{
			sceneId = AzurWorld.Instance.CurWorldId;
		}
		foreach (KeyValuePair<int, WorldNpcData> item in m_NpcDataMap)
		{
			int key = item.Key;
			TDWorldmap data = TDWorldmapTable.GetData(key, sceneId);
			if (data.spawnerId == spawnerId)
			{
				worldMapId = key;
				List<int> interactOptions = data.interactOptions;
				interactOptions.Remove(1);
				interactOptions.Remove(26);
				interactOptions.Remove(27);
				interactOptions.Remove(34);
				return interactOptions.Count == 0;
			}
		}
		worldMapId = -1;
		return false;
	}

	private int GetFirstIndexFromWaitingRemovingList(int mapId, int worldMapId, DensityLevelMarkerData.EDensityOverrideSource source)
	{
		int result = -1;
		for (int i = 0; i < m_OverrideDensityLevelWaitingForRemovingScene.Count; i++)
		{
			QueueableOverrideDensityLevelData queueableOverrideDensityLevelData = m_OverrideDensityLevelWaitingForRemovingScene.get_Item(i);
			if (queueableOverrideDensityLevelData.MapId == mapId && queueableOverrideDensityLevelData.WorldMapId == worldMapId && queueableOverrideDensityLevelData.Source == source)
			{
				result = i;
				break;
			}
		}
		return result;
	}

	private void RemoveFromWaitingRemovingList(int index)
	{
		m_OverrideDensityLevelWaitingForRemovingScene.RemoveAt(index);
	}

	public void RemoveDensityLevelOverrideImmediately(int mapId, int worldMapId, DensityLevelMarkerData.EDensityOverrideSource source)
	{
		if (!m_DensityLevelOverridingData.TryGetValue(mapId, out var value) || !value.TryGetValue(worldMapId, out var value2))
		{
			return;
		}
		if (!m_NpcDataMap.TryGetValue(worldMapId, out var value3))
		{
			RemoveAndClearDensityLevelOverride_Internal(mapId, worldMapId, source, value2, value);
			return;
		}
		DensityLevelMarkerData.EDensityLevel finalDensityLevel = value3.FinalDensityLevel;
		RemoveAndClearDensityLevelOverride_Internal(mapId, worldMapId, source, value2, value);
		DensityLevelMarkerData.EDensityLevel npcDensityLevel = GetNpcDensityLevel(worldMapId);
		if (finalDensityLevel != npcDensityLevel)
		{
			value3.SetFinalDensityLevel(npcDensityLevel);
			OnNpcDensityLevelChange(value3);
		}
	}

	private void RemoveAndClearDensityLevelOverride_Internal(int mapId, int worldMapId, DensityLevelMarkerData.EDensityOverrideSource source, NpcOverrideDensityLevelData npcOverridingData, Dictionary<int, NpcOverrideDensityLevelData> mapData)
	{
		npcOverridingData.RemoveSource(source);
		if (!npcOverridingData.IsOverriding())
		{
			NpcOverrideDensityLevelData.Release(npcOverridingData);
			mapData.Remove(worldMapId);
			if (mapData.Count == 0)
			{
				m_DensityLevelOverridingData.Remove(mapId);
			}
			if (m_NpcDataMap.TryGetValue(worldMapId, out var value))
			{
				value.Unit?.SetIsForcedShowNpc(value: false);
			}
		}
	}

	private bool IsNpcDensityLevelOverriding(int worldMapId)
	{
		int curWorldId = AzurWorld.Instance.CurWorldId;
		if (!m_DensityLevelOverridingData.TryGetValue(curWorldId, out var value))
		{
			return false;
		}
		if (value.TryGetValue(worldMapId, out var value2))
		{
			return value2.IsOverriding();
		}
		return false;
	}

	private DensityLevelMarkerData.EDensityLevel GetNpcDensityLevel(int worldMapId)
	{
		if (!m_NpcDataMap.TryGetValue(worldMapId, out var value))
		{
			return DensityLevelMarkerData.EDensityLevel.Invalid;
		}
		if (value.ConfigDensityLevel == DensityLevelMarkerData.EDensityLevel.XHighPriority)
		{
			return DensityLevelMarkerData.EDensityLevel.XHighPriority;
		}
		if (!IsNpcDensityLevelOverriding(worldMapId))
		{
			return value.ConfigDensityLevel;
		}
		return DensityLevelMarkerData.EDensityLevel.XHighPriority;
	}

	private void OnNpcDensityLevelChange(WorldNpcData npcData, bool isCreateFull = false)
	{
		DensityLevelMarkerData.EDensityLevel finalDensityLevel = npcData.FinalDensityLevel;
		if (finalDensityLevel == DensityLevelMarkerData.EDensityLevel.Invalid)
		{
			MJLog.LogError(ZString.Format("NPC密度等级错误, worldMapId: {0}", npcData.WorldMapId), ELogModule.NPCMgr);
		}
		else if (m_DensityLevelMarkDataMgr.IsDensityLevelPassed(finalDensityLevel))
		{
			if (!npcData.HasCreatedAOIItem)
			{
				CreateNpc(npcData, default, isCreateFull);
			}
		}
		else if (npcData.HasCreatedAOIItem)
		{
			RemoveNpc(npcData);
		}
	}

	public void SetGlobalNpcDensityLevel(DensityLevelMarkerData.EDensitySettingLevel level)
	{
		if (!m_DensityLevelMarkDataMgr.SetSettingLevel(level))
		{
			return;
		}
		foreach (WorldNpcData value in m_NpcDataMap.Values)
		{
			OnNpcDensityLevelChange(value);
		}
	}

	private void ApplyRemovementOfOverrideDensityLevel()
	{
		foreach (QueueableOverrideDensityLevelData item in m_OverrideDensityLevelWaitingForRemovingScene)
		{
			ApplySingleDensityOverrideCmd(item);
		}
		m_OverrideDensityLevelWaitingForRemovingScene.Clear();
		foreach (KeyValuePair<int, List<QueueableOverrideDensityLevelData>> item2 in m_OverrideDensityLevelWaitingForRemovingAOIOut)
		{
			List<QueueableOverrideDensityLevelData> value = item2.Value;
			foreach (QueueableOverrideDensityLevelData item3 in value)
			{
				ApplySingleDensityOverrideCmd(item3);
			}
			value.Clear();
			AzurCollectionPool<List<QueueableOverrideDensityLevelData>, QueueableOverrideDensityLevelData>.Release(value);
		}
		m_OverrideDensityLevelWaitingForRemovingAOIOut.Clear();
	}

	private void ApplySingleDensityOverrideCmd(in QueueableOverrideDensityLevelData cmd)
	{
		int mapId = cmd.MapId;
		int worldMapId = cmd.WorldMapId;
		if (m_DensityLevelOverridingData.TryGetValue(mapId, out var value) && value.TryGetValue(worldMapId, out var _))
		{
			RemoveDensityLevelOverrideImmediately(mapId, worldMapId, cmd.Source);
		}
	}

	private void ExecuteOverrideRemoveImmediately()
	{
		for (int i = 0; i < m_OverrideDensityNeed2RemoveImmediately.Count; i++)
		{
			QueueableOverrideDensityLevelData queueableOverrideDensityLevelData = m_OverrideDensityNeed2RemoveImmediately.get_Item(i);
			RemoveDensityLevelOverrideImmediately(queueableOverrideDensityLevelData.MapId, queueableOverrideDensityLevelData.WorldMapId, queueableOverrideDensityLevelData.Source);
		}
		m_OverrideDensityNeed2RemoveImmediately.Clear();
	}

	private void SetAOISId(int aoiSId, ref WorldNpcData npc)
	{
		if (aoiSId == 0)
		{
			aoiSId = -1;
		}
		npc.SetAOISId(aoiSId);
		if (aoiSId == -1)
		{
			m_NpcDataByAOISId.Remove(aoiSId);
		}
		else
		{
			m_NpcDataByAOISId.set_Item(aoiSId, npc);
		}
	}

	public void OnWorldNpcAOIObjectChange(int worldMapId)
	{
		if (m_NpcDataMap.TryGetValue(worldMapId, out var value) && value.Unit != null)
		{
			m_NpcDataByAOISId.Remove(value.AOISId);
			SetAOISId(value.Unit.DefaultAOIContainerId, ref value);
		}
	}

	private bool IsVector3Approximate(Vector3 a, Vector3 b)
	{
		return (a - b).sqrMagnitude < 0.5f;
	}

	public void SetMobileHumanoidNPCMaxLODLv(int lv)
	{
		m_MobileHumanoidNPCMaxLODLv = lv;
	}

	public bool ShouldShowNpcOnMapIcon(int mapId, int worldMapId)
	{
		if (CheckWorldMapNpcCreateNDeleteConditions(mapId, worldMapId))
		{
			return !TaskDeleteWorldControl.IsTaskDeleteNpcHidden(mapId, worldMapId);
		}
		return false;
	}

	private bool CheckWorldMapNpcCreateNDeleteConditions(int mapId, int worldMapId)
	{
		TDWorldmap data = TDWorldmapTable.GetData(worldMapId, mapId);
		if (data == null)
		{
			return false;
		}
		IReadOnlyList<IReadOnlyList<int>> appearCondList = data.AppearCondList;
		IReadOnlyList<IReadOnlyList<int>> disappearCondList = data.DisappearCondList;
		bool num = appearCondList.Count == 0 || ConditionHelper.CheckAllConditions(appearCondList, out var failedIds);
		bool flag = disappearCondList.Count != 0 && ConditionHelper.CheckAllConditions(disappearCondList, out failedIds, defaultValue: false);
		if (num)
		{
			return !flag;
		}
		return false;
	}

	private void RegisterWorldBattleDegradeItems()
	{
		m_degradeItem = AzurPlayCommonDegradeItem.Register("WorldNpcMgr.OnUpdate", Macro.EWorldDegradeSlot.WorldNpcMgr);
	}

	private void UnregisterWorldBattleDegradeItems()
	{
		AzurPlayCommonDegradeItem.Unregister(ref m_degradeItem);
	}

	public void SetGlobalNpcDensityLevelForLua(int originalSettingValue)
	{
		DensityLevelMarkerData.EDensitySettingLevel globalNpcDensityLevel = DensityLevelMarkerData.EDensitySettingLevel.XHigh;
		switch (originalSettingValue)
		{
		case 1:
			globalNpcDensityLevel = DensityLevelMarkerData.EDensitySettingLevel.Low;
			break;
		case 2:
			globalNpcDensityLevel = DensityLevelMarkerData.EDensitySettingLevel.Medium;
			break;
		case 3:
			globalNpcDensityLevel = DensityLevelMarkerData.EDensitySettingLevel.High;
			break;
		case 4:
			globalNpcDensityLevel = DensityLevelMarkerData.EDensitySettingLevel.XHigh;
			break;
		default:
			MJLog.LogError("不支持的密度等级设置界面原始值: [{0}]", originalSettingValue);
			break;
		}
		SetGlobalNpcDensityLevel(globalNpcDensityLevel);
	}

	private void InitForVATNPC()
	{
		if (AppConfigManager.IsMobilePlatform)
		{
			m_UseSimplifiedNpc = s_GMMobileVATDefaultOn;
		}
		ClassManager.Free(ClassManager.Get<VATAnimStateRecyclable>());
	}

	private void DisposeForVATNPC()
	{
		ClearVATNPCInventory();
	}

	private void ReadVATNPCInventory(int mapId)
	{
		if (m_VATNPCInventory == null)
		{
			m_VATNPCInventory = new HashSet<int>(100);
		}
		m_VATNPCInventory.Clear();
		string address = (AppConfigManager.IsMobilePlatform ? "World/VATNPCMobile/vat_npc_inventory.asset" : "World/VATNPC/vat_npc_inventory.asset");
		AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<VATNPCInventory>(address, EAssetOperationModule.World);
		VATNPCInventory asset = assetOperation.GetAsset<VATNPCInventory>();
		for (int i = 0; i < asset.Inventory.Count; i++)
		{
			VATNPCInventory.NPCList nPCList = asset.Inventory.get_Item(i);
			if (nPCList.MapId == mapId)
			{
				for (int j = 0; j < nPCList.NPCWorldMapId.Count; j++)
				{
					m_VATNPCInventory.Add(nPCList.NPCWorldMapId.get_Item(j));
				}
				break;
			}
		}
		assetOperation.Dispose();
	}

	private void ClearVATNPCInventory()
	{
		m_VATNPCInventory?.Clear();
		m_VATNPCInventory = null;
	}

	[BlackList]
	public bool IsVATNPC(int mapId, int worldMapId)
	{
		if (!m_UseSimplifiedNpc)
		{
			return false;
		}
		if (worldMapId == 0)
		{
			return false;
		}
		if (m_VATNPCInventory == null)
		{
			return false;
		}
		TDWorldmap data = TDWorldmapTable.GetData(worldMapId, mapId);
		if (data == null)
		{
			return false;
		}
		TDWorldSpawner data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnerId);
		if (!UseVATKiboNpc)
		{
			if (data2.ObjectType == EWorldObjectType.NpcKiBo)
			{
				return false;
			}
			if (data.aiTree != 14 || data.fsm != 1002)
			{
				return false;
			}
		}
		return m_VATNPCInventory.Contains(worldMapId);
	}

	[BlackList]
	public bool IsSingleSTP(int mapId, int worldMapId, out int stpId)
	{
		stpId = 0;
		if (worldMapId == 0)
		{
			return false;
		}
		TDWorldmap data = TDWorldmapTable.GetData(worldMapId, mapId);
		if (data == null)
		{
			return false;
		}
		if (data.aiTree != 14 || data.fsm != 1002 || data.GetCommonTagList.Count > 1 || data.GetCommonTagList == null || data.GetCommonTagList.Count == 0)
		{
			return false;
		}
		int stpTag = data.GetCommonTagList.get_Item(0);
		if (!AzurWorld.STPMgr.IsTagRelatedSTPSimplifiable(mapId, stpTag, out var stpPos, out stpId))
		{
			return false;
		}
		Vector3 position = data.Position;
		return IsSTPPosApproximate(stpPos, position);
	}

	private bool IsSTPPosApproximate(Vector3 stpPos, Vector3 npcPos)
	{
		return (stpPos - npcPos).sqrMagnitude <= 0.25f;
	}

	[BlackList]
	public static void SetUseSimplifiedNpc(bool use)
	{
		m_UseSimplifiedNpc = use;
	}

	[BlackList]
	public static void SetUseSimplifiedKiBoNpc(bool use)
	{
		UseVATKiboNpc = use;
	}

	[BlackList]
	public static void SetGMMobileVATDefaultOn(bool on)
	{
		s_GMMobileVATDefaultOn = on;
		if (AppConfigManager.IsMobilePlatform)
		{
			m_UseSimplifiedNpc = on;
		}
	}

	[BlackList]
	public void SetChangeVatDisGM(float dis)
	{
		m_changeVATDis = dis;
	}

	[BlackList]
	public void SetVATLodSwitchDisGM(float dis)
	{
		m_VATLodSwitchDis = dis;
	}

	[BlackList]
	public void SetVATLodSwitchMarginGM(float margin)
	{
		m_VATLodSwitchMargin = Mathf.Max(0f, margin);
	}

	[BlackList]
	public void SetVATLodEvaluateIntervalGM(float interval)
	{
		m_VATLodEvaluateInterval = Mathf.Max(0.05f, interval);
	}

	public static void VATNpcLog(string content)
	{
	}
}
