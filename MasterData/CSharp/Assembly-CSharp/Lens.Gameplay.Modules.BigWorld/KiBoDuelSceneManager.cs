using System;
using System.Collections.Generic;
using System.Linq;
using AK.Wwise;
using Azur.Gameplay.Condition;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.KiboDuelArena;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.Units.World.Utilities;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.Modules.BigWorld.Config.Base;
using Lens.Gameplay.Modules.BigWorld.KiBoVersus.Ai;
using Lens.Gameplay.Modules.BigWorld.KiboDuelSimulator;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.UI;
using Lens.Gameplay.World.Tools;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiBoDuelSceneManager : BasePlay, IKiboBattleScene, IKiboDuelMgr, IWorldInstanceCreatedCallback
{
	public static int ReferenceID = -10086;

	private KiboDuelSceneData m_scene_data = new KiboDuelSceneData();

	private bool m_isInKiBoDuel;

	private bool m_isUseKiBoDuelData;

	private bool m_HasMgrInit;

	private int m_battleFieldEntityId;

	private bool m_reqCreateTowerFinished;

	private bool m_PlayerEntityCreated;

	private int m_CurrentLevel;

	private bool m_IsPrepareToKiboDuel;

	private int m_ColliderEntityAOIId;

	private bool m_HasKiboDuelInit;

	private EntityHandle m_BattleEntity;

	private bool m_ReceiveUITimeOver;

	public bool IsBattleExit;

	private Dictionary<int, bool> m_towerCreatedDict = new Dictionary<int, bool>();

	private KiBoDuelData m_duelData = new KiBoDuelData();

	private KiBoDuelPosData m_DuelPosData = new KiBoDuelPosData();

	private KiBoSummonAreaCtrl m_summonAreaCtrl = new KiBoSummonAreaCtrl();

	private List<Vector3> m_tempSelfCampVerticesList = new List<Vector3>();

	private List<Vector3> m_tempEnemyCampVerticesList = new List<Vector3>();

	private List<Vector3> m_tempNeutralCampVerticesList = new List<Vector3>();

	private List<List<Vector3>> m_tempBlockVerticesList = new List<List<Vector3>>();

	private bool m_CheckIsTeleport;

	private bool m_IsPagePetDuelOpen;

	private bool m_IsPreloadDone;

	private bool m_IsLoadingEnd;

	private bool m_EnableSummon = true;

	private bool m_EnableSkill = true;

	private Transform m_PosPathRoot;

	private KiBoDuelPlayerUnitAdapter m_playerUnitAdapter;

	private List<int> m_buffList = new List<int>();

	private readonly IReadOnlyList<ECondType> m_kiboDuelAchievement = new ECondType[7]
	{
		ECondType.PetDuelOccupiedEnemy,
		ECondType.PetDuelDestroyTower,
		ECondType.PetDuelVictoryNoDamage,
		ECondType.PetDuelVictoryNoSkill,
		ECondType.PetDuelVictoryLowHp,
		ECondType.PetDuelVictoryAllSkill,
		ECondType.PetDuelVictoryNoKiboDie
	};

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
		}
	};

	private AzurPlayCommonDegradeItem m_degradeItem;

	private bool m_elementCondCreated;

	private bool m_tagSummonCondCreated;

	private bool m_skillUseCondCreated;

	private int m_elementVictoryCount;

	private int m_elementVictoryCondId;

	private Dictionary<int, int> m_tagSummonCondParam = new Dictionary<int, int>();

	private Dictionary<int, int> m_skillUseCondParam = new Dictionary<int, int>();

	private Dictionary<int, int> m_tagSummonCount = new Dictionary<int, int>();

	private Dictionary<int, int> m_skillUseCount = new Dictionary<int, int>();

	private bool m_occupiedEnemyCreated;

	private int m_occupiedEnemyCount;

	private int m_occupiedEnemyCondId;

	private bool m_destroyTowerCreated;

	private int m_destroyTowerCount;

	private int m_destroyTowerCondId;

	private bool m_noKiboDieCreated;

	private int m_KiboDieCount;

	private int m_noKiboDieCondId;

	private bool m_noSkillCreated;

	private int m_noSkillCondId;

	private bool m_allSkillCreated;

	private int m_allSkillCondId;

	private bool m_noDamageCreated;

	private int m_noDamageCondId;

	private bool m_lowHpCreated;

	private bool m_isWin;

	private Dictionary<int, ECampType> m_GroupCampMap = new Dictionary<int, ECampType>();

	private KiBoSimpleTerrainMono m_simpleTerrain;

	private float m_curTime;

	private float m_updateInterval;

	private List<EntityHandle> m_kiBoEntities = new List<EntityHandle>();

	private List<KiBoDuelAreaData> m_neutralAreaList = new List<KiBoDuelAreaData>();

	private const string SCENE_EFFECT_MEDIA_PACK_NAME = "pre_level_qibobattle_range_0";

	private EffectPool.EffectHandleRef m_SceneEffect;

	private EffectPool.EffectHandleRef m_SceneEffect_Offset;

	private float m_NeutralAreaLen;

	private GameObject m_PerformanceObj;

	public bool enableBirdView;

	public BirdViewCameraTacticsManager m_birdViewTactic;

	private Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator m_playableAnimator;

	private int m_NpcAnimTimerId;

	public GameObject PerformanceObj => m_PerformanceObj;

	protected override void OnCreate()
	{
		RegisterWorldBattleDegradeItems();
		if (!m_HasMgrInit)
		{
			m_HasMgrInit = true;
			ListenNetMsg(CSProtoIDType.CSProtoActivityKiboDuelStart, OnStartSync);
			ListenNetMsg(CSProtoIDType.CSProtoKiboDuelFightingInfoSync, OnInfoSync);
			NetManager.RegisterGameConnectEvent(EGameConnectStatus.FullReconnected, OnFullReconnect);
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnSvrSceneEnter, OnSvrSceneEnter);
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnSvrSceneLeave, OnSvrSceneLeave);
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnSceneLoaded, OnSceneLoaded);
			GameFlow.flowEvent.Listen(EGameFlowEvent.ScenePrepared, ScenePrepared);
			GameFlow.flowEvent.Listen(EGameFlowEvent.ProxyFlowComplete, ProxyFlowComplete);
			GameFlow.flowEvent.Listen(EGameFlowEvent.OnPlayerEntityCreate, OnPlayerEntityCreate);
			GameFlow.flowEvent.Listen(EGameFlowEvent.TransferSceneEnd, OnPlayerEntityCreate);
			EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.KiBoBattleInitPlayerTower, OnPlayerInit);
			EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.KiBoBattleExit, OnBattleExit);
			EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.KiBoDuelAreaOccupied, OnNeutralAreaChanged);
			EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.KiBoBattleResultCall, OnBattleResult);
			UIManager.RegisterEvent(EUIStatus.Showed, OnPageOpened);
			UIManager.RegisterEvent(EUIStatus.Closed, OnPageClose);
		}
	}

	protected override void OnDispose()
	{
		UnregisterWorldBattleDegradeItems();
		TimerMgr.instance.Stop(m_NpcAnimTimerId);
		m_NpcAnimTimerId = 0;
		DestroyPerformanceObj();
		ClearCountDownFlags();
		if (AzurWorld.AOI != null)
		{
			AzurWorld.AOI.SetAllDisable(disable: false, EAOIDisableType.ExceptIgnore, EAOIDisableReason.KiboDuel);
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
		m_isInKiBoDuel = false;
		KiboDuelAPI.SetKiboDuelMgr(null);
		KiboDuelAPI.kiboDuelType = ClientKiboDuelType.None;
		m_isUseKiBoDuelData = false;
		m_CheckIsTeleport = false;
		m_HasKiboDuelInit = false;
		m_HasMgrInit = false;
		m_CurrentLevel = 0;
		m_IsPrepareToKiboDuel = false;
		m_PlayerEntityCreated = false;
		if (m_battleFieldEntityId > 0)
		{
			m_BattleEntity = null;
			EntityManager.RemoveEntityWithEntityId(m_battleFieldEntityId);
			m_battleFieldEntityId = 0;
		}
		if (m_summonAreaCtrl != null)
		{
			m_summonAreaCtrl.OnExitKiBoDuel();
		}
		if (m_ColliderEntityAOIId > 0)
		{
			AzurWorld.AOI.RemoveItem(m_ColliderEntityAOIId);
			m_ColliderEntityAOIId = 0;
		}
		NetManager.UnregisterGameConnectEvent(EGameConnectStatus.FullReconnected, OnFullReconnect);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnSvrSceneEnter, OnSvrSceneEnter);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnSvrSceneLeave, OnSvrSceneLeave);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnSceneLoaded, OnSceneLoaded);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.ScenePrepared, ScenePrepared);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.ProxyFlowComplete, ProxyFlowComplete);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.OnPlayerEntityCreate, OnPlayerEntityCreate);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.TransferSceneEnd, OnPlayerEntityCreate);
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.KiBoBattleInitPlayerTower, OnPlayerInit);
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.KiBoBattleExit, OnBattleExit);
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.KiBoDuelAreaOccupied, OnNeutralAreaChanged);
		UIManager.UnregisterEvent(EUIStatus.Showed, OnPageOpened);
		UIManager.UnregisterEvent(EUIStatus.Closed, OnPageClose);
		ClearTower();
		DisposePlayerUnitAdapter();
		m_simpleTerrain = null;
		AudioManager.Play("Stop_Music_Qibo_Challenge");
	}

	protected override void OnWorldUpdate(float deltaTime)
	{
		if (m_degradeItem.TryGetUpdateDeltaTime(deltaTime, out deltaTime))
		{
			UpdateNeutralArea();
		}
	}

	public bool IsInKiBoDuel()
	{
		return m_isInKiBoDuel;
	}

	public bool IsPrepareToKiboDuel()
	{
		return m_IsPrepareToKiboDuel;
	}

	public bool IsUseKiBoDuelData()
	{
		return m_isUseKiBoDuelData;
	}

	public void SetUseKiBoDuelData(bool isUseKiBoDuelData)
	{
		m_isUseKiBoDuelData = isUseKiBoDuelData;
	}

	public void SetCurrentLevel(int level)
	{
		m_CurrentLevel = level;
		m_IsPrepareToKiboDuel = level > 0;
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

	public bool CanSummon()
	{
		return m_EnableSummon;
	}

	public bool CanSkill()
	{
		return m_EnableSkill;
	}

	public void RestartDuel()
	{
		IsBattleExit = false;
		RecordManager.ExitClear();
		StoreManager.GetStore<KiBoDuelStore>().ClearRecordData();
		OnExitDuelClear();
		OnGamePrepare();
		DestroyPerformanceObj();
	}

	public KiboDuelSceneData GetMapData()
	{
		return m_scene_data;
	}

	public void EndKiboDuel(bool isSelf)
	{
		if (isSelf)
		{
			if (EntityManager.GetAliveEntity(GetSelfTowerId()).entity is AliveEntity aliveEntity)
			{
				aliveEntity.BindHandle.KillAliveEntity(aliveEntity.data.entityId);
			}
		}
		else if (EntityManager.GetAliveEntity(GetEnemyTowerId()).entity is AliveEntity aliveEntity2)
		{
			aliveEntity2.BindHandle.KillAliveEntity(aliveEntity2.data.entityId);
		}
	}

	public ETransmitType GetTransmitType(EKiboDuelOpType opType)
	{
		m_TransmitTypeDict.TryGetValue(opType, out var value);
		return value;
	}

	public int GetSelfTowerId()
	{
		foreach (KeyValuePair<int, bool> item in m_towerCreatedDict)
		{
			if ((EntityManager.GetEntity(item.Key).entity as BaseTowerEntity).data.campType == KiboDuelDefine.SelfCamp)
			{
				return item.Key;
			}
		}
		return 0;
	}

	public int GetEnemyTowerId()
	{
		foreach (KeyValuePair<int, bool> item in m_towerCreatedDict)
		{
			if ((EntityManager.GetEntity(item.Key).entity as BaseTowerEntity).data.campType == KiboDuelDefine.EnemyCamp)
			{
				return item.Key;
			}
		}
		return 0;
	}

	public void StartBattle()
	{
		OnStartSync(0, null);
	}

	public void EndBattle()
	{
		OnQuitKiboDuel();
	}

	private void ClearCountDownFlags()
	{
		m_IsPagePetDuelOpen = false;
		m_IsPreloadDone = false;
		m_IsLoadingEnd = false;
	}

	private void OnPlayerEntityCreate(EGameFlowEvent id, VarList args)
	{
		if (m_isInKiBoDuel)
		{
			AzurWorld.KiboDuelSystemSceneMgr.StartKiboDuel();
			m_PlayerEntityCreated = true;
			UpdateTowerCreateState();
		}
	}

	private void OnInfoSync(int errorcode, object msgdata)
	{
		if (msgdata is KiboDuelFightingInfo kiboDuelFightingInfo && m_isInKiBoDuel && kiboDuelFightingInfo.status == 1)
		{
			AudioManager.Play("Stop_Music_Qibo_Challenge");
			OnQuitKiboDuel();
		}
	}

	private void OnFullReconnect(EGameConnectStatus id, VarList args)
	{
		OnQuitKiboDuel();
	}

	private void OnPageOpened(EUIStatus id, VarList args)
	{
		string a = args.GetString(0);
		if (m_isInKiBoDuel && string.Equals(a, "pagePetDuel"))
		{
			m_IsPagePetDuelOpen = true;
			TryStartKiboDuelCountDown();
		}
	}

	private void OnPageClose(EUIStatus id, VarList args)
	{
		string a = args.GetString(0);
		if (m_isInKiBoDuel)
		{
			if (string.Equals(a, "loading"))
			{
				m_IsLoadingEnd = true;
				AzurWorld.KiboDuelSystemSceneMgr.OpenKiboDuelUI();
				TryStartKiboDuelCountDown();
			}
			else if (string.Equals(a, "pagePetDuel"))
			{
				m_IsPagePetDuelOpen = false;
			}
		}
	}

	private void OnBattleUITimeOver(BaseDriveArgs obj)
	{
		DriveManager.RemoveDrive(EExternalDrive.KiBoBattleUITimeOver, OnBattleUITimeOver);
		if (m_BattleEntity == null)
		{
			m_ReceiveUITimeOver = true;
		}
		else if (!m_BattleEntity.GetEntity<KiBoFieldEntity>().data.kiBoPveProperty.uiCountDownInit)
		{
			m_BattleEntity.GetEntity<KiBoFieldEntity>().data.kiBoPveProperty.SetUICountDownInit();
		}
	}

	private void ProxyFlowComplete(EGameFlowEvent id, VarList args)
	{
	}

	private void ScenePrepared(EGameFlowEvent id, VarList args)
	{
		if (m_isInKiBoDuel)
		{
			m_CheckIsTeleport = false;
			EntityManager.PreloadAllPlayerKibo(OnPreloadDone);
		}
	}

	public void SwitchEnterKiboDuel()
	{
		if (m_isInKiBoDuel)
		{
			CreatePlayerUnitAdapter();
			AzurWorld.playerMgr.myPlayerUnitAdapter.pause = true;
			m_playerUnitAdapter.SwitchToFormationMainControl();
		}
	}

	private void OnPreloadDone()
	{
		m_IsPreloadDone = true;
		TryStartKiboDuelCountDown();
	}

	private void TryStartKiboDuelCountDown()
	{
		if (m_IsPreloadDone && m_IsPagePetDuelOpen && m_IsLoadingEnd)
		{
			if (Macro.IsKiboDuelSimulator)
			{
				KiboDuelSimulatorManager.instance.setPosAndRot();
			}
			WorldAdapter.StartKiboDuelCountDown();
		}
	}

	private void OnBattleExit(EBattleEvents id, VarList args)
	{
		if (m_isInKiBoDuel)
		{
			IsBattleExit = true;
			OnExitDuelClear();
		}
	}

	private void OnSceneLoaded(EWorldEvent id, VarList args)
	{
		if (!m_isInKiBoDuel)
		{
			ClearTower();
			return;
		}
		if (m_CheckIsTeleport)
		{
			m_CheckIsTeleport = false;
			OnPreloadDone();
		}
		LoadPosPath();
		CreateCollider();
	}

	private void LoadPosPath()
	{
	}

	private void CreateCollider()
	{
		if (m_ColliderEntityAOIId > 0)
		{
			AzurWorld.AOI.RemoveItem(m_ColliderEntityAOIId);
			m_ColliderEntityAOIId = 0;
		}
		if (m_ColliderEntityAOIId <= 0 && !(null == m_scene_data.tdKiboDuelMap))
		{
			TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(m_scene_data.tdKiboDuelMap.collisionID);
			if (!(null == data))
			{
				AOIBaseInfo baseData = new AOIBaseInfo
				{
					logicType = EAOILogicType.GameObject,
					isAlways = true,
					pos = GetAreaCenterPos()
				};
				WorldLoadPriorityUtility.TryGetLoadPriority(0, data.id, isDynamic: true, out var loadPriority);
				m_ColliderEntityAOIId = AzurWorld.AOI.CreateWorldEntity(baseData, new WorldInstanceCreationData
				{
					spawnerId = data.id,
					pos = GetAreaCenterPos(),
					rot = Quaternion.LookRotation(GetAreaDir()),
					scale = Vector3.one,
					callback = this,
					loadPriority = loadPriority
				});
				AzurWorld.AOI.SetIgnoreRangeCheck(m_ColliderEntityAOIId, ignore: true);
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

	private void OnGamePrepare()
	{
		KiBoPosPathMono mono = ((m_PosPathRoot == null) ? null : m_PosPathRoot.gameObject.GetComponent<KiBoPosPathMono>());
		CreatBirdViewCamera();
		CreateTower(mono);
		InitAreaEffect();
	}

	private void CreateBattleFieldEntity()
	{
		if (m_battleFieldEntityId <= 0)
		{
			EntityManager.CreateKiBoFieldData data = new EntityManager.CreateKiBoFieldData
			{
				path = m_scene_data.GetFsmPath(0)
			};
			if (Macro.IsKiboDuelSimulator)
			{
				data.path = KiboDuelSimulatorManager.instance.kiboDuelTeam.enemyData.GetFsmPath();
			}
			data.mode = EntityManager.KiBoBattleMode.SinglePlayerPVE;
			m_battleFieldEntityId = BattleManager.CreateKiBoFieldEntity(data, OnBattleFieldEntityCreated);
		}
	}

	private void OnBattleFieldEntityCreated(EntityHandle entity)
	{
		m_BattleEntity = entity;
		if (m_ReceiveUITimeOver)
		{
			m_ReceiveUITimeOver = false;
			m_BattleEntity.GetEntity<KiBoFieldEntity>().data.kiBoPveProperty.SetUICountDownInit();
		}
	}

	private void CreateTower(KiBoPosPathMono mono = null)
	{
		if (m_towerCreatedDict.Count > 0)
		{
			return;
		}
		m_reqCreateTowerFinished = false;
		List<List<int>> towerParamList = m_scene_data.tdKiboDuelMap.GetTowerParamList();
		int recommondLevel = m_scene_data.GetRecommondLevel();
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < towerParamList.Count; i++)
		{
			int num3 = 0;
			int num4 = towerParamList.get_Item(i).SafeGetDataSlient(num3++, 0);
			int level = recommondLevel;
			int num5 = towerParamList.get_Item(i).SafeGetDataSlient(num3++, 0);
			int groupId = towerParamList.get_Item(i).SafeGetDataSlient(num3++, 0);
			int index = towerParamList.get_Item(i).SafeGetDataSlient(num3++, 0);
			TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(num4);
			if (data == null)
			{
				continue;
			}
			EPetType ePetType = (EPetType)(1 << data.kiboType);
			if (ePetType != EPetType.Tower && ePetType != EPetType.ThisClam)
			{
				continue;
			}
			Transform transform = null;
			Vector3 vector = default;
			if (mono != null)
			{
				if (ePetType == EPetType.ThisClam)
				{
					transform = ((num5 == 6) ? mono.blueBase : mono.redBase);
				}
				else
				{
					switch (num5)
					{
					case 6:
						if (num >= mono.blueTurretsList.Count)
						{
							MJLog.LogError("防御塔配置错误 蓝");
							continue;
						}
						vector = mono.blueTurretsList.get_Item(num);
						num++;
						break;
					case 5:
						if (num2 >= mono.redTurretsList.Count)
						{
							MJLog.LogError("防御塔配置错误 红");
							continue;
						}
						vector = mono.redTurretsList.get_Item(num2);
						num2++;
						break;
					}
				}
			}
			TDWorldPosPath data2 = TDWorldPosPathTable.GetData(m_scene_data.prefabId, groupId, index);
			if (!(data2 == null) && (ePetType != EPetType.Tower || !(vector == default(Vector3))))
			{
				int num6 = 0;
				if (ePetType == EPetType.ThisClam)
				{
					EntityManager.CreateBaseTowerData data3 = default;
					data3.configID = num4;
					data3.campType = (ECampType)num5;
					data3.position = ((transform != null) ? transform.position : data2.posPoint.ToVec3());
					data3.rotation = Quaternion.Euler(data2.posRot.ToVec3());
					data3.level = level;
					data3.towerData = new InjectData.PetData();
					data3.towerData.petId = num4;
					data3.towerData.level = level;
					data3.towerGroupId = i;
					num6 = EntityManager.CreateBaseTowerEntity(data3, OnTowerCreate);
				}
				else
				{
					num6 = EntityManager.CreateDefenseTowerEntity(new EntityManager.CreateDefenseTowerData
					{
						configID = num4,
						campType = (ECampType)num5,
						position = ((vector == default(Vector3)) ? data2.posPoint.ToVec3() : vector),
						rotation = Quaternion.Euler(data2.posRot.ToVec3()),
						level = level,
						defenseGroupId = i
					}, OnTowerCreate);
				}
				if (!m_towerCreatedDict.TryGetValue(num6, out var value) || !value)
				{
					m_towerCreatedDict.set_Item(num6, false);
				}
			}
		}
		m_reqCreateTowerFinished = true;
		UpdateTowerCreateState();
	}

	private void ClearTower()
	{
		foreach (KeyValuePair<int, bool> item in m_towerCreatedDict)
		{
			EntityManager.RemoveEntityWithEntityId(item.Key);
		}
		m_towerCreatedDict.Clear();
		m_reqCreateTowerFinished = false;
	}

	private void OnPlayerInit(EBattleEvents id, VarList args)
	{
		if (m_isInKiBoDuel)
		{
			IsBattleExit = false;
			AzurWorld.KiboDuelSystemMgr.onCreateKiBoPVEFieldEntityEnd(BattleManager.kiBoFieldEntity);
			m_summonAreaCtrl.ShowSelfArea();
		}
	}

	private void OnExitDuelClear()
	{
		if (m_battleFieldEntityId > 0)
		{
			m_BattleEntity = null;
			EntityManager.RemoveImmediateEntityWithEntityId(m_battleFieldEntityId);
			m_battleFieldEntityId = 0;
		}
		m_IsPagePetDuelOpen = false;
		m_IsLoadingEnd = false;
		m_ReceiveUITimeOver = false;
		m_EnableSummon = true;
		m_EnableSkill = true;
		m_PlayerEntityCreated = false;
		m_summonAreaCtrl.OnExitKiBoDuel();
		KiboDuelAPI.KiBoSummonCancel();
		KiboDuelAPI.KiBoSummonClear();
		ClearTower();
		if (enableBirdView)
		{
			SwitchBirdView();
		}
		ORCAMoveManager.ClearAgents();
		EntityManager.ClearAllKiBo();
		AzurWorld.service.entity.ClearWorldData();
		KiboVersusAIUtility.Clear();
		ClearAreaEffect();
	}

	private void OnQuit(int arg1, object arg2)
	{
		OnQuitKiboDuel();
	}

	private void OnQuitKiboDuel()
	{
		if (m_isInKiBoDuel)
		{
			AzurWorld.AOI.SetAllDisable(disable: false, EAOIDisableType.ExceptIgnore, EAOIDisableReason.KiboDuel);
			if (m_PosPathRoot != null)
			{
				UnityEngine.Object.Destroy(m_PosPathRoot.gameObject);
				m_PosPathRoot = null;
			}
			FreeAllPetDuelCond();
			DestroyPerformanceObj();
			ClearCountDownFlags();
			if (Application.isMobilePlatform)
			{
				FxPostMobilePass.enable = true;
			}
			else
			{
				FxPostPCPass.enable = true;
				UberPass.fxPostEnable = true;
			}
			m_HasKiboDuelInit = false;
			m_isInKiBoDuel = false;
			KiboDuelAPI.SetKiboDuelMgr(null);
			KiboDuelAPI.kiboDuelType = ClientKiboDuelType.None;
			m_isUseKiBoDuelData = false;
			IsBattleExit = false;
			m_CurrentLevel = 0;
			m_IsPrepareToKiboDuel = false;
			m_buffList.Clear();
			ORCAMoveManager.ClearObstacles();
			OnExitDuelClear();
			RecordManager.ExitClear();
			StoreManager.GetStore<KiBoDuelStore>().ClearRecordData();
			if (m_ColliderEntityAOIId > 0)
			{
				AzurWorld.AOI.RemoveItem(m_ColliderEntityAOIId);
				m_ColliderEntityAOIId = 0;
			}
			EntityManager.MainPlayer.entity.Transmit(ETransmitType.KiboDuelEnd, null);
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.KiboDuelEnd);
			AzurWorld.KiboDuelSystemSceneMgr.ExitKiboDuel();
		}
	}

	private void OnStartSync(int arg1, object arg2)
	{
		if (arg1 != 0)
		{
			m_IsPrepareToKiboDuel = false;
		}
		else
		{
			InvokeManager.Call((int a) =>
			{
				m_IsPrepareToKiboDuel = false;
			}, 0, 2);
		}
		TDKiboDuel data = TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(m_CurrentLevel);
		m_isInKiBoDuel = null != data;
		if (!m_isInKiBoDuel)
		{
			m_HasKiboDuelInit = false;
			return;
		}
		KiboDuelAPI.SetKiboDuelMgr(this);
		KiboDuelAPI.kiboDuelType = ClientKiboDuelType.KiboDuel_PVE;
		AzurWorld.AOI.SetAllDisable(disable: true, EAOIDisableType.ExceptIgnore, EAOIDisableReason.KiboDuel);
		if (Application.isMobilePlatform)
		{
			FxPostMobilePass.enable = false;
		}
		else
		{
			FxPostPCPass.enable = false;
			UberPass.fxPostEnable = false;
		}
		if (!Macro.IsKiboDuelSimulator)
		{
			InitPetDuelCond();
		}
		if (!m_HasKiboDuelInit)
		{
			TDKiboDuelMap tDKiboDuelMap = TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetData(data.mapId);
			if (Macro.IsKiboDuelSimulator)
			{
				tDKiboDuelMap = KiboDuelSimulatorManager.instance.kiboDuelTeam.GetMapTd();
			}
			ClearCountDownFlags();
			m_CheckIsTeleport = true;
			m_HasKiboDuelInit = true;
			int prefabID = tDKiboDuelMap.prefabID;
			InitConfigData(data);
			PrefabManager.Instance.InstantiateAsync(StringTool.Format("Config/KiboDuel/pre_pos_path_root_{0}.prefab", prefabID), EAssetOperationModule.World, OnKiBoDuelRootLoaded);
		}
	}

	private void InitConfigData(TDKiboDuel td)
	{
		if (!(null == td))
		{
			TDKiboDuelMap mapTd = TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetData(td.mapId);
			if (Macro.IsKiboDuelSimulator)
			{
				mapTd = KiboDuelSimulatorManager.instance.kiboDuelTeam.GetMapTd();
			}
			m_scene_data.Clear();
			m_scene_data.Init(td, mapTd);
			TDDungeon data = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(td.id);
			if (null != data)
			{
				m_scene_data.difficulty = data.dungeonGroupOrder;
			}
			m_scene_data.tdDungeon = data;
		}
	}

	private void OnKiBoDuelRootLoaded(uint id, GameObject obj)
	{
		TDKiboDuel data = TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(m_CurrentLevel);
		if (null == data)
		{
			return;
		}
		if (obj != null)
		{
			if (m_PosPathRoot != null)
			{
				UnityEngine.Object.Destroy(m_PosPathRoot.gameObject);
				m_PosPathRoot = null;
			}
			m_PosPathRoot = obj.transform;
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
			m_ReceiveUITimeOver = false;
			DriveManager.RemoveDrive(EExternalDrive.KiBoBattleUITimeOver, OnBattleUITimeOver);
			DriveManager.AddDrive(EExternalDrive.KiBoBattleUITimeOver, OnBattleUITimeOver);
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.KiboDuelStart);
		}
		else
		{
			TDKiboDuelMap tDKiboDuelMap = TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetData(data.mapId);
			if (Macro.IsKiboDuelSimulator)
			{
				tDKiboDuelMap = KiboDuelSimulatorManager.instance.kiboDuelTeam.GetMapTd();
			}
			MJLog.LogError("{0} Load Fail", StringTool.Format("Config/KiboDuel/pre_pos_path_root_{0}.prefab", tDKiboDuelMap.art));
		}
	}

	private void OnTowerCreate(EntityHandle entity)
	{
		if (entity != null)
		{
			m_towerCreatedDict.set_Item(entity.entity.data.entityId, true);
			UpdateTowerCreateState();
		}
	}

	private void UpdateTowerCreateState()
	{
		if (!m_reqCreateTowerFinished)
		{
			return;
		}
		foreach (KeyValuePair<int, bool> item in m_towerCreatedDict)
		{
			if (!item.Value)
			{
				return;
			}
		}
		if (m_PlayerEntityCreated)
		{
			CreateBattleFieldEntity();
			m_reqCreateTowerFinished = true;
		}
	}

	private void OnSvrSceneEnter(EWorldEvent id, VarList args = null)
	{
	}

	private void OnSvrSceneLeave(EWorldEvent id, VarList args)
	{
		RelaxTimelinePlayer.ReleaseSceneCache();
		m_PlayerEntityCreated = false;
		UnpreloadComponent.UnmarkReference(ReferenceID);
	}

	private void RegisterWorldBattleDegradeItems()
	{
		m_degradeItem = AzurPlayCommonDegradeItem.Register("KiBoDuelSceneManager.OnWorldUpdate", Macro.EWorldDegradeSlot.KiBoDuelSceneManager);
	}

	private void UnregisterWorldBattleDegradeItems()
	{
		AzurPlayCommonDegradeItem.Unregister(ref m_degradeItem);
	}

	private void InitPetDuelCond()
	{
		FreeAllPetDuelCond();
		foreach (ECondType item in m_kiboDuelAchievement)
		{
			if (!AchievementStore.GetStore().GetIsAchievementCompleted((int)item))
			{
				List<int> conditionList = new List<int> { (int)item };
				switch (item)
				{
				case ECondType.PetDuelOccupiedEnemy:
					m_occupiedEnemyCondId = CreatePetDuelCond(conditionList);
					break;
				case ECondType.PetDuelDestroyTower:
					m_destroyTowerCondId = CreatePetDuelCond(conditionList);
					break;
				case ECondType.PetDuelVictoryNoKiboDie:
					m_noKiboDieCondId = CreatePetDuelCond(conditionList);
					break;
				case ECondType.PetDuelVictoryNoSkill:
					m_noSkillCondId = CreatePetDuelCond(conditionList);
					break;
				case ECondType.PetDuelVictoryAllSkill:
					m_allSkillCondId = CreatePetDuelCond(conditionList);
					break;
				case ECondType.PetDuelVictoryNoDamage:
					m_noDamageCondId = CreatePetDuelCond(conditionList);
					break;
				case ECondType.PetDuelVictoryLowHp:
					CreatePetDuelCond(conditionList);
					break;
				}
			}
		}
	}

	public int CreatePetDuelCond(List<int> conditionList)
	{
		int num = conditionList.get_Item(0);
		Action<int> changeCallback = null;
		switch (num)
		{
		case 13054:
			changeCallback = PetDuelElementVictoryCb;
			m_elementCondCreated = true;
			break;
		case 13055:
			changeCallback = PetDuelTagVictoryCb;
			m_tagSummonCondCreated = true;
			break;
		case 13056:
			changeCallback = PetDuelSkillVictoryCb;
			m_skillUseCondCreated = true;
			break;
		case 13073:
			changeCallback = PetDuelOccupiedEnemyCb;
			m_occupiedEnemyCreated = true;
			break;
		case 13074:
			changeCallback = PetDuelDestroyTowerCb;
			m_destroyTowerCreated = true;
			break;
		case 13080:
			changeCallback = PetDuelNoKiboDieCb;
			m_noKiboDieCreated = true;
			break;
		case 13076:
			m_noSkillCreated = true;
			break;
		case 13078:
			m_allSkillCreated = true;
			break;
		case 13075:
			m_noDamageCreated = true;
			break;
		case 13077:
			m_lowHpCreated = true;
			return 0;
		}
		return AzurWorld.ConditionMgr.CreateCond(conditionList, changeCallback);
	}

	private void PetDuelElementVictoryCb(int condId)
	{
		if (m_elementCondCreated)
		{
			m_elementVictoryCount++;
		}
	}

	private void PetDuelTagVictoryCb(int condId)
	{
		if (m_tagSummonCondCreated && m_tagSummonCondParam.TryGetValue(condId, out var value))
		{
			m_tagSummonCount.get_Item(value)++;
		}
	}

	private void PetDuelSkillVictoryCb(int condId)
	{
		if (m_skillUseCondCreated && m_skillUseCondParam.TryGetValue(condId, out var value))
		{
			m_skillUseCount.get_Item(value)++;
		}
	}

	private void PetDuelOccupiedEnemyCb(int condId)
	{
		if (m_occupiedEnemyCreated)
		{
			m_occupiedEnemyCount++;
		}
	}

	private void PetDuelDestroyTowerCb(int condId)
	{
		if (m_destroyTowerCreated)
		{
			m_destroyTowerCount++;
		}
	}

	private void PetDuelNoKiboDieCb(int condId)
	{
		if (m_noKiboDieCreated)
		{
			m_KiboDieCount++;
		}
	}

	private void FreePetDuelCond(int condId, int type)
	{
		CSClientBehaviourRecord cSClientBehaviourRecord = ProtoFactory.Get<CSClientBehaviourRecord>();
		cSClientBehaviourRecord.key = (uint)type;
		if (m_isWin)
		{
			switch (type)
			{
			case 13054:
				cSClientBehaviourRecord.args = new uint[2]
				{
					(uint)m_elementVictoryCount,
					1u
				};
				break;
			case 13055:
			{
				int num = m_tagSummonCondParam.get_Item(condId);
				cSClientBehaviourRecord.args = new uint[3]
				{
					(uint)num,
					(uint)m_tagSummonCount.get_Item(num),
					1u
				};
				break;
			}
			case 13056:
			{
				int num2 = m_skillUseCondParam.get_Item(condId);
				cSClientBehaviourRecord.args = new uint[3]
				{
					(uint)num2,
					(uint)m_skillUseCount.get_Item(num2),
					1u
				};
				break;
			}
			case 13080:
				cSClientBehaviourRecord.args = new uint[2]
				{
					(uint)(m_KiboDieCount + 1),
					1u
				};
				break;
			case 13076:
				if (AzurWorld.ConditionMgr.CheckCond(m_noSkillCondId))
				{
					cSClientBehaviourRecord.args = new uint[1] { 1u };
				}
				break;
			case 13078:
				if (AzurWorld.ConditionMgr.CheckCond(m_allSkillCondId))
				{
					cSClientBehaviourRecord.args = new uint[1] { 1u };
				}
				break;
			case 13075:
				if (AzurWorld.ConditionMgr.CheckCond(m_noDamageCondId))
				{
					cSClientBehaviourRecord.args = new uint[1] { 1u };
				}
				break;
			case 13077:
				if (EntityManager.GetAliveEntity(GetSelfTowerId())?.entity is AliveEntity aliveEntity && aliveEntity.IsValid())
				{
					cSClientBehaviourRecord.args = new uint[2]
					{
						(uint)(aliveEntity.data.aliveProperty.hpPercent * 100f),
						1u
					};
				}
				break;
			}
		}
		switch (type)
		{
		case 13073:
			cSClientBehaviourRecord.args = new uint[1] { (uint)m_occupiedEnemyCount };
			break;
		case 13074:
			cSClientBehaviourRecord.args = new uint[1] { (uint)m_destroyTowerCount };
			break;
		}
		if (cSClientBehaviourRecord.args != null)
		{
			NetManager.SendMessage(CSProtoIDType.CSProtoClientBehaviourRecord, cSClientBehaviourRecord);
		}
		AzurWorld.ConditionMgr.Free(condId);
	}

	private void FreeAllPetDuelCond()
	{
		if (m_tagSummonCondCreated)
		{
			foreach (KeyValuePair<int, int> item in m_tagSummonCondParam)
			{
				FreePetDuelCond(item.Key, 13055);
			}
		}
		if (m_skillUseCondCreated)
		{
			foreach (KeyValuePair<int, int> item2 in m_skillUseCondParam)
			{
				FreePetDuelCond(item2.Key, 13056);
			}
		}
		if (m_elementCondCreated)
		{
			FreePetDuelCond(m_elementVictoryCondId, 13054);
		}
		if (m_occupiedEnemyCreated)
		{
			FreePetDuelCond(m_occupiedEnemyCondId, 13073);
		}
		if (m_destroyTowerCreated)
		{
			FreePetDuelCond(m_destroyTowerCondId, 13074);
		}
		if (m_noKiboDieCreated)
		{
			FreePetDuelCond(m_noKiboDieCondId, 13080);
		}
		if (m_noSkillCreated)
		{
			FreePetDuelCond(m_noSkillCondId, 13076);
		}
		if (m_allSkillCreated)
		{
			FreePetDuelCond(m_allSkillCondId, 13078);
		}
		if (m_noDamageCreated)
		{
			FreePetDuelCond(m_noDamageCondId, 13075);
		}
		if (m_lowHpCreated)
		{
			FreePetDuelCond(0, 13077);
		}
		m_elementCondCreated = false;
		m_tagSummonCondCreated = false;
		m_skillUseCondCreated = false;
		m_elementVictoryCount = 0;
		m_elementVictoryCondId = 0;
		m_tagSummonCondParam.Clear();
		m_skillUseCondParam.Clear();
		m_tagSummonCount.Clear();
		m_skillUseCount.Clear();
		m_occupiedEnemyCreated = false;
		m_occupiedEnemyCount = 0;
		m_occupiedEnemyCondId = 0;
		m_destroyTowerCreated = false;
		m_destroyTowerCount = 0;
		m_destroyTowerCondId = 0;
		m_noKiboDieCreated = false;
		m_KiboDieCount = 0;
		m_noKiboDieCondId = 0;
		m_noSkillCreated = false;
		m_noSkillCondId = 0;
		m_allSkillCreated = false;
		m_allSkillCondId = 0;
		m_noDamageCreated = false;
		m_noDamageCondId = 0;
		m_lowHpCreated = false;
		m_isWin = false;
	}

	private void OnBattleResult(EBattleEvents id, VarList args)
	{
		int num = args.GetInt(0);
		m_isWin = num == 0;
		FreeAllPetDuelCond();
	}

	private void InitSceneData(TDKiboDuel td, Transform posPathRoot)
	{
		m_simpleTerrain = null;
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
		if (component.kiboSimpleTerrain != null)
		{
			m_simpleTerrain = component.kiboSimpleTerrain;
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
		if (m_tempNeutralCampVerticesList.Count > 3)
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
	}

	public bool GetSimpleTerrainHeight(Vector3 pos, out float height)
	{
		height = float.MinValue;
		if (m_simpleTerrain != null)
		{
			height = m_simpleTerrain.ComputeDropPoint(pos);
			return true;
		}
		return false;
	}

	public bool HasSimpleTerrain()
	{
		return m_simpleTerrain != null;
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

	private Vector3 GetScale()
	{
		if (null == m_scene_data.tdKiboDuelMap)
		{
			return Vector3.one;
		}
		return m_scene_data.tdKiboDuelMap.GetDuelScale();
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

	public void ClearAreaEffect()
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
	}

	private void UpdateNeutralArea()
	{
		m_curTime += Time.deltaTime;
		if (m_curTime < m_updateInterval)
		{
			return;
		}
		float curTime = m_curTime;
		m_curTime = 0f;
		m_kiBoEntities.Clear();
		EntityManager.GetKiBoList(m_kiBoEntities, EEntityType.KiBo);
		float num = TDGameExtend.floatVal(TDGameTable.GetData("KIBO_DUEL_OCCUPYING_TIME"));
		for (int i = 0; i < m_neutralAreaList.Count; i++)
		{
			KiBoDuelAreaData kiBoDuelAreaData = m_neutralAreaList.get_Item(i);
			if (IsAreaCanBeOccupy(kiBoDuelAreaData, out var campType))
			{
				if (campType == ECampType.Neutrality)
				{
					kiBoDuelAreaData.AddPercent(curTime / num);
				}
				else
				{
					kiBoDuelAreaData.AddPercent(campType, curTime / num);
				}
			}
		}
	}

	private bool IsAreaCanBeOccupy(KiBoDuelAreaData area, out ECampType campType)
	{
		campType = ECampType.Neutrality;
		for (int i = 0; i < m_kiBoEntities.Count; i++)
		{
			EntityHandle entityHandle = m_kiBoEntities.get_Item(i);
			Vector3 position = entityHandle.entity.transform.position;
			if (area.IsInArea(position))
			{
				ECampType campType2 = entityHandle.entity.data.campType;
				if (campType == ECampType.Neutrality)
				{
					campType = campType2;
				}
				else if (campType != campType2)
				{
					return false;
				}
			}
		}
		return true;
	}

	private void OnNeutralAreaChanged(EBattleEvents id, VarList args)
	{
		if (!m_isInKiBoDuel)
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

	public void GmOccupyNeutralArea(ECampType camp = ECampType.Blue)
	{
		for (int i = 0; i < m_neutralAreaList.Count; i++)
		{
			m_neutralAreaList.get_Item(i).AddPercent(camp, 1f);
		}
	}

	public void SetPerformanceObj(GameObject obj)
	{
		m_PerformanceObj = obj;
	}

	public void DestroyPerformanceObj()
	{
		if (m_PerformanceObj != null)
		{
			UnityEngine.Object.Destroy(m_PerformanceObj);
			m_PerformanceObj = null;
		}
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

	public Vector3 GetBluePos()
	{
		return KiboDuelAPI.GetMapData().GetEndPos(ECampType.Blue);
	}

	public void ShowEnemyNpcSummonAnim()
	{
		int num = AzurWorld.service.map.GetObjectsIdByType(EWorldObjectType.Npc).SafeGetDataSlient(0, 0);
		if (num <= 0)
		{
			return;
		}
		Entity entity = AzurWorld.WorldMapMgr.TryGetEntity(num)?.entity;
		if (entity != null)
		{
			m_playableAnimator = entity.data.animator;
			entity.data.animator.SetBool(AnimParamHash.Invite, value: true);
			TimerMgr.instance.Stop(m_NpcAnimTimerId);
			if (m_playableAnimator != null)
			{
				m_NpcAnimTimerId = TimerMgr.instance.Once(UpdateNpcAnim, 2f);
			}
		}
	}

	private void UpdateNpcAnim(float d)
	{
		if (!(null == m_playableAnimator))
		{
			m_playableAnimator.SetBool(AnimParamHash.Invite, value: false);
			m_playableAnimator = null;
		}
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

	public Vector3 GetPos(int groupId, int index)
	{
		TDWorldPosPath data = TDWorldPosPathTable.GetData(m_scene_data.mapId, groupId, index);
		if (null == data)
		{
			return Vector3.zero;
		}
		return data.posPoint.ToVec3();
	}

	public bool IsPosValid()
	{
		if (BattleManager.kiBoFieldEntity == null || !BattleManager.kiBoFieldEntity.IsValid())
		{
			return false;
		}
		Entity entity = BattleManager.kiBoFieldEntity.GetEntity<KiBoFieldEntity>().data.bluePlayer.entity;
		if (entity == null)
		{
			return false;
		}
		entity.Transmit(ETransmitType.KiBoGetSummonPosData, m_DuelPosData);
		return m_DuelPosData.isPosValid;
	}
}
