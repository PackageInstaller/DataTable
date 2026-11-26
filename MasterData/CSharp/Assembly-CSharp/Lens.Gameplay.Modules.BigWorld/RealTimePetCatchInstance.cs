using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.ActWait;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.WorldPlayable;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.UI;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using UnityEngine.InputSystem;
using XLua;

namespace Lens.Gameplay.Modules.BigWorld;

public class RealTimePetCatchInstance
{
	private enum EAimAdsorbState
	{
		Free,
		Locked
	}

	private struct AimAdsorbCandidateState
	{
		public EntityHandle Target;

		public CapsuleCollider AimCollider;

		public bool AimColliderResolved;

		public float PreviousDistancePx;

		public float EnterAccum;

		public float SwitchAccum;

		public int LastSeenScan;
	}

	private sealed class AimAdsorbCooldownState
	{
		public float Remaining;
	}

	private ERealTimePetCatchState m_state;

	private int m_updateTimerId;

	private EntityHandle m_heroEntity;

	private bool m_waitingForFacePageClose;

	private float m_facePageCloseStartTime;

	private GameObject m_debugGUIObj;

	private RealTimePetCatchDebugGUI m_debugGUI;

	private readonly RaycastHit[] m_raycastHits = new RaycastHit[16];

	private readonly Vector3[] m_visibilityTestPoints = new Vector3[5];

	private readonly RaycastHit[] m_visibilityRaycastHits = new RaycastHit[1];

	private readonly LayerMask m_castLayerMask = -2147483520;

	private readonly int m_visibilityObstacleLayerMask = 4097;

	private static float m_raycastMaxDistance;

	public static bool ShowDebugGUI;

	private EntityHandle m_aimedMonster;

	private Vector3 m_aimedWorldPos;

	private bool m_prevHasTarget;

	private float[] m_prevCatchRateInfos;

	private PetCatchManager.ECatchRejectReason m_prevCatchRejectReason;

	private const float k_ServerRateRequestInterval = 0.25f;

	private float m_serverRateRequestCooldown;

	private bool m_serverRateRequestDirty;

	private int m_lastHpBucket = -1;

	private EntityHandle m_prevAimedMonsterForServerRate;

	private float m_lastLocalTotalRate = -1f;

	private float m_lastServerTotalRate = -1f;

	private static readonly string[] s_flymsgAreaWhiteList;

	private List<BagManager.CapturePetBallInfo> m_ballList = new List<BagManager.CapturePetBallInfo>();

	private int m_selectedBallIndex = -1;

	private int m_ballType;

	private uint m_ballId;

	private const int m_cardsPerPage = 5;

	private int m_currentPage;

	private readonly Collider[] m_overlapResults = new Collider[32];

	private readonly HashSet<EntityHandle> m_processedEntities = new HashSet<EntityHandle>();

	private readonly HashSet<ulong> m_requestedCatchPetInfoUuids = new HashSet<ulong>();

	public static EAimDetectionShape AimShape;

	public static float m_aimCylinderRadius;

	public static float AimConeHalfAngle;

	private static readonly int[] LensItemIds;

	private int m_selectedLensIndex = -1;

	private int m_availableLensCount;

	public const string LocalSaveBallIdKey = "{0}_LastUsedRealTimePetCatchBallId";

	private bool m_forceCatchRateRefresh;

	private EAimAdsorbState m_adsorbState;

	private EntityHandle m_adsorbTarget;

	private CapsuleCollider m_adsorbTargetCollider;

	private bool m_adsorbTargetColliderResolved;

	private float m_adsorbExitAccum;

	private bool m_adsorbExitArmed;

	private float m_adsorbExitArmTimer;

	private float m_adsorbSwitchElapsed;

	private Vector2 m_adsorbPendingInput;

	private int m_adsorbAppliedMode;

	private int m_adsorbCandidateScanVersion;

	private readonly Collider[] m_adsorbScanResults = new Collider[32];

	private readonly HashSet<int> m_adsorbProcessedIds = new HashSet<int>();

	private readonly Dictionary<int, AimAdsorbCandidateState> m_adsorbCandidateStates = new Dictionary<int, AimAdsorbCandidateState>(32);

	private readonly Dictionary<int, AimAdsorbCooldownState> m_adsorbReentryCooldowns = new Dictionary<int, AimAdsorbCooldownState>(4);

	private readonly List<int> m_adsorbRemoveIds = new List<int>(32);

	private float m_fireCooldown;

	private static float s_fireCooldownDuration;

	private static float s_scrollCooldownDuration;

	private float m_scrollCooldown;

	private InputManager.KeyCallback m_onKiboCatchShootCallback;

	private InputManager.KeyCallback m_onKiboCatchAimCallback;

	private InputManager.KeyCallback m_onSwitchLensPrevCallback;

	private InputManager.KeyCallback m_onSwitchLensNextCallback;

	private InputManager.KeyCallback m_onUseLensCallback;

	private InputManager.KeyCallback m_onEvadeCallback;

	private InputManager.KeyCallback m_onCountermeasuresCallback;

	private InputManager.KeyCallback m_onBackCallback;

	private InputManager.KeyCallback m_onPetCatchCallback;

	private InputManager.KeyCallback m_onCallMountCallback;

	private InputManager.KeyCallback m_onPetCatchBall1Callback;

	private InputManager.KeyCallback m_onPetCatchBall2Callback;

	private InputManager.KeyCallback m_onPetCatchBall3Callback;

	private InputManager.KeyCallback m_onPetCatchBall4Callback;

	private InputManager.KeyCallback m_onPetCatchBall5Callback;

	private InputManager.KeyCallback m_onPetCatchBallNextCallback;

	private InputManager.KeyCallback m_onPetCatchBallPrevCallback;

	private InputManager.KeyCallback m_onTildeCallback;

	private InputManager.KeyCallback m_onTildeNextCallback;

	private InputManager.KeyCallback m_onTildePrevCallback;

	private InputManager.FloatCallback m_onMouseScrollCallback;

	private bool m_FractalPetCatch;

	private static readonly HashSet<EFsmStateType> HeroInterruptAimStates;

	private static readonly HashSet<EFsmStateType> MountInterruptAimStates;

	private static readonly HashSet<string> s_uiOpenBlockList;

	private static readonly HashSet<string> s_uiOpenAllowList;

	private static readonly HashSet<string> s_uiOpenClearMoveAxisList;

	public int CurrentPage => m_currentPage;

	public int TotalPages
	{
		get
		{
			if (m_ballList.Count > 0)
			{
				return (m_ballList.Count - 1) / 5 + 1;
			}
			return 1;
		}
	}

	public int CurrentBallType => m_ballType;

	public uint CurrentBallId => m_ballId;

	public float FireCooldown => m_fireCooldown;

	public float FireCooldownDuration => s_fireCooldownDuration;

	public bool IsActive => m_state != ERealTimePetCatchState.None;

	public ERealTimePetCatchState CurrentState => m_state;

	public IReadOnlyList<BagManager.CapturePetBallInfo> BallList => m_ballList;

	public int SelectedBallIndex => m_selectedBallIndex;

	private bool IsMountCatch
	{
		get
		{
			if (m_heroEntity != null)
			{
				return m_heroEntity.entity.data.entityType == EEntityType.Mount;
			}
			return false;
		}
	}

	private bool IsHeroCatch
	{
		get
		{
			if (m_heroEntity != null)
			{
				return m_heroEntity.entity.data.entityType == EEntityType.Hero;
			}
			return false;
		}
	}

	public float[] CurrentCatchRateInfos { get; private set; }

	public bool HasAimedTarget
	{
		get
		{
			if (m_aimedMonster != null)
			{
				return m_aimedMonster.IsValid();
			}
			return false;
		}
	}

	public EntityHandle AimedMonster => m_aimedMonster;

	public bool IsFireButtonHeld { get; private set; }

	private HeroData GetHeroData => m_heroEntity?.GetEntity<HeroEntity>()?.data;

	private static KiboCatchAimAssistRuntimeConfig AimAssistConfig => BattleConfigManager.GetKiboCatchAimAssistConfig();

	private static KiboCatchAimAssistMode1Config Mode1Config => AimAssistConfig.mode1;

	private static KiboCatchAimAssistMode2Config Mode2Config => AimAssistConfig.mode2;

	public static int AdsorbMode
	{
		get
		{
			return AimAssistConfig.adsorbMode;
		}
		set
		{
			AimAssistConfig.adsorbMode = value;
		}
	}

	public static float AdsorbCaptureRadiusPx
	{
		get
		{
			return Mode1Config.captureRadiusPx;
		}
		set
		{
			Mode1Config.captureRadiusPx = value;
		}
	}

	public static float AdsorbEnterClosingPx
	{
		get
		{
			return Mode1Config.enterClosingPx;
		}
		set
		{
			Mode1Config.enterClosingPx = value;
		}
	}

	public static float AdsorbEnterDecay
	{
		get
		{
			return Mode1Config.enterDecay;
		}
		set
		{
			Mode1Config.enterDecay = value;
		}
	}

	public static float AdsorbEnterDuration
	{
		get
		{
			return Mode1Config.enterDuration;
		}
		set
		{
			Mode1Config.enterDuration = value;
		}
	}

	public static float AdsorbMinInput
	{
		get
		{
			return Mode1Config.minInput;
		}
		set
		{
			Mode1Config.minInput = value;
		}
	}

	public static float AdsorbExitBudget
	{
		get
		{
			return Mode1Config.exitBudget;
		}
		set
		{
			Mode1Config.exitBudget = value;
		}
	}

	public static float AdsorbExitArmDelay
	{
		get
		{
			return Mode1Config.exitArmDelay;
		}
		set
		{
			Mode1Config.exitArmDelay = value;
		}
	}

	public static float AdsorbExitDecay
	{
		get
		{
			return Mode1Config.exitDecay;
		}
		set
		{
			Mode1Config.exitDecay = value;
		}
	}

	public static float AdsorbReleaseHysteresis
	{
		get
		{
			return Mode1Config.releaseHysteresis;
		}
		set
		{
			Mode1Config.releaseHysteresis = value;
		}
	}

	public static float AdsorbReentryCooldown
	{
		get
		{
			return Mode1Config.reentryCooldown;
		}
		set
		{
			Mode1Config.reentryCooldown = value;
		}
	}

	public static float AdsorbSwitchDirectionDot
	{
		get
		{
			return Mode1Config.switchDirectionDot;
		}
		set
		{
			Mode1Config.switchDirectionDot = value;
		}
	}

	public static float AdsorbSwitchMinDistanceWeight
	{
		get
		{
			return Mode1Config.switchMinDistanceWeight;
		}
		set
		{
			Mode1Config.switchMinDistanceWeight = value;
		}
	}

	public static float AdsorbSwitchThresholdRatio
	{
		get
		{
			return Mode1Config.switchThresholdRatio;
		}
		set
		{
			Mode1Config.switchThresholdRatio = value;
		}
	}

	public static float AdsorbFollowDamp
	{
		get
		{
			return Mode1Config.followDamp;
		}
		set
		{
			Mode1Config.followDamp = value;
		}
	}

	public static float AttractionOuterRadiusPx
	{
		get
		{
			return Mode2Config.outerRadiusPx;
		}
		set
		{
			Mode2Config.outerRadiusPx = value;
		}
	}

	public static float AttractionStrongRadiusPx
	{
		get
		{
			return Mode2Config.strongRadiusPx;
		}
		set
		{
			Mode2Config.strongRadiusPx = value;
		}
	}

	public static float AttractionHitRadiusPx
	{
		get
		{
			return Mode2Config.hitRadiusPx;
		}
		set
		{
			Mode2Config.hitRadiusPx = value;
		}
	}

	public static float AttractionWeakStrength
	{
		get
		{
			return Mode2Config.weakStrength;
		}
		set
		{
			Mode2Config.weakStrength = value;
		}
	}

	public static float AttractionStrongStrength
	{
		get
		{
			return Mode2Config.strongStrength;
		}
		set
		{
			Mode2Config.strongStrength = value;
		}
	}

	public static float AttractionHitFalloffPower
	{
		get
		{
			return Mode2Config.hitFalloffPower;
		}
		set
		{
			Mode2Config.hitFalloffPower = value;
		}
	}

	public bool IsAdsorbLocked => m_adsorbState == EAimAdsorbState.Locked;

	public EntityHandle AdsorbTarget => m_adsorbTarget;

	public event Action<int, int> OnPageChanged;

	public event Action<bool, float[]> OnCatchRateInfosChanged;

	public event Action<bool> OnFireButtonHeldStateChanged;

	public event Action OnShoot;

	public event Action OnBallCountsChanged;

	static RealTimePetCatchInstance()
	{
		m_raycastMaxDistance = 20f;
		ShowDebugGUI = false;
		s_flymsgAreaWhiteList = new string[1] { "area_flyMsg" };
		AimShape = EAimDetectionShape.Cylinder;
		m_aimCylinderRadius = 2f;
		AimConeHalfAngle = 10f;
		LensItemIds = new int[3] { 1800001, 1800002, 1800003 };
		s_fireCooldownDuration = 0.2f;
		s_scrollCooldownDuration = 0.15f;
		HeroInterruptAimStates = new HashSet<EFsmStateType>
		{
			EFsmStateType.Hit,
			EFsmStateType.HeavyHit,
			EFsmStateType.KnockUp,
			EFsmStateType.KnockBack,
			EFsmStateType.Swim,
			EFsmStateType.SprintSwim,
			EFsmStateType.StartSwim,
			EFsmStateType.SwimTurnBack,
			EFsmStateType.ForceSwim,
			EFsmStateType.FallHigh
		};
		MountInterruptAimStates = new HashSet<EFsmStateType>
		{
			EFsmStateType.SprintW,
			EFsmStateType.MountSprint,
			EFsmStateType.GlideSprint,
			EFsmStateType.FlySprint,
			EFsmStateType.HookFlySprint,
			EFsmStateType.WaterSurfaceDismount,
			EFsmStateType.GroundDismount,
			EFsmStateType.FlyDismount,
			EFsmStateType.GlideDismount,
			EFsmStateType.HookFlyDismount
		};
		s_uiOpenBlockList = new HashSet<string> { "pageCommonTip", "pageCommonTipCost", "pageNetCommonTip", "pageMultiTeam" };
		s_uiOpenAllowList = new HashSet<string> { "pagePetCatchScreenGuide" };
		s_uiOpenClearMoveAxisList = new HashSet<string> { "pageGetPet" };
		TDGame data = TDGameTable.GetData("STARLINK_AIM_MAX_DISTANCE");
		if (data != null)
		{
			m_raycastMaxDistance = data.floatVal;
		}
		TDGame data2 = TDGameTable.GetData("STARLINK_AIM_CYLINDER_RADIUS");
		if (data2 != null)
		{
			m_aimCylinderRadius = data2.floatVal;
		}
		TDGame data3 = TDGameTable.GetData("STARLINK_CARD_COOLING_TIME");
		if (data3 != null)
		{
			s_fireCooldownDuration = data3.floatVal;
		}
		TDGame data4 = TDGameTable.GetData("STARLINK_SCROLL_COOLDOWN");
		if (data4 != null)
		{
			s_scrollCooldownDuration = data4.floatVal;
		}
	}

	public void SetFireButtonHeld(bool held)
	{
		if (m_state == ERealTimePetCatchState.Aiming && IsFireButtonHeld != held)
		{
			IsFireButtonHeld = held;
			OnFireButtonHeldStateChanged?.Invoke(held);
			if (!held)
			{
				Shoot();
			}
		}
	}

	public void CancelFireButtonHeld()
	{
		if (m_state == ERealTimePetCatchState.Aiming && IsFireButtonHeld)
		{
			IsFireButtonHeld = false;
			OnFireButtonHeldStateChanged?.Invoke(obj: false);
		}
	}

	public void Enter(EntityHandle heroEntity)
	{
		if (m_FractalPetCatch)
		{
			MJLog.LogImportant("RealTimePetCatch[Enter]: 处于特殊捕获状态，跳过实时瞄准进入", ELogModule.PetCatch);
			AzurWorld.actWaitMgr.DispatchEvent(EActWait.OnRealtimePetCatchEnter);
			return;
		}
		if (m_waitingForFacePageClose && Time.realtimeSinceStartup - m_facePageCloseStartTime >= 2f)
		{
			m_waitingForFacePageClose = false;
		}
		if (IsActive || m_waitingForFacePageClose)
		{
			MJLog.LogImportant("RealTimePetCatch[Enter]: 已在瞄准或等待看脸页关闭，忽略本次进入", ELogModule.PetCatch);
			return;
		}
		m_heroEntity = heroEntity;
		if (m_heroEntity == null || !m_heroEntity.IsValid())
		{
			MJLog.LogImportant("RealTimePetCatch[Enter]: 主控实体失效，进入被拒绝", ELogModule.PetCatch);
			return;
		}
		if (m_heroEntity.entity.data.entityType == EEntityType.Hero && !m_heroEntity.GetEntity<HeroEntity>().state.CanKiboAim())
		{
			MJLog.LogImportant("RealTimePetCatch[Enter]: CanKiboAim 不满足，进入被拒绝", ELogModule.PetCatch);
			return;
		}
		if (UIManager.GetPage("pageFaceIn") != null)
		{
			MJLog.LogImportant("RealTimePetCatch[Enter]: 看脸页打开，等待关闭后重进", ELogModule.PetCatch);
			m_waitingForFacePageClose = true;
			m_facePageCloseStartTime = Time.realtimeSinceStartup;
			UIManager.Close("pageFaceIn", null, () =>
			{
				m_waitingForFacePageClose = false;
				Enter(heroEntity);
			}, igNoreAnim: true);
			return;
		}
		m_state = ERealTimePetCatchState.Aiming;
		m_aimedMonster = null;
		m_requestedCatchPetInfoUuids.Clear();
		m_currentPage = 0;
		ResetAimAdsorb();
		RefreshBallList();
		if (AzurWorld.PetCatchManagerMgr.RealTimeBallId != 0)
		{
			m_ballId = AzurWorld.PetCatchManagerMgr.RealTimeBallId;
		}
		else if (AzurWorld.playerMgr != null)
		{
			long num = AzurWorld.playerMgr.myPlayerId;
			string key = $"{num}_LastUsedRealTimePetCatchBallId";
			m_ballId = (uint)PlayerPrefsUtility.GetInt(key, 0, forceNoEncrypt: true);
			AzurWorld.PetCatchManagerMgr.RealTimeBallId = m_ballId;
			AzurWorld.PetCatchManagerMgr.RealTimeBallType = PetCatchManager.GetBallTypeByItemId(m_ballId);
		}
		if (!TryRestoreOrSelectFallback((int)m_ballId))
		{
			MJLog.LogImportant("RealTimePetCatch[Enter]: 恢复连结卡失败，进入被拒绝", ELogModule.PetCatch);
			Exit();
			return;
		}
		SetPage(m_selectedBallIndex / 5);
		RefreshLensList();
		int ballTypeByItemId = PetCatchManager.GetBallTypeByItemId((uint)m_ballList.get_Item(m_selectedBallIndex).id);
		using RealTimeStartCatchArgs realTimeStartCatchArgs = ClassManager.Get<RealTimeStartCatchArgs>();
		realTimeStartCatchArgs.ballType = ballTypeByItemId;
		m_heroEntity.entity.Transmit(ETransmitType.CastInput, null);
		if (m_heroEntity.entity.data.entityType == EEntityType.Hero && m_heroEntity.GetEntity<HeroEntity>().state.ForceKiboAim())
		{
			using SkillStopTransmitArgs args = ClassManager.Get<SkillStopTransmitArgs>();
			m_heroEntity.entity.Transmit(ETransmitType.SkillStop, args);
			m_heroEntity.entity.state.ForceChangeState(EFsmStateType.KiboCatchAim);
			m_heroEntity.entity.data.animator.CrossFadeInFixedTime("KiboCatchAim", 0.25f);
		}
		m_heroEntity.entity.Transmit(ETransmitType.KiboCatchAimStart, realTimeStartCatchArgs);
		UIManager.GetPage<PageMainCity>("pageMainCity")?.EnterPetCatchAimState();
		RegisterInputListeners();
		AzurWorld.InteractMgr?.SetAllWorldInteractUIVisible(visible: false, "RealTimePetCatch");
		CreateDebugGUI();
		StartUpdate();
		SendCatchPetInfoRequest();
		RegisterInterruptListeners();
		EventAdapter<EPetStoreEvent>.instance.Listen(EPetStoreEvent.refreshPetCatchHistoryInfos, OnCatchHistoryUpdated);
		LuaShitManager.L_PetStore?.DoStoreListenCallFunc("refreshPetCatchFoodBuff", OnFoodBuffRefresh);
		if (AzurWorld.FlymsgManager != null)
		{
			AzurWorld.FlymsgManager.PauseAllFlymsg(s_flymsgAreaWhiteList);
		}
		AzurWorld.PetCatchManagerMgr.Dispatch(EPetCatchEvent.EnterRealTimeCatch);
		GameAudioManager.PlaySound(AzurWorld.PetCatchManagerMgr.EnterPetCatchSound);
		if (AzurWorld.Instance.CurWorldId == 102)
		{
			List<MonsterGroupBattleInfo> list = BattleManager.battleNormalCenter?.GetNowBattleInfoList();
			if (list != null)
			{
				foreach (MonsterGroupBattleInfo item in list)
				{
					if (item?.enemyGroup != null && item.enemyGroup.GroupID == 405)
					{
						TriggerGuideEventArgs e = ClassManager.Get<TriggerGuideEventArgs>();
						e.guideId = 30015;
						ExternalManager.DispatchEvent(EExternalEventType.TriggerGuideById, e);
						ClassManager.Free(e);
						break;
					}
				}
			}
		}
		MJLog.LogImportant("RealTimePetCatch[Enter]: 进入实时瞄准模式", ELogModule.PetCatch);
	}

	private void SendCatchPetInfoRequest()
	{
		List<EntityHandle> allAliveEntity = EntityManager.GetAllAliveEntity();
		if (allAliveEntity == null || allAliveEntity.Count == 0)
		{
			return;
		}
		List<ulong> list = new List<ulong>();
		foreach (EntityHandle item in allAliveEntity)
		{
			if (!item.IsValid())
			{
				continue;
			}
			MonsterEntity entity = item.GetEntity<MonsterEntity>();
			if (entity != null)
			{
				MonsterData data = entity.data;
				if (data != null && data.config.petId != 0 && !data.NotCanBePetcatchType() && data.aliveState != EEntityAliveState.Dying && data.aliveState != EEntityAliveState.Dead)
				{
					list.Add(data.UUID);
				}
			}
		}
		if (list.Count != 0)
		{
			CSGetCatchPetInfo cSGetCatchPetInfo = ProtoFactory.Get<CSGetCatchPetInfo>();
			cSGetCatchPetInfo.tarIds = list.ToArray();
			cSGetCatchPetInfo.dayWeather = (uint)GameTime.GetServerPeriod();
			cSGetCatchPetInfo.reason = 1u;
			cSGetCatchPetInfo.petLenId = 0u;
			NetManager.SendMessage(CSProtoIDType.CSProtoGetCatchPetInfo, cSGetCatchPetInfo);
		}
	}

	public void Exit(bool isForceExit = false)
	{
		m_waitingForFacePageClose = false;
		if (!IsActive)
		{
			return;
		}
		_ = InputManager.IsPlayerMoveFocusGuardActive;
		UnregisterInterruptListeners();
		if (AzurWorld.FlymsgManager != null)
		{
			AzurWorld.FlymsgManager.ResumeFlymsg(s_flymsgAreaWhiteList);
		}
		StopUpdate();
		UnregisterInputListeners();
		EventAdapter<EPetStoreEvent>.instance.Cancel(EPetStoreEvent.refreshPetCatchHistoryInfos, OnCatchHistoryUpdated);
		LuaShitManager.L_PetStore?.DoStoreUnListenCallFunc("refreshPetCatchFoodBuff", OnFoodBuffRefresh);
		DestroyDebugGUI();
		AzurWorld.InteractMgr?.SetAllWorldInteractUIVisible(visible: true, "RealTimePetCatch");
		UIManager.GetPage<PageMainCity>("pageMainCity")?.ExitPetCatchAimState();
		if (m_heroEntity != null && m_heroEntity.IsValid())
		{
			using RealTimeStopCatchArgs realTimeStopCatchArgs = ClassManager.Get<RealTimeStopCatchArgs>();
			realTimeStopCatchArgs.isForceExit = isForceExit;
			m_heroEntity.entity.Transmit(ETransmitType.KiboCatchAimStop, realTimeStopCatchArgs);
		}
		m_state = ERealTimePetCatchState.None;
		m_aimedMonster = null;
		ResetAimAdsorb();
		m_requestedCatchPetInfoUuids.Clear();
		m_ballList.Clear();
		IsFireButtonHeld = false;
		m_prevHasTarget = false;
		m_prevCatchRateInfos = null;
		m_prevCatchRejectReason = PetCatchManager.ECatchRejectReason.None;
		m_forceCatchRateRefresh = false;
		m_serverRateRequestCooldown = 0f;
		m_serverRateRequestDirty = false;
		m_lastHpBucket = -1;
		m_prevAimedMonsterForServerRate = null;
		m_lastLocalTotalRate = -1f;
		m_lastServerTotalRate = -1f;
		CurrentCatchRateInfos = null;
		AzurWorld.PetCatchManagerMgr.Dispatch(EPetCatchEvent.ExitRealTimeCatch);
	}

	private void OnCatchHistoryUpdated(EPetStoreEvent id, VarList args)
	{
		if (IsActive)
		{
			m_forceCatchRateRefresh = true;
			MarkServerCatchRateDirty();
		}
	}

	private void OnFoodBuffRefresh()
	{
		if (IsActive)
		{
			m_forceCatchRateRefresh = true;
			MarkServerCatchRateDirty();
		}
	}

	private void MarkServerCatchRateDirty()
	{
		if (IsActive)
		{
			if (m_serverRateRequestCooldown > 0f)
			{
				m_serverRateRequestDirty = true;
			}
			else
			{
				RequestServerCatchRate();
			}
		}
	}

	private void RequestServerCatchRate()
	{
		if (!HasAimedTarget)
		{
			return;
		}
		int realTimeBallType = AzurWorld.PetCatchManagerMgr.RealTimeBallType;
		if (realTimeBallType > 0 && !PetCatchManager.TryGetFixedCatchSuccessRate(realTimeBallType, out var _))
		{
			MonsterData monsterData = m_aimedMonster.GetEntity<MonsterEntity>()?.data;
			if (monsterData != null && PetCatchManager.CheckCatchRejectReason(monsterData) == PetCatchManager.ECatchRejectReason.None && PetCatchManager.CheckStarshineCatchRejectReason(monsterData, realTimeBallType) == PetCatchManager.EStarshineCatchRejectReason.None)
			{
				m_serverRateRequestCooldown = 0.25f;
				AzurWorld.PetCatchManagerMgr.SendCatchPetProbability(realTimeBallType, monsterData.UUID);
			}
		}
	}

	public void OnServerCatchProbabilityUpdated(ulong targetUuid, int ballType, uint serverRate)
	{
		if (IsActive && HasAimedTarget && ballType == AzurWorld.PetCatchManagerMgr.RealTimeBallType)
		{
			MonsterData monsterData = m_aimedMonster.GetEntity<MonsterEntity>()?.data;
			if (monsterData != null && monsterData.UUID == targetUuid)
			{
				m_forceCatchRateRefresh = true;
			}
		}
	}

	public void OnReset()
	{
		if (IsActive)
		{
			Exit();
		}
		m_heroEntity = null;
		m_ballType = 0;
		m_ballId = 0u;
		IsFireButtonHeld = false;
	}

	private void StartUpdate()
	{
		StopUpdate();
		m_updateTimerId = TimerMgr.instance.Repeat(OnUpdate, 0f);
	}

	private void StopUpdate()
	{
		if (m_updateTimerId != 0)
		{
			TimerMgr.instance.Stop(m_updateTimerId);
			m_updateTimerId = 0;
		}
	}

	private void OnUpdate(float deltaTime)
	{
		if (!IsActive)
		{
			return;
		}
		if (m_fireCooldown > 0f)
		{
			m_fireCooldown -= deltaTime;
		}
		if (m_scrollCooldown > 0f)
		{
			m_scrollCooldown -= deltaTime;
		}
		if (m_serverRateRequestCooldown > 0f)
		{
			m_serverRateRequestCooldown -= deltaTime;
			if (m_serverRateRequestCooldown <= 0f && m_serverRateRequestDirty)
			{
				m_serverRateRequestDirty = false;
				RequestServerCatchRate();
			}
		}
		UpdateAimRaycast();
		TickAimAdsorb(deltaTime);
	}

	private void UpdateAimRaycast()
	{
		Camera mainCamera = CameraManager.mainCamera;
		if (mainCamera == null)
		{
			SetAimedTarget(null, Vector3.zero, 0f);
			return;
		}
		Vector3 position = mainCamera.transform.position;
		Vector3 forward = mainCamera.transform.forward;
		ECampType selfCamp = (EntityManager.ControllingEntity?.entity as AliveEntity)?.data.campType ?? ECampType.Player;
		EntityHandle entityHandle = null;
		float num = float.MaxValue;
		Vector3 worldPos = Vector3.zero;
		float successRate = 0f;
		if (AimShape == EAimDetectionShape.Ray)
		{
			int num2 = Physics.RaycastNonAlloc(mainCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f)), m_raycastHits, m_raycastMaxDistance, m_castLayerMask);
			for (int i = 0; i < num2; i++)
			{
				RaycastHit raycastHit = m_raycastHits[i];
				EntityHandle entityHandle2 = CollisionManager.GetEntityFromCollider(raycastHit.collider).entityHandle;
				if (entityHandle2 == null || !entityHandle2.IsValid())
				{
					continue;
				}
				MonsterEntity entity = entityHandle2.GetEntity<MonsterEntity>();
				if (entity != null)
				{
					MonsterData data = entity.data;
					if (data?.catchProperty != null && LockUtility.IsEnemy(selfCamp, data.campType) && raycastHit.distance < num)
					{
						num = raycastHit.distance;
						entityHandle = entityHandle2;
						worldPos = raycastHit.point;
						successRate = CalcSuccessRate(data);
					}
				}
			}
		}
		else if (AimShape == EAimDetectionShape.Cylinder)
		{
			Vector3 point = position + forward * m_raycastMaxDistance;
			int num3 = Physics.OverlapCapsuleNonAlloc(position, point, m_aimCylinderRadius, m_overlapResults, m_castLayerMask);
			m_processedEntities.Clear();
			for (int j = 0; j < num3; j++)
			{
				Collider collider = m_overlapResults[j];
				if (collider == null)
				{
					continue;
				}
				EntityHandle entityHandle3 = CollisionManager.GetEntityFromCollider(collider).entityHandle;
				if (entityHandle3 == null || !entityHandle3.IsValid() || !m_processedEntities.Add(entityHandle3))
				{
					continue;
				}
				MonsterEntity entity2 = entityHandle3.GetEntity<MonsterEntity>();
				if (entity2 == null)
				{
					continue;
				}
				MonsterData data2 = entity2.data;
				if (data2?.catchProperty == null || !LockUtility.IsEnemy(selfCamp, data2.campType))
				{
					continue;
				}
				Vector3 vector = entity2.transform?.position ?? Vector3.zero;
				if (!(vector == Vector3.zero))
				{
					float num4 = Vector3.Dot(vector - position, forward);
					if (!(num4 < 0f) && !(num4 > m_raycastMaxDistance) && num4 < num)
					{
						num = num4;
						entityHandle = entityHandle3;
						worldPos = vector;
						successRate = CalcSuccessRate(data2);
					}
				}
			}
		}
		else
		{
			int num5 = Physics.OverlapSphereNonAlloc(position, m_raycastMaxDistance, m_overlapResults, m_castLayerMask);
			m_processedEntities.Clear();
			for (int k = 0; k < num5; k++)
			{
				Collider collider2 = m_overlapResults[k];
				if (collider2 == null)
				{
					continue;
				}
				EntityHandle entityHandle4 = CollisionManager.GetEntityFromCollider(collider2).entityHandle;
				if (entityHandle4 == null || !entityHandle4.IsValid() || !m_processedEntities.Add(entityHandle4))
				{
					continue;
				}
				MonsterEntity entity3 = entityHandle4.GetEntity<MonsterEntity>();
				if (entity3 == null)
				{
					continue;
				}
				MonsterData data3 = entity3.data;
				if (data3?.catchProperty == null || !LockUtility.IsEnemy(selfCamp, data3.campType))
				{
					continue;
				}
				Vector3 vector2 = entity3.transform?.position ?? Vector3.zero;
				if (!(vector2 == Vector3.zero))
				{
					float distance = float.MaxValue;
					if (IsPointInCone(vector2, position, forward, m_raycastMaxDistance, AimConeHalfAngle, out distance) && distance < num)
					{
						num = distance;
						entityHandle = entityHandle4;
						worldPos = vector2;
						successRate = CalcSuccessRate(data3);
					}
				}
			}
		}
		if (entityHandle != null)
		{
			EEntityAliveState aliveState = entityHandle.GetEntity<MonsterEntity>().data.aliveState;
			if (aliveState == EEntityAliveState.Dying || aliveState == EEntityAliveState.Dead || !IsAimedMonsterVisible(mainCamera, entityHandle))
			{
				entityHandle = null;
				worldPos = Vector3.zero;
				successRate = 0f;
			}
		}
		SetAimedTarget(entityHandle, worldPos, successRate);
	}

	private bool IsAimedMonsterVisible(Camera cam, EntityHandle monster)
	{
		Collider collider = (monster.GetEntity<MonsterEntity>()?.model as ICollider)?.GetCollider(null);
		if (collider == null)
		{
			return true;
		}
		Bounds bounds = collider.bounds;
		m_visibilityTestPoints[0] = bounds.center;
		m_visibilityTestPoints[1] = bounds.center + Vector3.up * bounds.extents.y;
		m_visibilityTestPoints[2] = bounds.center - Vector3.up * bounds.extents.y;
		m_visibilityTestPoints[3] = bounds.center + Vector3.right * bounds.extents.x;
		m_visibilityTestPoints[4] = bounds.center - Vector3.right * bounds.extents.x;
		Vector3 position = cam.transform.position;
		for (int i = 0; i < m_visibilityTestPoints.Length; i++)
		{
			Vector3 vector = m_visibilityTestPoints[i] - position;
			float magnitude = vector.magnitude;
			if (magnitude <= Mathf.Epsilon)
			{
				return true;
			}
			if (Physics.RaycastNonAlloc(position, vector / magnitude, m_visibilityRaycastHits, magnitude, m_visibilityObstacleLayerMask, QueryTriggerInteraction.Ignore) == 0)
			{
				return true;
			}
		}
		return false;
	}

	private float CalcSuccessRate(MonsterData monsterData)
	{
		if (monsterData?.catchProperty == null)
		{
			return 0f;
		}
		int ballType = m_ballType;
		if (ballType == 0)
		{
			return 0f;
		}
		TDPetCatchitem petCatchitem = TDPetCatchitemTable.GetPetCatchitem(ballType);
		if (petCatchitem == null)
		{
			return 0f;
		}
		int foodItemBuffFortuneVal = GetFoodItemBuffFortuneVal();
		return PetCatchUtility.GetCatchSucessPer(petCatchitem, monsterData.catchProperty.catchModulus, monsterData.catchProperty.catchRadianModulus, monsterData, foodItemBuffFortuneVal);
	}

	private bool IsPointInCylinder(Vector3 point, Vector3 origin, Vector3 dir, float length, float radius, out float distance)
	{
		float num = Vector3.Dot(point - origin, dir);
		if (num < 0f || num > length)
		{
			distance = float.MaxValue;
			return false;
		}
		Vector3 vector = origin + dir * num;
		float sqrMagnitude = (point - vector).sqrMagnitude;
		float num2 = radius * radius;
		if (sqrMagnitude > num2)
		{
			distance = float.MaxValue;
			return false;
		}
		distance = num;
		return true;
	}

	private bool IsPointInCone(Vector3 point, Vector3 origin, Vector3 dir, float length, float halfAngleDeg, out float distance)
	{
		Vector3 vector = point - origin;
		distance = vector.magnitude;
		if (distance > length || distance <= 0.001f)
		{
			distance = float.MaxValue;
			return false;
		}
		if (Vector3.Angle(vector, dir) > halfAngleDeg)
		{
			distance = float.MaxValue;
			return false;
		}
		return true;
	}

	private int GetFoodItemBuffFortuneVal()
	{
		return StarLinkMealUtility.GetFoodItemBuffFortuneVal("STAR_LINK_UI_QUICK_USE_MEAL_LUCKY");
	}

	private static bool CatchRateInfosEqual(float[] a, float[] b)
	{
		if (a == b)
		{
			return true;
		}
		if (a == null || b == null)
		{
			return false;
		}
		if (a.Length != b.Length)
		{
			return false;
		}
		for (int i = 0; i < a.Length; i++)
		{
			if (Mathf.Abs(a[i] - b[i]) > 0.001f)
			{
				return false;
			}
		}
		return true;
	}

	private void SetAimedTarget(EntityHandle monster, Vector3 worldPos, float successRate)
	{
		m_aimedMonster = monster;
		m_aimedWorldPos = worldPos;
		if (monster != null && monster.IsValid())
		{
			MonsterData monsterData = monster.GetEntity<MonsterEntity>()?.data;
			if (monsterData != null)
			{
				PetStore store = StoreManager.GetStore<PetStore>();
				if (store != null && !store.petCatchHistoryDic.ContainsKey(monsterData.entityId) && !m_requestedCatchPetInfoUuids.Contains(monsterData.UUID))
				{
					m_requestedCatchPetInfoUuids.Add(monsterData.UUID);
					CSGetCatchPetInfo cSGetCatchPetInfo = ProtoFactory.Get<CSGetCatchPetInfo>();
					cSGetCatchPetInfo.tarIds = new ulong[1] { monsterData.UUID };
					cSGetCatchPetInfo.dayWeather = (uint)GameTime.GetServerPeriod();
					cSGetCatchPetInfo.reason = 1u;
					cSGetCatchPetInfo.petLenId = 0u;
					NetManager.SendMessage(CSProtoIDType.CSProtoGetCatchPetInfo, cSGetCatchPetInfo);
				}
			}
		}
		float[] array = null;
		m_lastLocalTotalRate = -1f;
		m_lastServerTotalRate = -1f;
		if (monster != null && monster.IsValid())
		{
			MonsterData monsterData2 = monster.GetEntity<MonsterEntity>()?.data;
			if (monsterData2 != null && monsterData2.catchProperty != null)
			{
				VarList catchRateInfos = PetCatchUtility.GetCatchRateInfos(monsterData2, monsterData2.catchProperty.catchModulus, monsterData2.catchProperty.catchRadianModulus, GetFoodItemBuffFortuneVal(), 0, null, AzurWorld.PetCatchManagerMgr.RealTimeBallType);
				if (catchRateInfos != null)
				{
					array = new float[8];
					for (int i = 0; i < 8; i++)
					{
						array[i] = catchRateInfos.GetFloat(i);
					}
					m_lastLocalTotalRate = array[0];
					if (AzurWorld.PetCatchManagerMgr.TryGetServerCatchProbability(monsterData2.UUID, AzurWorld.PetCatchManagerMgr.RealTimeBallType, out var ratePercent))
					{
						array[0] = ratePercent;
						m_lastServerTotalRate = ratePercent;
					}
					else
					{
						m_lastServerTotalRate = -1f;
					}
					if (m_debugGUI != null)
					{
						m_debugGUI.SetParamDebugInfo(PetCatchUtility.GetCatchRateDebugInfo(TDPetCatchitemTable.GetPetCatchitem(AzurWorld.PetCatchManagerMgr.RealTimeBallType), monsterData2.catchProperty.catchModulus, monsterData2.catchProperty.catchRadianModulus, monsterData2, GetFoodItemBuffFortuneVal()));
					}
				}
			}
		}
		CurrentCatchRateInfos = array;
		m_debugGUI?.SetRateSourceInfo(m_lastLocalTotalRate, m_lastServerTotalRate);
		if (monster != m_prevAimedMonsterForServerRate)
		{
			m_prevAimedMonsterForServerRate = monster;
			m_lastHpBucket = -1;
			MarkServerCatchRateDirty();
		}
		if (monster != null && monster.IsValid())
		{
			MonsterData monsterData3 = monster.GetEntity<MonsterEntity>()?.data;
			if (monsterData3 != null)
			{
				float totalMaxHp = monsterData3.GetTotalMaxHp();
				if (totalMaxHp > 0f)
				{
					int num = (int)(monsterData3.GetTotalHp() / totalMaxHp * 10f);
					if (m_lastHpBucket >= 0 && num != m_lastHpBucket)
					{
						MarkServerCatchRateDirty();
					}
					m_lastHpBucket = num;
				}
			}
		}
		PetCatchManager.ECatchRejectReason eCatchRejectReason = ((monster != null && monster.IsValid()) ? PetCatchManager.CheckCatchRejectReason(monster.GetEntity<MonsterEntity>()?.data) : PetCatchManager.ECatchRejectReason.None);
		bool hasAimedTarget = HasAimedTarget;
		if (hasAimedTarget != m_prevHasTarget || eCatchRejectReason != m_prevCatchRejectReason || (m_forceCatchRateRefresh && array != null) || !CatchRateInfosEqual(array, m_prevCatchRateInfos))
		{
			m_forceCatchRateRefresh = false;
			m_prevHasTarget = hasAimedTarget;
			m_prevCatchRateInfos = array;
			m_prevCatchRejectReason = eCatchRejectReason;
			OnCatchRateInfosChanged?.Invoke(HasAimedTarget, CurrentCatchRateInfos);
		}
		if (!(m_debugGUI != null))
		{
			return;
		}
		if (monster != null && monster.IsValid())
		{
			AliveEntity entity = monster.GetEntity<AliveEntity>();
			if (entity != null && entity.transform != null)
			{
				Vector3 worldPos2 = entity.transform.position + Vector3.up * 2f;
				m_debugGUI.SetTarget(hasTarget: true, worldPos2, entity.data.entityId, successRate);
				m_debugGUI.SetCatchRateInfos(CurrentCatchRateInfos);
				MonsterEntity entity2 = monster.GetEntity<MonsterEntity>();
				if (entity2 != null)
				{
					PetStore store2 = StoreManager.GetStore<PetStore>();
					if (store2 != null && store2.petCatchPetInfoHistoryDic.TryGetValue(entity2.data.UUID, out var value))
					{
						m_debugGUI.SetScanPetInfo(value);
					}
				}
			}
			else
			{
				m_debugGUI.SetTarget(hasTarget: true, worldPos, 0, successRate);
				m_debugGUI.SetCatchRateInfos(CurrentCatchRateInfos);
			}
		}
		else
		{
			m_debugGUI.SetTarget(hasTarget: false, Vector3.zero, 0);
			m_debugGUI.SetCatchRateInfos(null);
			m_debugGUI.SetParamDebugInfo(string.Empty);
		}
		bool active = monster != null && monster.IsValid() && m_selectedLensIndex >= 0;
		m_debugGUI.SetLensState(active, GetCurrentLensItemId());
	}

	private bool TryRestoreOrSelectFallback(int targetBallId)
	{
		bool flag = false;
		foreach (BagManager.CapturePetBallInfo ball in m_ballList)
		{
			if (ball.num > 0)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return false;
		}
		for (int i = 0; i < m_ballList.Count; i++)
		{
			if (m_ballList.get_Item(i).id == targetBallId && m_ballList.get_Item(i).num > 0)
			{
				if (i != m_selectedBallIndex)
				{
					SelectBall(i);
				}
				else if (m_debugGUI != null)
				{
					m_debugGUI.SetBallList(m_ballList, m_selectedBallIndex);
				}
				return true;
			}
		}
		int rarityOrderByItemId = GetRarityOrderByItemId((uint)targetBallId);
		int num = -1;
		if (rarityOrderByItemId != int.MaxValue)
		{
			int num2 = int.MinValue;
			for (int j = 0; j < m_ballList.Count; j++)
			{
				BagManager.CapturePetBallInfo capturePetBallInfo = m_ballList.get_Item(j);
				if (capturePetBallInfo.num > 0)
				{
					int rarityOrderByItemId2 = GetRarityOrderByItemId((uint)capturePetBallInfo.id);
					if (rarityOrderByItemId2 < rarityOrderByItemId && rarityOrderByItemId2 > num2)
					{
						num2 = rarityOrderByItemId2;
						num = j;
					}
				}
			}
		}
		if (num < 0)
		{
			int num3 = int.MaxValue;
			for (int k = 0; k < m_ballList.Count; k++)
			{
				BagManager.CapturePetBallInfo capturePetBallInfo2 = m_ballList.get_Item(k);
				if (capturePetBallInfo2.num > 0)
				{
					int rarityOrderByItemId3 = GetRarityOrderByItemId((uint)capturePetBallInfo2.id);
					if (rarityOrderByItemId3 < num3)
					{
						num3 = rarityOrderByItemId3;
						num = k;
					}
				}
			}
		}
		if (num >= 0)
		{
			SelectBall(num);
			return true;
		}
		return false;
	}

	private void RefreshBallList()
	{
		if (m_ballList.Count == 0)
		{
			List<BagManager.CapturePetBallInfo> list = AzurWorld.BagMgr?.GetAllCapturePetBall();
			if (list != null)
			{
				foreach (BagManager.CapturePetBallInfo item in list)
				{
					if (item != null && item.num > 0)
					{
						m_ballList.Add(item);
					}
				}
			}
			m_ballList.Sort((BagManager.CapturePetBallInfo a, BagManager.CapturePetBallInfo b) =>
			{
				int rarityOrderByItemId = GetRarityOrderByItemId((uint)a.id);
				int rarityOrderByItemId2 = GetRarityOrderByItemId((uint)b.id);
				return rarityOrderByItemId.CompareTo(rarityOrderByItemId2);
			});
		}
		else
		{
			for (int num = 0; num < m_ballList.Count; num++)
			{
				BagManager.CapturePetBallInfo capturePetBallInfo = m_ballList.get_Item(num);
				capturePetBallInfo.num = ((AzurWorld.BagMgr != null) ? AzurWorld.BagMgr.getItemNumByItemId(capturePetBallInfo.id) : 0);
			}
		}
		if (m_debugGUI != null)
		{
			m_debugGUI.SetBallList(m_ballList, m_selectedBallIndex);
		}
	}

	private int GetRarityOrderByItemId(uint itemId)
	{
		TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData((int)itemId);
		if (data == null)
		{
			return int.MaxValue;
		}
		return TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetData(data.subId).rarityOrder;
	}

	public void SelectBall(int index)
	{
		if (index < 0 || index >= m_ballList.Count)
		{
			return;
		}
		BagManager.CapturePetBallInfo capturePetBallInfo = m_ballList.get_Item(index);
		if (capturePetBallInfo == null || capturePetBallInfo.num <= 0)
		{
			WorldAdapter.ShowFlyMsg("notice_pet_catchitem_not_enough", isWordsKey: true);
			if (m_debugGUI != null)
			{
				m_debugGUI.ShowResult($"连结卡 [{index + 1}] 数量不足");
			}
			return;
		}
		int ballTypeByItemId = PetCatchManager.GetBallTypeByItemId((uint)capturePetBallInfo.id);
		int selectedBallIndex = m_selectedBallIndex;
		m_ballType = ballTypeByItemId;
		m_ballId = (uint)capturePetBallInfo.id;
		m_selectedBallIndex = index;
		if (selectedBallIndex != m_selectedBallIndex)
		{
			GameAudioManager.PlaySound(AzurWorld.PetCatchManagerMgr.SwitchCardSound);
		}
		int num = index / 5;
		if (num != m_currentPage)
		{
			SetPage(num);
		}
		AzurWorld.PetCatchManagerMgr.RealTimeBallId = m_ballId;
		AzurWorld.PetCatchManagerMgr.RealTimeBallType = m_ballType;
		if (AzurWorld.playerMgr != null)
		{
			long num2 = AzurWorld.playerMgr.myPlayerId;
			PlayerPrefsUtility.SetInt($"{num2}_LastUsedRealTimePetCatchBallId", (int)m_ballId, forceNoEncrypt: true);
			PlayerPrefsUtility.Save();
		}
		AzurWorld.PetCatchManagerMgr.Dispatch(EPetCatchEvent.CatchBallChangeRealTime);
		MarkServerCatchRateDirty();
		AzurWorld.PetCatchManagerMgr.NotifyCardChanged(ballTypeByItemId);
		if (m_debugGUI != null)
		{
			m_debugGUI.SetBallList(m_ballList, m_selectedBallIndex);
			m_debugGUI.ShowResult($"已切换: [{index + 1}] {capturePetBallInfo.name} x{capturePetBallInfo.num}");
		}
	}

	public void SelectBallOnCurrentPage(int pageSlot)
	{
		int num = m_currentPage * 5 + pageSlot;
		if (num >= 0 && num < m_ballList.Count)
		{
			SelectBall(num);
		}
	}

	public void SelectNextBallOnCurrentPage()
	{
		int value = m_selectedBallIndex + 1;
		value = Math.Clamp(value, m_currentPage * 5, (m_currentPage + 1) * 5 - 1);
		if (value >= 0 && value < m_ballList.Count && value != m_selectedBallIndex)
		{
			SelectBall(value);
		}
	}

	public void SelectPrevBallOnCurrentPage()
	{
		int value = m_selectedBallIndex - 1;
		value = Math.Clamp(value, m_currentPage * 5, (m_currentPage + 1) * 5 - 1);
		if (value >= 0 && value < m_ballList.Count && value != m_selectedBallIndex)
		{
			SelectBall(value);
		}
	}

	public void SelectBallOnPage(int pageslot, int ballslot)
	{
		if (IsActive && m_ballList.Count != 0 && pageslot >= 0 && pageslot < TotalPages)
		{
			int num = pageslot * 5 + ballslot;
			if (num >= 0 && num < m_ballList.Count)
			{
				SelectBall(num);
			}
		}
	}

	public void NextPage()
	{
		if (IsActive && m_ballList.Count != 0)
		{
			int totalPages = TotalPages;
			int page = (m_currentPage + 1) % totalPages;
			SetPage(page);
		}
	}

	public void PrevPage()
	{
		if (IsActive && m_ballList.Count != 0)
		{
			int totalPages = TotalPages;
			int page = (m_currentPage - 1 + totalPages) % totalPages;
			SetPage(page);
		}
	}

	private void SetPage(int newPage)
	{
		if (m_currentPage != newPage)
		{
			m_currentPage = newPage;
			OnPageChanged?.Invoke(m_currentPage, TotalPages);
		}
	}

	private int GetCurrentLensItemId()
	{
		if (m_selectedLensIndex < 0 || m_selectedLensIndex >= LensItemIds.Length)
		{
			return 0;
		}
		return LensItemIds[m_selectedLensIndex];
	}

	private void RefreshLensList()
	{
		m_availableLensCount = 0;
		for (int i = 0; i < LensItemIds.Length; i++)
		{
			if ((AzurWorld.BagMgr?.getItemNumByItemId(LensItemIds[i]) ?? 0) > 0)
			{
				m_availableLensCount++;
				if (m_selectedLensIndex < 0)
				{
					m_selectedLensIndex = i;
				}
			}
		}
		if (m_selectedLensIndex >= 0 && (AzurWorld.BagMgr?.getItemNumByItemId(GetCurrentLensItemId()) ?? 0) <= 0)
		{
			m_selectedLensIndex = -1;
			for (int j = 0; j < LensItemIds.Length; j++)
			{
				if ((AzurWorld.BagMgr?.getItemNumByItemId(LensItemIds[j]) ?? 0) > 0)
				{
					m_selectedLensIndex = j;
					break;
				}
			}
		}
		if (m_debugGUI != null)
		{
			m_debugGUI.SetLensList(LensItemIds, m_selectedLensIndex, m_availableLensCount);
		}
	}

	private void SwitchLens(bool next)
	{
		if (m_availableLensCount <= 1)
		{
			return;
		}
		int selectedLensIndex = m_selectedLensIndex;
		int num = (next ? 1 : (-1));
		int num2 = selectedLensIndex;
		for (int i = 0; i < LensItemIds.Length; i++)
		{
			num2 += num;
			if (num2 >= LensItemIds.Length)
			{
				num2 = 0;
			}
			if (num2 < 0)
			{
				num2 = LensItemIds.Length - 1;
			}
			if ((AzurWorld.BagMgr?.getItemNumByItemId(LensItemIds[num2]) ?? 0) > 0)
			{
				m_selectedLensIndex = num2;
				break;
			}
		}
		if (m_debugGUI != null)
		{
			m_debugGUI.SetLensList(LensItemIds, m_selectedLensIndex, m_availableLensCount);
			string lensName = GetLensName(GetCurrentLensItemId());
			m_debugGUI.ShowResult($"切换透镜: {lensName}");
		}
	}

	private void TryUseLens()
	{
		if (m_aimedMonster == null || !m_aimedMonster.IsValid())
		{
			if (m_debugGUI != null)
			{
				m_debugGUI.ShowResult("请先瞄准奇波再使用透镜");
			}
			return;
		}
		int currentLensItemId = GetCurrentLensItemId();
		if (currentLensItemId <= 0)
		{
			if (m_debugGUI != null)
			{
				m_debugGUI.ShowResult("无可用透镜");
			}
			return;
		}
		if ((AzurWorld.BagMgr?.getItemNumByItemId(currentLensItemId) ?? 0) <= 0)
		{
			if (m_debugGUI != null)
			{
				m_debugGUI.ShowResult("透镜数量不足");
			}
			return;
		}
		MonsterEntity entity = m_aimedMonster.GetEntity<MonsterEntity>();
		if (entity == null)
		{
			if (m_debugGUI != null)
			{
				m_debugGUI.ShowResult("目标无效");
			}
			return;
		}
		MonsterData data = entity.data;
		if (data == null)
		{
			if (m_debugGUI != null)
			{
				m_debugGUI.ShowResult("目标数据无效");
			}
			return;
		}
		CatchPetInfo catchPetInfo = StoreManager.GetStore<PetStore>()?.GetTargetMonsterEntityHistoryCatchPetInfo(data.UUID);
		if (catchPetInfo != null && (uint)currentLensItemId <= catchPetInfo.petLenId)
		{
			if (m_debugGUI != null)
			{
				m_debugGUI.ShowResult("已使用更高等级透镜");
			}
			return;
		}
		CSGetCatchPetInfo cSGetCatchPetInfo = ProtoFactory.Get<CSGetCatchPetInfo>();
		cSGetCatchPetInfo.tarIds = new ulong[1] { data.UUID };
		cSGetCatchPetInfo.dayWeather = (uint)GameTime.GetServerPeriod();
		cSGetCatchPetInfo.reason = 1u;
		cSGetCatchPetInfo.petLenId = (uint)currentLensItemId;
		NetManager.SendMessage(CSProtoIDType.CSProtoGetCatchPetInfo, cSGetCatchPetInfo, OnLensResponse);
		if (m_debugGUI != null)
		{
			m_debugGUI.ShowResult("正在使用透镜...");
		}
	}

	private void OnLensResponse(int errorCode, object msgData)
	{
		if (!IsActive)
		{
			return;
		}
		if (errorCode != 0)
		{
			if (m_debugGUI != null)
			{
				m_debugGUI.ShowResult($"透镜使用失败 (err:{errorCode})");
			}
			return;
		}
		if (m_debugGUI != null)
		{
			m_debugGUI.ShowResult("透镜使用成功，调研信息已获取");
		}
		if (m_aimedMonster != null && m_aimedMonster.IsValid() && m_debugGUI != null)
		{
			MonsterEntity entity = m_aimedMonster.GetEntity<MonsterEntity>();
			if (entity != null)
			{
				PetStore store = StoreManager.GetStore<PetStore>();
				if (store != null && store.petCatchPetInfoHistoryDic.TryGetValue(entity.data.UUID, out var value))
				{
					m_debugGUI.SetScanPetInfo(value);
				}
			}
		}
		RefreshLensList();
		if (m_aimedMonster != null && m_aimedMonster.IsValid())
		{
			MonsterEntity entity2 = m_aimedMonster.GetEntity<MonsterEntity>();
			if (entity2 != null)
			{
				float successRate = CalcSuccessRate(entity2.data);
				SetAimedTarget(m_aimedMonster, m_aimedWorldPos, successRate);
			}
		}
	}

	private string GetLensName(int lensItemId)
	{
		TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(lensItemId);
		if (data.id <= 0)
		{
			return $"Lens_{lensItemId}";
		}
		if (data.name == null)
		{
			return $"Lens_{lensItemId}";
		}
		return data.name.value;
	}

	public void SetDebugGUIVisible(bool visible)
	{
		ShowDebugGUI = visible;
		if (IsActive)
		{
			if (visible)
			{
				CreateDebugGUI();
			}
			else
			{
				DestroyDebugGUI();
			}
		}
	}

	private void CreateDebugGUI()
	{
		if (ShowDebugGUI && !(m_debugGUIObj != null))
		{
			m_debugGUIObj = new GameObject("[RealTimePetCatch_DebugGUI]");
			m_debugGUI = m_debugGUIObj.AddComponent<RealTimePetCatchDebugGUI>();
			UnityEngine.Object.DontDestroyOnLoad(m_debugGUIObj);
		}
	}

	private void DestroyDebugGUI()
	{
		if (!(m_debugGUIObj == null))
		{
			UnityEngine.Object.Destroy(m_debugGUIObj);
			m_debugGUIObj = null;
			m_debugGUI = null;
		}
	}

	private static bool IsAimEnemyCamp(MonsterData monsterData)
	{
		return LockUtility.IsEnemy((EntityManager.ControllingEntity?.entity as AliveEntity)?.data.campType ?? ECampType.Player, monsterData.campType);
	}

	public void OnAimAssistRawInput(float rawX, float rawY)
	{
		m_adsorbPendingInput.Set(rawX, rawY);
	}

	private void ResetAimAdsorb()
	{
		KiboCatchCameraTacticsManager kiboCatchTactics = GetKiboCatchTactics();
		if (m_adsorbState == EAimAdsorbState.Locked)
		{
			kiboCatchTactics?.ClearAdsorbTarget();
		}
		kiboCatchTactics?.ClearAttractionTarget();
		m_adsorbState = EAimAdsorbState.Free;
		m_adsorbTarget = null;
		m_adsorbTargetCollider = null;
		m_adsorbTargetColliderResolved = false;
		m_adsorbExitAccum = 0f;
		m_adsorbExitArmed = false;
		m_adsorbExitArmTimer = 0f;
		m_adsorbSwitchElapsed = 0f;
		m_adsorbPendingInput = Vector2.zero;
		m_adsorbAppliedMode = 0;
		m_adsorbCandidateScanVersion = 0;
		m_adsorbProcessedIds.Clear();
		m_adsorbCandidateStates.Clear();
		m_adsorbReentryCooldowns.Clear();
		m_adsorbRemoveIds.Clear();
	}

	private static KiboCatchCameraTacticsManager GetKiboCatchTactics()
	{
		return CameraManager.GetTactics(ECameraType.KiboCatch) as KiboCatchCameraTacticsManager;
	}

	private void TickAimAdsorb(float deltaTime)
	{
		Vector2 adsorbPendingInput = m_adsorbPendingInput;
		m_adsorbPendingInput = Vector2.zero;
		int num = Mathf.Clamp(AdsorbMode, 0, 2);
		if (num != m_adsorbAppliedMode)
		{
			ResetAimAdsorb();
			m_adsorbAppliedMode = num;
		}
		if (num == 0)
		{
			return;
		}
		Camera mainCamera = CameraManager.mainCamera;
		if (mainCamera == null)
		{
			ResetAimAdsorb();
			m_adsorbAppliedMode = num;
			return;
		}
		if (num == 2)
		{
			UpdateAttraction(mainCamera);
			return;
		}
		UpdateAdsorbReentryCooldowns(deltaTime);
		if (m_adsorbState == EAimAdsorbState.Locked)
		{
			UpdateAdsorbLocked(mainCamera, adsorbPendingInput, deltaTime);
		}
		else
		{
			UpdateAdsorbFree(mainCamera, adsorbPendingInput, deltaTime);
		}
	}

	private void UpdateAttraction(Camera cam)
	{
		m_adsorbCandidateScanVersion++;
		int adsorbCandidateScanVersion = m_adsorbCandidateScanVersion;
		int num = Physics.OverlapSphereNonAlloc(cam.transform.position, m_raycastMaxDistance, m_adsorbScanResults, m_castLayerMask);
		m_adsorbProcessedIds.Clear();
		EntityHandle entityHandle = null;
		CapsuleCollider capsuleCollider = null;
		float num2 = float.MaxValue;
		int num3 = int.MaxValue;
		float num4 = (float)Screen.width * 0.5f;
		float num5 = (float)Screen.height * 0.5f;
		float num6 = 1080f / (float)Screen.height;
		float num7 = Mathf.Max(0f, AttractionOuterRadiusPx);
		for (int i = 0; i < num; i++)
		{
			Collider collider = m_adsorbScanResults[i];
			if (collider == null)
			{
				continue;
			}
			EntityHandle entityHandle2 = CollisionManager.GetEntityFromCollider(collider).entityHandle;
			if (entityHandle2 == null || !entityHandle2.IsValid())
			{
				continue;
			}
			MonsterEntity entity = entityHandle2.GetEntity<MonsterEntity>();
			if (entity == null || entity.transform == null)
			{
				continue;
			}
			MonsterData data = entity.data;
			if (data?.catchProperty == null || !IsAimEnemyCamp(data))
			{
				continue;
			}
			int entityId = data.entityId;
			if (!m_adsorbProcessedIds.Add(entityId) || (data.aliveProperty != null && data.aliveProperty.hp <= 0f) || (AzurWorld.PetCatchManagerMgr != null && AzurWorld.PetCatchManagerMgr.IsTargetPerforming(entityHandle2)))
			{
				continue;
			}
			if (!m_adsorbCandidateStates.TryGetValue(entityId, out var value) || !value.AimColliderResolved)
			{
				value.AimCollider = GetAdsorbAimCollider(entity);
				value.AimColliderResolved = true;
			}
			Vector3 adsorbAimPoint = GetAdsorbAimPoint(entity, value.AimCollider);
			Vector3 vector = cam.WorldToScreenPoint(adsorbAimPoint);
			if (vector.z < 0f)
			{
				continue;
			}
			float num8 = vector.x - num4;
			float num9 = vector.y - num5;
			float num10 = Mathf.Sqrt(num8 * num8 + num9 * num9) * num6;
			if (!(num10 > num7))
			{
				value.Target = entityHandle2;
				value.LastSeenScan = adsorbCandidateScanVersion;
				m_adsorbCandidateStates.set_Item(entityId, value);
				if (num10 < num2 || (Mathf.Approximately(num10, num2) && entityId < num3))
				{
					entityHandle = entityHandle2;
					capsuleCollider = value.AimCollider;
					num2 = num10;
					num3 = entityId;
				}
			}
		}
		m_adsorbRemoveIds.Clear();
		foreach (KeyValuePair<int, AimAdsorbCandidateState> adsorbCandidateState in m_adsorbCandidateStates)
		{
			if (adsorbCandidateState.Value.LastSeenScan != adsorbCandidateScanVersion)
			{
				m_adsorbRemoveIds.Add(adsorbCandidateState.Key);
			}
		}
		for (int j = 0; j < m_adsorbRemoveIds.Count; j++)
		{
			m_adsorbCandidateStates.Remove(m_adsorbRemoveIds.get_Item(j));
		}
		KiboCatchCameraTacticsManager kiboCatchTactics = GetKiboCatchTactics();
		MonsterEntity monsterEntity = entityHandle?.GetEntity<MonsterEntity>();
		if (kiboCatchTactics == null || monsterEntity == null)
		{
			kiboCatchTactics?.ClearAttractionTarget();
			return;
		}
		float num11 = Mathf.Clamp(AttractionStrongRadiusPx, 0f, num7);
		float num12 = Mathf.Clamp(AttractionHitRadiusPx, 0f, num11);
		float num13 = Mathf.Max(0f, AttractionWeakStrength);
		float num14 = Mathf.Max(0f, AttractionStrongStrength);
		float strength;
		if (num2 <= 0.0001f)
		{
			strength = 0f;
		}
		else if (num2 > num11)
		{
			strength = num13;
		}
		else if (num2 > num12 || num12 <= 0.0001f)
		{
			strength = num14;
		}
		else
		{
			float f = num2 / num12;
			strength = num14 * Mathf.Pow(f, Mathf.Max(0f, AttractionHitFalloffPower));
		}
		kiboCatchTactics.SetAttractionTarget(GetAdsorbAimPoint(monsterEntity, capsuleCollider), strength);
	}

	private void UpdateAdsorbReentryCooldowns(float deltaTime)
	{
		if (m_adsorbReentryCooldowns.Count == 0)
		{
			return;
		}
		m_adsorbRemoveIds.Clear();
		foreach (KeyValuePair<int, AimAdsorbCooldownState> adsorbReentryCooldown in m_adsorbReentryCooldowns)
		{
			adsorbReentryCooldown.Value.Remaining -= deltaTime;
			if (adsorbReentryCooldown.Value.Remaining <= 0f)
			{
				m_adsorbRemoveIds.Add(adsorbReentryCooldown.Key);
			}
		}
		for (int i = 0; i < m_adsorbRemoveIds.Count; i++)
		{
			m_adsorbReentryCooldowns.Remove(m_adsorbRemoveIds.get_Item(i));
		}
	}

	private bool IsAdsorbTargetCoolingDown(int entityId)
	{
		if (m_adsorbReentryCooldowns.TryGetValue(entityId, out var value))
		{
			return value.Remaining > 0f;
		}
		return false;
	}

	private void UpdateAdsorbFree(Camera cam, Vector2 rawInput, float deltaTime)
	{
		float magnitude = rawInput.magnitude;
		EntityHandle entityHandle = UpdateAdsorbCandidates(cam, magnitude, deltaTime);
		if (entityHandle != null)
		{
			EnterAdsorbLock(entityHandle);
		}
	}

	private EntityHandle UpdateAdsorbCandidates(Camera cam, float inputMag, float deltaTime)
	{
		m_adsorbCandidateScanVersion++;
		int adsorbCandidateScanVersion = m_adsorbCandidateScanVersion;
		int num = Physics.OverlapSphereNonAlloc(cam.transform.position, m_raycastMaxDistance, m_adsorbScanResults, m_castLayerMask);
		m_adsorbProcessedIds.Clear();
		EntityHandle result = null;
		float num2 = float.MinValue;
		float num3 = float.MaxValue;
		int num4 = int.MaxValue;
		float num5 = (float)Screen.width * 0.5f;
		float num6 = (float)Screen.height * 0.5f;
		float num7 = 1080f / (float)Screen.height;
		for (int i = 0; i < num; i++)
		{
			Collider collider = m_adsorbScanResults[i];
			if (collider == null)
			{
				continue;
			}
			EntityHandle entityHandle = CollisionManager.GetEntityFromCollider(collider).entityHandle;
			if (entityHandle == null || !entityHandle.IsValid())
			{
				continue;
			}
			MonsterEntity entity = entityHandle.GetEntity<MonsterEntity>();
			if (entity == null)
			{
				continue;
			}
			MonsterData data = entity.data;
			if (data?.catchProperty == null || !IsAimEnemyCamp(data) || !m_adsorbProcessedIds.Add(data.entityId) || (AzurWorld.PetCatchManagerMgr != null && AzurWorld.PetCatchManagerMgr.IsTargetPerforming(entityHandle)))
			{
				continue;
			}
			int entityId = data.entityId;
			bool flag = m_adsorbCandidateStates.TryGetValue(entityId, out var value);
			if (!flag || !value.AimColliderResolved)
			{
				value.AimCollider = GetAdsorbAimCollider(entity);
				value.AimColliderResolved = true;
			}
			Vector3 adsorbAimPoint = GetAdsorbAimPoint(entity, value.AimCollider);
			Vector3 vector = cam.WorldToScreenPoint(adsorbAimPoint);
			if (vector.z < 0f)
			{
				continue;
			}
			float num8 = new Vector2(vector.x - num5, vector.y - num6).magnitude * num7;
			if (num8 > AdsorbCaptureRadiusPx)
			{
				continue;
			}
			if (!flag)
			{
				value.Target = entityHandle;
				value.PreviousDistancePx = num8;
				value.LastSeenScan = adsorbCandidateScanVersion;
			}
			else
			{
				value.Target = entityHandle;
				value.LastSeenScan = adsorbCandidateScanVersion;
				value.EnterAccum = Mathf.Max(0f, value.EnterAccum - value.EnterAccum * AdsorbEnterDecay * deltaTime);
				if (inputMag >= AdsorbMinInput && !IsAdsorbTargetCoolingDown(entityId))
				{
					float num9 = Mathf.Max(0f, value.PreviousDistancePx - num8);
					value.EnterAccum += num9;
				}
				value.PreviousDistancePx = num8;
			}
			m_adsorbCandidateStates.set_Item(entityId, value);
			if (!IsAdsorbTargetCoolingDown(entityId) && !(value.EnterAccum < AdsorbEnterClosingPx) && (value.EnterAccum > num2 || (Mathf.Approximately(value.EnterAccum, num2) && (num8 < num3 || (Mathf.Approximately(num8, num3) && entityId < num4)))))
			{
				result = value.Target;
				num2 = value.EnterAccum;
				num3 = num8;
				num4 = entityId;
			}
		}
		m_adsorbRemoveIds.Clear();
		foreach (KeyValuePair<int, AimAdsorbCandidateState> adsorbCandidateState in m_adsorbCandidateStates)
		{
			if (adsorbCandidateState.Value.LastSeenScan != adsorbCandidateScanVersion)
			{
				m_adsorbRemoveIds.Add(adsorbCandidateState.Key);
			}
		}
		for (int j = 0; j < m_adsorbRemoveIds.Count; j++)
		{
			m_adsorbCandidateStates.Remove(m_adsorbRemoveIds.get_Item(j));
		}
		return result;
	}

	private void UpdateAdsorbLocked(Camera cam, Vector2 rawInput, float deltaTime)
	{
		float magnitude = rawInput.magnitude;
		KiboCatchCameraTacticsManager kiboCatchTactics = GetKiboCatchTactics();
		if (!ValidateAdsorbTarget(cam, kiboCatchTactics, out var aimPoint))
		{
			ExitAdsorbLock(armCooldown: true);
			return;
		}
		m_adsorbSwitchElapsed += deltaTime;
		if (!m_adsorbExitArmed)
		{
			m_adsorbExitArmTimer += deltaTime;
			if (m_adsorbExitArmTimer >= AdsorbExitArmDelay)
			{
				m_adsorbExitArmed = true;
			}
			m_adsorbExitAccum = 0f;
		}
		else
		{
			m_adsorbExitAccum = Mathf.Max(0f, m_adsorbExitAccum - m_adsorbExitAccum * AdsorbExitDecay * deltaTime);
			m_adsorbExitAccum += magnitude;
			EntityHandle entityHandle = null;
			CapsuleCollider bestCollider = null;
			float bestAccum = 0f;
			if (magnitude >= Mathf.Max(AdsorbMinInput, 0.0001f))
			{
				entityHandle = UpdateAdsorbSwitchCandidates(cam, rawInput, magnitude, m_adsorbSwitchElapsed, out bestCollider, out bestAccum);
				m_adsorbSwitchElapsed = 0f;
			}
			if (m_adsorbExitAccum >= AdsorbExitBudget)
			{
				float num = Mathf.Max(0f, AdsorbExitBudget * AdsorbSwitchThresholdRatio);
				if (entityHandle != null && bestAccum >= num)
				{
					SwitchAdsorbTarget(kiboCatchTactics, entityHandle, bestCollider);
				}
				else
				{
					ExitAdsorbLock(armCooldown: true);
				}
				return;
			}
		}
		kiboCatchTactics.SetAdsorbTarget(aimPoint, AdsorbFollowDamp);
	}

	private EntityHandle UpdateAdsorbSwitchCandidates(Camera cam, Vector2 rawInput, float inputMag, float elapsed, out CapsuleCollider bestCollider, out float bestAccum)
	{
		m_adsorbCandidateScanVersion++;
		int adsorbCandidateScanVersion = m_adsorbCandidateScanVersion;
		int num = Physics.OverlapSphereNonAlloc(cam.transform.position, m_raycastMaxDistance, m_adsorbScanResults, m_castLayerMask);
		m_adsorbProcessedIds.Clear();
		EntityHandle result = null;
		bestCollider = null;
		bestAccum = float.MinValue;
		float num2 = float.MaxValue;
		float num3 = float.MaxValue;
		int num4 = int.MaxValue;
		int num5 = m_adsorbTarget?.GetEntity<MonsterEntity>()?.data?.entityId ?? (-1);
		float num6 = (float)Screen.width * 0.5f;
		float num7 = (float)Screen.height * 0.5f;
		float num8 = 1080f / (float)Screen.height;
		float num9 = 1f / inputMag;
		float num10 = rawInput.x * num9;
		float num11 = rawInput.y * num9;
		float num12 = Mathf.Clamp(AdsorbSwitchDirectionDot, -0.999f, 0.999f);
		float b = Mathf.Clamp01(AdsorbSwitchMinDistanceWeight);
		float num13 = Mathf.Max(0.0001f, AdsorbCaptureRadiusPx);
		for (int i = 0; i < num; i++)
		{
			Collider collider = m_adsorbScanResults[i];
			if (collider == null)
			{
				continue;
			}
			EntityHandle entityHandle = CollisionManager.GetEntityFromCollider(collider).entityHandle;
			if (entityHandle == null || !entityHandle.IsValid())
			{
				continue;
			}
			MonsterEntity entity = entityHandle.GetEntity<MonsterEntity>();
			if (entity == null || entity.transform == null)
			{
				continue;
			}
			MonsterData data = entity.data;
			if (data?.catchProperty == null || !IsAimEnemyCamp(data))
			{
				continue;
			}
			int entityId = data.entityId;
			if (!m_adsorbProcessedIds.Add(entityId) || entityId == num5 || IsAdsorbTargetCoolingDown(entityId) || (data.aliveProperty != null && data.aliveProperty.hp <= 0f) || (AzurWorld.PetCatchManagerMgr != null && AzurWorld.PetCatchManagerMgr.IsTargetPerforming(entityHandle)))
			{
				continue;
			}
			if (!m_adsorbCandidateStates.TryGetValue(entityId, out var value) || !value.AimColliderResolved)
			{
				value.AimCollider = GetAdsorbAimCollider(entity);
				value.AimColliderResolved = true;
			}
			Vector3 adsorbAimPoint = GetAdsorbAimPoint(entity, value.AimCollider);
			Vector3 vector = cam.WorldToScreenPoint(adsorbAimPoint);
			if (vector.z < 0f)
			{
				continue;
			}
			float num14 = (vector.x - num6) * num8;
			float num15 = (vector.y - num7) * num8;
			float num16 = Mathf.Sqrt(num14 * num14 + num15 * num15);
			if (num16 > AdsorbCaptureRadiusPx || num16 <= 0.0001f)
			{
				continue;
			}
			float num17 = 1f / num16;
			float num18 = (num10 * num14 + num11 * num15) * num17;
			value.Target = entityHandle;
			value.LastSeenScan = adsorbCandidateScanVersion;
			value.SwitchAccum = Mathf.Max(0f, value.SwitchAccum - value.SwitchAccum * AdsorbExitDecay * elapsed);
			if (num18 > num12)
			{
				float num19 = Mathf.InverseLerp(num12, 1f, num18);
				float num20 = Mathf.Lerp(1f, b, Mathf.Clamp01(num16 / num13));
				value.SwitchAccum += inputMag * num19 * num20;
			}
			m_adsorbCandidateStates.set_Item(entityId, value);
			if (!(num18 <= num12))
			{
				float num21 = num10 * num14 + num11 * num15;
				float num22 = Mathf.Abs(num10 * num15 - num11 * num14);
				if (value.SwitchAccum > bestAccum || (Mathf.Approximately(value.SwitchAccum, bestAccum) && (num22 < num2 || (Mathf.Approximately(num22, num2) && (num21 < num3 || (Mathf.Approximately(num21, num3) && entityId < num4))))))
				{
					result = value.Target;
					bestCollider = value.AimCollider;
					bestAccum = value.SwitchAccum;
					num2 = num22;
					num3 = num21;
					num4 = entityId;
				}
			}
		}
		m_adsorbRemoveIds.Clear();
		foreach (KeyValuePair<int, AimAdsorbCandidateState> adsorbCandidateState in m_adsorbCandidateStates)
		{
			if (adsorbCandidateState.Value.LastSeenScan != adsorbCandidateScanVersion)
			{
				m_adsorbRemoveIds.Add(adsorbCandidateState.Key);
			}
		}
		for (int j = 0; j < m_adsorbRemoveIds.Count; j++)
		{
			m_adsorbCandidateStates.Remove(m_adsorbRemoveIds.get_Item(j));
		}
		return result;
	}

	private bool ValidateAdsorbTarget(Camera cam, KiboCatchCameraTacticsManager tactics, out Vector3 aimPoint)
	{
		aimPoint = Vector3.zero;
		if (m_adsorbTarget == null || !m_adsorbTarget.IsValid())
		{
			return false;
		}
		MonsterEntity entity = m_adsorbTarget.GetEntity<MonsterEntity>();
		if (entity == null || entity.transform == null)
		{
			return false;
		}
		MonsterData data = entity.data;
		if (data?.catchProperty == null)
		{
			return false;
		}
		if (!IsAimEnemyCamp(data))
		{
			return false;
		}
		if (data.aliveProperty != null && data.aliveProperty.hp <= 0f)
		{
			return false;
		}
		if (AzurWorld.PetCatchManagerMgr != null && AzurWorld.PetCatchManagerMgr.IsTargetPerforming(m_adsorbTarget))
		{
			return false;
		}
		if (tactics == null)
		{
			return false;
		}
		if (!m_adsorbTargetColliderResolved)
		{
			m_adsorbTargetCollider = GetAdsorbAimCollider(entity);
			m_adsorbTargetColliderResolved = true;
		}
		aimPoint = GetAdsorbAimPoint(entity, m_adsorbTargetCollider);
		Vector3 vector = cam.WorldToScreenPoint(aimPoint);
		if (vector.z < 0f)
		{
			return false;
		}
		if (Vector3.Distance(cam.transform.position, aimPoint) > m_raycastMaxDistance)
		{
			return false;
		}
		float num = (float)Screen.width * 0.5f;
		float num2 = (float)Screen.height * 0.5f;
		if (new Vector2(vector.x - num, vector.y - num2).magnitude * (1080f / (float)Screen.height) > AdsorbCaptureRadiusPx * AdsorbReleaseHysteresis)
		{
			return false;
		}
		return true;
	}

	private void EnterAdsorbLock(EntityHandle target)
	{
		m_adsorbState = EAimAdsorbState.Locked;
		m_adsorbTarget = target;
		m_adsorbTargetCollider = null;
		m_adsorbTargetColliderResolved = false;
		m_adsorbExitAccum = 0f;
		m_adsorbExitArmed = false;
		m_adsorbExitArmTimer = 0f;
		m_adsorbSwitchElapsed = 0f;
		m_adsorbCandidateStates.Clear();
		MonsterEntity monsterEntity = target?.GetEntity<MonsterEntity>();
		if (monsterEntity != null)
		{
			m_adsorbTargetCollider = GetAdsorbAimCollider(monsterEntity);
			m_adsorbTargetColliderResolved = true;
			GetKiboCatchTactics()?.EnterAdsorbTarget(GetAdsorbAimPoint(monsterEntity, m_adsorbTargetCollider), AdsorbFollowDamp, AdsorbEnterDuration);
		}
	}

	private void SwitchAdsorbTarget(KiboCatchCameraTacticsManager tactics, EntityHandle target, CapsuleCollider targetCollider)
	{
		int entityId = (m_adsorbTarget?.GetEntity<MonsterEntity>())?.data?.entityId ?? (-1);
		MonsterEntity monsterEntity = target?.GetEntity<MonsterEntity>();
		if (monsterEntity != null)
		{
			m_adsorbTarget = target;
			m_adsorbTargetCollider = targetCollider;
			m_adsorbTargetColliderResolved = true;
			m_adsorbExitAccum = 0f;
			m_adsorbExitArmed = false;
			m_adsorbExitArmTimer = 0f;
			m_adsorbSwitchElapsed = 0f;
			m_adsorbCandidateStates.Clear();
			if (AdsorbReentryCooldown > 0f)
			{
				ArmAdsorbReentryCooldown(entityId, Mathf.Max(0f, AdsorbExitArmDelay) + AdsorbReentryCooldown);
			}
			tactics.EnterAdsorbTarget(GetAdsorbAimPoint(monsterEntity, m_adsorbTargetCollider), AdsorbFollowDamp, AdsorbEnterDuration);
		}
	}

	private void ExitAdsorbLock(bool armCooldown)
	{
		int entityId = -1;
		if (m_adsorbState == EAimAdsorbState.Locked)
		{
			entityId = m_adsorbTarget?.GetEntity<MonsterEntity>()?.data?.entityId ?? (-1);
			GetKiboCatchTactics()?.ClearAdsorbTarget();
		}
		m_adsorbState = EAimAdsorbState.Free;
		m_adsorbTarget = null;
		m_adsorbTargetCollider = null;
		m_adsorbTargetColliderResolved = false;
		m_adsorbExitAccum = 0f;
		m_adsorbExitArmed = false;
		m_adsorbExitArmTimer = 0f;
		m_adsorbSwitchElapsed = 0f;
		m_adsorbCandidateStates.Clear();
		if (armCooldown)
		{
			ArmAdsorbReentryCooldown(entityId);
		}
	}

	private void ArmAdsorbReentryCooldown(int entityId)
	{
		ArmAdsorbReentryCooldown(entityId, AdsorbReentryCooldown);
	}

	private void ArmAdsorbReentryCooldown(int entityId, float duration)
	{
		if (entityId >= 0 && !(duration <= 0f))
		{
			if (m_adsorbReentryCooldowns.TryGetValue(entityId, out var value))
			{
				value.Remaining = duration;
				return;
			}
			m_adsorbReentryCooldowns.set_Item(entityId, new AimAdsorbCooldownState
			{
				Remaining = duration
			});
		}
	}

	private static CapsuleCollider GetAdsorbAimCollider(MonsterEntity monsterEntity)
	{
		return (monsterEntity?.transform)?.gameObject.GetComponent<CapsuleCollider>();
	}

	private static Vector3 GetAdsorbAimPoint(MonsterEntity monsterEntity, CapsuleCollider capsuleCollider)
	{
		RelativeTransform transform = monsterEntity.transform;
		if (transform == null)
		{
			return Vector3.zero;
		}
		if (!(capsuleCollider != null))
		{
			return transform.position;
		}
		return capsuleCollider.bounds.center;
	}

	private void RegisterInputListeners()
	{
		m_onKiboCatchShootCallback = OnKiboCatchShoot;
		m_onKiboCatchAimCallback = OnKiboCatchAim;
		m_onSwitchLensPrevCallback = OnSwitchLensPrev;
		m_onSwitchLensNextCallback = OnSwitchLensNext;
		m_onUseLensCallback = OnUseLens;
		m_onEvadeCallback = OnEvade;
		m_onCountermeasuresCallback = OnCountermeasures;
		m_onBackCallback = OnBack;
		m_onPetCatchCallback = OnPetCatch;
		m_onCallMountCallback = OnCallMount;
		m_onPetCatchBall1Callback = (bool isPress) =>
		{
			if (isPress)
			{
				SelectBallOnCurrentPage(0);
			}
		};
		m_onPetCatchBall2Callback = (bool isPress) =>
		{
			if (isPress)
			{
				SelectBallOnCurrentPage(1);
			}
		};
		m_onPetCatchBall3Callback = (bool isPress) =>
		{
			if (isPress)
			{
				SelectBallOnCurrentPage(2);
			}
		};
		m_onPetCatchBall4Callback = (bool isPress) =>
		{
			if (isPress)
			{
				SelectBallOnCurrentPage(3);
			}
		};
		m_onPetCatchBall5Callback = (bool isPress) =>
		{
			if (isPress)
			{
				SelectBallOnCurrentPage(4);
			}
		};
		m_onPetCatchBallNextCallback = (bool isPress) =>
		{
			if (isPress)
			{
				SelectNextBallOnCurrentPage();
			}
		};
		m_onPetCatchBallPrevCallback = (bool isPress) =>
		{
			if (isPress)
			{
				SelectPrevBallOnCurrentPage();
			}
		};
		m_onTildeCallback = OnTilde;
		m_onTildeNextCallback = (bool isPress) =>
		{
			if (isPress)
			{
				SelectBallOnPage(m_currentPage + 1, 0);
			}
		};
		m_onTildePrevCallback = (bool isPress) =>
		{
			if (isPress)
			{
				SelectBallOnPage(m_currentPage - 1, 0);
			}
		};
		m_onMouseScrollCallback = OnMouseScroll;
		InputManager.AddKeyListener(EInputKeyType.EMainKiboCatchShoot, m_onKiboCatchShootCallback);
		InputManager.AddKeyListener(EInputKeyType.EMainKiboCatchAim, m_onKiboCatchAimCallback);
		InputManager.AddKeyListener(EInputKeyType.EMainEvade, m_onEvadeCallback);
		InputManager.AddKeyListener(EInputKeyType.EMainCountermeasures, m_onCountermeasuresCallback);
		(m_heroEntity?.entity?.handler as AliveHandler)?.skillEventHandler.RegisterSkillStartHandler(OnCountermeasuresSkillStart);
		InputManager.AddKeyListener(EInputKeyType.ERealTimeCatchBack, m_onBackCallback);
		InputManager.HookKey(EInputKeyType.ERealTimeCatchBack, m_onBackCallback);
		InputManager.AddKeyListener(EInputKeyType.EMainPetCatch, m_onPetCatchCallback);
		InputManager.AddKeyListener(EInputKeyType.EMainCallMount, m_onCallMountCallback);
		InputManager.HookKey(EInputKeyType.EMainCallMount, m_onCallMountCallback);
		InputManager.AddKeyListener(EInputKeyType.EMainPetCatchBall1, m_onPetCatchBall1Callback);
		InputManager.AddKeyListener(EInputKeyType.EMainPetCatchBall2, m_onPetCatchBall2Callback);
		InputManager.AddKeyListener(EInputKeyType.EMainPetCatchBall3, m_onPetCatchBall3Callback);
		InputManager.AddKeyListener(EInputKeyType.EMainPetCatchBall4, m_onPetCatchBall4Callback);
		InputManager.AddKeyListener(EInputKeyType.EMainPetCatchBall5, m_onPetCatchBall5Callback);
		InputManager.AddKeyListener(EInputKeyType.EMainPetCatchBallNext, m_onPetCatchBallNextCallback);
		InputManager.AddKeyListener(EInputKeyType.EMainPetCatchBallPrev, m_onPetCatchBallPrevCallback);
		InputManager.AddKeyListener(EInputKeyType.EMainTilde, m_onTildeCallback);
		InputManager.AddKeyListener(EInputKeyType.EMainTildeNext, m_onTildeNextCallback);
		InputManager.AddKeyListener(EInputKeyType.EMainTildePrev, m_onTildePrevCallback);
		InputManager.AddSingleAxisListener(InputManager.EInputSingleAxisType.EMainMouseScroll, m_onMouseScrollCallback);
	}

	private void UnregisterInputListeners()
	{
		InputManager.RemoveKeyListener(EInputKeyType.EMainKiboCatchShoot, m_onKiboCatchShootCallback);
		InputManager.RemoveKeyListener(EInputKeyType.EMainKiboCatchAim, m_onKiboCatchAimCallback);
		InputManager.RemoveKeyListener(EInputKeyType.EMainEvade, m_onEvadeCallback);
		InputManager.RemoveKeyListener(EInputKeyType.EMainCountermeasures, m_onCountermeasuresCallback);
		(m_heroEntity?.entity?.handler as AliveHandler)?.skillEventHandler.RemoveSkillStartHandle(OnCountermeasuresSkillStart);
		InputManager.RemoveKeyListener(EInputKeyType.ERealTimeCatchBack, m_onBackCallback);
		InputManager.UnhookKey(EInputKeyType.ERealTimeCatchBack, m_onBackCallback);
		InputManager.RemoveKeyListener(EInputKeyType.EMainPetCatch, m_onPetCatchCallback);
		InputManager.RemoveKeyListener(EInputKeyType.EMainCallMount, m_onCallMountCallback);
		InputManager.UnhookKey(EInputKeyType.EMainCallMount, m_onCallMountCallback);
		InputManager.RemoveKeyListener(EInputKeyType.EMainPetCatchBall1, m_onPetCatchBall1Callback);
		InputManager.RemoveKeyListener(EInputKeyType.EMainPetCatchBall2, m_onPetCatchBall2Callback);
		InputManager.RemoveKeyListener(EInputKeyType.EMainPetCatchBall3, m_onPetCatchBall3Callback);
		InputManager.RemoveKeyListener(EInputKeyType.EMainPetCatchBall4, m_onPetCatchBall4Callback);
		InputManager.RemoveKeyListener(EInputKeyType.EMainPetCatchBall5, m_onPetCatchBall5Callback);
		InputManager.RemoveKeyListener(EInputKeyType.EMainPetCatchBallNext, m_onPetCatchBallNextCallback);
		InputManager.RemoveKeyListener(EInputKeyType.EMainPetCatchBallPrev, m_onPetCatchBallPrevCallback);
		InputManager.RemoveKeyListener(EInputKeyType.EMainTilde, m_onTildeCallback);
		InputManager.RemoveKeyListener(EInputKeyType.EMainTildeNext, m_onTildeNextCallback);
		InputManager.RemoveKeyListener(EInputKeyType.EMainTildePrev, m_onTildePrevCallback);
		InputManager.RemoveSingleAxisListener(InputManager.EInputSingleAxisType.EMainMouseScroll, m_onMouseScrollCallback);
		m_onKiboCatchShootCallback = null;
		m_onKiboCatchAimCallback = null;
		m_onSwitchLensPrevCallback = null;
		m_onSwitchLensNextCallback = null;
		m_onUseLensCallback = null;
		m_onEvadeCallback = null;
		m_onCountermeasuresCallback = null;
		m_onBackCallback = null;
		m_onPetCatchCallback = null;
		m_onCallMountCallback = null;
		m_onPetCatchBall1Callback = null;
		m_onPetCatchBall2Callback = null;
		m_onPetCatchBall3Callback = null;
		m_onPetCatchBall4Callback = null;
		m_onPetCatchBall5Callback = null;
		m_onPetCatchBallNextCallback = null;
		m_onPetCatchBallPrevCallback = null;
		m_onTildeCallback = null;
		m_onTildeNextCallback = null;
		m_onTildePrevCallback = null;
		m_onMouseScrollCallback = null;
	}

	private void OnKiboCatchShoot(bool isPress)
	{
		if (m_state == ERealTimePetCatchState.Aiming)
		{
			bool isPcPlatformForUI = AppConfigManager.IsPcPlatformForUI;
			bool isMobilePlatformForUI = AppConfigManager.IsMobilePlatformForUI;
			bool isEnableGamePad = InputManager.IsEnableGamePad;
			if ((isPcPlatformForUI || (isMobilePlatformForUI & isEnableGamePad)) && isPress)
			{
				Shoot();
			}
		}
	}

	public void Shoot()
	{
		if (m_state != ERealTimePetCatchState.Aiming || m_fireCooldown > 0f)
		{
			return;
		}
		LuaTable l_PetStore = LuaShitManager.L_PetStore;
		if (l_PetStore != null && !l_PetStore.DoFunc<bool>("checkPetBoxCanPlace"))
		{
			AzurWorld.FlymsgManager.ShowNormalMsgByKey("notice_tips_pethome_full_cannot_starlink");
			return;
		}
		if (s_fireCooldownDuration > 0f)
		{
			m_fireCooldown = s_fireCooldownDuration;
		}
		m_heroEntity.entity.Transmit(ETransmitType.KiboCatchShoot, null);
		OnShoot?.Invoke();
	}

	private void OnKiboCatchAim(bool isPress)
	{
	}

	private void OnSwitchLensPrev(bool isPress)
	{
		if (isPress && m_state == ERealTimePetCatchState.Aiming)
		{
			SwitchLens(next: false);
		}
	}

	private void OnSwitchLensNext(bool isPress)
	{
		if (isPress && m_state == ERealTimePetCatchState.Aiming)
		{
			SwitchLens(next: true);
		}
	}

	private void OnUseLens(bool isPress)
	{
		if (isPress && m_state == ERealTimePetCatchState.Aiming)
		{
			TryUseLens();
		}
	}

	private void OnEvade(bool isPress)
	{
		if (isPress && IsActive && !IsMountCatch && !IsInKiboCatchJumpState())
		{
			Gamepad current = Gamepad.current;
			if ((current == null || !(current.rightShoulder.ReadValue() > 0.1f)) && CanHeroInputExitPetCatch())
			{
				Exit();
			}
		}
	}

	private void OnCountermeasures(bool isPress)
	{
		if (isPress && IsActive && !IsMountCatch && !IsInKiboCatchJumpState() && CanHeroInputExitPetCatch())
		{
			Exit();
		}
	}

	private void OnCountermeasuresSkillStart(SkillStartInfo info)
	{
		if (IsActive)
		{
			SkillProperty.Skill skill = m_heroEntity?.GetEntity<HeroEntity>()?.data.skillProperty.GetSkillBySlot(209);
			if (skill != null && skill.id == info.skillId)
			{
				Exit();
			}
		}
	}

	private bool CanHeroInputExitPetCatch()
	{
		return true;
	}

	private bool IsInKiboCatchJumpState()
	{
		HeroEntity heroEntity = m_heroEntity?.GetEntity<HeroEntity>();
		if (heroEntity == null)
		{
			return false;
		}
		if (heroEntity.state.currentFsmStateType != EFsmStateType.KiboCatchAimCurveJump && heroEntity.state.currentFsmStateType != EFsmStateType.KiboCatchAimCurveStandJump && heroEntity.state.currentFsmStateType != EFsmStateType.KiboCatchAimJumpLoop)
		{
			return heroEntity.state.currentFsmStateType == EFsmStateType.KiboCatchAimFall;
		}
		return true;
	}

	private void OnBack(bool isPress)
	{
		if (isPress && IsActive)
		{
			Exit();
		}
	}

	private void OnPetCatch(bool isPress)
	{
		if (isPress && IsActive)
		{
			Exit();
		}
	}

	private void OnCallMount(bool isPress)
	{
		if (isPress && IsActive && IsMountCatch)
		{
			AzurWorld.mountMgr.ReqLeaveMount();
		}
	}

	private void OnTilde(bool isPress)
	{
		if (isPress && IsActive)
		{
			NextPage();
		}
	}

	private void OnMouseScroll(float scroll)
	{
		if (IsActive && AppConfigManager.IsPcPlatformForUI && !(Mathf.Abs(scroll) < 0.01f) && !(m_scrollCooldown > 0f))
		{
			if (s_scrollCooldownDuration > 0f)
			{
				m_scrollCooldown = s_scrollCooldownDuration;
			}
			int num = ((scroll > 0f) ? (m_selectedBallIndex - 1) : (m_selectedBallIndex + 1));
			if (num >= 0 && num < m_ballList.Count && num != m_selectedBallIndex)
			{
				SelectBall(num);
			}
		}
	}

	private void RegisterInterruptListeners()
	{
		GameFlow.flowEvent.Listen(EGameFlowEvent.CutWorldStart, OnCutWorldStart);
		GameFlow.flowEvent.Listen(EGameFlowEvent.TransferSceneEnd, OnTransferSceneEnd);
		NetManager.RegisterGameConnectEvent(EGameConnectStatus.FullReconnected, OnFullReconnected);
		EventAdapter<EStoryEvent>.instance.Listen(EStoryEvent.StoryStart, OnStoryStart);
		EntityManager.entityDyingHandler.Add(OnEntityDying);
		(m_heroEntity?.GetEntity<AliveEntity>())?.handler.onFsmStateChange.Add(OnFsmStateChanged);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.EPlayerMountStateChangeEvent, OnMountStateChanged);
		ExternalManager.AddEvent(EExternalEventType.MountStateChange, OnExternalMountStateChanged);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.MultiPlayerCityChange, OnMultiPlayerCityChanged);
		if (AzurWorld.PlayableUnitMgr != null)
		{
			AzurWorld.PlayableUnitMgr.RegisterEvent(EPlayableEvent.OnPlayableStarted, OnPlayableStarted);
		}
		EventAdapter<EBagEvent>.instance.Listen(EBagEvent.BagChange, OnBagChanged);
		UIManager.RegisterEvent(EUIStatus.PreOpen, OnUIPagePreOpen);
		UIManager.RegisterEvent(EUIStatus.Closed, OnUIPageClosed);
		(EntityManager.MainPlayer?.GetEntity<PlayerEntity>()?.data)?.AddPlayerSkillInputIgnoreCallback(EPlayerInputType.ignorePetCatch, OnIgnorePetCatchChanged);
	}

	private void UnregisterInterruptListeners()
	{
		GameFlow.flowEvent.Cancel(EGameFlowEvent.CutWorldStart, OnCutWorldStart);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.TransferSceneEnd, OnTransferSceneEnd);
		NetManager.UnregisterGameConnectEvent(EGameConnectStatus.FullReconnected, OnFullReconnected);
		EventAdapter<EStoryEvent>.instance.Cancel(EStoryEvent.StoryStart, OnStoryStart);
		EntityManager.entityDyingHandler.Remove(OnEntityDying);
		(m_heroEntity?.GetEntity<AliveEntity>())?.handler.onFsmStateChange.Remove(OnFsmStateChanged);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.EPlayerMountStateChangeEvent, OnMountStateChanged);
		ExternalManager.RemoveEvent(EExternalEventType.MountStateChange, OnExternalMountStateChanged);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.MultiPlayerCityChange, OnMultiPlayerCityChanged);
		if (AzurWorld.PlayableUnitMgr != null)
		{
			AzurWorld.PlayableUnitMgr.UnregisterEvent(EPlayableEvent.OnPlayableStarted, OnPlayableStarted);
		}
		EventAdapter<EBagEvent>.instance.Cancel(EBagEvent.BagChange, OnBagChanged);
		UIManager.UnregisterEvent(EUIStatus.PreOpen, OnUIPagePreOpen);
		UIManager.UnregisterEvent(EUIStatus.Closed, OnUIPageClosed);
		(EntityManager.MainPlayer?.GetEntity<PlayerEntity>()?.data)?.RemovePlayerSkillInputIgnoreCallback(EPlayerInputType.ignorePetCatch, OnIgnorePetCatchChanged);
	}

	private void OnIgnorePetCatchChanged(bool isIgnored)
	{
		if (IsActive && isIgnored)
		{
			Exit();
		}
	}

	private void OnPlayableStarted(EPlayableEvent id, VarList args)
	{
		if (PetCatchManager.IsPetCatchInterruptPlayableId(args?.GetInt(0) ?? 0))
		{
			Exit();
		}
	}

	private void OnCutWorldStart(EGameFlowEvent id, VarList args = null)
	{
		Exit();
	}

	private void OnTransferSceneEnd(EGameFlowEvent id, VarList args = null)
	{
		Exit();
	}

	private void OnFullReconnected(EGameConnectStatus id, VarList args = null)
	{
		Exit();
	}

	private void OnStoryStart(EStoryEvent id, VarList args = null)
	{
		Exit();
	}

	private void OnEntityDying(EntityHandle entity)
	{
		if (entity == m_heroEntity)
		{
			Exit();
		}
	}

	private void OnFsmStateChanged(EFsmStateType prev, EFsmStateType curr)
	{
		if (IsActive && (IsMountCatch ? MountInterruptAimStates : HeroInterruptAimStates).Contains(curr))
		{
			Exit();
		}
	}

	private void OnMountStateChanged(EPlayerEvent id, VarList args)
	{
		if (id == EPlayerEvent.EPlayerMountStateChangeEvent && IsActive)
		{
			bool flag = args?.GetBool(0) ?? false;
			if (IsHeroCatch & flag)
			{
				Exit();
			}
			else if (IsMountCatch && !flag)
			{
				Exit();
			}
		}
	}

	private void OnExternalMountStateChanged(BaseEventArgs arg)
	{
		if (!IsActive || !IsMountCatch || !(arg is MountStateChangeEventArgs { state: var state }))
		{
			return;
		}
		MountEntity entity = m_heroEntity.GetEntity<MountEntity>();
		if (entity != null && (state == WorldMapPlayerMountStatusType.WmpmstWaterSurface || state == WorldMapPlayerMountStatusType.WmpmstWaterUnder))
		{
			ulong uid = entity.data.createMountData.uid;
			if (!MountUtil.CheckMountContainMoveType(uid, WorldMapPlayerMountStatusType.WmpmstWaterSurface) && !MountUtil.CheckMountContainMoveType(uid, WorldMapPlayerMountStatusType.WmpmstWaterUnder) && !MountUtil.CheckMountCanFly(uid))
			{
				Exit();
			}
		}
	}

	private void OnMultiPlayerCityChanged(EWorldEvent id, VarList args)
	{
		if (IsActive && args != null && args.GetBool(0))
		{
			Exit();
		}
	}

	private void OnBagChanged(EBagEvent id, VarList args)
	{
		if (!IsActive)
		{
			return;
		}
		int num = ((m_selectedBallIndex >= 0 && m_selectedBallIndex < m_ballList.Count) ? m_ballList.get_Item(m_selectedBallIndex).id : 0);
		RefreshBallList();
		if (!TryRestoreOrSelectFallback(num))
		{
			Exit();
			return;
		}
		if (m_ballId != num && num > 0)
		{
			BagManager.CapturePetBallInfo capturePetBallInfo = m_ballList.get_Item(m_selectedBallIndex);
			if (m_debugGUI != null)
			{
				m_debugGUI.ShowResult($"连结卡耗尽，自动降级: [{m_selectedBallIndex + 1}] {capturePetBallInfo.name} x{capturePetBallInfo.num}");
			}
		}
		OnBallCountsChanged?.Invoke();
	}

	private void OnUIPagePreOpen(EUIStatus status, VarList args)
	{
		if (!IsActive)
		{
			return;
		}
		string text = args?.GetString(0);
		if (!string.IsNullOrEmpty(text) && !s_uiOpenAllowList.Contains(text))
		{
			bool flag = s_uiOpenClearMoveAxisList.Contains(text);
			PageConfig pageConfig = UIManager.GetPageConfig(text);
			bool num = pageConfig.displayMode == EUIDisplay.Normal || pageConfig.displayMode == EUIDisplay.SceneUI;
			bool flag2 = s_uiOpenBlockList.Contains(text);
			if (flag)
			{
				ClearRealtimeCatchMoveAxis();
			}
			if (num || flag2)
			{
				Exit();
			}
		}
	}

	private void OnUIPageClosed(EUIStatus status, VarList args)
	{
		if (IsActive)
		{
			string text = args?.GetString(0);
			if (!string.IsNullOrEmpty(text) && s_uiOpenClearMoveAxisList.Contains(text))
			{
				ClearRealtimeCatchMoveAxis();
			}
		}
	}

	private void ClearRealtimeCatchMoveAxis()
	{
		InputManager.ClearPlayerMoveAxisInput();
		PlayerEntity playerEntity = EntityManager.MainPlayer?.GetEntity<PlayerEntity>();
		if (playerEntity != null)
		{
			playerEntity.data.SetPlayerOriginMoveAxis(Vector2.zero);
			playerEntity.data.SetPlayerMoveAxis(Vector2.zero);
		}
		AliveEntity aliveEntity = GetMoveAxisClearTarget()?.GetEntity<AliveEntity>();
		if (aliveEntity != null)
		{
			aliveEntity.state.globalData.movementInput = Vector2.zero;
			aliveEntity.state.globalData.movementDirection = Vector3.zero;
			aliveEntity.data.inputVector = Vector2.zero;
			aliveEntity.state.globalData.inputDirEase = Vector2.zero;
			aliveEntity.state.globalData.inputDirEaseX = 0f;
			aliveEntity.state.globalData.inputDirEaseY = 0f;
			aliveEntity.state.globalData.speedRate = 0f;
			aliveEntity.state.globalData.fastRunSpeedRate = 0f;
			aliveEntity.data.characterControlProperty.SetMovementDirection(Vector3.zero);
			if (aliveEntity.characterMovement != null)
			{
				aliveEntity.characterMovement.velocity = Vector3.zero;
			}
			aliveEntity.data.animator.SetFloat(AnimParamHash.InputDir_X, 0f);
			aliveEntity.data.animator.SetFloat(AnimParamHash.InputDir_Y, 0f);
			aliveEntity.data.animator.SetFloat(AnimParamHash.InputDirEase_X, 0f);
			aliveEntity.data.animator.SetFloat(AnimParamHash.InputDirEase_Y, 0f);
			aliveEntity.data.animator.SetFloat(AnimParamHash.InputDir_XWithSpeedRate, 0f);
			aliveEntity.data.animator.SetFloat(AnimParamHash.InputDir_YWithSpeedRate, 0f);
			aliveEntity.data.animator.SetFloat(AnimParamHash.SpeedRate, 0f);
		}
	}

	private EntityHandle GetMoveAxisClearTarget()
	{
		if (m_heroEntity != null && m_heroEntity.IsValid())
		{
			return m_heroEntity;
		}
		if (EntityManager.ControllingEntity != null && EntityManager.ControllingEntity.IsValid())
		{
			return EntityManager.ControllingEntity;
		}
		return null;
	}

	public void SetFractalPetCatch(bool value)
	{
		m_FractalPetCatch = value;
	}
}
