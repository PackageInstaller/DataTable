using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Service;
using Cysharp.Threading.Tasks;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.KiBoVersus.Ai;
using Lens.Gameplay.UI;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Azur.Gameplay.KiboDuelArena;

public class KiboDuelArenaManager : BasePlay<EKiboDuelArenaEvent>, IKiboDuelMgr
{
	private enum EArenaStatusBlockReason
	{
		None,
		RuntimeOrConfigNotReady,
		BattleLoadNotReported,
		ExitMissingResult,
		PresentationNotReady,
		StingerStageInvalid,
		StingerResultMissing
	}

	private ulong m_summonCd;

	private bool m_canSummon = true;

	private KiboDuelArenaFlowController m_FlowCtrl;

	private bool m_IsSceneRuntimeReady;

	private bool m_IsPresentationReady;

	private bool m_HasReportedLoadingPageComplete;

	public BirdViewRotateNewCameraTacticsManager m_birdViewTactic;

	public LastKillCameraTacticsManager m_lastKillTactic;

	private int m_globalTimeScaleId;

	private readonly object m_AudioEndStateToken = new object();

	private int m_dungeonId;

	private int m_guideEntityId;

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
			ETransmitType.KiBoArenaReplaceConfirm
		},
		{
			EKiboDuelOpType.SummonClear,
			ETransmitType.KiBoArenaClearSummonData
		},
		{
			EKiboDuelOpType.SummonChangePos,
			ETransmitType.KiBoArenaChangeSummonPos
		}
	};

	private KiBoDuelPosData m_DuelPosData = new KiBoDuelPosData();

	private KiBoRingPlayerCardGroup m_blueKiBoRingPlayerCardGroup;

	private AzurPlayCommonDegradeItem m_degradeItem;

	private bool m_IsInKiboDuel;

	private bool m_IsEnemyLeave;

	private Dictionary<ulong, int> m_EntityDict = new Dictionary<ulong, int>();

	private Dictionary<ulong, int> m_SelfPlayerCreateEntityDict = new Dictionary<ulong, int>();

	private Dictionary<ulong, int> m_EnemyPlayerCreateEntityDict = new Dictionary<ulong, int>();

	private Dictionary<ulong, int> m_SelfInFightEntityDict = new Dictionary<ulong, int>();

	private Dictionary<ulong, int> m_EnemyInFightEntityDict = new Dictionary<ulong, int>();

	private HashSet<ulong> m_ControlObjects = new HashSet<ulong>();

	private List<KiboDuelPVPPlayerInfo> m_playerInfos = new List<KiboDuelPVPPlayerInfo>();

	private SCKiboDuelArenaResultInfo m_KiboDuelArenaResultInfo;

	private ulong m_MyHeroGuid;

	private ulong m_EnemyHeroGuid;

	private bool m_IsArenaConfigApplied;

	private uint m_ArenaDungeonId;

	private KiboDuelArenaStingerStage m_StingerStage;

	private bool m_HasReportedPlayerLoadFinish;

	private readonly Dictionary<ulong, KiBoSummonData> m_PendingInFightChanges = new Dictionary<ulong, KiBoSummonData>();

	private KiboDuelArenaStatus m_LastBlockedStatus;

	private EKiboDuelStageType m_LastBlockedStage;

	private EArenaStatusBlockReason m_LastBlockReason;

	public bool canSummon => m_canSummon;

	public bool IsSceneRuntimeReady => m_IsSceneRuntimeReady;

	internal bool IsArenaConfigApplied => m_IsArenaConfigApplied;

	public int dungeonId => m_dungeonId;

	public KiBoRingPlayerCardGroup blueKiBoRingPlayerCardGroup => m_blueKiBoRingPlayerCardGroup;

	public bool IsEnemyLeave => m_IsEnemyLeave;

	public List<KiboDuelPVPPlayerInfo> playerInfos => m_playerInfos;

	public SCKiboDuelArenaResultInfo KiboDuelArenaResultInfo => m_KiboDuelArenaResultInfo;

	public KiboDuelArenaStatus serverStatus { get; private set; }

	public ulong statusEndtime { get; private set; }

	public bool HasReportedPlayerLoadFinish => m_HasReportedPlayerLoadFinish;

	internal override void Create()
	{
		base.Create();
		AddNetMessageListeners();
	}

	internal override void Dispose()
	{
		EntityManager.entityBirthHandler.Remove(OnEntityBirth);
		RemoveNetMessageListeners();
		ResetArenaSyncState();
		m_ControlObjects.Clear();
		base.Dispose();
	}

	protected override void OnCreate()
	{
		base.OnCreate();
		RegisterWorldBattleDegradeItems();
	}

	protected override void OnDispose()
	{
		UnregisterWorldBattleDegradeItems();
		base.OnDispose();
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_degradeItem.TryGetUpdateDeltaTime(deltaTime, out deltaTime) && m_FlowCtrl != null)
		{
			m_FlowCtrl.Update(deltaTime);
		}
	}

	public void Initialize()
	{
		m_IsSceneRuntimeReady = false;
		m_IsPresentationReady = false;
		m_HasReportedLoadingPageComplete = false;
		EntityManager.entityBirthHandler.Add(OnEntityBirth);
		m_FlowCtrl = new KiboDuelArenaFlowController();
		m_FlowCtrl.Create();
		m_IsInKiboDuel = true;
		m_canSummon = true;
		KiboDuelAPI.SetKiboDuelMgr(this);
		OnArenaRuntimeInitialized();
	}

	public void PrepareForNewArenaRound()
	{
		m_HasReportedLoadingPageComplete = false;
		AzurWorld.KiboArenaSystemMgr.SetHasSyncLevelId(ret: false);
		ResetArenaSyncState();
	}

	public bool CanEnterArenaPresentation()
	{
		if (!m_IsInKiboDuel || !IsSceneRuntimeReady || (serverStatus != KiboDuelArenaStatus.KiboDuelArenaStatusFirst && !HasReportedPlayerLoadFinish))
		{
			return false;
		}
		switch (serverStatus)
		{
		case KiboDuelArenaStatus.KiboDuelArenaStatusFirst:
		case KiboDuelArenaStatus.KiboDuelArenaStatusRegular:
		case KiboDuelArenaStatus.KiboDuelArenaStatusFinish:
			return true;
		case KiboDuelArenaStatus.KiboDuelArenaStatusStinger:
		{
			KiboDuelArenaStingerStage storyStageType = m_FlowCtrl.data.storyStageType;
			if (storyStageType != KiboDuelArenaStingerStage.KiboDuelArenaStingerStageFirst)
			{
				return storyStageType == KiboDuelArenaStingerStage.KiboDuelArenaStingerStageFinish;
			}
			return true;
		}
		default:
			return false;
		}
	}

	public bool TryEnterArenaPresentation(Action onBeforeUIOpen = null)
	{
		if (m_IsInKiboDuel)
		{
			return m_FlowCtrl?.GetComponent<UIFlowComponent>()?.TryEnterArenaPresentation(onBeforeUIOpen) == true;
		}
		return false;
	}

	public void ReportLoadingPageCompleteIfNeeded()
	{
		if (!m_HasReportedLoadingPageComplete && serverStatus == KiboDuelArenaStatus.KiboDuelArenaStatusFirst && AzurWorld.KiboArenaSystemMgr.GetIsPvpMode())
		{
			m_HasReportedLoadingPageComplete = true;
			StoreManager.GetStore<KiboArenaStore>().ReqLoadingPageComplete();
		}
	}

	public void NotifyArenaPresentationReady()
	{
		m_IsPresentationReady = true;
		TryApplyLatestArenaStatus();
	}

	public void NotifyArenaLoadingInterrupted()
	{
		if (m_IsInKiboDuel)
		{
			m_FlowCtrl?.GetComponent<UIFlowComponent>()?.NotifyArenaLoadingInterrupted();
		}
	}

	public void SetSummonEnable(bool enable)
	{
		m_canSummon = enable;
	}

	public void SetSummonCd(ulong cd)
	{
		m_summonCd = cd;
	}

	public void EnterKiboDuelArena()
	{
		EntityManager.MainPlayer?.GetEntity<PlayerEntity>()?.AddKiboArenaSystemUpdate();
		m_FlowCtrl.OnEnterArena();
		CreatBirdViewCamera();
		CreatLastKillViewCamera();
		EntityManager.MainPlayer?.GetEntity<AliveEntity>()?.Transmit(ETransmitType.KiboArenaStart, null);
		SetMainPlayerInvulnerable(enable: true);
		m_summonCd = 0uL;
		EntityManager.entityBirthHandler.Add(OnEntityBirthHandler);
		FindWeatherEntity();
		CreateGuideEntity();
		m_IsSceneRuntimeReady = true;
		StoreManager.GetStore<KiboArenaStore>().ClearCampaignCreateGuard();
		TryApplyLatestArenaStatus();
	}

	public void ExitKiboDuelArena()
	{
		m_IsSceneRuntimeReady = false;
		m_IsPresentationReady = false;
		Clean();
		m_IsInKiboDuel = false;
		KiboDuelAPI.SetKiboDuelMgr(null);
		EntityManager.entityBirthHandler.Remove(OnEntityBirth);
		EntityManager.MainPlayer?.GetEntity<AliveEntity>()?.Transmit(ETransmitType.KiboArenaEnd, null);
		SetMainPlayerInvulnerable(enable: false);
		m_FlowCtrl.Dispose();
		m_FlowCtrl = null;
		ResetArenaSyncState();
		m_summonCd = 0uL;
		EntityManager.MainPlayer?.GetEntity<PlayerEntity>()?.RemoveKiboArenaSystemUpdate();
		AudioManager.Play("Stop_Music_GamePlay_Qibo_Ring_PVP_InGame");
	}

	public void RestartDuel()
	{
		Clean();
	}

	public void StartPreload()
	{
		m_FlowCtrl.StartPreload();
	}

	public bool CheckPreloadEnd()
	{
		int num = 1 & ((m_FlowCtrl?.CheckPreloadEnd() ?? false) ? 1 : 0);
		if (num != 0)
		{
			AzurWorld.KiboDuelArenaMgr.Dispatch(EKiboDuelArenaEvent.PreloadEnd);
		}
		return (byte)num != 0;
	}

	public float GetPreloadProgress()
	{
		return 1f;
	}

	private void SetKiboDuelType(ClientKiboDuelType duelType)
	{
		if (duelType == ClientKiboDuelType.None)
		{
			AzurWorld.KiboArenaSystemMgr.SetHasSyncLevelId(ret: false);
		}
		KiboDuelAPI.kiboDuelType = duelType;
	}

	public EntityHandle GetKiboByGuid(ulong guid)
	{
		if (m_EntityDict == null)
		{
			return null;
		}
		if (m_EntityDict.TryGetValue(guid, out var value))
		{
			return EntityManager.GetEntity(value);
		}
		return null;
	}

	public EntityHandle GetKiboBySourcePetGuid(ulong srcPetGuid)
	{
		int value = 0;
		EntityHandle result = null;
		if (m_SelfPlayerCreateEntityDict.TryGetValue(srcPetGuid, out value) || m_EnemyPlayerCreateEntityDict.TryGetValue(srcPetGuid, out value))
		{
			result = EntityManager.GetEntity(value);
		}
		return result;
	}

	public EntityHandle GetMyPlayerControllingEntity()
	{
		return EntityManager.GetAliveEntityByUUID(m_MyHeroGuid);
	}

	public EntityHandle GetEnemyPlayerControllingEntity()
	{
		return EntityManager.GetAliveEntityByUUID(m_EnemyHeroGuid);
	}

	private void Clean()
	{
		EntityManager.RemoveAllBullets();
		foreach (KeyValuePair<ulong, int> item in m_EntityDict)
		{
			EntityManager.RemoveEntityWithEntityId(item.Value);
		}
		SetKiboDuelType(ClientKiboDuelType.None);
		AzurWorld.KiboDuelSystemMgr.SetPlayercampType(0u);
		ResetArenaRoundSyncState();
		m_EntityDict.Clear();
		m_SelfPlayerCreateEntityDict.Clear();
		m_EnemyPlayerCreateEntityDict.Clear();
		m_SelfInFightEntityDict.Clear();
		m_EnemyInFightEntityDict.Clear();
		EntityManager.MainPlayer?.entity?.Transmit(ETransmitType.KiBoArenaClearSummonData, null);
		KiBoDuelStore store = StoreManager.GetStore<KiBoDuelStore>();
		foreach (KeyValuePair<ulong, int> arenaNpc in store.arenaNpcList)
		{
			EntityManager.RemoveEntityWithEntityId(arenaNpc.Value);
		}
		store.arenaNpcList.Clear();
		if (m_birdViewTactic != null)
		{
			m_birdViewTactic.SetEnabled(isEnable: false);
		}
		if (m_lastKillTactic != null)
		{
			m_lastKillTactic.SetEnabled(isEnable: false);
		}
		RemoveTimeScaleChange();
		m_canSummon = true;
		m_MyHeroGuid = 0uL;
		m_EnemyHeroGuid = 0uL;
		KiboVersusAIUtility.IsPausePlayerAi(pause: true);
		ORCAMoveManager.ClearAgents();
		ORCAMoveManager.ClearObstacles();
		m_blueKiBoRingPlayerCardGroup?.Clear();
		EntityManager.entityBirthHandler.Remove(OnEntityBirthHandler);
		DestroyGuideEntity();
		m_ControlObjects.Clear();
	}

	private void InitConfigData(TDDungeon dungeonTd)
	{
		if (!(null == dungeonTd))
		{
			m_dungeonId = dungeonTd.id;
			m_FlowCtrl.SceneData.Clear();
			TDKiboDuelMap mapTd = default;
			if (dungeonTd.dungeonType == 400)
			{
				TDKiboDuel data = TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(dungeonTd.gameplayID);
				_ = data.id;
				mapTd = TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetData(data.mapId);
				m_FlowCtrl.SceneData.Init(data, mapTd);
				SetKiboDuelType(ClientKiboDuelType.KiboRing_PVE);
			}
			else if (dungeonTd.dungeonType == 401)
			{
				TDKiboDuelPvp data2 = TDBaseTable<TDKiboDuelPvpTable, TDKiboDuelPvp, int>.GetData(dungeonTd.gameplayID);
				_ = data2.id;
				mapTd = TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetData(data2.art);
				m_FlowCtrl.SceneData.Init(data2, mapTd);
				SetKiboDuelType(ClientKiboDuelType.KiboRing_PVP);
			}
			m_FlowCtrl.data.mapId = mapTd.id;
			m_FlowCtrl.SceneData.difficulty = dungeonTd.dungeonGroupOrder;
			m_FlowCtrl.SceneData.tdDungeon = dungeonTd;
			StoreManager.GetStore<KiBoDuelStore>().SetCurChallengeLevelId(dungeonTd.gameplayID);
			AzurWorld.KiboArenaSystemMgr.SetHasSyncLevelId(ret: true);
			Dispatch(EKiboDuelArenaEvent.KiboArenaLevelUpdate);
		}
	}

	private void OnEntityBirth(EntityHandle e)
	{
		if (e != null)
		{
			bool flag = e.GetEntity<KiBoEntity>() != null;
			bool flag2 = (e.GetEntity<HeroEntity>() != null || e.GetEntity<KiBoRingNpcEntity>() != null) && m_EnemyHeroGuid != 0L && e.GetData<AliveData>().UUID == m_EnemyHeroGuid;
			if (flag || flag2)
			{
				TryReportPlayerLoadFinish();
			}
		}
	}

	private void TryReportPlayerLoadFinish()
	{
		if (m_HasReportedPlayerLoadFinish || !m_IsInKiboDuel)
		{
			return;
		}
		KiboArenaStore store = StoreManager.GetStore<KiboArenaStore>();
		if (store.AllFormationPetGuid.Count + store.allEnemyPetGuid.Count == 0 || !AreKiboEntitiesReady(store.AllFormationPetGuid) || !AreKiboEntitiesReady(store.allEnemyPetGuid))
		{
			return;
		}
		if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVP)
		{
			EntityHandle enemyPlayerControllingEntity = GetEnemyPlayerControllingEntity();
			if (m_EnemyHeroGuid == 0L || enemyPlayerControllingEntity == null || !enemyPlayerControllingEntity.IsValid())
			{
				return;
			}
		}
		m_HasReportedPlayerLoadFinish = true;
		NetManager.SendMessage(CSProtoIDType.CSProtoMultiCampaignPlayerLoadFinish);
	}

	private bool AreKiboEntitiesReady(List<ulong> petGuids)
	{
		for (int i = 0; i < petGuids.Count; i++)
		{
			EntityHandle kiboBySourcePetGuid = GetKiboBySourcePetGuid(petGuids.get_Item(i));
			if (kiboBySourcePetGuid == null || !kiboBySourcePetGuid.IsValid() || kiboBySourcePetGuid.GetEntity<KiBoEntity>() == null)
			{
				return false;
			}
		}
		return true;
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
		m_birdViewTactic.EnsureInputRegistered();
	}

	private void CreatLastKillViewCamera()
	{
		m_lastKillTactic = CameraManager.GetTactics(ECameraType.LastKill) as LastKillCameraTacticsManager;
		if (m_lastKillTactic == null)
		{
			m_lastKillTactic = CameraManager.CreateLastKillTactics();
		}
	}

	public void SwitchBirdView()
	{
	}

	public void ResumeKiboDuel(bool enable)
	{
	}

	private void SetMainPlayerInvulnerable(bool enable)
	{
		if (enable)
		{
			EntityManager.MainPlayer?.entity?.AddSystem(ClassManager.Get<UnbelievableSystem>());
		}
		else
		{
			EntityManager.MainPlayer?.entity?.RemoveSystem<UnbelievableSystem>();
		}
	}

	private void OnEntityBirthHandler(EntityHandle obj)
	{
		if (obj.entity is AliveEntity aliveEntity && aliveEntity.data.configId == 1000014)
		{
			InitializeWeatherEntity(aliveEntity);
		}
	}

	private void FindWeatherEntity()
	{
		EntityHandle aliveEntityByUUIDFast = EntityManager.GetAliveEntityByUUIDFast(1873497444987126350uL);
		if (aliveEntityByUUIDFast != null)
		{
			AliveEntity entity = aliveEntityByUUIDFast.GetEntity<AliveEntity>();
			if (entity != null)
			{
				InitializeWeatherEntity(entity);
			}
		}
	}

	private void InitializeWeatherEntity(AliveEntity aliveEntity)
	{
		aliveEntity.data.SetEntityType(EEntityType.WeatherEntity);
		if (AzurWorld.service.TryGetServerItemRecord(aliveEntity.data.UUID, FightObjType.FOMapItem, out var record) && record.playerNetworkState.HasValue)
		{
			aliveEntity.data.SetPlayerNetworkState(record.playerNetworkState.Value);
		}
		aliveEntity.Transmit(ETransmitType.SyncWeatherControlState, null);
	}

	public void ApplyTimeScaleChange()
	{
		EnterAudioState(EKiboArenaAudioState.End, m_AudioEndStateToken);
		if (m_globalTimeScaleId == 0)
		{
			m_globalTimeScaleId = TimeScaleManager.SetGlobalTimeScaleForever(BattleConfigManager.Data.arenaEndingTimeScale, TimeScalePriority.KiboArena, ECampTypeFilter.ALL, EEntityTypeFilter.Alive, syncCameraTimeScale: true);
		}
	}

	public void RemoveTimeScaleChange()
	{
		ExitAudioState(EKiboArenaAudioState.End, m_AudioEndStateToken);
		if (m_globalTimeScaleId != 0)
		{
			TimeScaleManager.RemoveGlobalTimeScale(m_globalTimeScaleId);
			m_globalTimeScaleId = 0;
		}
	}

	private void CreateGuideEntity()
	{
		if (!string.IsNullOrEmpty(GetMapData().GetGuideFsmPath(0)) && m_guideEntityId <= 0)
		{
			m_guideEntityId = EntityManager.CreateGenericEntity(OnGuideEntityCreated);
		}
	}

	private void OnGuideEntityCreated(EntityHandle entity)
	{
		UniTask.Void(async () =>
		{
			GenericEntity genericEntity = entity.GetEntity<GenericEntity>();
			genericEntity.data.transform.name = "KiBoDuelArenaGuide";
			(genericEntity.data as GenericData).fsmPath = GetMapData().GetGuideFsmPath(0);
			await genericEntity.AddSystem(ClassManager.Get<AliveGraphFsmSystem>());
			genericEntity.Transmit(ETransmitType.SetAliveFsmInitActive, null);
		});
	}

	public void DestroyGuideEntity()
	{
		if (m_guideEntityId > 0)
		{
			EntityManager.RemoveEntityWithEntityId(m_guideEntityId);
			m_guideEntityId = 0;
		}
	}

	public bool LastKillValid()
	{
		if (m_lastKillTactic != null)
		{
			return m_lastKillTactic.cineMachineCamera.LookAt != null;
		}
		return false;
	}

	public void FocusOn(int loseCamp)
	{
		if (CameraManager.GetTactics(ECameraType.SkillTimeline) == null || !CameraManager.GetTactics(ECameraType.SkillTimeline).enable)
		{
			m_lastKillTactic.SetEnabled(isEnable: true);
			m_birdViewTactic.SetEnabled(isEnable: false);
		}
	}

	private void RegisterWorldBattleDegradeItems()
	{
		m_degradeItem = AzurPlayCommonDegradeItem.Register("KiboDuelArenaManager.OnUpdate", Macro.EWorldDegradeSlot.KiboDuelArenaManager);
	}

	private void UnregisterWorldBattleDegradeItems()
	{
		AzurPlayCommonDegradeItem.Unregister(ref m_degradeItem);
	}

	public bool IsInKiBoDuel()
	{
		return m_IsInKiboDuel;
	}

	public bool IsPosValid()
	{
		EntityManager.MainPlayer?.entity?.Transmit(ETransmitType.KiBoArenaGetSummonPosData, m_DuelPosData);
		return m_DuelPosData.isPosValid;
	}

	public void SetCurrentLevelBuff(List<int> buffList)
	{
	}

	public void EndKiboDuel(bool isSelf)
	{
	}

	public bool IsInSummonArea(ECampType campType, Vector3 pos, float colliderParm = 0f, bool isGlobal = false)
	{
		KiboDuelArenaSummonAreaCtrl summonAreaCtrl = m_FlowCtrl.data.summonAreaCtrl;
		if (summonAreaCtrl.IsInSummonArea(campType, pos, colliderParm, isGlobal))
		{
			return !summonAreaCtrl.IsInBlockArea(pos, colliderParm);
		}
		return false;
	}

	public UniTask WaitSceneRootReady(CancellationToken cancellationToken)
	{
		return m_FlowCtrl.GetComponent<SceneComponent>().WaitSceneRootReady(cancellationToken);
	}

	public bool HasSimpleTerrain()
	{
		return m_FlowCtrl.GetComponent<SceneComponent>().HasSimpleTerrain();
	}

	public bool GetSimpleTerrainHeight(Vector3 pos, out float height)
	{
		return m_FlowCtrl.GetComponent<SceneComponent>().GetSimpleTerrainHeight(pos, out height);
	}

	public void ShowSummonRangeEffect(bool isGlobal)
	{
		m_FlowCtrl?.GetComponent<SceneComponent>()?.ShowSummonRangeEffect(isGlobal);
	}

	public void HideSummonRangeEffect()
	{
		m_FlowCtrl?.GetComponent<SceneComponent>()?.HideSummonRangeEffect();
	}

	public void ClearAreaEffect()
	{
		m_FlowCtrl?.GetComponent<SceneComponent>()?.ClearAreaEffect();
	}

	public bool IsInSelfSummonArea(Vector3 pos, float colliderParm, bool isGlobal)
	{
		return IsInSummonArea(KiboDuelDefine.SelfCamp, pos, colliderParm, isGlobal);
	}

	public void GetSummonAreaLinePosList(ECampType campType, List<Vector3> linePosList)
	{
		if (linePosList != null)
		{
			linePosList.Clear();
			KiboDuelArenaSummonAreaCtrl summonAreaCtrl = m_FlowCtrl.data.summonAreaCtrl;
			if (campType == KiboDuelDefine.SelfCamp)
			{
				summonAreaCtrl.GetSelfForwardLinePosList(linePosList);
			}
			else if (campType == KiboDuelDefine.EnemyCamp)
			{
				summonAreaCtrl.GetEnemyForwardLinePosList(linePosList);
			}
		}
	}

	public ETransmitType GetTransmitType(EKiboDuelOpType opType)
	{
		m_TransmitTypeDict.TryGetValue(opType, out var value);
		return value;
	}

	public KiboDuelSceneData GetMapData()
	{
		return m_FlowCtrl?.SceneData;
	}

	public KiboDuelArenaRuntimeData GetRuntimeData()
	{
		return m_FlowCtrl?.data;
	}

	public void SetEnemyLeave(bool isEnemyLeave)
	{
		m_IsEnemyLeave = isEnemyLeave;
	}

	public void EnterAudioState(EKiboArenaAudioState state, object token)
	{
		m_FlowCtrl?.GetComponent<KiboArenaAudioComponent>()?.EnterState(state, token);
	}

	public void ExitAudioState(EKiboArenaAudioState state, object token)
	{
		m_FlowCtrl?.GetComponent<KiboArenaAudioComponent>()?.ExitState(state, token);
	}

	private void NotifyAudioAttentionChanged()
	{
		m_FlowCtrl?.GetComponent<KiboArenaAudioComponent>()?.NotifyAttentionChanged();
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
		if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVE)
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
			MJLog.LogError("[KIBODUEL_DEBUG][{0}] unfind in m_EntityDict  call: HandleOwnerControl isAdd:{1} agentUid:{2}", entityGuid, isAdd, agentUid, ELogModule.NestCoop);
		}
	}

	public void SendQuitMessage()
	{
		NetManager.SendMessage(CSProtoIDType.CSProtoMultiCampaignQuit);
	}

	private void AddNetMessageListeners()
	{
		NetManager.AddListener<SCKiboDuelPVPAllInfo>(CSProtoIDType.SCProtoKiboDuelPVPAllInfoSync, OnSocket_11700);
		NetManager.AddListener<SCKiboDuelArenaResultInfo>(CSProtoIDType.SCProtoKiboDuelArenaResultInfoSync, OnSocket_11806);
		NetManager.AddListener<SCKiboDuelArenaInfo>(CSProtoIDType.SCProtoKiboDuelArenaInfoSync, OnSocket_11800);
		NetManager.AddListener<KiboDuelPVPPlayerInfo>(CSProtoIDType.SCProtoKiboDuelSingleInfoSync, OnSocket_11801);
		NetManager.AddListener<SCKiboInFightChange>(CSProtoIDType.SCProtoKiboInFightChange, OnInFightChange);
		NetManager.AddListener<SummonTimelinePlaySync>(CSProtoIDType.SCProtoSummonTimelinePlaySync, OnSummonTimelinePlaySync);
		NetManager.AddListener<SCKiboDuelArenaStingerInfo>(CSProtoIDType.SCProtoKiboDuelArenaStingerInfoSync, OnSocket_11807);
		NetManager.AddListener<KiboDuelSkillPauseSync>(CSProtoIDType.SCProtoKiboDuelSkillPauseSync, OnSkillPauseSync);
	}

	private void RemoveNetMessageListeners()
	{
		NetManager.RemoveListener<SCKiboDuelPVPAllInfo>(CSProtoIDType.SCProtoKiboDuelPVPAllInfoSync, OnSocket_11700);
		NetManager.RemoveListener<SCKiboDuelArenaResultInfo>(CSProtoIDType.SCProtoKiboDuelArenaResultInfoSync, OnSocket_11806);
		NetManager.RemoveListener<SCKiboDuelArenaInfo>(CSProtoIDType.SCProtoKiboDuelArenaInfoSync, OnSocket_11800);
		NetManager.RemoveListener<KiboDuelPVPPlayerInfo>(CSProtoIDType.SCProtoKiboDuelSingleInfoSync, OnSocket_11801);
		NetManager.RemoveListener<SCKiboInFightChange>(CSProtoIDType.SCProtoKiboInFightChange, OnInFightChange);
		NetManager.RemoveListener<SCKiboDuelArenaStingerInfo>(CSProtoIDType.SCProtoKiboDuelArenaStingerInfoSync, OnSocket_11807);
		NetManager.RemoveListener<SummonTimelinePlaySync>(CSProtoIDType.SCProtoSummonTimelinePlaySync, OnSummonTimelinePlaySync);
		NetManager.RemoveListener<KiboDuelSkillPauseSync>(CSProtoIDType.SCProtoKiboDuelSkillPauseSync, OnSkillPauseSync);
	}

	private void OnSummonTimelinePlaySync(int errorCode, SummonTimelinePlaySync sync)
	{
		if (errorCode == 0 && sync != null && m_IsInKiboDuel && KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVE && sync.play)
		{
			KiBoSummonTimelinePlayData args = new KiBoSummonTimelinePlayData
			{
				play = sync.play,
				startTime = sync.startTime,
				isKeySummon = sync.isKeySummon
			};
			EntityManager.MainPlayer?.entity?.Transmit(ETransmitType.KiBoArenaSummonTimelinePlaySync, args);
		}
	}

	private void OnSkillPauseSync(int errorCode, KiboDuelSkillPauseSync arg)
	{
		if (errorCode == 0 && arg != null && m_IsInKiboDuel)
		{
			KiBoArenaPerformUtil.EnableKiboArenaPerformPause(arg.guid, arg.pause);
		}
	}

	private void OnInFightChange(int arg1, SCKiboInFightChange arg2)
	{
		if (arg2 == null || arg2.changes == null)
		{
			return;
		}
		bool flag = !m_HasReportedPlayerLoadFinish || EntityManager.MainPlayer?.entity == null;
		foreach (KiboInFight change in arg2.changes)
		{
			KiBoSummonData value;
			if (flag)
			{
				if (!m_PendingInFightChanges.TryGetValue(change.kiboGuid, out value))
				{
					value = ClassManager.Get<KiBoSummonData>();
					m_PendingInFightChanges.Add(change.kiboGuid, value);
				}
			}
			else if (!m_PendingInFightChanges.Remove(change.kiboGuid, out value))
			{
				value = ClassManager.Get<KiBoSummonData>();
			}
			value.kiboEntityGuid = change.kiboGuid;
			value.state = ((!change.inFight) ? 1 : 2);
			value.pos = change.pos.ToClientPos();
			value.rot = change.angle;
			value.isFirst = change.isFirst;
			if (!flag)
			{
				ApplyInFightChange(value);
				ClassManager.Free(value);
			}
		}
		if (!flag)
		{
			RefreshInFightKiboData();
		}
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.KiboArenaInFightChange);
		NotifyAudioAttentionChanged();
	}

	private void ApplyInFightChange(KiBoSummonData data)
	{
		EntityManager.MainPlayer.entity.Transmit(ETransmitType.KiBoArenaSummonSync, data);
		if (data.state == 2)
		{
			EntityHandle aliveEntityByUUID = EntityManager.GetAliveEntityByUUID(data.kiboEntityGuid);
			if (aliveEntityByUUID != null && aliveEntityByUUID.IsValid())
			{
				AliveEntity entity = aliveEntityByUUID.GetEntity<AliveEntity>();
				int configId = aliveEntityByUUID.GetEntity<Entity>().data.configId;
				bool isPlayer = entity.data.campType == KiboDuelDefine.SelfCamp;
				ulong source_pet_guid = entity.data.source_pet_guid;
				AzurWorld.KiboDuelSystemMgr.HandleKiBoSummoned(configId, data.kiboEntityGuid, isPlayer, source_pet_guid);
			}
		}
	}

	private void RefreshInFightKiboData()
	{
		KiBoSummonGetInFightKiboData kiBoSummonGetInFightKiboData = ClassManager.Get<KiBoSummonGetInFightKiboData>();
		EntityManager.MainPlayer.entity.Transmit(ETransmitType.KiBoArenaGetInFightKibo, kiBoSummonGetInFightKiboData);
		m_SelfInFightEntityDict.Clear();
		m_EnemyInFightEntityDict.Clear();
		foreach (KeyValuePair<ulong, int> item in kiBoSummonGetInFightKiboData.selfInFightDict)
		{
			m_SelfInFightEntityDict.set_Item(item.Key, item.Value);
		}
		foreach (KeyValuePair<ulong, int> item2 in kiBoSummonGetInFightKiboData.enemyInFightDict)
		{
			m_EnemyInFightEntityDict.set_Item(item2.Key, item2.Value);
		}
		ClassManager.Free(kiBoSummonGetInFightKiboData);
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.KiboArenaInFightChange);
	}

	private void ReplayPendingInFightChanges()
	{
		if (m_PendingInFightChanges.Count == 0 || EntityManager.MainPlayer?.entity == null)
		{
			return;
		}
		foreach (KeyValuePair<ulong, KiBoSummonData> pendingInFightChange in m_PendingInFightChanges)
		{
			ApplyInFightChange(pendingInFightChange.Value);
		}
		ClearPendingInFightChanges();
		RefreshInFightKiboData();
	}

	private void ClearPendingInFightChanges()
	{
		foreach (KeyValuePair<ulong, KiBoSummonData> pendingInFightChange in m_PendingInFightChanges)
		{
			ClassManager.Free(pendingInFightChange.Value);
		}
		m_PendingInFightChanges.Clear();
	}

	public void OnKiboDead(bool isSelf, ulong srcGuid)
	{
		(isSelf ? m_SelfInFightEntityDict : m_EnemyInFightEntityDict).Remove(srcGuid, out var _);
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.KiboArenaInFightChange);
		if (isSelf)
		{
			NotifyAudioAttentionChanged();
		}
	}

	public void SimulatorOnKiboChange(bool isSelf, bool add, ulong srcGuid, int entityId)
	{
		Dictionary<ulong, int> dictionary = (isSelf ? m_SelfInFightEntityDict : m_EnemyInFightEntityDict);
		if (add)
		{
			dictionary.set_Item(srcGuid, entityId);
		}
		else
		{
			dictionary.Remove(srcGuid);
		}
	}

	public List<int> GetSelfListEnitityId()
	{
		return m_SelfInFightEntityDict.Values.ToList();
	}

	public List<int> GetEnemyListEnitityId()
	{
		return m_EnemyInFightEntityDict.Values.ToList();
	}

	public List<int> GetAliveEntityList(bool isSelf = true)
	{
		Dictionary<ulong, int> dictionary = (isSelf ? m_SelfPlayerCreateEntityDict : m_EnemyPlayerCreateEntityDict);
		List<int> list = new List<int>();
		foreach (KeyValuePair<ulong, int> item in dictionary)
		{
			KiBoEntity kiBoEntity = EntityManager.GetEntity(item.Value)?.GetEntity<KiBoEntity>();
			if (kiBoEntity != null && kiBoEntity.data.aliveProperty.hp > 0f)
			{
				list.Add(item.Value);
			}
		}
		return list;
	}

	public int GetKiboEntityCount(bool isSelf = true)
	{
		return (isSelf ? StoreManager.GetStore<KiboArenaStore>().AllFormationPetGuid : StoreManager.GetStore<KiboArenaStore>().allEnemyPetGuid).Count;
	}

	private void OnSocket_11801(int errorCode, KiboDuelPVPPlayerInfo rspData)
	{
		if (errorCode == 0 && rspData != null && rspData.attr != null)
		{
			KiBoDuelStore store = StoreManager.GetStore<KiBoDuelStore>();
			store.ClearArenaStore();
			if (serverStatus != KiboDuelArenaStatus.KiboDuelArenaStatusRegular)
			{
				store.ClearRecordData();
			}
			store.SyncKiBoDuelHeroInfo(rspData.attr.heroInfo);
			if (rspData.attr.heroInfo != null)
			{
				store.curPetDuelHeroGuid = rspData.attr.heroInfo.heroGuid;
			}
			store.SyncArenaPetInfos(rspData.playerId, rspData.attr.infos);
			m_ArenaDungeonId = rspData.dungeonId;
			m_IsArenaConfigApplied = false;
			AzurWorld.KiboDuelSystemMgr.SetPlayercampType(rspData.playerCamp);
			TryApplyArenaConfig();
			TryApplyLatestArenaStatus();
		}
	}

	private void OnSocket_11700(int errorCode, SCKiboDuelPVPAllInfo rspData)
	{
		if (errorCode != 0 || rspData == null || rspData.playerInfoes == null)
		{
			return;
		}
		KiBoDuelStore store = StoreManager.GetStore<KiBoDuelStore>();
		for (int i = 0; i < rspData.playerInfoes.Count; i++)
		{
			bool flag = rspData.playerInfoes.get_Item(i).playerId == AzurWorld.playerMgr.myPlayerId;
			ulong heroGuid = rspData.playerInfoes.get_Item(i).attr.heroInfo.heroGuid;
			if (flag)
			{
				m_MyHeroGuid = heroGuid;
			}
			else
			{
				if (flag)
				{
					continue;
				}
				m_EnemyHeroGuid = heroGuid;
				bool isNpc = KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVE;
				if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVP && rspData.playerInfoes.get_Item(i).isRobot)
				{
					isNpc = true;
					int robotId = (int)rspData.playerInfoes.get_Item(i).robotId;
					TDKiboDuelRobot data = TDBaseTable<TDKiboDuelRobotTable, TDKiboDuelRobot, int>.GetData(robotId);
					if (null == data)
					{
						MJLog.LogError("[ARENA] missing pvp robot config. robotId:{0}", robotId, ELogModule.KiboArena);
					}
					else
					{
						m_FlowCtrl.SceneData.Init(data);
					}
				}
				store.SyncArenaPetInfos(rspData.playerInfoes.get_Item(i).playerId, rspData.playerInfoes.get_Item(i).attr.infos, isNpc);
			}
		}
		m_playerInfos = rspData.playerInfoes;
		foreach (KiboDuelPVPPlayerInfo playerInfo in rspData.playerInfoes)
		{
			if (playerInfo.isRobot && playerInfo.name == string.Empty)
			{
				playerInfo.name = StoreManager.GetStore<KiboArenaStore>().enemyName;
			}
		}
	}

	private void OnSocket_11806(int errorCode, SCKiboDuelArenaResultInfo rspData)
	{
		if (errorCode == 0 && rspData != null)
		{
			m_KiboDuelArenaResultInfo = rspData;
			TryApplyLatestArenaStatus();
		}
	}

	private void OnSocket_11800(int errorCode, SCKiboDuelArenaInfo rspData)
	{
		if (errorCode != 0 || rspData == null)
		{
			return;
		}
		if (m_HasReportedPlayerLoadFinish)
		{
			ReplayPendingInFightChanges();
		}
		KiboDuelArenaStatus kiboDuelArenaStatus = serverStatus;
		serverStatus = rspData.status;
		statusEndtime = rspData.statusEndtime;
		if (serverStatus != KiboDuelArenaStatus.KiboDuelArenaStatusStinger)
		{
			m_StingerStage = KiboDuelArenaStingerStage.KiboDuelArenaStingerStageInvalid;
		}
		if (rspData.ShouldSerializeIsCompetition())
		{
			AzurWorld.KiboArenaSystemMgr.SetCurIsRankMode(rspData.isCompetition);
		}
		AzurWorld.KiboArenaSystemMgr.SetCurKiboArenaMode_Sync(rspData.enterType);
		if (kiboDuelArenaStatus != rspData.status)
		{
			Dispatch(EKiboDuelArenaEvent.ServerStatusChanged, VarList.Get() < serverStatus);
		}
		else
		{
			Dispatch(EKiboDuelArenaEvent.ServerStatusEndTimeChanged, VarList.Get() < statusEndtime);
		}
		TryApplyLatestArenaStatus();
		if (rspData.status == KiboDuelArenaStatus.KiboDuelArenaStatusStart)
		{
			if (m_blueKiBoRingPlayerCardGroup == null)
			{
				m_blueKiBoRingPlayerCardGroup = new KiBoRingPlayerCardGroup(KiboDuelDefine.SelfCamp);
			}
			m_blueKiBoRingPlayerCardGroup.InitKiBoCardList();
		}
		if (rspData.inSpeedStage)
		{
			Dispatch(EKiboDuelArenaEvent.KiboBattleSpeedChanged, VarList.Get() < rspData.inSpeedStage);
		}
		if (rspData.costChange)
		{
			Dispatch(EKiboDuelArenaEvent.KiboCostSpeedChanged, VarList.Get() < rspData.costChange);
		}
	}

	private void OnSocket_11807(int errorCode, SCKiboDuelArenaStingerInfo rspData)
	{
		if (errorCode == 0 && rspData != null)
		{
			m_StingerStage = (KiboDuelArenaStingerStage)rspData.stage;
			Dispatch(EKiboDuelArenaEvent.StoryStatusChanged, VarList.Get() < (int)rspData.stage);
			TryApplyLatestArenaStatus();
		}
	}

	private void OnArenaRuntimeInitialized()
	{
		KiBoArenaPerformUtil.ResetKiboArenaPerformPause();
		m_IsArenaConfigApplied = false;
		TryApplyArenaConfig();
		TryApplyLatestArenaStatus();
	}

	private void TryApplyArenaConfig()
	{
		if (m_ArenaDungeonId != 0 && !m_IsArenaConfigApplied && m_FlowCtrl != null)
		{
			InitConfigData(TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData((int)m_ArenaDungeonId));
			m_IsArenaConfigApplied = true;
		}
	}

	private void TryApplyLatestArenaStatus()
	{
		if (serverStatus == KiboDuelArenaStatus.KiboDuelArenaStatusNone || m_FlowCtrl == null)
		{
			return;
		}
		if (serverStatus == KiboDuelArenaStatus.KiboDuelArenaStatusStinger)
		{
			if (m_StingerStage != KiboDuelArenaStingerStage.KiboDuelArenaStingerStageInvalid)
			{
				m_FlowCtrl.data.storyStageType = m_StingerStage;
			}
		}
		else
		{
			m_FlowCtrl.data.storyStageType = KiboDuelArenaStingerStage.KiboDuelArenaStingerStageInvalid;
		}
		EKiboDuelStageType eKiboDuelStageType = MapArenaStatusToStage(serverStatus);
		if (eKiboDuelStageType != EKiboDuelStageType.None && CanApplyArenaStatus(eKiboDuelStageType))
		{
			FsmComponent component = m_FlowCtrl.GetComponent<FsmComponent>();
			if (component == null)
			{
				MJLog.LogError("[FSM] Fsm component not found!", ELogModule.KiboArena);
			}
			else if (component.CurrentStageType != eKiboDuelStageType)
			{
				m_LastBlockedStatus = KiboDuelArenaStatus.KiboDuelArenaStatusNone;
				m_LastBlockedStage = EKiboDuelStageType.None;
				m_LastBlockReason = EArenaStatusBlockReason.None;
				component.TransitionToStage(eKiboDuelStageType);
			}
		}
	}

	private bool CanApplyArenaStatus(EKiboDuelStageType targetStage)
	{
		if (targetStage == EKiboDuelStageType.Init || targetStage == EKiboDuelStageType.Start)
		{
			return true;
		}
		if (!m_IsSceneRuntimeReady || !m_IsArenaConfigApplied)
		{
			LogApplyArenaStatusBlocked(EArenaStatusBlockReason.RuntimeOrConfigNotReady);
			return false;
		}
		if (targetStage == EKiboDuelStageType.Battle && !m_HasReportedPlayerLoadFinish)
		{
			LogApplyArenaStatusBlocked(EArenaStatusBlockReason.BattleLoadNotReported);
			return false;
		}
		if (targetStage == EKiboDuelStageType.Exit)
		{
			if (m_KiboDuelArenaResultInfo == null)
			{
				LogApplyArenaStatusBlocked(EArenaStatusBlockReason.ExitMissingResult);
				return false;
			}
			return true;
		}
		if (!m_IsPresentationReady)
		{
			LogApplyArenaStatusBlocked(EArenaStatusBlockReason.PresentationNotReady);
			return false;
		}
		if (targetStage != EKiboDuelStageType.Story)
		{
			return true;
		}
		if (m_StingerStage == KiboDuelArenaStingerStage.KiboDuelArenaStingerStageInvalid)
		{
			LogApplyArenaStatusBlocked(EArenaStatusBlockReason.StingerStageInvalid);
			return false;
		}
		if (m_StingerStage == KiboDuelArenaStingerStage.KiboDuelArenaStingerStageFinish && m_KiboDuelArenaResultInfo == null)
		{
			LogApplyArenaStatusBlocked(EArenaStatusBlockReason.StingerResultMissing);
			return false;
		}
		return true;
	}

	private void LogApplyArenaStatusBlocked(EArenaStatusBlockReason reason)
	{
		EKiboDuelStageType eKiboDuelStageType = MapArenaStatusToStage(serverStatus);
		if (m_LastBlockedStatus != serverStatus || m_LastBlockedStage != eKiboDuelStageType || m_LastBlockReason != reason)
		{
			m_LastBlockedStatus = serverStatus;
			m_LastBlockedStage = eKiboDuelStageType;
			m_LastBlockReason = reason;
		}
	}

	private void ResetArenaSyncState()
	{
		ResetArenaRoundSyncState();
		m_IsArenaConfigApplied = false;
		m_ArenaDungeonId = 0u;
		m_LastBlockedStatus = KiboDuelArenaStatus.KiboDuelArenaStatusNone;
		m_LastBlockedStage = EKiboDuelStageType.None;
		m_LastBlockReason = EArenaStatusBlockReason.None;
	}

	private void ResetArenaRoundSyncState()
	{
		KiBoArenaPerformUtil.ResetKiboArenaPerformPause();
		serverStatus = KiboDuelArenaStatus.KiboDuelArenaStatusNone;
		statusEndtime = 0uL;
		m_StingerStage = KiboDuelArenaStingerStage.KiboDuelArenaStingerStageInvalid;
		m_KiboDuelArenaResultInfo = null;
		m_HasReportedPlayerLoadFinish = false;
		ClearPendingInFightChanges();
	}

	private EKiboDuelStageType MapArenaStatusToStage(KiboDuelArenaStatus status)
	{
		return status switch
		{
			KiboDuelArenaStatus.KiboDuelArenaStatusReady => EKiboDuelStageType.Init, 
			KiboDuelArenaStatus.KiboDuelArenaStatusStart => EKiboDuelStageType.Start, 
			KiboDuelArenaStatus.KiboDuelArenaStatusFirst => EKiboDuelStageType.FirstKiboPick, 
			KiboDuelArenaStatus.KiboDuelArenaStatusRegular => EKiboDuelStageType.Battle, 
			KiboDuelArenaStatus.KiboDuelArenaStatusFinish => EKiboDuelStageType.Settle, 
			KiboDuelArenaStatus.KiboDuelArenaStatusStinger => EKiboDuelStageType.Story, 
			KiboDuelArenaStatus.KiboDuelArenaStatusExit => EKiboDuelStageType.Exit, 
			_ => EKiboDuelStageType.None, 
		};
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
			ulong unitId2 = objAppearIndexData.cliBattleData.unitId;
			Vector3 pos = objAppearIndexData.cliBattleData.fobjBaseData.moveInfo.pos.ToClientPos();
			int num = 0;
			KiBoSummonData kiBoSummonData = ClassManager.Get<KiBoSummonData>();
			kiBoSummonData.kiBoGuid = sourcePetGuid;
			kiBoSummonData.kiboEntityGuid = unitId2;
			kiBoSummonData.pos = pos;
			kiBoSummonData.rot = objAppearIndexData.cliBattleData.fobjBaseData.moveInfo.angle;
			kiBoSummonData.skinId = (int)objAppearIndexData.cliBattleData.petBaseData.skinId;
			bool inFight = objAppearIndexData.cliBattleData.petBaseData.inFight;
			kiBoSummonData.state = ((!inFight) ? 1 : 2);
			EntityManager.MainPlayer.entity.Transmit(ETransmitType.KiboArenaSummonAllKibo, kiBoSummonData);
			num = kiBoSummonData.entityId;
			ClassManager.Free(kiBoSummonData);
			m_EntityDict.set_Item(unitId2, num);
			bool flag = StoreManager.GetStore<KiboArenaStore>().AllFormationPetGuid.Contains(sourcePetGuid);
			if (flag)
			{
				m_SelfPlayerCreateEntityDict.set_Item(sourcePetGuid, num);
			}
			else
			{
				m_EnemyPlayerCreateEntityDict.set_Item(sourcePetGuid, num);
			}
			Dictionary<ulong, int> dictionary = (flag ? m_SelfInFightEntityDict : m_EnemyInFightEntityDict);
			bool flag2;
			if (inFight)
			{
				flag2 = !dictionary.TryGetValue(sourcePetGuid, out var value2) || value2 != num;
				dictionary.set_Item(sourcePetGuid, num);
			}
			else
			{
				flag2 = dictionary.Remove(sourcePetGuid);
			}
			if (flag2 && m_HasReportedPlayerLoadFinish)
			{
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.KiboArenaInFightChange);
			}
			TryReportPlayerLoadFinish();
			return true;
		}
		case FightObjType.FOKiboDuelTower:
		case FightObjType.FOKiboDuelThisClam:
			return true;
		case FightObjType.FOBotHero:
		{
			ulong unitId = objAppearIndexData.cliBattleData.unitId;
			KiboDuelSceneData mapData = GetMapData();
			if (mapData == null)
			{
				MJLog.LogError("[ARENA] create bot hero failed. map data is null. guid:{0}", unitId, ELogModule.KiboArena);
				return true;
			}
			int worldSpawnerId = 0;
			int unitPropertyId = 500836;
			if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVE)
			{
				worldSpawnerId = mapData.GetWorldSpawnerId();
			}
			else if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVP && !mapData.TryGetRobotNpcConfig(out worldSpawnerId, out unitPropertyId))
			{
				MJLog.LogError("[ARENA] create pvp robot failed. invalid robot config. guid:{0}", unitId, ELogModule.KiboArena);
				return true;
			}
			if (worldSpawnerId <= 0 || unitPropertyId <= 0)
			{
				MJLog.LogError("[ARENA] create bot hero failed. invalid config. type:{0} guid:{1} spawner:{2} unitProperty:{3}", KiboDuelAPI.kiboDuelType, unitId, worldSpawnerId, unitPropertyId, ELogModule.KiboArena);
				return true;
			}
			int value = EntityManager.CreateKiBoRingNpcEntity(new EntityManager.CreateKiBoRingNpcData
			{
				uuid = unitId,
				campType = ECampType.Red,
				unitPropertyId = unitPropertyId,
				spawnId = worldSpawnerId,
				rot = Quaternion.Euler(new Vector3(0f, objAppearIndexData.cliBattleData.fobjBaseData.moveInfo.angle, 0f)),
				pos = objAppearIndexData.cliBattleData.fobjBaseData.moveInfo.pos.ToClientPos()
			}, (EntityHandle npcEntity) =>
			{
				npcEntity.entity.Transmit(ETransmitType.HideAllHud, null);
				AzurWorld.Instance.SetEntityAttachToNode(npcEntity, "[Node-OtherPlayer]");
			});
			store.arenaNpcList.set_Item(unitId, value);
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
		StoreManager.GetStore<KiBoDuelStore>();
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
			KiBoSummonData kiBoSummonData = new KiBoSummonData();
			kiBoSummonData.kiBoGuid = record.srcGuid;
			kiBoSummonData.kiboEntityGuid = record.entityGuid;
			EntityManager.MainPlayer.entity.Transmit(ETransmitType.KiBoArenaKiboDisappear, kiBoSummonData);
			bool flag = false;
			bool flag2 = false;
			if (m_SelfPlayerCreateEntityDict.Remove(record.srcGuid, out value))
			{
				flag = m_SelfInFightEntityDict.Remove(record.srcGuid);
				flag2 = flag;
			}
			else if (m_EnemyPlayerCreateEntityDict.Remove(record.srcGuid, out value))
			{
				flag = m_EnemyInFightEntityDict.Remove(record.srcGuid);
			}
			if (flag)
			{
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.KiboArenaInFightChange);
				if (flag2)
				{
					NotifyAudioAttentionChanged();
				}
			}
			return true;
		}
		return false;
	}
}
