using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.Units.World.Utilities;
using Azur.Gameplay.World.Service;
using Cinemachine;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config.Base;
using Lens.Gameplay.Modules.BigWorld.KiboDuelSimulator;
using Lens.Gameplay.UI;
using Lens.Gameplay.World.Tools;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.Azur;
using UnityEngine.Timeline;

namespace Azur.Gameplay.NestCoop;

public class NestCoopKiboDuelMgr : BasePlay, IKiboDuelMgr, IWorldInstanceCreatedCallback
{
	private Transform m_PosPathRoot;

	private KiBoPosPathMono m_PosPathMono;

	private KiboDuelSceneData m_scene_data = new KiboDuelSceneData();

	private KiBoDuelPosData m_DuelPosData = new KiBoDuelPosData();

	private KiBoSummonAreaCtrl m_summonAreaCtrl = new KiBoSummonAreaCtrl();

	private List<Vector3> m_tempSelfCampVerticesList = new List<Vector3>();

	private List<Vector3> m_tempEnemyCampVerticesList = new List<Vector3>();

	private List<Vector3> m_tempNeutralCampVerticesList = new List<Vector3>();

	private List<List<Vector3>> m_tempBlockVerticesList = new List<List<Vector3>>();

	private Dictionary<int, ECampType> m_GroupCampMap = new Dictionary<int, ECampType>();

	private List<EntityHandle> m_kiBoEntities = new List<EntityHandle>();

	private List<KiBoDuelAreaData> m_neutralAreaList = new List<KiBoDuelAreaData>();

	private Dictionary<int, bool> m_towerCreatedDict = new Dictionary<int, bool>();

	private const string SCENE_EFFECT_MEDIA_PACK_NAME = "pre_level_qibobattle_range_0";

	private EffectPool.EffectHandleRef m_SceneEffect;

	private EffectPool.EffectHandleRef m_SceneEffect_Offset;

	private float m_NeutralAreaLen;

	private KiBoFieldMono m_BornColliderGo;

	private bool m_ShowBornCollider;

	private int m_ThisClamEntityId;

	private int m_KiboBossEntityId;

	private int m_StarLinkTimeLimit;

	private NestCoopNeutralAreaSync m_NeuAreaData;

	private int m_battleFieldEntityId;

	private Dictionary<EKiboDuelOpType, ETransmitType> m_TransmitTypeDict = new Dictionary<EKiboDuelOpType, ETransmitType>
	{
		{
			EKiboDuelOpType.SummonStart,
			ETransmitType.KiBoSummonStart
		},
		{
			EKiboDuelOpType.SummonConfirm,
			ETransmitType.KiBoSummonConfirm
		},
		{
			EKiboDuelOpType.SummonCancel,
			ETransmitType.KiBoSummonCancel
		},
		{
			EKiboDuelOpType.SummonReplace,
			ETransmitType.NestCoopKiBoSummonReplace
		}
	};

	private AzurPlayCommonDegradeItem m_degradeItem;

	private bool m_IsInKiboDuel;

	private int m_CurrentLevel;

	private int m_MapId;

	private bool m_IsPrepareToKiboDuel;

	private int m_ColliderEntityAOIId;

	private bool m_isUseKiBoDuelData;

	private Action<EntityHandle> m_FsmCreateCallback;

	private List<int> m_buffList = new List<int>();

	private List<int> m_npcList = new List<int>();

	private List<int> m_PlayerList = new List<int>();

	private List<long> m_PlayerTempList = new List<long>();

	private Dictionary<ulong, bool> m_NpcLoadDict = new Dictionary<ulong, bool>();

	private Dictionary<ulong, int> m_EntityDict = new Dictionary<ulong, int>();

	private HashSet<ulong> m_ControlObjects = new HashSet<ulong>();

	private Dictionary<ulong, List<int>> m_PlayerCreateEntityDict = new Dictionary<ulong, List<int>>();

	private Dictionary<ulong, List<int>> m_NpcCreateEntityDict = new Dictionary<ulong, List<int>>();

	private static string ENTER_TIME_LINE_PATH_1 = "Timeline/NestCoop/nestcoop_combat_start/pre_nestcoop_combat_start_01.prefab";

	private static string ENTER_TIME_LINE_PATH_2 = "Timeline/NestCoop/nestcoop_combat_start/pre_nestcoop_combat_start_02.prefab";

	private static string LINK_TIME_LINE_PATH_1 = "Timeline/NestCoop/nestcoop_startlink_perform/pre_nestcoop_startlink_perform_01.prefab";

	private static string LINK_TIME_LINE_PATH_2 = "Timeline/NestCoop/nestcoop_startlink_perform/pre_nestcoop_startlink_perform_02.prefab";

	private static string LINK_TIME_LINE_END_PATH_1 = "Timeline/NestCoop/nestcoop_startlink_getkibo/pre_nestcoop_startlink_getkibo_01.prefab";

	private static string LINK_TIME_LINE_END_PATH_2 = "Timeline/NestCoop/nestcoop_startlink_getkibo/pre_nestcoop_startlink_getkibo_01.prefab";

	private GameObject m_timelineObj;

	private AssetOperation m_timelineHandle;

	private Action m_callBack;

	private bool m_isEnter;

	private bool m_isStarLink;

	private bool m_isStarLinkEnd;

	private Transform m_bossFollowNode;

	private Transform m_starLinkLight;

	private Transform[] m_charFollowNode = new Transform[3];

	private CinemachineVirtualCamera m_camera;

	private GameObject m_starLinkTimelineObj;

	private Transform m_starLinkBossFollowNode;

	private Transform[] m_starLinkCharFollowNode = new Transform[3];

	private AliveEntity m_starLinkBossEntity;

	private List<AliveEntity> m_starLinkCharEntity = new List<AliveEntity>();

	private int m_performanceTimerId;

	private AliveEntity m_bossEntity;

	private List<AliveEntity> m_charEntity = new List<AliveEntity>();

	private static List<string> CHAR_NODE_NAME = new List<string> { "char02", "char01", "char03" };

	private static List<string> ANIM_NAME_LIST = new List<string> { "FormationAdmission", "FormationIdle", "Idle" };

	private static float SWITCH_TIME = 2.366667f;

	private static float CALL_BACK_TIME = 3.016667f;

	private static float HIDE_TIME = 0.666667f;

	private float m_timelineTime;

	private bool m_switchAnim;

	private float m_bossRangeInterval = 0.1f;

	private float m_curBossRangeTime;

	private float BOSS_RANGE_SHOW_DIS = 15f;

	private bool m_hideStarLink;

	private static string[] HERO_RANGE_PATH = new string[3] { "Effect/Common/Nestcoop/pre_qibobattle_hero_range_02.prefab", "Effect/Common/Nestcoop/pre_qibobattle_hero_range_04.prefab", "Effect/Common/Nestcoop/pre_qibobattle_hero_range_03.prefab" };

	private static string BOSS_TARGET_RANGE = "Effect/Common/Nestcoop/pre_qibobattle_boss_range.prefab";

	private EffectPool.EffectHandleRef m_bossTargetRangeEffect;

	private List<EffectPool.EffectHandleRef> m_heroTargetRangeEffect;

	private List<EntityHandle> m_heroRangeEntityHandles;

	private AliveEntity m_bossRangeEntity;

	private static EEntityType[] m_kiBoType = new EEntityType[2]
	{
		EEntityType.KiBo,
		EEntityType.KiBoMonster
	};

	public bool enableBirdView;

	public BirdViewCameraTacticsManager m_birdViewTactic;

	private KiBoDuelPlayerUnitAdapter m_playerUnitAdapter;

	private bool m_EnableSummon = true;

	private bool m_EnableSkill = true;

	public bool isStarLinkEnd => m_isStarLinkEnd;

	protected override void OnCreate()
	{
		RegisterWorldBattleDegradeItems();
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnSvrSceneLeave, OnSvrSceneLeave);
		NetManager.AddListener(CSProtoIDType.CSProtoNestCoopKiboSummonSync, OnSummonSync);
		NetManager.AddListener(CSProtoIDType.SCProtoNestCoopCampaignSync, OnNestCoopEnter);
		NetManager.AddListener(CSProtoIDType.SCProtoNestNeutralAreaSync, OnNeutralAreaSync);
		EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.KiBoDuelAreaOccupied, OnNeutralAreaChanged);
		NetManager.RegisterGameConnectEvent(EGameConnectStatus.StartFullReconnect, OnStartFullReconnect);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.EOnOtherPlayerReady, OnOtherPlayerReady);
	}

	protected override void OnDispose()
	{
		UnregisterWorldBattleDegradeItems();
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnSvrSceneLeave, OnSvrSceneLeave);
		NetManager.RemoveListener(CSProtoIDType.CSProtoNestCoopKiboSummonSync, OnSummonSync);
		NetManager.RemoveListener(CSProtoIDType.SCProtoNestCoopCampaignSync, OnNestCoopEnter);
		NetManager.RemoveListener(CSProtoIDType.SCProtoNestNeutralAreaSync, OnNeutralAreaSync);
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.KiBoDuelAreaOccupied, OnNeutralAreaChanged);
		NetManager.UnregisterGameConnectEvent(EGameConnectStatus.StartFullReconnect, OnStartFullReconnect);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.EOnOtherPlayerReady, OnOtherPlayerReady);
	}

	private void OnStartFullReconnect(EGameConnectStatus id, VarList args)
	{
		foreach (KeyValuePair<ulong, List<int>> item in m_PlayerCreateEntityDict)
		{
			if (item.Value == null)
			{
				continue;
			}
			foreach (int item2 in item.Value)
			{
				_ = item2;
			}
		}
		foreach (KeyValuePair<ulong, int> item3 in m_EntityDict)
		{
			EntityManager.RemoveEntityWithEntityId(item3.Value);
		}
		m_EntityDict.Clear();
		m_PlayerCreateEntityDict.Clear();
		m_NpcCreateEntityDict.Clear();
		EntityManager.MainPlayer?.entity?.Transmit(ETransmitType.KiBoClearSummonData, null);
	}

	private void OnNeutralAreaSync(int errorcode, object msgdata)
	{
		if (msgdata is NestCoopNeutralAreaSync neuAreaData)
		{
			m_NeuAreaData = neuAreaData;
			RefreshArea(0);
		}
	}

	private void OnNestCoopEnter(int errorcode, object msgdata)
	{
		SCNestCoopCampaign sCNestCoopCampaign = msgdata as SCNestCoopCampaign;
		m_IsInKiboDuel = true;
		m_MapId = (int)sCNestCoopCampaign.dungeonSceneId;
		m_CurrentLevel = (int)sCNestCoopCampaign.dungeonId;
		TDNestcoopLevel data = TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetData(m_CurrentLevel);
		TDKiboDuelMap data2 = TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetData(m_MapId);
		int prefabID = data2.prefabID;
		InitConfigData(data, data2);
		PrefabManager.Instance.InstantiateAsync($"Config/KiboDuel/pre_pos_path_root_{prefabID}.prefab", EAssetOperationModule.World, OnKiBoDuelRootLoaded, null, AssetLoadPriority.GetPriority("UI_Page_NonConfig"));
		OtherInit();
		KiboDuelAPI.SetKiboDuelMgr(this);
	}

	private void OtherInit()
	{
		if (Application.isMobilePlatform)
		{
			FxPostMobilePass.enable = false;
			return;
		}
		FxPostPCPass.enable = false;
		UberPass.fxPostEnable = false;
	}

	public ETransmitType GetTransmitType(EKiboDuelOpType opType)
	{
		m_TransmitTypeDict.TryGetValue(opType, out var value);
		return value;
	}

	public bool HasSimpleTerrain()
	{
		return false;
	}

	public bool GetSimpleTerrainHeight(Vector3 pos, out float height)
	{
		height = 0f;
		return false;
	}

	private void OnSummonRsp(int errorcode, object msgdata)
	{
		if (errorcode != 0)
		{
			WorldAdapter.ShowFlyMsg(TDErrorCodeTable.GetErrorCodeName(errorcode));
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.NestCoopSummon, VarList.Get() < value: false);
		}
	}

	private void OnSummonSync(int errorcode, object msgdata)
	{
		if (EntityManager.MainPlayer != null && EntityManager.MainPlayer.IsValid() && errorcode != 0)
		{
			NestCoopSummonInfo nestCoopSummonInfo = (NestCoopSummonInfo)msgdata;
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.NestCoopSummon, VarList.Get() < value: false < nestCoopSummonInfo.sourcePetGuid < nestCoopSummonInfo.guid);
		}
	}

	private void OnSvrSceneLeave(EWorldEvent id, VarList args)
	{
	}

	private void OnQuitKiboDuel()
	{
		if (!m_IsInKiboDuel)
		{
			return;
		}
		ClearTimeline();
		EntityManager.RemoveAllBullets();
		foreach (int npc in m_npcList)
		{
			EntityManager.RemoveEntityWithEntityId(npc);
		}
		m_npcList.Clear();
		m_NpcLoadDict.Clear();
		m_IsInKiboDuel = false;
		KiboDuelAPI.SetKiboDuelMgr(null);
		KiboDuelAPI.kiboDuelType = ClientKiboDuelType.None;
		if (m_PosPathRoot != null)
		{
			UnityEngine.Object.Destroy(m_PosPathRoot.gameObject);
			m_PosPathRoot = null;
		}
		if (Application.isMobilePlatform)
		{
			FxPostMobilePass.enable = true;
		}
		else
		{
			FxPostPCPass.enable = true;
			UberPass.fxPostEnable = true;
		}
		m_isUseKiBoDuelData = false;
		m_CurrentLevel = 0;
		m_KiboBossEntityId = 0;
		m_ThisClamEntityId = 0;
		m_buffList.Clear();
		ORCAMoveManager.ClearObstacles();
		OnExitDuelClear();
		DisposePerformanceUpdate();
		StoreManager.GetStore<KiBoDuelStore>().ClearRecordData();
		StoreManager.GetStore<KiBoDuelStore>();
		if (m_ColliderEntityAOIId > 0)
		{
			AzurWorld.AOI.RemoveItem(m_ColliderEntityAOIId);
			m_ColliderEntityAOIId = 0;
		}
		m_PlayerList.Clear();
		m_EntityDict.Clear();
		m_PlayerCreateEntityDict.Clear();
		if (EntityManager.MainPlayer != null && EntityManager.MainPlayer.IsValid())
		{
			EntityManager.MainPlayer.entity.Transmit(ETransmitType.KiboDuelEnd, null);
		}
		AzurWorld.KiboDuelSystemSceneMgr.ExitKiboDuel();
		m_scene_data.Clear();
		m_ShowBornCollider = false;
	}

	private void OnExitDuelClear()
	{
		m_EnableSummon = true;
		m_EnableSkill = true;
		if (m_battleFieldEntityId > 0)
		{
			EntityManager.RemoveEntityWithEntityId(m_battleFieldEntityId);
			m_battleFieldEntityId = 0;
		}
		m_summonAreaCtrl.OnExitKiBoDuel();
		KiBoSummonCancel();
		KiBoSummonClear();
		ClearTower();
		if (enableBirdView)
		{
			SwitchBirdView();
		}
		ORCAMoveManager.ClearAgents();
		EntityManager.ClearAllKiBo();
		ClearAreaEffect();
		m_NeuAreaData = null;
	}

	private void ClearTower()
	{
		foreach (KeyValuePair<int, bool> item in m_towerCreatedDict)
		{
			EntityManager.RemoveEntityWithEntityId(item.Key);
		}
		m_towerCreatedDict.Clear();
	}

	private void ClearAreaEffect()
	{
		for (int i = 0; i < m_neutralAreaList.Count; i++)
		{
			m_neutralAreaList.get_Item(i).ClearEffect();
		}
		if (m_SceneEffect.IsValid())
		{
			EffectManager.FreeEffectHandleRef(m_SceneEffect);
			m_SceneEffect = default;
		}
		if (m_SceneEffect_Offset.IsValid())
		{
			EffectManager.FreeEffectHandleRef(m_SceneEffect_Offset);
			m_SceneEffect_Offset = default;
		}
		m_summonAreaCtrl.OnExitKiBoDuel();
	}

	private void InitConfigData(TDNestcoopLevel td, TDKiboDuelMap mapTd)
	{
		if (!(null == mapTd))
		{
			m_scene_data.Init(td, mapTd);
			TDDungeon data = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(td.id);
			if (null != data)
			{
				m_scene_data.difficulty = data.dungeonGroupOrder;
			}
			m_scene_data.tdDungeon = data;
			m_StarLinkTimeLimit = td.starLinkTimeLimit;
		}
	}

	private void InitSceneData(TDNestcoopLevel td, Transform posPathRoot)
	{
		m_tempSelfCampVerticesList.Clear();
		m_tempEnemyCampVerticesList.Clear();
		m_tempNeutralCampVerticesList.Clear();
		m_tempBlockVerticesList.Clear();
		m_GroupCampMap.Clear();
		for (int i = 0; i < m_neutralAreaList.Count; i++)
		{
			m_neutralAreaList.get_Item(i).ClearEffect();
		}
		m_neutralAreaList.Clear();
		LoadDataFromPrefab(posPathRoot);
		CreateCollider();
	}

	private void CreateCollider()
	{
		if (m_ColliderEntityAOIId <= 0 && !(null == m_scene_data.tdKiboDuelMap))
		{
			TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(m_scene_data.tdKiboDuelMap.collisionID);
			if (!(null == data))
			{
				WorldLoadPriorityUtility.TryGetLoadPriority(0, data.id, isDynamic: true, out var loadPriority);
				AOIBaseInfo baseData = new AOIBaseInfo
				{
					logicType = EAOILogicType.GameObject,
					isAlways = true
				};
				m_ColliderEntityAOIId = AzurWorld.AOI.CreateWorldEntity(baseData, new WorldInstanceCreationData
				{
					spawnerId = data.id,
					pos = GetAreaCenterPos(),
					rot = Quaternion.LookRotation(GetAreaDir()),
					scale = Vector3.one,
					callback = this,
					loadPriority = loadPriority
				});
			}
		}
	}

	void IWorldInstanceCreatedCallback.OnWorldInstanceCreated(IWorldInstance worldInstance)
	{
		OnEntityCreate(worldInstance);
	}

	private void OnEntityCreate(IWorldInstance obj)
	{
		if (obj is WorldInstance worldInstance)
		{
			worldInstance.gameObject.SetLayerWithChildren(10);
			AzurWorld.Instance.SetGameObjectAttachToNode(worldInstance.gameObject, "[Node-AirWall]");
		}
	}

	private void OnKiBoDuelRootLoaded(uint id, GameObject obj)
	{
		if (obj != null)
		{
			if (m_PosPathRoot != null)
			{
				UnityEngine.Object.Destroy(m_PosPathRoot.gameObject);
				m_PosPathRoot = null;
			}
			m_PosPathRoot = obj.transform;
			KiBoPosPathMono posPathMono = ((m_PosPathRoot == null) ? null : m_PosPathRoot.gameObject.GetComponent<KiBoPosPathMono>());
			m_PosPathMono = posPathMono;
			m_BornColliderGo = m_PosPathMono.bornBlock;
			RefreshBornCollider();
			AzurWorld.Instance.SetGameObjectAttachToNode(obj, "[Node-BattleField]");
		}
	}

	private void OnStartDuelInit()
	{
		GameObject gameObject = m_PosPathRoot.gameObject;
		TDNestcoopLevel data = TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetData(m_CurrentLevel);
		if (null == data)
		{
			return;
		}
		if (gameObject != null)
		{
			InitSceneData(data, m_PosPathRoot);
			try
			{
				OnGamePrepare();
			}
			catch (Exception ex)
			{
				MJLog.LogError(ex.ToString());
				throw;
			}
			ORCAMoveManager.AddAirWallObstacle(m_tempSelfCampVerticesList, m_tempEnemyCampVerticesList, m_scene_data.endPosDict.get_Item(ECampType.Blue), m_scene_data.endPosDict.get_Item(ECampType.Red));
			EntityManager.MainPlayer.entity?.Transmit(ETransmitType.KiboDuelStart, null);
		}
		else
		{
			TDKiboDuelMap tDKiboDuelMap = TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetData(m_MapId);
			if (Macro.IsKiboDuelSimulator)
			{
				tDKiboDuelMap = KiboDuelSimulatorManager.instance.kiboDuelTeam.GetMapTd();
			}
			MJLog.LogError("{0} Load Fail", $"Config/KiboDuel/pre_pos_path_root_{tDKiboDuelMap.art}.prefab");
		}
	}

	private void OnGamePrepare()
	{
		CreatBirdViewCamera();
		InitAreaEffect();
	}

	private void LoadDataFromPrefab(Transform posPathRoot)
	{
		KiBoPosPathMono component = posPathRoot.gameObject.GetComponent<KiBoPosPathMono>();
		Vector3 selfCampAreaPos = component.selfCampAreaPos;
		Vector3 enemyCampAreaPos = component.enemyCampAreaPos;
		Vector3 neutralCampAreaPos = component.neutralCampAreaPos;
		m_tempSelfCampVerticesList.AddRange(component.selfCampVerticesList);
		m_tempEnemyCampVerticesList.AddRange(component.enemyCampVerticesList);
		if (component.neutralCampVerticesList != null)
		{
			m_tempNeutralCampVerticesList.AddRange(component.neutralCampVerticesList);
		}
		foreach (KiBoFieldMono blockField in component.blockFields)
		{
			List<Vector3> list = new List<Vector3>();
			list.AddRange(blockField.verticesList);
			m_tempBlockVerticesList.Add(list);
		}
		m_NeutralAreaLen = component.neutralLength;
		List<List<int>> posGroupParam = m_scene_data.tdKiboDuelMap.GetPosGroupParam();
		for (int i = 0; i < posGroupParam.Count; i++)
		{
			ECampType value = (ECampType)posGroupParam.get_Item(i).SafeGetDataSlient(0, 0);
			int key = posGroupParam.get_Item(i).SafeGetDataSlient(1, 0);
			m_GroupCampMap.TryAdd(key, value);
		}
		for (int j = 0; j < posPathRoot.childCount; j++)
		{
			Transform child = posPathRoot.GetChild(j);
			WorldDataPosPath component2 = child.gameObject.GetComponent<WorldDataPosPath>();
			if (!(component2 != null))
			{
				continue;
			}
			ECampType value2 = ECampType.None;
			m_GroupCampMap.TryGetValue(component2.posPathGroup, out value2);
			if (component2.funcType == EWorldPosPathType.Pos)
			{
				if (value2 == ECampType.Blue || value2 == ECampType.Red)
				{
					m_scene_data.endPosDict.TryAdd(value2, child.position);
				}
			}
			else if (component2.funcType == EWorldPosPathType.Path && (value2 == ECampType.Blue || value2 == ECampType.Red))
			{
				if (!m_scene_data.pathDict.ContainsKey(value2))
				{
					m_scene_data.pathDict.Add(value2, new List<PathData>());
				}
				PathData pathData = new PathData();
				pathData.posList = new List<Vector3>();
				for (int k = 0; k < child.childCount; k++)
				{
					Transform child2 = child.GetChild(k);
					pathData.posList.Add(child2.position);
				}
				m_scene_data.pathDict.get_Item(value2).Add(pathData);
			}
		}
		Vector3 dir = m_scene_data.endPosDict.get_Item(ECampType.Red) - m_scene_data.endPosDict.get_Item(ECampType.Blue);
		Vector3 normalized = dir.normalized;
		Vector3 defaultLinePos = component.selfCampAreaPos + normalized * (0.5f * component.selfLength);
		Vector3 frontLinePos = component.neutralCampAreaPos + normalized * (0.5f * component.neutralLength);
		if (m_scene_data.HasNeutualArea() && m_tempNeutralCampVerticesList.Count > 3)
		{
			List<Vector3> tempNeutralCampVerticesList = m_tempNeutralCampVerticesList;
			List<Vector3> tempNeutralCampVerticesList2 = m_tempNeutralCampVerticesList;
			Vector3 vector = m_tempNeutralCampVerticesList.get_Item(3);
			Vector3 vector2 = m_tempNeutralCampVerticesList.get_Item(2);
			Vector3 vector3;
			tempNeutralCampVerticesList.set_Item(2, vector3 = vector);
			tempNeutralCampVerticesList2.set_Item(3, vector3 = vector2);
			m_neutralAreaList.Add(new KiBoDuelAreaData(neutralCampAreaPos, dir, GetScale().z, m_tempNeutralCampVerticesList, m_NeutralAreaLen));
		}
		m_summonAreaCtrl.Init(m_tempBlockVerticesList, m_tempSelfCampVerticesList, selfCampAreaPos, m_tempEnemyCampVerticesList, enemyCampAreaPos, m_scene_data.endPosDict.get_Item(ECampType.Blue), m_scene_data.endPosDict.get_Item(ECampType.Red), GetScale().z, defaultLinePos, frontLinePos);
		m_GroupCampMap.Clear();
		m_summonAreaCtrl.ShowSelfArea();
	}

	private Vector3 GetScale()
	{
		if (null == m_scene_data.tdKiboDuelMap)
		{
			return Vector3.one;
		}
		return m_scene_data.tdKiboDuelMap.GetDuelScale();
	}

	private void OnTowerCreate(EntityHandle entity)
	{
		if (entity != null)
		{
			m_towerCreatedDict.set_Item(entity.entity.data.entityId, true);
		}
	}

	protected override void OnWorldUpdate(float deltaTime)
	{
		if (m_degradeItem.TryGetUpdateDeltaTime(deltaTime, out deltaTime))
		{
			UpdateNeutralArea();
		}
	}

	private void UpdateNeutralArea()
	{
		if (m_NeuAreaData != null)
		{
			for (int i = 0; i < m_neutralAreaList.Count; i++)
			{
				RefreshArea(i);
			}
		}
	}

	private void RefreshArea(int index)
	{
		float num = TDGameExtend.floatVal(TDGameTable.GetData("KIBO_DUEL_OCCUPYING_TIME"));
		KiBoDuelAreaData kiBoDuelAreaData = m_neutralAreaList.SafeGetDataSlient(index);
		if (kiBoDuelAreaData == null || m_NeuAreaData == null)
		{
			return;
		}
		NestCoopNeutralAreaInfo nestCoopNeutralAreaInfo = m_NeuAreaData.areaLists.SafeGetDataSlient(index);
		if (nestCoopNeutralAreaInfo == null)
		{
			return;
		}
		ECampType camp = (ECampType)nestCoopNeutralAreaInfo.camp;
		if (camp == ECampType.None || camp == ECampType.Neutrality)
		{
			return;
		}
		if (nestCoopNeutralAreaInfo.camp == nestCoopNeutralAreaInfo.occupyCamp)
		{
			if (!kiBoDuelAreaData.isOccupied)
			{
				kiBoDuelAreaData.SetPercent(camp, 1.01f);
			}
			return;
		}
		double num2 = TimeUtility.NowMillisecond - (double)nestCoopNeutralAreaInfo.updateTime;
		float num3 = (float)(nestCoopNeutralAreaInfo.blueProgress + (int)num2) / (num * 1000f);
		if (num3 < 1f)
		{
			kiBoDuelAreaData.SetPercent(camp, num3);
		}
	}

	private void OnNeutralAreaChanged(EBattleEvents id, VarList args)
	{
		if (!m_IsInKiboDuel)
		{
			return;
		}
		float num = float.MaxValue;
		KiBoDuelAreaData kiBoDuelAreaData = null;
		bool isSelfOccupy = false;
		foreach (KiBoDuelAreaData neutralArea in m_neutralAreaList)
		{
			if (neutralArea.ownerCamp == KiboDuelDefine.SelfCamp)
			{
				float num2 = Vector3.Distance(neutralArea.centerPos, m_scene_data.endPosDict.get_Item(KiboDuelDefine.SelfCamp));
				if (num2 < num)
				{
					kiBoDuelAreaData = neutralArea;
					num = num2;
				}
				isSelfOccupy = true;
			}
			else if (neutralArea.ownerCamp == KiboDuelDefine.EnemyCamp)
			{
				kiBoDuelAreaData = neutralArea;
				isSelfOccupy = false;
			}
		}
		if (kiBoDuelAreaData != null)
		{
			m_summonAreaCtrl.SetOccupy(kiBoDuelAreaData.centerPos, kiBoDuelAreaData.vertices.ToList(), isSelfOccupy);
		}
		else
		{
			m_summonAreaCtrl.SetOccupy(Vector3.zero, null, isSelfOccupy: true);
		}
	}

	private void InitAreaEffect()
	{
		if (m_SceneEffect.IsValid())
		{
			return;
		}
		for (int i = 0; i < m_neutralAreaList.Count; i++)
		{
			m_neutralAreaList.get_Item(i).InitEffect();
			RefreshArea(i);
		}
		Vector3 scale = GetScale();
		float originSummonAreaLen = (scale.x - m_NeutralAreaLen) / 2f;
		Vector3 dir = GetAreaDir();
		if (!TDMediaPackTable.TryGetVfxPrefab("pre_level_qibobattle_range_0", out var sceneEffectPath))
		{
			return;
		}
		m_SceneEffect = EffectManager.GetEffectHandleRef(sceneEffectPath, Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect e, EffectPool.EffectHandleRef effectRef) =>
		{
			e.ReBindParent(GlobalEffectManager.globalEffectNode.transform);
			e.transform.position = GetAreaCenterPos() + (m_NeutralAreaLen + originSummonAreaLen) / 2f * dir;
			e.transform.rotation = Quaternion.AngleAxis(-90f, Vector3.up) * Quaternion.LookRotation(dir);
			KiboDuelGrid effectGrid = e.gameObject.GetComponent<KiboDuelGrid>();
			effectGrid.InitParts();
			effectGrid.SetOpenDirection(KiboDuelGrid.OpenDirection.Left);
			effectGrid.SetSize(originSummonAreaLen, scale.z);
			m_SceneEffect_Offset = EffectManager.GetEffectHandleRef(sceneEffectPath, Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect effect, EffectPool.EffectHandleRef effectHandleRef) =>
			{
				effect.ReBindParent(GlobalEffectManager.globalEffectNode.transform);
				effect.transform.position = GetAreaCenterPos() - (m_NeutralAreaLen + originSummonAreaLen) / 2f * dir;
				effect.transform.rotation = Quaternion.AngleAxis(-90f, Vector3.up) * Quaternion.LookRotation(-dir);
				effectGrid = effect.gameObject.GetComponent<KiboDuelGrid>();
				effectGrid.InitParts();
				effectGrid.SetOpenDirection(KiboDuelGrid.OpenDirection.Left);
				effectGrid.SetSize(originSummonAreaLen, scale.z);
			});
		});
	}

	private Vector3 GetAreaCenterPos()
	{
		return (m_scene_data.endPosDict.get_Item(ECampType.Blue) + m_scene_data.endPosDict.get_Item(ECampType.Red)) / 2f;
	}

	private Vector3 GetAreaDir(int offset = 1)
	{
		Vector3 result = offset * (m_scene_data.endPosDict.get_Item(ECampType.Red) - m_scene_data.endPosDict.get_Item(ECampType.Blue)).normalized;
		result.y = 0f;
		return result;
	}

	public int GetBossEntityId()
	{
		return m_KiboBossEntityId;
	}

	public bool CheckLoadEnd()
	{
		if ((AzurWorld.NestCoopMgr.GetServerData.GetIsMultiple ? 4 : 3) == 3)
		{
			if ((bool)m_BornColliderGo && m_NpcLoadDict.Count == m_npcList.Count)
			{
				return m_npcList.Count != 0;
			}
			return false;
		}
		return m_BornColliderGo;
	}

	public bool IsInKiBoDuel()
	{
		return IsInKiboDuel();
	}

	private void RegisterWorldBattleDegradeItems()
	{
		m_degradeItem = AzurPlayCommonDegradeItem.Register("NestCoopKiboDuelMgr.OnWorldUpdate", Macro.EWorldDegradeSlot.NestCoopKiboDuelMgr);
	}

	private void UnregisterWorldBattleDegradeItems()
	{
		AzurPlayCommonDegradeItem.Unregister(ref m_degradeItem);
	}

	public void Start(ClientKiboDuelType duelType)
	{
		m_IsInKiboDuel = true;
		KiboDuelAPI.kiboDuelType = duelType;
		OnStartDuelInit();
		InitBattleEffect();
		if (duelType == ClientKiboDuelType.NestCoop_PVE)
		{
			TryShowNpc();
		}
		KiboDuelAPI.SetKiboDuelMgr(this);
	}

	public void CreateBattleFieldEntity(Action<EntityHandle> onCreateFsmCallback)
	{
		if (m_battleFieldEntityId <= 0)
		{
			m_battleFieldEntityId = BattleManager.CreateKiBoFieldEntity(new EntityManager.CreateKiBoFieldData
			{
				path = m_scene_data.GetNestCoopFsmPath(0),
				mode = EntityManager.KiBoBattleMode.CoopPlayerPVE
			}, onCreateFsmCallback);
		}
	}

	public void Quit()
	{
		OnQuitKiboDuel();
	}

	public void OnBattleEnd()
	{
		if (m_ColliderEntityAOIId > 0)
		{
			AzurWorld.AOI.RemoveItem(m_ColliderEntityAOIId);
			m_ColliderEntityAOIId = 0;
		}
		m_PosPathRoot?.gameObject.SetActive(value: false);
		EntityManager.MainPlayer.entity.Transmit(ETransmitType.KiBoSummonCancel, null);
		EntityManager.ClearNestCoopEntity();
		ClearAreaEffect();
	}

	public void RestartDuel()
	{
	}

	public void ShowBornCollider(bool show)
	{
		m_ShowBornCollider = show;
		RefreshBornCollider();
	}

	private void RefreshBornCollider()
	{
		if (!(null == m_BornColliderGo))
		{
			m_BornColliderGo.gameObject.SetActive(m_ShowBornCollider);
		}
	}

	public bool IsInKiboDuel()
	{
		return m_IsInKiboDuel;
	}

	public bool IsUseKiBoDuelData()
	{
		return m_isUseKiBoDuelData;
	}

	public void SetUseKiBoDuelData(bool isUseKiBoDuelData)
	{
		m_isUseKiBoDuelData = isUseKiBoDuelData;
	}

	public int GetCurrentLevel()
	{
		return m_CurrentLevel;
	}

	public void SetCurrentLevelBuff(List<int> buffList)
	{
		m_buffList = buffList;
	}

	public List<int> GetCurrentLevelBuff()
	{
		return m_buffList;
	}

	public List<int> GetPlayerList()
	{
		m_PlayerList.Clear();
		m_PlayerTempList.Clear();
		if (PlayerUnitHelper.GetPlayerTeamHero(ref m_PlayerTempList))
		{
			for (int i = 0; i < m_PlayerTempList.Count; i++)
			{
				EntityHandle aliveEntityByUUID = EntityManager.GetAliveEntityByUUID(PlayerHelper.GetInternalData(m_PlayerTempList.get_Item(i)).heroGuid);
				if (aliveEntityByUUID != null && aliveEntityByUUID.IsValid())
				{
					m_PlayerList.Add(aliveEntityByUUID.entity.data.entityId);
				}
			}
		}
		return m_PlayerList;
	}

	public bool CanSummon()
	{
		return m_EnableSummon;
	}

	public bool CanSkill()
	{
		return m_EnableSkill;
	}

	public int CreateKiboBossEntity(EntityManager.CreateKiBoBossData createData, Action<EntityHandle> callBack)
	{
		m_KiboBossEntityId = EntityManager.CreateKiBoBossEntity(createData, callBack);
		return m_KiboBossEntityId;
	}

	public int CreateDefenseTower(NestTowerData tData, ulong towerUid, ulong sourcePetGuid)
	{
		EntityManager.CreateDefenseTowerData data = default;
		data.uid = towerUid;
		data.sourcePetGuid = tData.guid;
		data.configID = tData.cfgId;
		data.campType = (ECampType)tData.camp;
		data.position = tData.pos;
		data.rotation = Quaternion.Euler(new Vector3(0f, tData.angle, 0f));
		data.level = tData.angle;
		data.towerData = new InjectData.PetData();
		data.towerData.petId = tData.cfgId;
		data.towerData.level = m_scene_data.GetRecommondLevel();
		data.playerNetworkState = GetNetWorkState(towerUid);
		return EntityManager.CreateDefenseTowerEntity(data, OnTowerCreate);
	}

	public int CreateTower(NestTowerData tData, ulong towerUid, ulong sourcePetGuid)
	{
		EntityManager.CreateBaseTowerData data = default;
		data.uid = towerUid;
		data.sourcePetGuid = tData.guid;
		data.configID = tData.cfgId;
		data.campType = (ECampType)tData.camp;
		data.position = tData.pos;
		data.rotation = Quaternion.Euler(new Vector3(0f, tData.angle, 0f));
		data.level = tData.level;
		data.towerData = new InjectData.PetData();
		data.towerData.petId = tData.cfgId;
		data.towerData.level = m_scene_data.GetRecommondLevel();
		data.towerGroupId = 1;
		data.playerNetworkState = GetNetWorkState(towerUid);
		m_ThisClamEntityId = EntityManager.CreateBaseTowerEntity(data, OnTowerCreate);
		return m_ThisClamEntityId;
	}

	private void TryShowNpc()
	{
		Quaternion rotation = Quaternion.LookRotation(GetAreaDir());
		for (int i = 0; i < m_npcList.Count; i++)
		{
			EntityHandle aliveEntity = EntityManager.GetAliveEntity(m_npcList.get_Item(i));
			if (aliveEntity != null && aliveEntity.IsValid())
			{
				AzurWorld.visbleMgr.SetEntityVisible(show: true, m_npcList.get_Item(i), EEntityHideSource.DungeonPreloadHide);
				aliveEntity.GetEntity<KiBoAIFriendEntity>().data.SetRotation(rotation);
			}
		}
	}

	public void CreateNpc()
	{
		Dictionary<ulong, CNestCoopNpcInfo> nestCoopNpcInfos = StoreManager.GetStore<KiBoDuelStore>().nestCoopNpcInfos;
		AzurWorld.playerMgr.myPlayerData.mapData.GetPlayerPosition();
		int num = 1;
		m_npcList.Clear();
		m_NpcLoadDict.Clear();
		foreach (CNestCoopNpcInfo value in nestCoopNpcInfos.Values)
		{
			if (value.npc_guid != 0L)
			{
				Vector3 pos = m_PosPathMono.borthPosList.SafeGetDataSlient(num++);
				EntityManager.KiBoAIFriendInfo kiBoAIFriendInfo = new EntityManager.KiBoAIFriendInfo
				{
					campType = ECampType.Blue,
					pos = pos,
					uid = value.npc_guid
				};
				m_NpcLoadDict.set_Item(value.npc_guid, false);
				kiBoAIFriendInfo.configID = (int)value.npc_id;
				kiBoAIFriendInfo.playerNetworkState = EPlayerNetworkState.LocalControlled;
				int num2 = EntityManager.CreateKiBoAIFriendEntity(kiBoAIFriendInfo, BindHeroRangeEffect);
				AzurWorld.visbleMgr.SetEntityVisible(show: false, num2, EEntityHideSource.DungeonPreloadHide);
				m_npcList.Add(num2);
			}
		}
		if (!AzurWorld.NestCoopMgr.GetServerData.GetIsMultiple && m_npcList.Count == 0)
		{
			MJLog.LogError("[ProxyPrepareTask][NestCoop] PVE 缺少有效 NPC 数据，服务器数量:{0}，无法完成预加载", nestCoopNpcInfos.Count, ELogModule.NestCoop);
		}
	}

	public List<int> GetNpcHeroIdList()
	{
		return m_npcList;
	}

	public void StartUICountDown()
	{
		WorldAdapter.StartKiboDuelCountDown();
	}

	public void PreloadAllKibo()
	{
	}

	public void EndKiboDuel(bool isSelf)
	{
	}

	public KiboDuelSceneData GetMapData()
	{
		return m_scene_data;
	}

	public bool IsPosValid()
	{
		if (EntityManager.MainPlayer == null || !EntityManager.MainPlayer.IsValid())
		{
			return false;
		}
		EntityManager.MainPlayer.entity.Transmit(ETransmitType.KiBoGetSummonPosData, m_DuelPosData);
		return m_DuelPosData.isPosValid;
	}

	public bool IsInSelfSummonArea(Vector3 pos, float colliderParm, bool isGlobal)
	{
		return IsInSummonArea(KiboDuelDefine.SelfCamp, pos, colliderParm, isGlobal);
	}

	public bool IsInSummonArea(ECampType campType, Vector3 pos, float colliderParm = 0f, bool isGlobal = false)
	{
		if (m_summonAreaCtrl.IsInSummonArea(campType, pos, colliderParm, isGlobal))
		{
			return !m_summonAreaCtrl.IsInBlockArea(pos);
		}
		return false;
	}

	public void GetSummonAreaLinePosList(ECampType campType, List<Vector3> linePosList)
	{
		if (linePosList != null)
		{
			linePosList.Clear();
			if (campType == KiboDuelDefine.SelfCamp)
			{
				m_summonAreaCtrl.GetSelfForwardLinePosList(linePosList);
			}
			else if (campType == KiboDuelDefine.EnemyCamp)
			{
				m_summonAreaCtrl.GetEnemyForwardLinePosList(linePosList);
			}
		}
	}

	public void GmOccupyNeutralArea(ECampType camp = ECampType.Blue)
	{
		for (int i = 0; i < m_neutralAreaList.Count; i++)
		{
			m_neutralAreaList.get_Item(i).AddPercent(camp, 1f);
		}
	}

	public void ShowNeutralAreaHud(bool isShow)
	{
		for (int i = 0; i < m_neutralAreaList.Count; i++)
		{
			int progressBarHudUuid = m_neutralAreaList.get_Item(i).GetProgressBarHudUuid();
			AzurWorld.HUDMgr.SetVisible(progressBarHudUuid, isShow);
		}
	}

	public int GetStarLinkTimeLimit()
	{
		return m_StarLinkTimeLimit;
	}

	public void ClearBattleFSM()
	{
		if (m_battleFieldEntityId > 0)
		{
			EntityManager.RemoveEntityWithEntityId(m_battleFieldEntityId);
			m_battleFieldEntityId = 0;
		}
	}

	public IReadOnlyDictionary<ulong, List<int>> GetAllPlayerPetDict()
	{
		foreach (KeyValuePair<ulong, List<int>> item in m_PlayerCreateEntityDict)
		{
			if (item.Value == null)
			{
				continue;
			}
			foreach (int item2 in item.Value)
			{
				_ = item2;
			}
		}
		return m_PlayerCreateEntityDict;
	}

	public IReadOnlyDictionary<ulong, List<int>> GetAllNpcPetDict()
	{
		return m_NpcCreateEntityDict;
	}

	private void SetControlData(ulong uuid, bool isAdd)
	{
		if (isAdd)
		{
			m_ControlObjects.Add(uuid);
		}
		else
		{
			m_ControlObjects.Remove(uuid);
		}
		EntityHandle aliveEntityByUUID = EntityManager.GetAliveEntityByUUID(uuid);
		if (aliveEntityByUUID != null && aliveEntityByUUID.IsValid())
		{
			AliveEntity entity = aliveEntityByUUID.GetEntity<AliveEntity>();
			entity.data.SetPlayerNetworkState(GetNetWorkState(uuid));
			if (isAdd)
			{
				(entity as KiBoVersusBaseEntity)?.FallbackExitEntryState();
			}
		}
	}

	private bool IsObjectControl(ulong entityGuid)
	{
		if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.NestCoop_PVE || KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboDuel_PVE)
		{
			return true;
		}
		if (AzurWorld.Instance.IsMulitPlayerOnlineMode)
		{
			return m_ControlObjects.Contains(entityGuid);
		}
		return true;
	}

	public EPlayerNetworkState GetNetWorkState(ulong entityGuid)
	{
		if (!IsObjectControl(entityGuid))
		{
			return EPlayerNetworkState.RemoteControlled;
		}
		return EPlayerNetworkState.LocalControlled;
	}

	public void HandleOwnerControl(MultipleAoiRecord dt, bool isAdd, ulong agentUid)
	{
		ulong entityGuid = dt.entityGuid;
		SetControlData(entityGuid, isAdd);
		if (m_EntityDict.TryGetValue(entityGuid, out var value))
		{
			EntityHandle entity = EntityManager.GetEntity(value);
			if (entity != null && entity.IsValid())
			{
				EPlayerNetworkState netWorkState = GetNetWorkState(entityGuid);
				entity.GetEntity<AliveEntity>().data.SetPlayerNetworkState(netWorkState);
			}
		}
		else
		{
			MJLog.LogError("[NESTCOOP][KIBODUEL_DEBUG][{0}] unfind in m_EntityDict  call: HandleOwnerControl isAdd:{1} agentUid:{2}", entityGuid, isAdd, agentUid, ELogModule.NestCoop);
		}
	}

	public bool OnObjAppear(ObjAppearData obj)
	{
		if (obj == null)
		{
			return false;
		}
		ObjAppearIndexData objAppearIndexData = obj.objDatas.SafeGetDataSlient(0);
		if (objAppearIndexData == null)
		{
			return false;
		}
		KiBoDuelStore store = StoreManager.GetStore<KiBoDuelStore>();
		switch (obj.objType)
		{
		case FightObjType.FOKiboDuelPet:
		{
			ulong sourcePetGuid = objAppearIndexData.cliBattleData.petBaseData.sourcePetGuid;
			Dictionary<ulong, Lens.Gameplay.UI.PetData> allPetsByPlayerId = store.GetAllPetsByPlayerId(AzurWorld.playerMgr.myPlayerId);
			ulong unitId2 = objAppearIndexData.cliBattleData.unitId;
			Vector3 pos = objAppearIndexData.cliBattleData.fobjBaseData.moveInfo.pos.ToClientPos();
			int value3 = 0;
			if (allPetsByPlayerId.ContainsKey(sourcePetGuid))
			{
				KiBoSummonData kiBoSummonData = ClassManager.Get<KiBoSummonData>();
				kiBoSummonData.kiBoGuid = sourcePetGuid;
				kiBoSummonData.kiboEntityGuid = unitId2;
				kiBoSummonData.pos = pos;
				kiBoSummonData.rot = objAppearIndexData.cliBattleData.fobjBaseData.moveInfo.angle;
				kiBoSummonData.skinId = (int)objAppearIndexData.cliBattleData.petBaseData.skinId;
				EntityManager.MainPlayer.entity.Transmit(ETransmitType.NestCoopKiBoSummonConfirm, kiBoSummonData);
				value3 = kiBoSummonData.entityId;
				ClassManager.Free(kiBoSummonData);
			}
			else
			{
				Quaternion rot = Quaternion.Euler(new Vector3(0f, objAppearIndexData.cliBattleData.fobjBaseData.moveInfo.angle, 0f));
				if (m_EntityDict.TryGetValue(unitId2, out value3))
				{
					MJLog.LogError("[NESTCOOP][KIBODUEL_DEBUG][{0}] is already exist", unitId2, ELogModule.NestCoop);
					EntityManager.RemoveEntityWithEntityId(value3);
				}
				Lens.Gameplay.UI.PetData nestPet = store.GetNestPet(sourcePetGuid);
				value3 = EntityManager.CreateNestCoopKiBoEntityTaskByServer(unitId2, sourcePetGuid, pos, rot, nestPet.lv, OnOtherKiboCreate);
			}
			m_EntityDict.set_Item(unitId2, value3);
			bool flag = store.IsPlayerSummon(sourcePetGuid, out var playerGuid);
			ulong key = playerGuid;
			if (flag)
			{
				if (!m_PlayerCreateEntityDict.TryGetValue(key, out var value4))
				{
					value4 = new List<int>();
					m_PlayerCreateEntityDict.set_Item(key, value4);
				}
				if (value3 != 0 && !value4.Contains(value3))
				{
					value4.Add(value3);
				}
			}
			else
			{
				if (!store.IsNpcSummon(sourcePetGuid, out var npcGuid))
				{
					MJLog.LogError("[NESTCOOP][KIBO_DUEL][{0}] is not a player or npc pet", sourcePetGuid, ELogModule.NestCoop);
					return true;
				}
				key = npcGuid;
				if (!m_NpcCreateEntityDict.TryGetValue(key, out var value5))
				{
					value5 = new List<int>();
					m_NpcCreateEntityDict.set_Item(key, value5);
				}
				if (value3 != 0 && !value5.Contains(value3))
				{
					value5.Add(value3);
				}
			}
			return true;
		}
		case FightObjType.FOKiboDuelTower:
		{
			if (store.nestTowerDataDict.TryGetValue(objAppearIndexData.cliBattleData.petBaseData.sourcePetGuid, out var value6))
			{
				ulong unitId3 = objAppearIndexData.cliBattleData.unitId;
				int value7 = CreateDefenseTower(value6, unitId3, objAppearIndexData.cliBattleData.petBaseData.sourcePetGuid);
				m_EntityDict.set_Item(unitId3, value7);
			}
			return true;
		}
		case FightObjType.FOKiboDuelThisClam:
		{
			if (store.nestTowerDataDict.TryGetValue(objAppearIndexData.cliBattleData.petBaseData.sourcePetGuid, out var value))
			{
				ulong unitId = objAppearIndexData.cliBattleData.unitId;
				int value2 = CreateTower(value, unitId, objAppearIndexData.cliBattleData.petBaseData.sourcePetGuid);
				m_EntityDict.set_Item(unitId, value2);
			}
			return true;
		}
		default:
			return false;
		}
	}

	public bool OnObjDisappear(MultipleAoiRecord record)
	{
		if (record == null)
		{
			return false;
		}
		KiBoDuelStore store = StoreManager.GetStore<KiBoDuelStore>();
		FightObjType objType = record.objType;
		if ((uint)(objType - 20) <= 2u)
		{
			bool result = false;
			if (m_EntityDict.Remove(record.entityGuid, out var value))
			{
				result = true;
				EntityManager.RemoveEntityWithEntityId(value);
			}
			if (record.objType != FightObjType.FOKiboDuelPet)
			{
				return result;
			}
			if (store.IsPlayerSummon(record.srcGuid, out var _))
			{
				KiBoSummonReplace kiBoSummonReplace = new KiBoSummonReplace();
				kiBoSummonReplace.srcGuid = record.srcGuid;
				EntityManager.MainPlayer.entity.Transmit(ETransmitType.NestCoopDestroyKibo, kiBoSummonReplace);
				using Dictionary<ulong, List<int>>.Enumerator enumerator = m_PlayerCreateEntityDict.GetEnumerator();
				while (enumerator.MoveNext() && !enumerator.Current.Value.Remove(value))
				{
				}
			}
			else
			{
				if (!store.IsNpcSummon(record.srcGuid, out var npcGuid))
				{
					return true;
				}
				if (m_NpcCreateEntityDict.TryGetValue(npcGuid, out var value2))
				{
					value2.Remove(value);
				}
			}
			return true;
		}
		return false;
	}

	private void OnOtherKiboCreate(EntityHandle obj)
	{
		if (EntityManager.MainPlayer != null && EntityManager.MainPlayer.IsValid())
		{
			bool flag = StoreManager.GetStore<KiBoDuelStore>().IsNpcSummon(obj.GetEntity<KiBoEntity>().data.source_pet_guid, out var _);
			KiBoSummonOtherData kiBoSummonOtherData = new KiBoSummonOtherData();
			kiBoSummonOtherData.kiBoEntity = obj;
			kiBoSummonOtherData.petCfgId = obj.entity.data.configId;
			kiBoSummonOtherData.srcType = (flag ? EKiboSummonSrcType.NpcSummon : EKiboSummonSrcType.NetSummon);
			EntityManager.MainPlayer.entity.Transmit(ETransmitType.NestCoopOnKiboBorn, kiBoSummonOtherData);
		}
	}

	private void StartPerformanceUpdate()
	{
		if (m_performanceTimerId == 0)
		{
			m_performanceTimerId = TimerMgr.instance.Repeat(UpdateTimeline, 0f);
		}
	}

	private void DisposePerformanceUpdate()
	{
		if (m_performanceTimerId != 0)
		{
			TimerMgr.instance.Stop(m_performanceTimerId);
			m_performanceTimerId = 0;
		}
	}

	public void StartEnterTimeline(EntityHandle bossHandle, Action cb = null)
	{
		ClearTimeline();
		StartPerformanceUpdate();
		m_bossEntity = bossHandle.GetEntity<AliveEntity>();
		TDNestcoopLevel data = TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetData(m_CurrentLevel);
		string address = ((m_bossEntity as KiBoBossEntity).config.moveType.Contains(2) ? ENTER_TIME_LINE_PATH_2 : ENTER_TIME_LINE_PATH_1);
		m_timelineHandle = AssetManager.Instance.LoadAssetSync<GameObject>(address, EAssetOperationModule.Battle);
		m_callBack = cb;
		StartBossEmote(data.introKiboEmotion.get_Item(0));
		if (m_timelineHandle.Success)
		{
			GameObject asset = m_timelineHandle.GetAsset<GameObject>();
			m_timelineObj = AzurAssets.Instantiate(asset, isAsync: false).Result;
			m_timelineObj.SetActive(value: false);
			PlayableDirector componentInChildren = m_timelineObj.GetComponentInChildren<PlayableDirector>();
			if (componentInChildren != null && componentInChildren.playableAsset != null)
			{
				componentInChildren.stopped += EnterTimelineEnd;
				TimelineAsset timelineAsset = componentInChildren.playableAsset as TimelineAsset;
				if (timelineAsset != null)
				{
					foreach (TrackAsset outputTrack in timelineAsset.GetOutputTracks())
					{
						UnityEngine.Object genericBinding = componentInChildren.GetGenericBinding(outputTrack);
						if (genericBinding != null && genericBinding is Animator animator)
						{
							if (animator.transform.parent.name == "kibo")
							{
								m_bossFollowNode = animator.transform.parent;
								animator.gameObject.SetActive(value: false);
								outputTrack.muted = true;
								m_bossEntity.Play("Engage_Idle");
							}
							if (animator.transform.name == "Cam_Grp_Top")
							{
								animator.transform.parent.localPosition = new Vector3(data.introCameraShift.get_Item(0), data.introCameraShift.get_Item(1), data.introCameraShift.get_Item(2));
							}
						}
						if (CameraManager.GetMainCameraBrain() != null && outputTrack is CinemachineTrack)
						{
							componentInChildren.SetGenericBinding(outputTrack, CameraManager.GetMainCameraBrain());
						}
					}
					m_timelineObj.transform.rotation = m_timelineObj.transform.rotation * Quaternion.Inverse(m_bossFollowNode.transform.rotation) * m_bossEntity.transform.rotation;
					m_timelineObj.transform.position = m_timelineObj.transform.position + m_bossEntity.transform.position - m_bossFollowNode.position;
				}
			}
			m_camera = m_timelineObj.GetComponentInChildren<CinemachineVirtualCamera>();
			m_timelineObj.SetActive(value: true);
			m_isEnter = true;
		}
		else
		{
			ResetBossEmote();
			ClearTimeline();
		}
	}

	public void UpdateStarLinkTimelineHero(List<EntityHandle> heroHandle, EntityHandle bossHandle)
	{
		if (!m_isStarLink)
		{
			return;
		}
		if (!m_isStarLinkEnd)
		{
			m_charEntity.Clear();
			m_bossEntity = bossHandle.GetEntity<AliveEntity>();
		}
		m_starLinkBossEntity = bossHandle.GetEntity<AliveEntity>();
		m_starLinkCharEntity.Clear();
		foreach (EntityHandle item in new List<EntityHandle>
		{
			heroHandle.get_Item(1),
			heroHandle.get_Item(0),
			heroHandle.get_Item(2)
		})
		{
			AliveEntity aliveEntity = item?.GetEntity<AliveEntity>();
			if (aliveEntity != null && aliveEntity.IsValid())
			{
				m_starLinkCharEntity.Add(aliveEntity);
				if (!m_isStarLinkEnd)
				{
					m_charEntity.Add(aliveEntity);
				}
			}
		}
	}

	public void StartStarLinkTimeline(List<EntityHandle> heroHandle, EntityHandle bossHandle, Action cb = null)
	{
		ClearTimeline();
		StartPerformanceUpdate();
		m_bossEntity = bossHandle.GetEntity<AliveEntity>();
		m_starLinkBossEntity = m_bossEntity;
		TDNestcoopLevel data = TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetData(m_CurrentLevel);
		string address = ((data.starlinkKiboCamera == 2) ? LINK_TIME_LINE_PATH_2 : LINK_TIME_LINE_PATH_1);
		m_timelineHandle = AssetManager.Instance.LoadAssetSync<GameObject>(address, EAssetOperationModule.Battle);
		m_callBack = cb;
		foreach (EntityHandle item in new List<EntityHandle>
		{
			heroHandle.get_Item(1),
			heroHandle.get_Item(0),
			heroHandle.get_Item(2)
		})
		{
			if (item != null && item.IsValid())
			{
				m_charEntity.Add(item.GetEntity<AliveEntity>());
				m_starLinkCharEntity.Add(item.GetEntity<AliveEntity>());
			}
		}
		StartBossEmote(data.starlinkKiboEmotion);
		if (m_timelineHandle.Success)
		{
			GameObject asset = m_timelineHandle.GetAsset<GameObject>();
			m_timelineObj = AzurAssets.Instantiate(asset, isAsync: false).Result;
			m_timelineObj.SetActive(value: false);
			m_starLinkTimelineObj = m_timelineObj;
			PlayableDirector componentInChildren = m_timelineObj.GetComponentInChildren<PlayableDirector>();
			if (componentInChildren != null && componentInChildren.playableAsset != null)
			{
				componentInChildren.stopped += StarLinkTimelineEnd;
				TimelineAsset timelineAsset = componentInChildren.playableAsset as TimelineAsset;
				if (timelineAsset != null)
				{
					foreach (TrackAsset outputTrack in timelineAsset.GetOutputTracks())
					{
						UnityEngine.Object genericBinding = componentInChildren.GetGenericBinding(outputTrack);
						if (genericBinding != null && genericBinding is Animator animator)
						{
							if (animator.transform.parent.name == "kibo")
							{
								m_bossFollowNode = animator.transform.parent;
								m_starLinkBossFollowNode = m_bossFollowNode;
								animator.gameObject.SetActive(value: false);
								outputTrack.muted = true;
								m_bossEntity.Play(data.starlinkKiboAction);
								m_bossEntity.data.animator.lockState = true;
							}
							if (animator.transform.name == "MainLight_Timeline")
							{
								m_starLinkLight = animator.transform;
								m_starLinkLight.gameObject.SetActive(value: true);
							}
							int num = CHAR_NODE_NAME.IndexOf(animator.transform.parent.name);
							if (num >= 0)
							{
								animator.gameObject.SetActive(value: false);
								if (num < m_charEntity.Count)
								{
									m_charFollowNode[num] = animator.transform.parent;
									m_starLinkCharFollowNode[num] = m_charFollowNode[num];
									outputTrack.muted = true;
									if (num == 0)
									{
										m_charEntity.get_Item(num).Play(ANIM_NAME_LIST.get_Item(0));
									}
									else
									{
										m_charEntity.get_Item(num).Play(ANIM_NAME_LIST.get_Item(1));
									}
								}
							}
						}
						_ = CameraManager.GetMainCameraBrain() != null;
					}
					TDWorldPosPath data2 = TDWorldPosPathTable.GetData(m_scene_data.prefabId, KiboDuelAPI.GetMapData().group, KiboDuelAPI.GetMapData().index);
					if (data2 != null)
					{
						m_bossEntity.transform.position = data2.posPoint.ToVec3();
						m_bossEntity.transform.rotation = Quaternion.Euler(data2.posRot.ToVec3());
					}
					m_timelineObj.transform.rotation = m_timelineObj.transform.rotation * Quaternion.Inverse(m_bossFollowNode.transform.rotation) * m_bossEntity.transform.rotation;
					m_timelineObj.transform.position += m_bossEntity.transform.position - m_bossFollowNode.position;
				}
			}
			m_camera = m_timelineObj.GetComponentInChildren<CinemachineVirtualCamera>();
			m_timelineObj.SetActive(value: true);
			m_isStarLink = true;
			m_timelineTime = 0f;
			m_switchAnim = false;
		}
		else
		{
			ResetBossEmote();
			ClearTimeline();
		}
	}

	public void StartStarLinkEndTimeline(EntityHandle heroHandle, EntityHandle petHandle, Action cb = null)
	{
		ClearTimeline(remainStarLink: true);
		StartPerformanceUpdate();
		m_bossEntity = petHandle.GetEntity<AliveEntity>();
		m_bossEntity.SetVisible(visible: false);
		string lINK_TIME_LINE_END_PATH_ = LINK_TIME_LINE_END_PATH_1;
		m_timelineHandle = AssetManager.Instance.LoadAssetSync<GameObject>(lINK_TIME_LINE_END_PATH_, EAssetOperationModule.Battle);
		m_callBack = cb;
		m_charEntity.Add(heroHandle.GetEntity<AliveEntity>());
		if (m_timelineHandle.Success)
		{
			GameObject asset = m_timelineHandle.GetAsset<GameObject>();
			m_timelineObj = AzurAssets.Instantiate(asset, isAsync: false).Result;
			m_timelineObj.SetActive(value: false);
			PlayableDirector componentInChildren = m_timelineObj.GetComponentInChildren<PlayableDirector>();
			if (componentInChildren != null && componentInChildren.playableAsset != null)
			{
				componentInChildren.stopped += OnTimelineEndCallBack;
				TimelineAsset timelineAsset = componentInChildren.playableAsset as TimelineAsset;
				if (timelineAsset != null)
				{
					foreach (TrackAsset outputTrack in timelineAsset.GetOutputTracks())
					{
						UnityEngine.Object genericBinding = componentInChildren.GetGenericBinding(outputTrack);
						if (genericBinding != null && genericBinding is Animator animator)
						{
							if (animator.transform.name == "kibo")
							{
								m_bossFollowNode = animator.transform;
							}
							else if (animator.transform.name == CHAR_NODE_NAME.get_Item(1))
							{
								m_charFollowNode[0] = animator.transform;
								HeroEntity heroEntity = m_charEntity.get_Item(0) as HeroEntity;
								m_charEntity.get_Item(0).Play(heroEntity.data.heroConfig.nestcoopSuccessAction);
							}
						}
						if (CameraManager.GetMainCameraBrain() != null && outputTrack is CinemachineTrack)
						{
							componentInChildren.SetGenericBinding(outputTrack, CameraManager.GetMainCameraBrain());
						}
					}
					m_timelineObj.transform.rotation = m_timelineObj.transform.rotation * Quaternion.Inverse(m_charFollowNode[0].transform.rotation) * m_charEntity.get_Item(0).transform.rotation;
					m_timelineObj.transform.position += m_charEntity.get_Item(0).transform.position - m_charFollowNode[0].position;
				}
			}
			m_camera = m_timelineObj.GetComponentInChildren<CinemachineVirtualCamera>();
			m_timelineTime = 0f;
			m_timelineObj.SetActive(value: true);
			m_starLinkLight?.gameObject.SetActive(value: false);
			m_hideStarLink = true;
			m_isStarLinkEnd = true;
		}
		else
		{
			ClearTimeline(remainStarLink: true);
		}
	}

	private void UpdateTimeline(float deltaTime)
	{
		UpdateBossRange(deltaTime);
		UpdateHeroRange();
		if ((!m_isEnter && !m_isStarLink && !m_isStarLinkEnd) || m_timelineObj == null || !m_bossEntity.IsValid())
		{
			return;
		}
		m_bossEntity.transform.position = m_bossFollowNode.transform.position;
		m_bossEntity.transform.rotation = m_bossFollowNode.transform.rotation;
		if (m_isEnter)
		{
			return;
		}
		if (m_isStarLinkEnd)
		{
			for (int i = 0; i < m_charEntity.Count; i++)
			{
				AliveEntity aliveEntity = m_charEntity.get_Item(i);
				if (aliveEntity != null && aliveEntity.IsValid())
				{
					aliveEntity.transform.position = m_charFollowNode[i].transform.position;
					aliveEntity.transform.rotation = m_charFollowNode[i].transform.rotation;
				}
			}
			m_timelineTime += deltaTime;
			if (m_timelineTime > HIDE_TIME && deltaTime != 0f)
			{
				m_bossEntity.SetVisible(visible: true);
				TDNestcoopLevel data = TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetData(m_CurrentLevel);
				m_bossEntity.Play(data.starlinkSuccesKiboAction);
				m_bossEntity.data.animator.lockState = true;
			}
		}
		else
		{
			if (!m_isStarLink)
			{
				return;
			}
			m_timelineTime += deltaTime;
			bool flag = false;
			if (!m_switchAnim && m_timelineTime > SWITCH_TIME)
			{
				m_switchAnim = true;
				flag = true;
			}
			for (int j = 0; j < m_charEntity.Count; j++)
			{
				AliveEntity aliveEntity2 = m_charEntity.get_Item(j);
				if (aliveEntity2 != null && aliveEntity2.IsValid())
				{
					aliveEntity2.transform.position = m_charFollowNode[j].transform.position;
					aliveEntity2.transform.rotation = m_charFollowNode[j].transform.rotation;
					if (flag)
					{
						aliveEntity2.Play(ANIM_NAME_LIST.get_Item(2));
					}
				}
			}
			if (m_timelineTime > CALL_BACK_TIME && m_callBack != null && deltaTime != 0f)
			{
				m_callBack?.Invoke();
				m_callBack = null;
			}
		}
	}

	private void StartBossEmote(int emoteIndex)
	{
		if (m_bossEntity != null && m_bossEntity.IsValid())
		{
			KiboExpression kiboExpression = m_bossEntity.model.Get<KiboExpression>();
			if (!(kiboExpression == null))
			{
				kiboExpression.SetEyeAndMouth(emoteIndex, KiboExpression.EEmoteLayer.High);
			}
		}
	}

	private void ResetBossEmote()
	{
		if (m_bossEntity != null && m_bossEntity.IsValid())
		{
			KiboExpression kiboExpression = m_bossEntity.model.Get<KiboExpression>();
			if (!(kiboExpression == null))
			{
				kiboExpression.RemoveEyeAndMouthLayer(KiboExpression.EEmoteLayer.High);
			}
		}
	}

	private void EnterTimelineEnd(PlayableDirector director)
	{
		OnTimelineEnd();
		ClearTimeline();
	}

	private void StarLinkTimelineEnd(PlayableDirector director)
	{
		OnTimelineEnd();
	}

	private void OnTimelineEndCallBack(PlayableDirector director)
	{
		OnTimelineEnd();
	}

	public void StarLinkEndTimelineEnd()
	{
		ClearTimeline(remainStarLink: true);
		m_isStarLinkEnd = false;
		if (m_isStarLink)
		{
			m_timelineObj = m_starLinkTimelineObj;
			m_bossFollowNode = m_starLinkBossFollowNode;
			m_starLinkBossEntity.model.gameObject.SetActive(value: true);
			m_bossEntity = m_starLinkBossEntity;
			StartBossEmote(TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetData(m_CurrentLevel).starlinkKiboEmotion);
			for (int i = 0; i < m_starLinkCharFollowNode.Length; i++)
			{
				m_charFollowNode[i] = m_starLinkCharFollowNode[i];
			}
			m_charEntity.Clear();
			for (int j = 0; j < m_starLinkCharEntity.Count; j++)
			{
				m_charEntity.Add(m_starLinkCharEntity.get_Item(j));
			}
			if (!m_hideStarLink && m_isStarLink)
			{
				m_starLinkLight?.gameObject.SetActive(value: false);
				m_hideStarLink = true;
			}
			UpdateTimeline(0f);
		}
	}

	public void StarLinkShowUiEnd()
	{
		if (m_hideStarLink && m_isStarLink)
		{
			m_starLinkLight?.gameObject.SetActive(value: true);
			m_hideStarLink = false;
			UpdateTimeline(0f);
		}
	}

	public void SetTimelineCameraEnable(bool flag)
	{
		if ((m_isEnter || m_isStarLink || m_isStarLinkEnd) && (bool)m_camera)
		{
			m_camera.enabled = flag;
		}
	}

	public void ClearTimeline(bool remainStarLink = false)
	{
		if (!m_isEnter && !m_isStarLink && !m_isStarLinkEnd)
		{
			return;
		}
		m_timelineHandle.Dispose();
		m_timelineHandle = default;
		foreach (AliveEntity item in m_charEntity)
		{
			if (item.IsValid())
			{
				item.data.animator.lockState = false;
			}
		}
		if (m_isStarLinkEnd)
		{
			if (m_bossEntity != null && m_bossEntity.IsValid())
			{
				m_bossEntity.SetVisible(visible: true);
				m_bossEntity.data.animator.lockState = false;
				m_bossEntity.Play("Engage_Idle");
			}
			foreach (AliveEntity item2 in m_charEntity)
			{
				if (item2.IsValid())
				{
					item2.Play(ANIM_NAME_LIST.get_Item(2));
				}
			}
		}
		if (!remainStarLink)
		{
			if (m_starLinkTimelineObj != null)
			{
				UnityEngine.Object.DestroyImmediate(m_starLinkTimelineObj);
				m_starLinkTimelineObj = null;
			}
			if (m_starLinkBossEntity != null && m_starLinkBossEntity.IsValid())
			{
				m_starLinkBossEntity.data.animator.lockState = false;
			}
			m_starLinkBossEntity = null;
			m_starLinkCharEntity.Clear();
			m_isStarLink = false;
			m_starLinkLight = null;
		}
		if (m_starLinkBossEntity != null)
		{
			m_starLinkBossEntity.model.gameObject.SetActive(value: false);
		}
		if (m_timelineObj != m_starLinkTimelineObj && m_timelineObj != null)
		{
			UnityEngine.Object.DestroyImmediate(m_timelineObj);
		}
		m_timelineObj = null;
		m_isEnter = false;
		m_isStarLinkEnd = false;
		m_bossEntity = null;
		m_camera = null;
		m_charEntity.Clear();
		m_timelineTime = 0f;
	}

	private void OnTimelineEnd()
	{
		ResetBossEmote();
		m_callBack?.Invoke();
		m_callBack = null;
	}

	private void InitBattleEffect()
	{
		List<EntityHandle> allAliveEntity = EntityManager.GetAllAliveEntity();
		for (int i = 0; i < allAliveEntity.Count; i++)
		{
			if (allAliveEntity.get_Item(i).GetEntity<KiBoBossEntity>() != null)
			{
				m_bossRangeEntity = allAliveEntity.get_Item(i).GetEntity<KiBoBossEntity>();
			}
		}
		using EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>();
		effectTransmitArgs.id = EffectManager.GetEffectId();
		effectTransmitArgs.effectSourceInfo = EffectSourceInfo.Create(EffectSourceType.Normal);
		effectTransmitArgs.offset = Vector3.zero;
		effectTransmitArgs.euler = Vector3.zero;
		effectTransmitArgs.duration = -1;
		effectTransmitArgs.bindType = EEffectBindType.Local;
		effectTransmitArgs.bindScaleType = EEffectScaleType.World;
		effectTransmitArgs.path = BOSS_TARGET_RANGE;
		effectTransmitArgs.freezeRotX = true;
		effectTransmitArgs.freezeRotY = true;
		effectTransmitArgs.freezeRotZ = true;
		effectTransmitArgs.scale = Vector3.one;
		effectTransmitArgs.bindScaleType = EEffectScaleType.World;
		effectTransmitArgs.rotateType = EEffectRotateType.Self;
		m_bossRangeEntity.Transmit(ETransmitType.CreateEffect, effectTransmitArgs);
		m_bossTargetRangeEffect = effectTransmitArgs.effectHandleRef;
	}

	private void OnOtherPlayerReady(EPlayerEvent id, VarList args)
	{
		if (!IsInKiboDuel())
		{
			return;
		}
		uint num = args.GetUint(0);
		if (num != 0)
		{
			OtherPlayerData otherPlayerData = AzurWorld.playerMgr.GetOtherPlayerData(num);
			if (otherPlayerData != null && otherPlayerData.mainControlFormationHero != null)
			{
				OnOtherPlayerCreate(otherPlayerData.mainControlFormationHero.GetHeroEntity());
			}
		}
	}

	private void OnOtherPlayerCreate(EntityHandle handle)
	{
		BindHeroRangeEffect(handle);
		if ((!m_isStarLink && !m_isStarLinkEnd) || m_charEntity.Count == 0)
		{
			return;
		}
		AliveEntity entity = handle.GetEntity<AliveEntity>();
		for (int i = 1; i < m_charEntity.Count; i++)
		{
			if (!m_charEntity.get_Item(i).IsValid())
			{
				m_charEntity.set_Item(i, entity);
				m_starLinkCharEntity.set_Item(i, entity);
				m_charEntity.get_Item(i).Play(ANIM_NAME_LIST.get_Item(2));
				return;
			}
		}
		if (m_charEntity.Count < 3)
		{
			m_charEntity.Add(entity);
			m_starLinkCharEntity.Add(entity);
			entity.Play(ANIM_NAME_LIST.get_Item(2));
		}
	}

	public void BindHeroRangeEffect(EntityHandle handle)
	{
		KiBoDuelStore store = StoreManager.GetStore<KiBoDuelStore>();
		ulong uUID = handle.GetData<AliveData>().UUID;
		if (handle.GetEntity<KiBoAIFriendEntity>() == null)
		{
			uUID = handle.GetEntity<AliveEntity>().GetPlayer().GetData<AliveData>()
				.UUID;
		}
		int num = store.GetNestOwnerPos(uUID) - 1;
		if (num < 0)
		{
			num = 1;
		}
		string path = HERO_RANGE_PATH[num];
		using (EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>())
		{
			effectTransmitArgs.id = EffectManager.GetEffectId();
			effectTransmitArgs.effectSourceInfo = EffectSourceInfo.Create(EffectSourceType.Normal);
			effectTransmitArgs.offset = Vector3.zero;
			effectTransmitArgs.euler = Vector3.zero;
			effectTransmitArgs.duration = -1;
			effectTransmitArgs.bindType = EEffectBindType.World;
			effectTransmitArgs.bindScaleType = EEffectScaleType.World;
			effectTransmitArgs.path = path;
			effectTransmitArgs.freezeRotX = true;
			effectTransmitArgs.freezeRotY = true;
			effectTransmitArgs.freezeRotZ = true;
			effectTransmitArgs.scale = Vector3.one;
			effectTransmitArgs.rotateType = EEffectRotateType.Self;
			handle.entity.Transmit(ETransmitType.CreateEffect, effectTransmitArgs);
			AddHeroEffect(effectTransmitArgs.effectHandleRef, handle);
		}
		m_NpcLoadDict.set_Item(uUID, true);
		bool flag = false;
		foreach (KeyValuePair<ulong, bool> item in m_NpcLoadDict)
		{
			if (item.Value)
			{
				flag = true;
				continue;
			}
			flag = false;
			break;
		}
		if (flag)
		{
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.NestCoopNpcAllLoaded);
		}
	}

	private void AddHeroEffect(EffectPool.EffectHandleRef handle, EntityHandle entityHandle)
	{
		if (m_heroTargetRangeEffect == null)
		{
			m_heroTargetRangeEffect = new List<EffectPool.EffectHandleRef>();
			m_heroRangeEntityHandles = new List<EntityHandle>();
		}
		m_heroTargetRangeEffect.Add(handle);
		m_heroRangeEntityHandles.Add(entityHandle);
	}

	private void UpdateHeroRange()
	{
		if (m_heroTargetRangeEffect == null)
		{
			return;
		}
		for (int i = 0; i < m_heroTargetRangeEffect.Count; i++)
		{
			EffectPool.EffectHandleRef effectHandleRef = m_heroTargetRangeEffect.get_Item(i);
			if (!effectHandleRef.IsValid())
			{
				continue;
			}
			Transform transform = effectHandleRef.effect?.transform;
			if (!(transform == null))
			{
				if (i < m_heroRangeEntityHandles.Count && m_heroRangeEntityHandles.get_Item(i).IsValid())
				{
					transform.position = m_heroRangeEntityHandles.get_Item(i).entity.transform.position;
				}
				transform.rotation = Quaternion.identity;
			}
		}
	}

	private void UpdateBossRange(float deltaTime)
	{
		if (m_bossRangeEntity == null || !m_bossRangeEntity.IsValid() || !m_bossTargetRangeEffect.IsValid())
		{
			return;
		}
		m_curBossRangeTime += deltaTime;
		if (m_curBossRangeTime < m_bossRangeInterval)
		{
			return;
		}
		m_curBossRangeTime = 0f;
		bool flag = false;
		m_kiBoEntities.Clear();
		EntityManager.GetKiBoList(m_kiBoEntities, m_kiBoType);
		for (int i = 0; i < m_kiBoEntities.Count; i++)
		{
			if (Vector3.Distance(m_kiBoEntities.get_Item(i).entity.transform.position, m_bossRangeEntity.transform.position) < BOSS_RANGE_SHOW_DIS)
			{
				flag = true;
				break;
			}
		}
		m_bossTargetRangeEffect.effect.transform.gameObject.SetActive(!flag);
	}

	public void CreatePlayerUnitAdapter()
	{
		if (m_playerUnitAdapter == null)
		{
			m_playerUnitAdapter = new KiBoDuelPlayerUnitAdapter();
			m_playerUnitAdapter.Create(AzurWorld.playerMgr.myPlayerId);
		}
	}

	public void DisposePlayerUnitAdapter()
	{
		if (m_playerUnitAdapter != null)
		{
			m_playerUnitAdapter.Dispose();
			m_playerUnitAdapter = null;
		}
	}

	public static void KiBoSummonCancel()
	{
		if (EntityManager.MainPlayer != null)
		{
			EntityManager.MainPlayer.entity?.Transmit(ETransmitType.KiBoSummonCancel, null);
		}
	}

	public static void KiBoSummonClear()
	{
		if (EntityManager.MainPlayer != null)
		{
			EntityManager.MainPlayer.entity?.Transmit(ETransmitType.KiBoClearSummonData, null);
		}
	}

	public void SetSummonEnable(bool enable)
	{
		m_EnableSummon = enable;
	}

	public void SetSkillEnable(bool enable)
	{
		m_EnableSkill = enable;
	}

	private void CreatBirdViewCamera()
	{
		m_birdViewTactic = CameraManager.GetTactics(ECameraType.BirdView) as BirdViewCameraTacticsManager;
		if (m_birdViewTactic == null)
		{
			m_birdViewTactic = CameraManager.CreateBirdViewTactics();
		}
		else
		{
			m_birdViewTactic.InitializeConfig();
		}
	}

	public void SwitchBirdView()
	{
		enableBirdView = !enableBirdView;
		m_birdViewTactic.SetEnabled(enableBirdView);
		BirdViewArgs birdViewArgs = ClassManager.Get<BirdViewArgs>();
		birdViewArgs.isEnable = enableBirdView;
		ExternalManager.DispatchEvent(EExternalEventType.PetFightBirdView, birdViewArgs);
	}

	public void ResumeKiboDuel(bool enable)
	{
		m_birdViewTactic.mouseControl = enable;
		m_birdViewTactic.ShowCursor(enable);
	}
}
