using System;
using System.Collections.Generic;
using System.Linq;
using AK.Wwise;
using Azur.Gameplay.Condition;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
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
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config.Base;
using Lens.Gameplay.Modules.BigWorld.KiBoVersus.Ai;
using Lens.Gameplay.Modules.BigWorld.KiboDuelSimulator;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.World.Tools;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiboRingSimulatorSceneManager : BasePlay, IKiboBattleScene, IKiboDuelMgr, IWorldInstanceCreatedCallback
{
	public static int ReferenceID = -10086;

	private KiboDuelSceneData m_scene_data = new KiboDuelSceneData();

	private bool m_isInKiBoDuel;

	private bool m_isUseKiBoDuelData;

	private bool m_HasMgrInit;

	private int m_battleFieldEntityId;

	private int m_weatherEntityId;

	private int m_guideEntityId;

	private int m_CurrentLevel;

	private bool m_IsPrepareToKiboDuel;

	private int m_ColliderEntityAOIId;

	private bool m_HasKiboDuelInit;

	private EntityHandle m_BattleEntity;

	private bool m_ReceiveUITimeOver;

	public bool IsBattleExit;

	private KiBoDuelData m_duelData = new KiBoDuelData();

	private KiBoDuelPosData m_DuelPosData = new KiBoDuelPosData();

	private IKiboSummonAreaCtrl m_summonAreaCtrl;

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

	private RelaxTimelinePlayer m_RelaxTimelinePlayer;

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
			ETransmitType.KiBoArenaSummonStart
		},
		{
			EKiboDuelOpType.SummonConfirm,
			ETransmitType.KiBoArenaSummonConfirm
		},
		{
			EKiboDuelOpType.SummonCancel,
			ETransmitType.KiBoArenaSummonCancel
		},
		{
			EKiboDuelOpType.SummonReplace,
			ETransmitType.RingSimulatorBack
		},
		{
			EKiboDuelOpType.SummonClear,
			ETransmitType.KiBoArenaClearSummonData
		}
	};

	private AzurPlayCommonDegradeItem m_degradeItem;

	private Dictionary<int, ECampType> m_GroupCampMap = new Dictionary<int, ECampType>();

	private KiBoSimpleTerrainMono m_simpleTerrain;

	private float m_curTime;

	private float m_updateInterval;

	private List<EntityHandle> m_kiBoEntities = new List<EntityHandle>();

	private List<KiBoDuelAreaData> m_neutralAreaList = new List<KiBoDuelAreaData>();

	private EffectPool.EffectHandleRef m_SceneEffect;

	private EffectPool.EffectHandleRef m_SceneEffect_Offset;

	private EffectPool.EffectHandleRef m_LineEffect;

	private float m_NeutralAreaLen;

	private GameObject m_PerformanceObj;

	public BirdViewRotateNewCameraTacticsManager m_birdViewTactic;

	private Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator m_playableAnimator;

	private int m_NpcAnimTimerId;

	public KiBoRingSimulatorCardGroup redKiBoRingSimulatorCardGroup => KiboDuelSimulatorManager.instance.redKiBoRingSimulatorCardGroup;

	public KiBoRingPlayerCardGroup blueKiBoRingPlayerCardGroup => KiboDuelSimulatorManager.instance.blueKiBoRingPlayerCardGroup;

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
			UIManager.RegisterEvent(EUIStatus.Showed, OnPageOpened);
			UIManager.RegisterEvent(EUIStatus.Closed, OnPageClose);
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		m_RelaxTimelinePlayer?.Update(deltaTime);
	}

	protected override void OnDispose()
	{
		UnregisterWorldBattleDegradeItems();
		m_RelaxTimelinePlayer?.Dispose();
		m_RelaxTimelinePlayer = null;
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
		if (m_battleFieldEntityId > 0)
		{
			m_BattleEntity = null;
			EntityManager.RemoveEntityWithEntityId(m_battleFieldEntityId);
			m_battleFieldEntityId = 0;
		}
		if (m_weatherEntityId > 0)
		{
			EntityManager.RemoveEntityWithEntityId(m_weatherEntityId);
			m_weatherEntityId = 0;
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
		DisposePlayerUnitAdapter();
		m_simpleTerrain = null;
		AudioManager.Play("Stop_Music_Qibo_Challenge");
		DestroyGuideEntity();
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
			CreateBattleFieldEntity();
			CreateGuideEntity();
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
				AzurWorld.KiboArenaSystemMgr.EnterKiboArena();
				m_IsLoadingEnd = true;
				AzurWorld.KiboDuelSystemSceneMgr.OpenKiboArenaUI();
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
		if (m_IsPreloadDone && m_IsPagePetDuelOpen && m_IsLoadingEnd && Macro.IsKiboDuelSimulator)
		{
			KiboDuelSimulatorManager.instance.setPosAndRot();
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
		if (m_isInKiBoDuel && m_CheckIsTeleport)
		{
			m_CheckIsTeleport = false;
			OnPreloadDone();
		}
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
		CreatBirdViewCamera();
		PlayLineEffect();
		InitAreaEffect();
		CreateCollider();
		StartRelaxTimelinePlayer();
	}

	private void StartRelaxTimelinePlayer()
	{
		if (Macro.IsKiboRingSimulator)
		{
			if (m_RelaxTimelinePlayer == null)
			{
				m_RelaxTimelinePlayer = new RelaxTimelinePlayer(IsRelaxTimelineBattleStage);
			}
			m_RelaxTimelinePlayer.Start();
		}
	}

	private bool IsRelaxTimelineBattleStage()
	{
		if (!Macro.IsKiboRingSimulator || !m_isInKiBoDuel || IsBattleExit || m_BattleEntity == null || !m_BattleEntity.IsValid())
		{
			return false;
		}
		KiBoPVEProperty kiBoPVEProperty = m_BattleEntity.GetEntity<KiBoFieldEntity>()?.data?.kiBoPveProperty;
		if (kiBoPVEProperty != null && kiBoPVEProperty.uiCountDownInit && kiBoPVEProperty.startTimeStamp > 0f)
		{
			return kiBoPVEProperty.isTimeUpdate;
		}
		return false;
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

	private void CreateWeatherEntity()
	{
		if (m_weatherEntityId <= 0)
		{
			m_weatherEntityId = EntityManager.CreateGenericEntity(OnWeatherEntityCreated);
		}
	}

	private void OnWeatherEntityCreated(EntityHandle entity)
	{
		GenericEntity entity2 = entity.GetEntity<GenericEntity>();
		entity2.data.SetEntityType(EEntityType.WeatherEntity);
		_ = (m_scene_data.tdKiboDuelMap.GetPointBlue() + m_scene_data.tdKiboDuelMap.GetPointRed()) / 2f;
		entity2.data.SetPosition(m_PosPathRoot.position);
		entity2.AddSystem(ClassManager.Get<EffectSystem>());
		entity2.AddSystem(ClassManager.Get<AliveElementSystem>());
	}

	public EntityHandle GetWeatherEntity()
	{
		return EntityManager.GetEntity(m_weatherEntityId);
	}

	private void CreateGuideEntity()
	{
		if (m_guideEntityId <= 0)
		{
			m_guideEntityId = EntityManager.CreateGenericEntity(OnGuideEntityCreated);
		}
	}

	private void OnGuideEntityCreated(EntityHandle entity)
	{
		UniTask.Void(async () =>
		{
			GenericEntity genericEntity = entity.GetEntity<GenericEntity>();
			string guideFsmPath = GetMapData().GetGuideFsmPath(0);
			if (string.IsNullOrEmpty(guideFsmPath))
			{
				(genericEntity.data as GenericData).fsmPath = "Config/Battle/KiBoFsm/GuideFsm/ast_guide_fsm_kiboaeran_debug.asset";
			}
			else
			{
				(genericEntity.data as GenericData).fsmPath = guideFsmPath;
			}
			genericEntity.data.transform.name = "KiBoDuelArenaGuide";
			await genericEntity.AddSystem(ClassManager.Get<AliveGraphFsmSystem>());
			genericEntity.Transmit(ETransmitType.SetAliveFsmInitActive, null);
		});
	}

	private void DestroyGuideEntity()
	{
		if (m_guideEntityId > 0)
		{
			EntityManager.RemoveEntityWithEntityId(m_guideEntityId);
			m_guideEntityId = 0;
		}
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
		m_RelaxTimelinePlayer?.Suspend();
		if (m_battleFieldEntityId > 0)
		{
			m_BattleEntity = null;
			EntityManager.RemoveImmediateEntityWithEntityId(m_battleFieldEntityId);
			m_battleFieldEntityId = 0;
		}
		if (m_weatherEntityId > 0)
		{
			EntityManager.RemoveImmediateEntityWithEntityId(m_weatherEntityId);
			m_weatherEntityId = 0;
		}
		DestroyGuideEntity();
		m_IsPagePetDuelOpen = false;
		m_IsLoadingEnd = false;
		m_ReceiveUITimeOver = false;
		m_EnableSummon = true;
		m_EnableSkill = true;
		m_summonAreaCtrl.OnExitKiBoDuel();
		KiboDuelAPI.KiBoSummonCancel();
		KiboDuelAPI.KiBoSummonClear();
		if (m_birdViewTactic != null)
		{
			m_birdViewTactic.SetEnabled(isEnable: false);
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
			if (m_ColliderEntityAOIId > 0)
			{
				AzurWorld.AOI.RemoveItem(m_ColliderEntityAOIId);
				m_ColliderEntityAOIId = 0;
			}
			EntityManager.MainPlayer.entity.Transmit(ETransmitType.KiboArenaEnd, null);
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
			PrefabManager.Instance.InstantiateAsync($"Config/KiboDuel/pre_pos_path_root_{prefabID}.prefab", EAssetOperationModule.World, OnKiBoDuelRootLoaded);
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
			CreateWeatherEntity();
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
			EntityManager.MainPlayer.entity?.Transmit(ETransmitType.KiboArenaStart, null);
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
			MJLog.LogError("{0} Load Fail", $"Config/KiboDuel/pre_pos_path_root_{tDKiboDuelMap.art}.prefab");
		}
	}

	private void OnSvrSceneEnter(EWorldEvent id, VarList args = null)
	{
	}

	private void OnSvrSceneLeave(EWorldEvent id, VarList args)
	{
		RelaxTimelinePlayer.ReleaseSceneCache();
		UnpreloadComponent.UnmarkReference(ReferenceID);
	}

	public int GetSelfTowerId()
	{
		return 0;
	}

	public int GetEnemyTowerId()
	{
		return 0;
	}

	public ETransmitType GetTransmitType(EKiboDuelOpType opType)
	{
		m_TransmitTypeDict.TryGetValue(opType, out var value);
		return value;
	}

	private void RegisterWorldBattleDegradeItems()
	{
		m_degradeItem = AzurPlayCommonDegradeItem.Register("KiboRingSimulatorSceneManager.OnWorldUpdate", Macro.EWorldDegradeSlot.KiboRingSimulatorSceneManager);
	}

	private void UnregisterWorldBattleDegradeItems()
	{
		AzurPlayCommonDegradeItem.Unregister(ref m_degradeItem);
	}

	private void InitSceneData(TDKiboDuel td, Transform posPathRoot)
	{
		KiBoPosPathMono component = posPathRoot.gameObject.GetComponent<KiBoPosPathMono>();
		if (null != component)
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
			LoadDataFromPrefab(posPathRoot, component);
		}
		KiboArenaMapMono component2 = posPathRoot.gameObject.GetComponent<KiboArenaMapMono>();
		if (null != component2)
		{
			if (component2.kiboSimpleTerrain != null)
			{
				m_simpleTerrain = component2.kiboSimpleTerrain;
			}
			KiboDuelArenaSummonAreaCtrl kiboDuelArenaSummonAreaCtrl = new KiboDuelArenaSummonAreaCtrl();
			kiboDuelArenaSummonAreaCtrl.Init(component2);
			m_summonAreaCtrl = kiboDuelArenaSummonAreaCtrl;
			m_scene_data.Init(component2);
		}
	}

	private void LoadDataFromPrefab(Transform posPathRoot, KiBoPosPathMono mono)
	{
		Vector3 selfCampAreaPos = mono.selfCampAreaPos;
		Vector3 enemyCampAreaPos = mono.enemyCampAreaPos;
		Vector3 neutralCampAreaPos = mono.neutralCampAreaPos;
		m_tempSelfCampVerticesList.AddRange(mono.selfCampVerticesList);
		m_tempEnemyCampVerticesList.AddRange(mono.enemyCampVerticesList);
		if (mono.neutralCampVerticesList != null)
		{
			m_tempNeutralCampVerticesList.AddRange(mono.neutralCampVerticesList);
		}
		if (mono.kiboSimpleTerrain != null)
		{
			m_simpleTerrain = mono.kiboSimpleTerrain;
		}
		foreach (KiBoFieldMono blockField in mono.blockFields)
		{
			List<Vector3> list = new List<Vector3>();
			list.AddRange(blockField.verticesList);
			m_tempBlockVerticesList.Add(list);
		}
		m_NeutralAreaLen = mono.neutralLength;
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
			WorldDataPosPath component = child.gameObject.GetComponent<WorldDataPosPath>();
			if (!(component != null))
			{
				continue;
			}
			ECampType value2 = ECampType.None;
			m_GroupCampMap.TryGetValue(component.posPathGroup, out value2);
			if (component.funcType == EWorldPosPathType.Pos)
			{
				if (value2 == ECampType.Blue || value2 == ECampType.Red)
				{
					m_scene_data.endPosDict.TryAdd(value2, child.position);
				}
			}
			else if (component.funcType == EWorldPosPathType.Path && (value2 == ECampType.Blue || value2 == ECampType.Red))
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
		Vector3 areaCenterPos = GetAreaCenterPos();
		Vector3 frontLinePos = mono.neutralCampAreaPos + normalized * (0.5f * mono.neutralLength);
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
		KiBoSummonAreaCtrl kiBoSummonAreaCtrl = new KiBoSummonAreaCtrl();
		kiBoSummonAreaCtrl.Init(m_tempBlockVerticesList, m_tempSelfCampVerticesList, selfCampAreaPos, m_tempEnemyCampVerticesList, enemyCampAreaPos, m_scene_data.endPosDict.get_Item(ECampType.Blue), m_scene_data.endPosDict.get_Item(ECampType.Red), GetScale().z, areaCenterPos, frontLinePos);
		m_summonAreaCtrl = kiBoSummonAreaCtrl;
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
		Vector3 scale = GetScale();
		float originSummonAreaLen = scale.x / 2f;
		Vector3 dir = GetAreaDir();
		if (!TDMediaPackTable.TryGetVfxPrefab("pre_level_qibobattle_range_3", out var vfxPrefab) || !TDMediaPackTable.TryGetVfxPrefab("pre_level_qibobattle_range_2", out var blueCampEffectPath))
		{
			return;
		}
		m_SceneEffect = EffectManager.GetEffectHandleRef(vfxPrefab, Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect e, EffectPool.EffectHandleRef effectRef) =>
		{
			e.ReBindParent(GlobalEffectManager.globalEffectNode.transform);
			e.transform.position = GetAreaCenterPos() + originSummonAreaLen / 2f * dir;
			e.transform.rotation = Quaternion.AngleAxis(-90f, Vector3.up) * Quaternion.LookRotation(dir);
			KiboDuelGrid effectGrid = e.gameObject.GetComponent<KiboDuelGrid>();
			effectGrid.InitParts();
			effectGrid.SetOpenDirection(KiboDuelGrid.OpenDirection.Left);
			effectGrid.SetSize(originSummonAreaLen, scale.z);
			m_SceneEffect_Offset = EffectManager.GetEffectHandleRef(blueCampEffectPath, Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect effect, EffectPool.EffectHandleRef effectHandleRef) =>
			{
				effect.ReBindParent(GlobalEffectManager.globalEffectNode.transform);
				effect.transform.position = GetAreaCenterPos() - originSummonAreaLen / 2f * dir;
				effect.transform.rotation = Quaternion.AngleAxis(-90f, Vector3.up) * Quaternion.LookRotation(-dir);
				effectGrid = effect.gameObject.GetComponent<KiboDuelGrid>();
				effectGrid.InitParts();
				effectGrid.SetOpenDirection(KiboDuelGrid.OpenDirection.Left);
				effectGrid.SetSize(originSummonAreaLen, scale.z);
			});
		});
	}

	private void PlayLineEffect()
	{
		if (!m_LineEffect.IsValid() && TDMediaPackTable.TryGetVfxPrefab("pre_kibo_advance_line", out var vfxPrefab))
		{
			Vector3 scale = new Vector3(GetScale().x, 1f, 1f);
			Vector3 dir = GetAreaDir();
			Vector3 centerPos = GetAreaCenterPos();
			m_LineEffect = EffectManager.GetEffectHandleRef(vfxPrefab, Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect e, EffectPool.EffectHandleRef effectRef) =>
			{
				m_LineEffect = effectRef;
				e = effectRef.effect;
				e.ReBindParent(GlobalEffectManager.globalEffectNode.transform);
				e.transform.localScale = scale;
				e.Play();
				e.gameObject.transform.rotation = Quaternion.LookRotation(dir);
				e.gameObject.transform.position = centerPos;
			});
		}
	}

	private Vector3 GetScale()
	{
		return m_scene_data.GetScale();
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
		if (m_LineEffect.IsValid())
		{
			EffectManager.FreeEffectHandleRef(m_LineEffect);
			m_LineEffect = default;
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
		m_birdViewTactic = CameraManager.GetTactics(ECameraType.BirdViewRotateNew) as BirdViewRotateNewCameraTacticsManager;
		if (m_birdViewTactic == null)
		{
			m_birdViewTactic = CameraManager.CreateBirdViewRotateNewTactics();
		}
		else
		{
			m_birdViewTactic.InitializeConfig();
		}
		m_birdViewTactic.SetEnabled(isEnable: true);
	}

	public void SwitchBirdView()
	{
	}

	public void ResumeKiboDuel(bool enable)
	{
	}

	public Vector3 GetBluePos()
	{
		return m_scene_data.GetEndPos(ECampType.Blue);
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
		entity.Transmit(ETransmitType.KiBoArenaGetSummonPosData, m_DuelPosData);
		return m_DuelPosData.isPosValid;
	}

	public void ForceEnd(bool flag)
	{
		ECampType eCampType = (flag ? ECampType.Red : ECampType.Blue);
		List<EntityHandle> list = new List<EntityHandle>();
		EntityManager.GetKiBoList(list);
		foreach (EntityHandle item in list)
		{
			KiBoEntity entity = item.GetEntity<KiBoEntity>();
			if (entity != null && entity.data.campType == eCampType)
			{
				item.KillAliveEntity(entity.data.entityId);
			}
		}
	}
}
