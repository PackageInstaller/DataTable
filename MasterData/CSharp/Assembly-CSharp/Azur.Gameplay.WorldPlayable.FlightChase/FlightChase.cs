using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Gameplay.Modules.BigWorld.Core.Enum;
using Gameplay.Tools.RailEditor;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.BlackMask;
using Protocal.Cs;
using UnityEngine;
using YooAsset;

namespace Azur.Gameplay.WorldPlayable.FlightChase;

public class FlightChase : IPlayableModule, IClass
{
	public enum EState
	{
		[Tooltip("未初始化时的默认状态")]
		None,
		[Tooltip("已经初始化,还未开始的静止状态")]
		Idle,
		[Tooltip("玩法开始状态,预加载,重置位置等等")]
		Start,
		[Tooltip("已经开始过一次,重新开始的开始状态")]
		Restart,
		[Tooltip("可以控制移动的游玩状态")]
		Playing,
		[Tooltip("正在播放玩法内剧情(非QTE)")]
		Story,
		[Tooltip("正在处于QTE表演中")]
		QTE,
		[Tooltip("失败暂停状态")]
		Fail,
		[Tooltip("已胜利")]
		Success,
		[Tooltip("正在放弃重置状态")]
		Cancelling
	}

	public enum EStartMainControlResetState
	{
		None,
		CreatePlayerHandler,
		SwitchToSpecificHero,
		RideOnFakeMount,
		ResetTransform,
		Finish
	}

	private const float RESET_BLACKMASK_MAX_DURATION = 30f;

	private const float MIN_RESET_DURATION = 1f;

	private const string MONSTER_BEVTREE_CHASING_KEY = "isChasing";

	private const string MONSTER_BEVTREE_START_CHASE_TRIGGER_KEY = "startChase";

	private PlayableUnit m_PlayableUnit;

	private EStartMainControlResetState m_StartMainControlResetState;

	private bool m_IsInMonsterReset;

	private bool m_IsQtePreloading;

	private FightChaseInitData m_InitData;

	private SkyBattleUiOption m_UiOption;

	private PlayableUnitAdapter m_PlayerHandler;

	private PlayableObjectBase m_MonsterPlayableObj;

	private EnemyGroupUnit m_MonsterEnemyGroup;

	private EnemyUnit m_MonsterUnit;

	private EntityHandle m_MonsterEntityHandle;

	private List<PlayableObjectBase> m_BoostCircleObjs = new List<PlayableObjectBase>();

	private RailConfig m_RailConfig;

	private AssetOperation m_RailConfigLoadOperation;

	private List<int> m_QteStoryIds = new List<int>();

	private bool m_HasRegisterRailMoveListener;

	private RailQTEConfig m_curQTEConfig;

	private Dictionary<int, int> m_qteTimeControl = new Dictionary<int, int>();

	private BlackMaskHandle m_BlackMaskHandle;

	private int m_BlackMaskTimerId;

	private int m_RestartMinDurationTimerId;

	private int m_AoiExcludeRangeId;

	private int m_DisableVoiceEntityId;

	private Vector3 m_EntrancePosition;

	private Quaternion m_EntranceRotation;

	private BlackMaskHandle m_CancelBlackMaskHandle;

	private int m_CancelCompleteTimerId;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public bool isUnique => true;

	PlayableUnit IPlayableModule.playableUnit
	{
		get
		{
			return m_PlayableUnit;
		}
		set
		{
			m_PlayableUnit = value;
		}
	}

	public EState curState { get; private set; }

	public float curHeroHp { get; private set; }

	public float curBossHp { get; private set; }

	private event Action<IPlayableModule> m_OnStartEvent;

	private event Action<IPlayableModule, bool> m_OnStopEvent;

	public void OnReset()
	{
		ClearCancelTransfer();
		if (curState != EState.Idle && curState != EState.None && curState != EState.Success)
		{
			CancelInternal();
		}
		m_PlayableUnit = null;
		ResetInitData();
		m_OnStartEvent = null;
		m_OnStopEvent = null;
	}

	public void OnCreate()
	{
	}

	public void OnPlayableStart()
	{
	}

	public void OnPlayableStop()
	{
	}

	public void RegisterOnStartEvent(Action<IPlayableModule> cb)
	{
		m_OnStartEvent += cb;
	}

	public void UnregisterOnStartEvent(Action<IPlayableModule> cb)
	{
		m_OnStartEvent -= cb;
	}

	public void RegisterOnStopEvent(Action<IPlayableModule, bool> cb)
	{
		m_OnStopEvent += cb;
	}

	public void UnregisterOnStopEvent(Action<IPlayableModule, bool> cb)
	{
		m_OnStopEvent -= cb;
	}

	public void Initialize(in FightChaseInitData initData)
	{
		if (curState != EState.None)
		{
			return;
		}
		if (initData.bossHp <= 0f || initData.heroHp <= 0f)
		{
			MJLog.LogError("【飞行追逐】玩法初始化失败,boss血量或玩家血量不合法,bossHp:{0},heroHp:{1}", initData.bossHp, initData.heroHp, ELogModule.Playable);
			return;
		}
		if (string.IsNullOrEmpty(initData.railConfigPath))
		{
			MJLog.LogError("【飞行追逐】玩法初始化失败,轨道资源路径不合法", ELogModule.Playable);
			return;
		}
		if (TDBaseTable<TDHeroTable, TDHero, int>.GetData(initData.specificHeroId) == null)
		{
			MJLog.LogError("【飞行追逐】玩法初始化失败,配置的专用角色id:{0}不合法,找不到对应配置,检查hero表", initData.specificHeroId, ELogModule.Playable);
			return;
		}
		if (TDBaseTable<TDPetTable, TDPet, int>.GetData(initData.fakeMountId) == null)
		{
			MJLog.LogError("【飞行追逐】玩法初始化失败,配置的专用坐骑id:{0}不合法,找不到对应配置,检查pet表", initData.fakeMountId, ELogModule.Playable);
			return;
		}
		if (!string.IsNullOrEmpty(initData.monsterTag))
		{
			m_PlayableUnit.TryGetFirstPlayableObject(initData.monsterTag, out m_MonsterPlayableObj);
		}
		if (m_MonsterPlayableObj == null)
		{
			MJLog.LogError("【飞行追逐】玩法初始化失败,追逐怪物的玩法子对象tag:{0} 不合法,找不到对应子对象", initData.monsterTag, ELogModule.Playable);
			ResetInitData();
			return;
		}
		if (!string.IsNullOrEmpty(initData.boostCircleTag))
		{
			m_PlayableUnit.TryGetPlayableObjects(initData.boostCircleTag, ref m_BoostCircleObjs);
		}
		m_InitData = initData;
		SetCurrentState(EState.Idle);
	}

	public void Start()
	{
		if (curState == EState.Idle)
		{
			if (!AzurWorld.playerMgr.myPlayerData.TryGetControllingEntPosRot(out m_EntrancePosition, out m_EntranceRotation))
			{
				MJLog.LogError("【飞行追逐】无法记录入口位置，取消开始玩法", ELogModule.Playable);
				return;
			}
			RailCameraTacticsBase.EnterCamera(ERailCameraType.Track);
			SetCurrentState(EState.Start);
		}
	}

	public void ReStart()
	{
		if (curState != EState.None)
		{
			SetCurrentState(EState.Restart);
		}
	}

	public void Stop()
	{
		if (curState != EState.None && curState != EState.Idle && curState != EState.Success)
		{
			CancelWithTransfer();
		}
	}

	private void ResetInitData()
	{
		curState = EState.None;
		m_InitData = default;
		m_MonsterPlayableObj = null;
		m_UiOption = null;
		curBossHp = 0f;
		curHeroHp = 0f;
		m_BoostCircleObjs.Clear();
		m_StartMainControlResetState = EStartMainControlResetState.None;
		m_IsInMonsterReset = false;
		m_IsQtePreloading = false;
	}

	private void ResetPlayingBusinessStates(bool resetPlayer = true)
	{
		CloseUiBlackMask();
		ExitRailCamera();
		TransmitStopTravelToEntities();
		EnableDisabledMainControlVoice();
		if (resetPlayer)
		{
			ResetPlayerHandler();
		}
		CloseUiPageSkyBattle();
		CloseUiPageSkyBattleFailure();
		DeleteOverrideBornPos();
		DestroyMonsterInstance();
		UnregisterStoryAndQteEvents();
		UnloadRailConfig();
		UnregisterHeroDamageCallback();
		UnRegisterRailMoveListener();
		RemoveClearWorld();
		DisposeResetTimer();
		ResetQteData();
	}

	private void CancelInternal()
	{
		ClearCancelTransfer();
		AzurWorld.PlayableUnitMgr.DispatchEvent(EPlayableEvent.OnFlightChaseFail, VarList.Get() < m_PlayableUnit.id);
		m_OnStopEvent?.Invoke(this, arg2: true);
		ResetPlayingBusinessStates();
		ForceLeaveBattle();
		SetCurrentState(EState.Idle);
		m_InitData.OnCancel?.Invoke();
	}

	private void ClearCancelTransfer()
	{
		if (m_CancelCompleteTimerId != 0)
		{
			TimerMgr.instance.Stop(m_CancelCompleteTimerId);
			m_CancelCompleteTimerId = 0;
		}
		m_CancelBlackMaskHandle?.Close("FlightChase.CancelReset");
		m_CancelBlackMaskHandle = null;
	}

	private void CancelWithTransfer()
	{
		if (curState == EState.None || curState == EState.Idle || curState == EState.Success || curState == EState.Cancelling)
		{
			return;
		}
		curState = EState.Cancelling;
		int capturedVersion = version;
		m_CancelBlackMaskHandle = BlackMaskManager.Instance.Play(BlackMaskHelper.CreatePlayable(isWhite: false, 0.2f, 0.3f, 0f, blockInput: true, isContinuous: false, isSkipFadeIn: false, autoClose: false, closeKiboLoading: true, (bool success) =>
		{
			if (capturedVersion == version && curState == EState.Cancelling)
			{
				if (!success)
				{
					CancelInternal();
				}
				else
				{
					ResetPlayingBusinessStates(resetPlayer: false);
					ForceLeaveBattle();
					AzurWorld.positionMgr.ClientTransferStartFlow(m_EntrancePosition, m_EntranceRotation.eulerAngles, ETranslateLoadingType.NearNoBlack, () =>
					{
						if (capturedVersion == version && curState == EState.Cancelling)
						{
							ResetPlayerHandler();
							m_CancelCompleteTimerId = TimerMgr.instance.Once((float _) =>
							{
								CompleteCancel(capturedVersion);
							}, 1.5f, "flightChaseCancel");
						}
					});
				}
			}
		}));
	}

	private void CompleteCancel(int capturedVersion)
	{
		if (capturedVersion != version || curState != EState.Cancelling)
		{
			return;
		}
		m_CancelCompleteTimerId = 0;
		BlackMaskHandle cancelBlackMaskHandle = m_CancelBlackMaskHandle;
		m_CancelBlackMaskHandle = null;
		Action onCancel = m_InitData.OnCancel;
		curState = EState.Idle;
		try
		{
			AzurWorld.PlayableUnitMgr.DispatchEvent(EPlayableEvent.OnFlightChaseFail, VarList.Get() < m_PlayableUnit.id);
			m_OnStopEvent?.Invoke(this, arg2: true);
			onCancel?.Invoke();
		}
		finally
		{
			cancelBlackMaskHandle?.Close("FlightChase.CancelComplete");
		}
	}

	private void SetCurrentState(EState state)
	{
		if (curState == state || (curState == EState.Cancelling && state != EState.Idle))
		{
			return;
		}
		_ = curState;
		switch (state)
		{
		case EState.Start:
			CreateAccelerateCircles();
			OverridePlayerResetPos();
			RegisterStoryAndQteEvents();
			curState = state;
			ClearWorld();
			BeginStartReset();
			AzurWorld.PlayableUnitMgr.DispatchEvent(EPlayableEvent.OnFlightChaseRestart, VarList.Get() < m_PlayableUnit.id);
			m_InitData.OnRestart?.Invoke();
			m_OnStartEvent?.Invoke(this);
			break;
		case EState.Restart:
			curState = state;
			TransmitPauseTravelToEntities();
			SetMonsterBehaviorTreeChasing(isChasing: false);
			if (m_InitData.debugMode)
			{
				UnloadRailConfig();
			}
			BeginStartReset();
			AzurWorld.PlayableUnitMgr.DispatchEvent(EPlayableEvent.OnFlightChaseRestart, VarList.Get() < m_PlayableUnit.id);
			m_InitData.OnRestart?.Invoke();
			m_OnStartEvent?.Invoke(this);
			break;
		case EState.Playing:
			if (curState == EState.Fail || curState == EState.Success)
			{
				return;
			}
			SetMonsterBehaviorTreeChasing(isChasing: true);
			break;
		case EState.Story:
		case EState.QTE:
			SetMonsterBehaviorTreeChasing(isChasing: false);
			TransmitPauseTravelToEntities();
			break;
		case EState.Fail:
			curState = state;
			SetMonsterBehaviorTreeChasing(isChasing: false);
			TransmitPauseTravelToEntities();
			OpenUiPageSkyBattleFailure();
			AzurWorld.PlayableUnitMgr.DispatchEvent(EPlayableEvent.OnFlightChaseFail, VarList.Get() < m_PlayableUnit.id);
			break;
		case EState.Success:
			curState = state;
			AzurWorld.PlayableUnitMgr.DispatchEvent(EPlayableEvent.OnFlightChaseSuccess, VarList.Get() < m_PlayableUnit.id);
			m_InitData.OnSuccess?.Invoke();
			m_OnStopEvent?.Invoke(this, arg2: true);
			ResetPlayingBusinessStates();
			ForceLeaveBattle();
			break;
		}
		curState = state;
	}

	private void BeginStartReset()
	{
		m_StartMainControlResetState = EStartMainControlResetState.None;
		m_IsInMonsterReset = true;
		OpenUiBlackMask();
		StartResetTimer();
		CheckAndLoadRailConfig();
		CheckAndResetMainControlToStart();
		CheckAndResetMonsterToStart();
		ResetHpDataToStart();
		ResetQteData();
	}

	private void CheckAndFinishStartReset()
	{
		if ((curState != EState.Start && curState != EState.Restart) || m_IsInMonsterReset || m_RailConfig == null || m_IsQtePreloading || m_StartMainControlResetState != EStartMainControlResetState.Finish || m_RestartMinDurationTimerId != 0)
		{
			return;
		}
		EState eState = curState;
		SetCurrentState(EState.Playing);
		RegisterRailMoveListener();
		switch (eState)
		{
		case EState.Restart:
			if (m_InitData.debugMode)
			{
				TransmitTravelStartToEntities();
			}
			else
			{
				TransmitResumeTravelToEntities(-1, -1);
			}
			break;
		case EState.Start:
			TransmitTravelStartToEntities();
			break;
		default:
			MJLog.LogError("【飞行追逐】未知状态,开始失败", ELogModule.Playable);
			break;
		}
		CloseUiBlackMask();
		m_InitData.OnStartPlay?.Invoke();
		SetCameraStartPos();
		OpenUiPageSkyBattle();
	}

	private void StartResetTimer()
	{
		if (m_RestartMinDurationTimerId == 0)
		{
			m_RestartMinDurationTimerId = TimerMgr.instance.Once(OnResetTimeUp, 1f, "flightChaseReset");
		}
	}

	private void OnResetTimeUp(float _)
	{
		m_RestartMinDurationTimerId = 0;
		CheckAndFinishStartReset();
	}

	private void DisposeResetTimer()
	{
		if (m_RestartMinDurationTimerId != 0)
		{
			TimerMgr.instance.Stop(m_RestartMinDurationTimerId);
			m_RestartMinDurationTimerId = 0;
		}
	}

	private void OverridePlayerResetPos()
	{
		AzurWorld.playerMgr.ReqChangePlayerExtraStatus(WorldMapPlayerStatusType.WmpstSightsee, 0uL, null);
	}

	private void DeleteOverrideBornPos()
	{
		AzurWorld.playerMgr.ReqChangePlayerExtraStatus(WorldMapPlayerStatusType.WmpstNormal, 0uL, null);
	}

	private void CheckAndResetMainControlToStart()
	{
		if (curState == EState.Start || curState == EState.Restart)
		{
			m_StartMainControlResetState = EStartMainControlResetState.None;
			if (m_PlayerHandler == null)
			{
				m_StartMainControlResetState = EStartMainControlResetState.CreatePlayerHandler;
				m_PlayerHandler = new PlayableUnitAdapter();
				m_PlayerHandler.Create(AzurWorld.playerMgr.myPlayerId);
				m_PlayerHandler.SetHeroConfigId(m_InitData.specificHeroId);
			}
			CheckAndSwitchToSpecificHero();
		}
	}

	private void ResetPlayerHandler()
	{
		if (m_PlayerHandler == null)
		{
			return;
		}
		if (AzurWorld.mountMgr.IsLocalMount)
		{
			AzurWorld.mountMgr.LeaveLocalMount(DisposePlayerHandler, isForce: true);
			return;
		}
		DisposePlayerHandler();
		PlayerUnitAdapter playerUnitAdapter = AzurWorld.playerMgr?.myPlayerUnitAdapter;
		if (playerUnitAdapter != null && playerUnitAdapter.pause)
		{
			playerUnitAdapter.pause = false;
			playerUnitAdapter.ResumePlayerUnit();
		}
	}

	private void DisposePlayerHandler()
	{
		m_PlayerHandler?.Dispose();
		m_PlayerHandler = null;
	}

	private void CheckAndSwitchToSpecificHero()
	{
		if (curState == EState.Start || curState == EState.Restart)
		{
			if (AzurWorld.mountMgr.GetRideMountId() != 0L)
			{
				AzurWorld.mountMgr.ForceLeaveMount();
			}
			AzurWorld.playerMgr.myPlayerUnitAdapter.pause = true;
			m_StartMainControlResetState = EStartMainControlResetState.SwitchToSpecificHero;
			HeroEntity heroEntity = EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>();
			if (heroEntity != null && heroEntity.IsValid() && heroEntity.data.heroConfig.id == m_InitData.specificHeroId)
			{
				OnFormationMainControlSwitched();
			}
			else
			{
				m_PlayerHandler.SwitchToFormationMainControlInheritCurrentPos(OnFormationMainControlSwitched, isForce: false, isSyncLoad: true);
			}
		}
	}

	private void OnFormationMainControlSwitched()
	{
		if (curState == EState.Start || curState == EState.Restart)
		{
			m_StartMainControlResetState = EStartMainControlResetState.RideOnFakeMount;
			DisableMainControlVoice();
			if (AzurWorld.playerMgr.myPlayerData.isMountMainControl)
			{
				CheckAndResetMainControlTransform();
			}
			else
			{
				AzurWorld.mountMgr.RideLocalMount(m_InitData.fakeMountId, isForce: true, CheckAndResetMainControlTransform, WorldMapPlayerMountStatusType.WmpmstFly, EPetCreateType.FlightChase, m_PlayerHandler);
			}
		}
	}

	private void CheckAndResetMainControlTransform()
	{
		if (curState != EState.Start && curState != EState.Restart)
		{
			return;
		}
		m_StartMainControlResetState = EStartMainControlResetState.ResetTransform;
		if (TryGetMountPetEntity(out var petEntity))
		{
			if (curState == EState.Restart)
			{
				using FlightChaseTransmitArgs flightChaseTransmitArgs = ClassManager.Get<FlightChaseTransmitArgs>();
				flightChaseTransmitArgs.railConfig = m_RailConfig;
				flightChaseTransmitArgs.railId = 0;
				petEntity.Transmit(ETransmitType.FlightTravelReset, flightChaseTransmitArgs);
			}
			m_StartMainControlResetState = EStartMainControlResetState.Finish;
			RegisterHeroDamageCallback();
			CheckAndFinishStartReset();
		}
		else
		{
			MJLog.LogError("【飞行追逐】重置主控状态失败,上马后找不到主控坐骑entity", ELogModule.Playable);
		}
	}

	private void DisableMainControlVoice()
	{
		if (m_DisableVoiceEntityId != 0)
		{
			EnableDisabledMainControlVoice();
		}
		HeroEntity heroEntity = EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>();
		if (heroEntity != null)
		{
			m_DisableVoiceEntityId = heroEntity.data.entityId;
			heroEntity.Transmit(ETransmitType.DisableVoice, null);
		}
	}

	private void EnableDisabledMainControlVoice()
	{
		if (m_DisableVoiceEntityId != 0)
		{
			(EntityManager.GetAliveEntity(m_DisableVoiceEntityId)?.GetEntity<HeroEntity>())?.Transmit(ETransmitType.EnableVoice, null);
			m_DisableVoiceEntityId = 0;
		}
	}

	private void CheckAndResetMonsterToStart()
	{
		if (curState == EState.Start || curState == EState.Restart)
		{
			m_IsInMonsterReset = true;
			if (m_MonsterEntityHandle == null)
			{
				m_MonsterPlayableObj.RegisterInstanceCreateCallback(OnMonsterEntityCreated);
				m_MonsterPlayableObj.CreateInstance();
			}
			else
			{
				ResetMonsterTransform();
			}
		}
	}

	private void OnMonsterEntityCreated(AzurUnitInstanceComponentBase obj)
	{
		if (m_MonsterPlayableObj == null)
		{
			return;
		}
		m_MonsterPlayableObj.UnregisterInstanceCreateCallback(OnMonsterEntityCreated);
		if (m_MonsterPlayableObj.TryGetEnemyGroupUnit(out m_MonsterEnemyGroup))
		{
			m_MonsterEnemyGroup.IsForbidEnterBattle = true;
			for (int i = 0; i < m_MonsterEnemyGroup.MaxEnemyCount; i++)
			{
				EnemyUnit enemyUnitByEnemyIndex = m_MonsterEnemyGroup.GetEnemyUnitByEnemyIndex(i);
				if (enemyUnitByEnemyIndex?.Entity != null)
				{
					m_MonsterUnit = enemyUnitByEnemyIndex;
					m_MonsterEntityHandle = enemyUnitByEnemyIndex.Entity;
					break;
				}
			}
			if (m_MonsterEntityHandle == null || !m_MonsterEntityHandle.IsValid())
			{
				MJLog.LogError("【飞行追逐】怪物创建失败,怪物entity不合法!", ELogModule.Playable);
			}
			else
			{
				m_MonsterUnit.EventOnEnemyTakeDamage -= OnMonsterTakeDamage;
				m_MonsterUnit.EventOnEnemyTakeDamage += OnMonsterTakeDamage;
			}
		}
		else
		{
			MJLog.LogError("【飞行追逐】怪物创建失败,找不到怪物enemyGroup!", ELogModule.Playable);
		}
		ResetMonsterTransform();
	}

	private void ResetMonsterTransform()
	{
		if (curState != EState.Start && curState != EState.Restart)
		{
			return;
		}
		AliveEntity aliveEntity = m_MonsterEntityHandle?.GetEntity<AliveEntity>();
		if (aliveEntity == null || !aliveEntity.IsValid())
		{
			MJLog.LogError("【飞行追逐】重置怪物到初始位置失败,怪物未创建!", ELogModule.Playable);
			return;
		}
		if (curState == EState.Restart)
		{
			using FlightChaseTransmitArgs flightChaseTransmitArgs = ClassManager.Get<FlightChaseTransmitArgs>();
			flightChaseTransmitArgs.railConfig = m_RailConfig;
			if (TryGetMountPetEntity(out var petEntity))
			{
				flightChaseTransmitArgs.followEntityId = petEntity.data.entityId;
			}
			flightChaseTransmitArgs.railId = 1;
			aliveEntity.Transmit(ETransmitType.FlightTravelReset, flightChaseTransmitArgs);
		}
		m_IsInMonsterReset = false;
		CheckAndFinishStartReset();
	}

	private void DestroyMonsterInstance()
	{
		if (m_MonsterPlayableObj != null)
		{
			m_MonsterPlayableObj.DestroyInstance();
			m_MonsterEnemyGroup = null;
			m_MonsterUnit = null;
			m_MonsterEntityHandle = null;
		}
	}

	private void SetMonsterBehaviorTreeChasing(bool isChasing)
	{
		if (m_MonsterEntityHandle != null && m_MonsterEntityHandle.IsValid())
		{
			MonsterEntity entity = m_MonsterEntityHandle.GetEntity<MonsterEntity>();
			OverrideParamsData overrideParamsData = ClassManager.Get<OverrideParamsData>();
			overrideParamsData.boolOverrideParamDict.set_Item("isChasing", isChasing);
			overrideParamsData.boolOverrideParamDict.set_Item("startChase", isChasing);
			entity.Transmit(ETransmitType.OverrideBevTreeParams, overrideParamsData);
			ClassManager.Free(overrideParamsData);
		}
	}

	private void ForceLeaveBattle()
	{
		WorldHelper.RequestExitBattleWithAll(AzurWorld.playerMgr.myPlayerData.FightSetInfo);
		BattleManager.relationGraph.ClearRelationGraph();
		BattleManager.relationGraph.MarkDirtyIsInBattleRelation();
	}

	private void CheckAndLoadRailConfig()
	{
		if (m_RailConfig != null)
		{
			CheckAndFinishStartReset();
		}
		else
		{
			m_RailConfigLoadOperation = AssetManager.Instance.LoadAssetAsync<RailConfig>(m_InitData.railConfigPath, EAssetOperationModule.World, OnRailConfigLoaded, LoadPriority.High);
		}
	}

	private void OnRailConfigLoaded(AssetOperation operation)
	{
		if (operation.Success)
		{
			RailConfig asset = operation.GetAsset<RailConfig>();
			if ((object)asset != null)
			{
				m_RailConfig = asset;
				ParseRailConfig();
				if (!PreloadAllQteAssets())
				{
					CheckAndFinishStartReset();
				}
				return;
			}
		}
		MJLog.LogError("【飞行追逐】加载RailConfig失败,给定轨道配置路径:{0}找不到对应轨道配置资源", m_InitData.railConfigPath, ELogModule.Playable);
	}

	private void UnloadRailConfig()
	{
		if (m_RailConfigLoadOperation.IsValid)
		{
			m_RailConfigLoadOperation.Dispose();
		}
		m_RailConfigLoadOperation = default;
		UnloadPreloadStory();
		m_QteStoryIds.Clear();
		m_RailConfig = null;
	}

	private void ParseRailConfig()
	{
		List<Rail> list = m_RailConfig?.railGroups?.rails;
		if (list == null || list.Count <= 0)
		{
			return;
		}
		m_QteStoryIds.Clear();
		foreach (Rail rail in m_RailConfig.railGroups.rails)
		{
			if (rail.controlPoints == null || rail.controlPoints.Count == 0)
			{
				continue;
			}
			foreach (ControlPoint controlPoint in rail.controlPoints)
			{
				if (controlPoint == null)
				{
					continue;
				}
				List<RailBindData> bindData = controlPoint.bindData;
				if (bindData == null || bindData.Count <= 0)
				{
					continue;
				}
				foreach (RailBindData item in bindData)
				{
					if (!(item.config is RailQTEConfig railQTEConfig))
					{
						continue;
					}
					m_QteStoryIds.Add(railQTEConfig.id);
					List<int> subQteStoryIds = railQTEConfig.subQteStoryIds;
					if (subQteStoryIds == null || subQteStoryIds.Count <= 0)
					{
						continue;
					}
					foreach (int subQteStoryId in railQTEConfig.subQteStoryIds)
					{
						m_QteStoryIds.Add(subQteStoryId);
					}
				}
			}
		}
	}

	private ControlPoint GetControlPointConfig(int railId, int controlId)
	{
		if (m_RailConfig == null)
		{
			return null;
		}
		foreach (Rail rail in m_RailConfig.railGroups.rails)
		{
			if (rail.ID != railId)
			{
				continue;
			}
			foreach (ControlPoint controlPoint in rail.controlPoints)
			{
				if (controlPoint.ID == controlId)
				{
					return controlPoint;
				}
			}
		}
		return null;
	}

	private void CreateAccelerateCircles()
	{
		foreach (PlayableObjectBase boostCircleObj in m_BoostCircleObjs)
		{
			boostCircleObj.CreateInstance();
		}
	}

	private void ResetHpDataToStart()
	{
		curBossHp = m_InitData.bossHp;
		curHeroHp = m_InitData.heroHp;
	}

	private void OnMonsterTakeDamage(EnemyUnit unit, DamageRecord damageRecord)
	{
		if (curState == EState.Playing && unit == m_MonsterUnit && damageRecord != null && damageRecord.type == EDamageType.Dummy)
		{
			SetMonsterHp(curBossHp - damageRecord.damage);
		}
	}

	private void SetMonsterHp(float newHp)
	{
		if (curState != EState.Playing || curBossHp <= 0f)
		{
			return;
		}
		newHp = Mathf.Max(0f, newHp);
		if (!Mathf.Approximately(curBossHp, newHp))
		{
			float prevHp = curBossHp;
			curBossHp = newHp;
			DispatchBossHpRefreshEvent(prevHp);
			if (curBossHp <= 0f)
			{
				SetCurrentState(EState.Success);
			}
		}
	}

	private void RegisterHeroDamageCallback()
	{
		HeroEntity heroEntity = EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>();
		if (heroEntity != null && heroEntity.IsValid())
		{
			heroEntity.handler.onCommonDamageRecordHandler.Remove(OnHeroTakeDamage);
			heroEntity.handler.onCommonDamageRecordHandler.Add(OnHeroTakeDamage);
		}
		else
		{
			MJLog.LogError("【飞行追逐】注册主控伤害监听失败,主控角色entity不合法!", ELogModule.Playable);
		}
	}

	private void UnregisterHeroDamageCallback()
	{
		HeroEntity heroEntity = EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>();
		if (heroEntity != null && heroEntity.IsValid())
		{
			heroEntity.handler.onCommonDamageRecordHandler.Remove(OnHeroTakeDamage);
		}
	}

	private void OnHeroTakeDamage(DamageRecord damageRecord)
	{
		if (curState == EState.Playing && damageRecord != null && damageRecord.type == EDamageType.Dummy)
		{
			SetHeroHp(curHeroHp - damageRecord.damage);
		}
	}

	private void SetHeroHp(float newHp)
	{
		if (curHeroHp <= 0f)
		{
			return;
		}
		newHp = Mathf.Max(0f, newHp);
		if (!Mathf.Approximately(curHeroHp, newHp))
		{
			float prevHp = curHeroHp;
			curHeroHp = newHp;
			DispatchHeroHpRefreshEvent(prevHp);
			if (curHeroHp <= 0f)
			{
				SetCurrentState(EState.Fail);
			}
		}
	}

	private void TransmitTravelStartToEntities()
	{
		FlightChaseTransmitArgs flightChaseTransmitArgs = ClassManager.Get<FlightChaseTransmitArgs>();
		flightChaseTransmitArgs.railConfig = m_RailConfig;
		if (TryGetMountPetEntity(out var petEntity))
		{
			flightChaseTransmitArgs.railId = 0;
			petEntity.Transmit(ETransmitType.FlightTravelStart, flightChaseTransmitArgs);
			flightChaseTransmitArgs.followEntityId = petEntity.data.entityId;
		}
		flightChaseTransmitArgs.railId = 1;
		m_MonsterEntityHandle?.GetEntity<AliveEntity>()?.Transmit(ETransmitType.FlightTravelStart, flightChaseTransmitArgs);
		flightChaseTransmitArgs.Free();
	}

	private void TransmitPauseTravelToEntities()
	{
		if (TryGetMountPetEntity(out var petEntity))
		{
			petEntity.Transmit(ETransmitType.PauseRailMove, null);
		}
		if (m_MonsterEntityHandle != null && m_MonsterEntityHandle.IsValid())
		{
			m_MonsterEntityHandle.GetEntity<AliveEntity>().Transmit(ETransmitType.PauseRailMove, null);
		}
	}

	private void TransmitResumeTravelToEntities(int switchRailId, int resumeRailPointId)
	{
		if (TryGetMountPetEntity(out var petEntity))
		{
			EntityHandle bindHandle = petEntity.BindHandle;
			SwitchRailTransmitArgs switchRailTransmitArgs = ClassManager.Get<SwitchRailTransmitArgs>();
			switchRailTransmitArgs.switchRailId = switchRailId;
			switchRailTransmitArgs.switchPointId = resumeRailPointId;
			bindHandle?.GetEntity<AliveEntity>()?.Transmit(ETransmitType.ResumeRailMove, switchRailTransmitArgs);
			ClassManager.Free(switchRailTransmitArgs);
			if (m_MonsterEntityHandle != null && m_MonsterEntityHandle.IsValid())
			{
				m_MonsterEntityHandle.GetEntity<AliveEntity>().Transmit(ETransmitType.ResumeRailMove, null);
			}
		}
	}

	private void TransmitStopTravelToEntities()
	{
		if (TryGetMountPetEntity(out var petEntity))
		{
			petEntity.Transmit(ETransmitType.FlightTravelFinish, null);
		}
		if (m_MonsterEntityHandle != null && m_MonsterEntityHandle.IsValid())
		{
			m_MonsterEntityHandle.GetEntity<AliveEntity>().Transmit(ETransmitType.FlightTravelFinish, null);
		}
	}

	private void SetRailCamera(RailConfigBase config)
	{
		if (curState == EState.Playing && config is RailCameraConfig railCameraConfig)
		{
			RailCameraTacticsBase.EnterRailCameraArgs enterRailCameraArgs = ClassManager.Get<RailCameraTacticsBase.EnterRailCameraArgs>();
			enterRailCameraArgs.config = railCameraConfig;
			enterRailCameraArgs.target = m_MonsterEntityHandle;
			RailCameraTacticsBase.ChangeCamera(railCameraConfig.cameraType, enterRailCameraArgs);
			ClassManager.Free(enterRailCameraArgs);
		}
	}

	private void SetCameraStartPos()
	{
		FlightChaseTrackTacticsManager obj = RailCameraTacticsBase.GetRailTactics(ERailCameraType.Track) as FlightChaseTrackTacticsManager;
		obj?.SetPathPosition(0f);
		obj?.SetAutoDolly(autoDolly: true);
	}

	private void ExitRailCamera()
	{
		RailCameraTacticsBase.EndCamera(ERailCameraType.Normal);
		RailCameraTacticsBase.EndCamera(ERailCameraType.LookAt);
		RailCameraTacticsBase.EndCamera(ERailCameraType.Track);
	}

	private void RegisterRailMoveListener()
	{
		if (!m_HasRegisterRailMoveListener)
		{
			EntityManager.ControllingEntity.GetEntity<AliveEntity>().handler.railMoveChangeControlHandler.Remove(OnRailMoveChangeControlCallback);
			EntityManager.ControllingEntity.GetEntity<AliveEntity>().handler.railMoveChangeControlHandler.Add(OnRailMoveChangeControlCallback);
			if (m_MonsterEntityHandle != null && m_MonsterEntityHandle.IsValid())
			{
				m_MonsterEntityHandle.GetEntity<AliveEntity>().handler.railMoveChangeControlHandler.Remove(OnRailMoveChangeControlCallback);
				m_MonsterEntityHandle.GetEntity<AliveEntity>().handler.railMoveChangeControlHandler.Add(OnRailMoveChangeControlCallback);
			}
			if (TryGetMountPetEntity(out var petEntity))
			{
				petEntity.handler.railMoveCompletedHandler.Remove(OnRailMoveCompleted);
				petEntity.handler.railMoveCompletedHandler.Add(OnRailMoveCompleted);
			}
			else
			{
				MJLog.LogError("【飞行追逐】监听飞行系统完成事件失败,主控角色entity不合法!", ELogModule.Playable);
			}
			m_HasRegisterRailMoveListener = true;
		}
	}

	private void UnRegisterRailMoveListener()
	{
		if (m_HasRegisterRailMoveListener)
		{
			EntityManager.ControllingEntity.GetEntity<AliveEntity>().handler.railMoveChangeControlHandler.Remove(OnRailMoveChangeControlCallback);
			if (m_MonsterEntityHandle != null && m_MonsterEntityHandle.IsValid())
			{
				m_MonsterEntityHandle.GetEntity<AliveEntity>().handler.railMoveChangeControlHandler.Remove(OnRailMoveChangeControlCallback);
			}
			if (TryGetMountPetEntity(out var petEntity))
			{
				petEntity.handler.railMoveCompletedHandler.Remove(OnRailMoveCompleted);
			}
			m_HasRegisterRailMoveListener = false;
		}
	}

	private void OnRailMoveChangeControlCallback(int railGroupId, int railId, int controlId)
	{
		ControlPoint controlPointConfig = GetControlPointConfig(railId, controlId);
		if (controlPointConfig == null || controlPointConfig.bindData.Count <= 0)
		{
			return;
		}
		foreach (RailBindData bindDatum in controlPointConfig.bindData)
		{
			switch (bindDatum.config.Type)
			{
			case ERailConfigType.RailCamera:
				SetRailCamera(bindDatum.config);
				break;
			case ERailConfigType.QTE:
				EnterQTE(bindDatum.config);
				break;
			case ERailConfigType.FreedomDialog:
				PlayFreedomDialog(bindDatum.config);
				break;
			case ERailConfigType.RailBulletSkill:
				CastBulletSkill(bindDatum.config);
				break;
			case ERailConfigType.RailTrackCameraPosition:
				SetTrackCameraPosition(bindDatum.config);
				break;
			}
		}
	}

	private void CastBulletSkill(RailConfigBase config)
	{
		if (config is RailBulletConfig railBulletConfig && m_MonsterEntityHandle != null && m_MonsterEntityHandle.IsValid())
		{
			AliveEntity entity = m_MonsterEntityHandle.GetEntity<AliveEntity>();
			SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
			skillTransmitArgs.skillId = railBulletConfig.skillId;
			skillTransmitArgs.hasForceTargetPos = true;
			skillTransmitArgs.forceTargetPosition = railBulletConfig.skillPosition;
			skillTransmitArgs.forceTargetRotation = railBulletConfig.skillRotation;
			entity.Transmit(ETransmitType.SkillStart, skillTransmitArgs);
			ClassManager.Free(skillTransmitArgs);
		}
	}

	private void SetTrackCameraPosition(RailConfigBase config)
	{
		if (config is RailTrackCameraPositionConfig railTrackCameraPositionConfig && CameraManager.GetTactics(ECameraType.FlightChaseTrack) is FlightChaseTrackTacticsManager flightChaseTrackTacticsManager)
		{
			flightChaseTrackTacticsManager.SetPathPosition(railTrackCameraPositionConfig.pathPosition);
		}
	}

	private void OnRailMoveCompleted(int railId)
	{
		if (curState == EState.Playing)
		{
			SetCurrentState(EState.Success);
		}
	}

	private void ClearWorld()
	{
		AddAoiExcludeRange();
		SetSpecificWorldUnitsVisible(isVisible: false);
	}

	private void RemoveClearWorld()
	{
		RemoveAoiExcludeRange();
		SetSpecificWorldUnitsVisible(isVisible: true);
	}

	private void SetSpecificWorldUnitsVisible(bool isVisible)
	{
		if (m_InitData.specificRemoveWorldmapIds == null)
		{
			return;
		}
		foreach (int specificRemoveWorldmapId in m_InitData.specificRemoveWorldmapIds)
		{
			AzurWorld.visbleMgr.SetWorldUnitVisibleByWorldMapId(isVisible, AzurWorld.Instance.CurWorldId, specificRemoveWorldmapId, EEntityHideSource.PlayableBusinessLogic);
		}
	}

	private void AddAoiExcludeRange()
	{
		if (m_AoiExcludeRangeId == 0 && m_InitData.excludeRadius != 0f && m_PlayableUnit != null && m_PlayableUnit.id != 0)
		{
			Vector3 pos = m_PlayableUnit.Pos + m_InitData.excludeCenterLocalPosition;
			m_AoiExcludeRangeId = AzurWorld.AOI.AddExcludeRange(EAOIExcludeType.Playable, m_PlayableUnit.id, pos, m_InitData.excludeRadius, 1000f, EAOIExcludeMode.Realtime);
			AzurWorld.Instance.SetNodeVisible("[Node-AirWall]", visible: false, WorldConst.EAzurWorldNodeHideType.FlightChase);
		}
	}

	private void RemoveAoiExcludeRange()
	{
		if (m_AoiExcludeRangeId != 0)
		{
			AzurWorld.AOI.RemoveExcludeRange(m_AoiExcludeRangeId);
			m_AoiExcludeRangeId = 0;
			AzurWorld.Instance.SetNodeVisible("[Node-AirWall]", visible: true, WorldConst.EAzurWorldNodeHideType.FlightChase);
		}
	}

	private void OpenUiPageSkyBattle()
	{
		if (m_UiOption == null)
		{
			m_UiOption = new SkyBattleUiOption
			{
				bossHp = m_InitData.bossHp,
				bossEntityId = (m_MonsterEntityHandle?.GetData<AliveData>()?.entityId).GetValueOrDefault(),
				heroHp = m_InitData.heroHp,
				heroEntityId = (EntityManager.ControllingEntity.GetData<AliveData>()?.entityId ?? 0)
			};
		}
		UIManager.Open<PageSkyBattle>(m_UiOption);
	}

	private void CloseUiPageSkyBattle()
	{
		UIManager.Close<PageSkyBattle>();
	}

	private void OpenUiPageSkyBattleFailure()
	{
		UIManager.Open<PageSkyBattleFailure>();
		RegisterFailUiEventCb();
	}

	private void CloseUiPageSkyBattleFailure()
	{
		UIManager.Close<PageSkyBattleFailure>();
	}

	private void RegisterFailUiEventCb()
	{
		AzurWorld.PlayableUnitMgr.RegisterEvent(EPlayableEvent.OnFlightChaseFailUiRestartClick, OnSkyBattleFailUiRestartClick);
		AzurWorld.PlayableUnitMgr.RegisterEvent(EPlayableEvent.OnFlightChaseFailUiClose, OnSkyBattleFailUiClose);
	}

	private void UnregisterFailUiEventCb()
	{
		AzurWorld.PlayableUnitMgr.UnregisterEvent(EPlayableEvent.OnFlightChaseFailUiRestartClick, OnSkyBattleFailUiRestartClick);
		AzurWorld.PlayableUnitMgr.UnregisterEvent(EPlayableEvent.OnFlightChaseFailUiClose, OnSkyBattleFailUiClose);
	}

	private void OnSkyBattleFailUiRestartClick(EPlayableEvent id, VarList args)
	{
		ReStart();
	}

	private void OnSkyBattleFailUiClose(EPlayableEvent id, VarList args)
	{
		UnregisterFailUiEventCb();
	}

	private void DispatchBossHpRefreshEvent(float prevHp)
	{
		VarList args = VarList.Get() < m_PlayableUnit.id < m_InitData.bossHp < curBossHp < prevHp;
		AzurWorld.PlayableUnitMgr.DispatchEvent(EPlayableEvent.OnFlightChaseBossHpChanged, args);
	}

	private void DispatchHeroHpRefreshEvent(float prevHp)
	{
		VarList args = VarList.Get() < m_PlayableUnit.id < m_InitData.heroHp < curHeroHp < prevHp;
		AzurWorld.PlayableUnitMgr.DispatchEvent(EPlayableEvent.OnFlightChaseHeroHpChanged, args);
	}

	private void OpenUiBlackMask()
	{
		if (m_BlackMaskTimerId == 0)
		{
			m_BlackMaskTimerId = TimerMgr.instance.Once(OnUiBlackMaskTimeUp, 30f, "flightChase");
			BlackMaskRequest blackMaskRequest = BlackMaskHelper.CreatePlayable(isWhite: false, 0.75f, 0f, 0f, blockInput: true);
			blackMaskRequest.Source = EBlackMaskSource.Playable;
			m_BlackMaskHandle = BlackMaskManager.Instance.Play(blackMaskRequest);
			if (Macro.OPEN_LOADINGSCENE_SYNC_LOAD)
			{
				Macro.forceSyncLoadAssetMask = ACF.SetFlag(Macro.forceSyncLoadAssetMask, 4);
				Macro.isLoadingSceneBlockFrames = true;
				Macro.isLoadingSceneClearPool = true;
			}
		}
	}

	private void CloseUiBlackMask()
	{
		if (Macro.OPEN_LOADINGSCENE_SYNC_LOAD)
		{
			Macro.forceSyncLoadAssetMask = ACF.ClearFlag(Macro.forceSyncLoadAssetMask, 4);
			Macro.isLoadingSceneBlockFrames = false;
			Macro.isLoadingSceneClearPool = false;
		}
		m_BlackMaskHandle?.Close("FlightChase close UI black mask", 0.75f);
		m_BlackMaskHandle = null;
		if (m_BlackMaskTimerId != 0)
		{
			TimerMgr.instance.Stop(m_BlackMaskTimerId);
			m_BlackMaskTimerId = 0;
		}
	}

	private void OnUiBlackMaskTimeUp(float deltaTime)
	{
		if (m_BlackMaskTimerId != 0)
		{
			MJLog.LogError("【飞行追逐】初始状态重置超时,保底解除黑幕,超时时间:{0},怪物重置是否完成:{1},主控重置状态:{2},QTE是否正在预加载:{3}", 30f, !m_IsInMonsterReset, m_StartMainControlResetState, !m_IsQtePreloading, ELogModule.Playable);
			CloseUiBlackMask();
		}
	}

	private bool TryGetMountPetEntity(out MountEntity petEntity)
	{
		petEntity = null;
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity != null)
		{
			MountEntity entity = controllingEntity.GetEntity<MountEntity>();
			if (entity != null && entity.IsValid() && entity.data.entityType == EEntityType.Mount)
			{
				petEntity = entity;
				return true;
			}
		}
		return false;
	}

	private void ResetQteData()
	{
		m_curQTEConfig = null;
		m_qteTimeControl.Clear();
	}

	private void RegisterStoryAndQteEvents()
	{
		EventAdapter<EStoryEvent>.instance.RegisterEvent(EStoryEvent.QTELogicBroadcast, OnQTELogicBroadcast);
		EventAdapter<EStoryEvent>.instance.RegisterEvent(EStoryEvent.QTECancelRetryWhenFail, OnQTECancelRetryWhenFail);
	}

	private void UnregisterStoryAndQteEvents()
	{
		EventAdapter<EStoryEvent>.instance.UnregisterEvent(EStoryEvent.QTELogicBroadcast, OnQTELogicBroadcast);
		EventAdapter<EStoryEvent>.instance.UnregisterEvent(EStoryEvent.QTECancelRetryWhenFail, OnQTECancelRetryWhenFail);
	}

	private void OnQTELogicBroadcast(EStoryEvent id, VarList varList)
	{
		if (varList.GetInt(2) != 1)
		{
			return;
		}
		if (m_curQTEConfig == null)
		{
			MJLog.LogError("【飞行追逐】QTE结束时，当前QTE配置为空", ELogModule.Playable);
			return;
		}
		if (m_InitData.autoFinishChaseQteId > 0 && m_InitData.autoFinishChaseQteId == m_curQTEConfig.id)
		{
			SetCurrentState(EState.Success);
			return;
		}
		TransmitResumeTravelToEntities(-1, m_curQTEConfig.leavePointId);
		m_curQTEConfig = null;
		SetCurrentState(EState.Playing);
		if (m_InitData.qteSuccessDamage > 0f)
		{
			SetMonsterHp(curBossHp - m_InitData.qteSuccessDamage);
		}
	}

	private void OnQTECancelRetryWhenFail(EStoryEvent id, VarList varList)
	{
		if (curState == EState.QTE)
		{
			CancelWithTransfer();
		}
	}

	private void EnterQTE(RailConfigBase config)
	{
		if (config is RailQTEConfig railQTEConfig && TryGetMountPetEntity(out var _) && CanQTE(railQTEConfig))
		{
			SetCurrentState(EState.QTE);
			m_curQTEConfig = railQTEConfig;
			AzurWorld.StoryMgr.PlayStory(railQTEConfig.id);
			if (railQTEConfig.playTimes > -1)
			{
				m_qteTimeControl.TryAdd(railQTEConfig.id, railQTEConfig.playTimes);
				m_qteTimeControl.get_Item(railQTEConfig.id)--;
			}
		}
	}

	private bool CanQTE(RailQTEConfig qteConfig)
	{
		if (curState != EState.Playing)
		{
			return false;
		}
		if (qteConfig.playTimes <= -1)
		{
			return true;
		}
		if (m_qteTimeControl.TryGetValue(qteConfig.id, out var value))
		{
			return value > 0;
		}
		return true;
	}

	private bool PreloadAllQteAssets()
	{
		if (m_QteStoryIds.Count == 0)
		{
			return false;
		}
		m_IsQtePreloading = true;
		AzurWorld.StoryMgr.PreloadStory(m_QteStoryIds, OnQteStoryPreloadFinished);
		return true;
	}

	private void OnQteStoryPreloadFinished(bool isSuccess)
	{
		m_IsQtePreloading = false;
		CheckAndFinishStartReset();
	}

	private void UnloadPreloadStory()
	{
		m_IsQtePreloading = false;
		AzurWorld.StoryMgr.ClearPreloadStory();
	}

	private void PlayFreedomDialog(RailConfigBase config)
	{
		if (config is RailFreedomDialogConfig { storyId: var storyId } && !AzurWorld.FreedomDialogMgr.TryPlayFreedomDialogStory(storyId, 2))
		{
			MJLog.LogError("【飞行追逐】自由对话播放失败,找不到id {0} 对应的自由对话", storyId, ELogModule.Playable);
		}
	}
}
