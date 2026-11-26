using System;
using System.Collections;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.ActWait;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.GameCoroutine;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Flows;
using Azur.Gameplay.FunctionJump;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.NestCoop;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.WorldElapse;
using Cysharp.Threading.Tasks;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Framework;
using Lens.Framework.Avatar;
using Lens.Framework.Managers;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.Tools.TimelineExtensions.PetCatch;
using Lens.Gameplay.UI;
using Protocal.Cs;
using Protocal.ProtoID;
using RootMotion;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class PetCatchInstance
{
	private struct TimelineNotifyCameraEvent
	{
		public EPetCatchTimelineEventType eventType;

		public float duration;
	}

	public class MultipleRobotPetcatchInfo
	{
		public float catchInterval;

		public bool isCatching;

		public float randIntervalTime;

		public bool isFinish;

		public bool isNpcRobot;

		public int curBollType;

		public bool mainHeroIsCatching;
	}

	public readonly struct PetCatchEventContext(EPetCatchTimelineEventType timelineEventType = EPetCatchTimelineEventType.None, bool catchResult = false, bool cameraLock = true, float randRate = -1f)
	{
		public readonly EPetCatchTimelineEventType timelineEventType = timelineEventType;

		public readonly bool catchResult = catchResult;

		public readonly bool cameraLock = cameraLock;

		public readonly float randRate = randRate;
	}

	private EntityHandle m_IndependentEntity;

	private EPetCatchOperType m_CurPetCatchOperType;

	private List<long> m_CoroutineIds = new List<long>();

	private List<int> m_TimerIds = new List<int>();

	private ETimePeriod m_lockTimePeriod;

	private int m_PetcatchTimerId;

	private bool m_IsPetInfoRequestSent;

	private bool m_IsPetInfoReceived;

	private List<CatchPetInfo> m_CachedPetInfos;

	private float m_PetInfoWaitTime;

	private const float m_PetInfoTimeoutThreshold = 2f;

	private bool m_IsStartLoadTimelineAsset;

	private EPetcatchMoveInputMode m_MoveInputMode = EPetcatchMoveInputMode.MouseMove;

	private EntityHandle m_monsterEntity;

	private PetCatchTacticsManager m_cameraTactic;

	private const float m_invalidDis = 10000f;

	private float m_remainSelectChangeTime;

	private float m_catchCameraParamCfg;

	private List<EntityHandle> m_AimedMonsters = new List<EntityHandle>();

	private const string MONSTER_CENTER_BONE = "HitPoint";

	private float m_remainPetCatchEnterTime;

	private bool m_isDoEnterCameraAnimtion;

	private float m_petCatchEnterCameraDuration = 0.5f;

	private float fovConfig = 85f;

	private Vector3 offsetVector3 = new Vector3(0f, 2f, -1f);

	private float cDis = 0.15f;

	private float lookAtOffset = 0.4f;

	private Vector3 m_cDisOffset = Vector3.zero;

	private bool m_isDoChangeSelectAnimation;

	private Vector3 m_changeSelectStarLookPos;

	private Vector3 m_changeSelectLerpLookPos;

	private Vector3 m_changeSelectEndLookPos;

	private float m_changeSelectAngle;

	private Vector3 m_changeSelectEndLookDir;

	private Vector3 m_changeSelectAxis;

	private float m_changeSelectDuration;

	private float m_startArmL;

	private float m_endArmL;

	private float rotateAngleVelocity = 140f;

	private AnimationCurve m_changeSelectRoteAngleCurve;

	private float m_focusDis;

	private float m_remainFocusAniDuration;

	private Vector3 m_focusStartPos;

	private Vector3 m_focusEndPos;

	private Vector3 m_FocusStartRot;

	private Vector3 m_FocusEndRot;

	private bool m_isDoFocusCameraAnimation;

	private float[] m_bangBangStageCameraDis = new float[7] { 10000f, 10000f, 10000f, 10000f, 10000f, 10000f, 10000f };

	private float m_PrepareToBangDuration = 1f;

	private float m_PrepareToBangCurTime;

	private float m_standardStartDis = 6f;

	private float m_standardForwardCatchDis = 1.4f;

	private float m_standardBackCatchDis = 0.7f;

	private float m_standardForwardCatchLastDis = 1.8f;

	private float m_focusAimDuration = 0.5f;

	private AnimationCurve m_focusCurve;

	private AnimationCurve m_focusHorizonCurve;

	private float m_FocusVerticalOffset;

	private bool m_isDoBangBangCameraAniamtion;

	private float m_bangBangCameraAniTime;

	private float m_remainBangBangCameraAniTime;

	private Vector3 m_bangBangCameraStartPos;

	private Vector3 m_bangBangCameraEndPos;

	private List<TimelineNotifyCameraEvent> m_timelineNotifyCameraEventList = new List<TimelineNotifyCameraEvent>();

	private EPetCatchTimelineEventType m_curTimeline_NotifyCameraType;

	private AnimationCurve m_catchCameraForwardCurve;

	private AnimationCurve m_catchCameraBackCurve;

	private AnimationCurve m_catchCameraLastForwardCurve;

	private float m_cameraFadeDuration = 1f;

	private float m_remainCamFadeTime;

	private AvatarBehaviour m_avatar;

	private bool m_isEndCamera;

	private const float a = 4.4f;

	private const float b = 0.0233f;

	private float xRot;

	private float yRot = 20f;

	private float duration = 0.5f;

	private float disConfig = 1.5f;

	private PetCatchTimelineControl petCatchTimelineControl;

	private PetCatchSimpleTimelineControl m_PetCatchSimpleTimelineCtrl;

	private PetCatchResultInfo m_petCatchResultInfo;

	private PetCatchTimelineEventArgs m_petCatchTimelineEventArgs;

	private Vector3 m_SphereOffset;

	private Dictionary<string, UnityEngine.Object> m_cache = new Dictionary<string, UnityEngine.Object>();

	private float m_remainder;

	private bool petCatchTimelineControlIsPlay;

	private bool m_IsTriggerChangeUpdateCatchBall;

	private CrackEffectRuleCache m_CrackRuleCache;

	public ulong CurCatchPetGuid;

	private long m_SnapShotFrameTask = -1L;

	private List<EntityHandle> m_BreakCatchMonsterList = new List<EntityHandle>();

	private List<EntityHandle> m_CanCatchMonsterList = new List<EntityHandle>();

	private HashSet<EntityHandle> m_CanCatchMonsterSet = new HashSet<EntityHandle>();

	private List<EntityHandle> m_SelectMonsterList = new List<EntityHandle>();

	private List<EntityHandle> m_LeftMonsterList = new List<EntityHandle>();

	private List<EntityHandle> m_RightMonsterList = new List<EntityHandle>();

	private Plane[] s_mainCameraplanes = new Plane[6];

	private List<Renderer> s_renders = new List<Renderer>(16);

	private readonly Vector3[] m_VisibilityTestPoints = new Vector3[5];

	private readonly RaycastHit[] m_VisibilityRaycastHits = new RaycastHit[1];

	private readonly int m_VisibilityObstacleLayer = 4097;

	private readonly HashSet<int> m_SweepVisibleMonsters = new HashSet<int>();

	private bool m_SweepStarted;

	private bool m_SweepCompleted;

	private float m_SweepLastYaw;

	private float m_SweepAccumulatedYaw;

	private int m_SweepLastFrame = -1;

	private bool m_IsEnterMultipleCatchState;

	private bool m_IsStartStarLinkEndTimeline;

	private bool m_IsCatchStepDownTimeExit;

	private bool m_IsResetMultipleCatchData;

	private List<EntityHandle> m_AllHeroHandleList;

	private List<EntityHandle> m_OtherHeroHandleList;

	private Dictionary<int, bool> m_AllHeroCatchStateDict;

	private Dictionary<int, MultipleRobotPetcatchInfo> m_OtherHeroInfoDict;

	private const float m_OtherHeroFixedPetcatchTime = 3f;

	private const string m_MultipleCatchLinePath = "Assets/ResourcesAssets/Effect/Timeline/Zhuachong2/pre_zhuachong_line.prefab";

	private const string m_MultipleCatchBallEffectPath = "Assets/ResourcesAssets/Effect/Timeline/Zhuachong2/pre_card_L";

	private Dictionary<int, uint> m_MultipleCatchLineDict;

	private Dictionary<uint, PetCatchLineRenderComponet> m_PetCatchLineRenderComponetDict;

	private Dictionary<int, EffectPool.EffectHandleRef> m_MultipleCatchBallEffectToOtherHero;

	private Dictionary<int, GameObject> m_MultipleCatchBallEffectRootDict;

	private Dictionary<int, Transform> m_MultipleCatchLeftHandTransDict;

	private EntityHandle m_MultipleHeroCatchSuccKiboHandle;

	private uint m_CatchBallId;

	private bool m_FractalPetCatch;

	public const string LocalSaveBallIdKey = "{0}_LastUsedPetCatchBallId";

	private bool m_IsStartSimpleReconnect;

	private bool m_IsStartFullReconnect;

	private EntityHandle GetMainPlayer => EntityManager.MainPlayer;

	private EntityHandle GetHeroEntity => EntityManager.ControllingEntity;

	private HeroData GetHeroData => GetHeroEntity?.GetEntity<HeroEntity>()?.data;

	private HeroCatchProperty GetHeroCatchProperty => GetHeroData?.catchProperty;

	private float ValidScreenCirclePercent => m_cameraTactic.ScreenCirclePercent;

	private int m_selectIndex { get; set; }

	private EntityHandle GetKiBoBossEntityHandle => EntityManager.GetKiBoBoss();

	private KiBoBossData GetKiBoBossData
	{
		get
		{
			if (!IsNestCoopPetCatch())
			{
				return null;
			}
			return GetKiBoBossEntityHandle?.GetEntity<KiBoBossEntity>()?.data;
		}
	}

	public uint CatchBallId => m_CatchBallId;

	public int CatchBallType { get; private set; }

	public void TryEntryNestCoopPetCatch()
	{
		if (!IsNestCoopPetCatch() || m_IsStartFullReconnect || m_IsEnterMultipleCatchState)
		{
			return;
		}
		if (StoreManager.GetStore<NestCoopStore>().CheckDailyCatchPetTimesReachLimit())
		{
			WorldAdapter.ShowFlyMsg("notice_nestcoop_starlink_num_max", isWordsKey: true);
			return;
		}
		if (CheckMultipleHeroIsCatchSuccess(GetHeroData.entityId))
		{
			WorldAdapter.ShowFlyMsg("notice_nestcoop_starlink_success", isWordsKey: true);
			return;
		}
		InitPetcatchParams();
		EnsureCrackRuleCacheInitialized();
		RemoveInvalidCanCatchMonsters();
		if (m_CanCatchMonsterList.Count == 0)
		{
			UpdateCatchAngle(null, GetKiBoBossData);
			OnChangeCatchState(MonsterCatchProperty.ECatchState.CanCatch, GetKiBoBossEntityHandle);
		}
		SendPetInfoRequestEarly();
		AzurWorld.PetCatchManagerMgr.CheckAndLoadCatchTimeline(isSimple: false, EnterMultiplePetCatch, GetHeroEntity);
	}

	private void TryEntrySinglePetCatch()
	{
		if (GetHeroEntity.entity.state.GetCurrentStateType() == EFsmStateType.PetCatch)
		{
			SetPetCatchElapse(isPause: false);
			return;
		}
		if (BattleManager.battleNormalCenter.isInSwtichBattle)
		{
			if (!BattleManager.battleNormalCenter.isExitingBattle)
			{
				WorldAdapter.ShowFlyMsg("notice_pet_catch_in_battle_switch", isWordsKey: true);
			}
			SetPetCatchElapse(isPause: false);
			ClearTimelineAsset();
			FunctionJumpManager.Instance.Close(40001);
			return;
		}
		foreach (EntityHandle allMonster in EntityManager.GetAllMonsters())
		{
			if (AzurWorld.visbleMgr.IsEntityVisible(allMonster))
			{
				CanMonsterBeCatch(allMonster);
			}
		}
		if (GetCanCatchMonsterCount() <= 0)
		{
			AzurWorld.PetCatchManagerMgr.CheckAndLoadCatchTimeline(isSimple: true, EnterPetCatchFail, GetHeroEntity);
			SetPetCatchElapse(isPause: false);
			return;
		}
		InitPetcatchParams();
		EnsureCrackRuleCacheInitialized();
		InputManager.ForbidInput(fobid: true, InputManager.EForbidInputReason.PetCatch);
		SendPetInfoRequestEarly();
		AzurWorld.PetCatchManagerMgr.CheckAndLoadCatchTimeline(isSimple: false, EnterPetCatch, GetHeroEntity);
	}

	public void TriggerSinglePetCatchTimePause()
	{
		if (!m_IsStartLoadTimelineAsset)
		{
			m_IsStartLoadTimelineAsset = true;
			AddCoroutine(CoroutineManager.Start(SetPetCatchTimePause()));
		}
	}

	private void EnterPetCatchFail()
	{
		StartUpdate();
		TriggerHeroCatchChange(EPetCatchEventType.Catch_DisplayNothingCatch);
	}

	private void EnterPetCatch()
	{
		SortSelectMonster();
		if (!CheckCurSelectMonsterValid())
		{
			CleanupPetInfoRequest();
			FunctionJumpManager.Instance.Close(40001);
			return;
		}
		AzurWorld.HUDMgr.SetAllVisible(visible: false, "Petcatch");
		EntityManager.entityBirthHandler.Add(OnEntityBirth);
		m_CurPetCatchOperType = EPetCatchOperType.Single;
		StartUpdate();
		AudioManager.Play("Play_SFX_System_Catching_Start");
		InputManager.SetInputmap(EInputMapType.PetCatch, enableUI: true);
		SetCatchMonsterGroupLockState(isLock: true);
		AzurWorld.ScanMgr.StopScan();
		LookAtCameraTacticsManager.SetForbidLockLook(forbid: true, closeLookAt: true);
		GetMainPlayer.entity.Transmit(ETransmitType.ResetPreInputCache, null);
		SetHeroEntitySkillStop();
		SetHideEffectAndModel();
		GetHeroEntity.entity.state.ForceChangeState(EFsmStateType.PetCatch);
		UIManager.GetGroup(EUIGroup.Stack).TransitionShowOrHideAll(showOrHide: false);
		NotifyEnterCatchState(m_CachedPetInfos);
		TriggerHeroCatchChange(EPetCatchEventType.Catch_EnterCatch);
		m_lockTimePeriod = GameTime.GetServerPeriod();
		StartFrameTaskCreateMonsterSnapShot();
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.PetCatchStart);
		OnPetcatchListenEvent();
		AzurWorld.PriorityQueueManager.Freeze(isFreeze: true, 1);
	}

	public void ExitPetCatch()
	{
		EntityManager.entityBirthHandler.Remove(OnEntityBirth);
		if (!CheckIsCanExitPetCatch())
		{
			FunctionJumpManager.Instance.Close(40001);
			return;
		}
		SetCatchMonsterGroupLockState(isLock: false);
		SetPetCatchElapse(isPause: false);
		TriggerHeroCatchChange(EPetCatchEventType.Catch_ExitCatch);
		GetHeroEntity.entity.state.ForceChangeState(EFsmStateType.Idle);
		SetShowEffectAndModel();
		RemoveCatchSuccessMonster();
		NoticeExitCatchState();
		m_lockTimePeriod = ETimePeriod.None;
		StopFrameTaskCreateMonsterSnapShot(destroy: true);
		CheckPetCatchUiFinish(isResultUiClose: false);
		AudioManager.Play("Play_SFX_System_Catching_End");
		AzurWorld.HUDMgr.SetAllVisible(visible: true, "Petcatch");
		OnPetcatchListenEvent(isRemove: true);
		OnReset();
		m_CurPetCatchOperType = EPetCatchOperType.None;
		AzurWorld.PriorityQueueManager.Freeze(isFreeze: false, 1);
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.PetCatchEnd);
		FunctionJumpManager.Instance.Close(40001);
	}

	public void SingleReceivePetCatch(bool success, float randRate, bool isBattleSimulator = false)
	{
		GetMainPlayer.GetEntity<PlayerEntity>().data.SetSetCDTime();
		TriggerHeroCatchChange(EPetCatchEventType.Catch_StartCatch, new PetCatchEventContext(EPetCatchTimelineEventType.None, success, cameraLock: true, randRate));
		NotifyCatchIsSuccess(GetHeroData.entityId, success, -1L);
		AddCoroutine(CoroutineManager.Start(CheckNoResponseExitPetcatch()));
		if (!isBattleSimulator)
		{
			_ = $"单人奇波捕获接收服务器的捕捉消息 捕捉成否状态为 {success}, 此次捕捉的概率为 {randRate}";
		}
	}

	public void SingleSendPetCatch(OnNetMsgCallback callback = null)
	{
		if (m_FractalPetCatch)
		{
			AzurWorld.actWaitMgr.DispatchEvent(EActWait.OnPetCatchStart);
		}
		else
		{
			if (GetHeroCatchProperty.heroCatchState != HeroCatchState.Catching)
			{
				return;
			}
			GetHeroCatchProperty.SetCurCatchState(HeroCatchState.CatchSend);
			if (Macro.IsBattleSimulator)
			{
				SingleReceivePetCatch(success: true, 100f, isBattleSimulator: true);
				return;
			}
			EntityHandle curCatchMonster = GetHeroCatchProperty.curCatchMonster;
			if (curCatchMonster != null)
			{
				MonsterData monsterData = curCatchMonster.GetEntity<MonsterEntity>()?.data;
				if (monsterData != null && monsterData.BelongGroup != null)
				{
					EntityPosition entityPosition = ProtoFactory.Get<EntityPosition>();
					entityPosition.x = monsterData.transform.position.x;
					entityPosition.y = monsterData.transform.position.y;
					entityPosition.z = monsterData.transform.position.z;
					CSCatchPet cSCatchPet = ProtoFactory.Get<CSCatchPet>();
					cSCatchPet.tarId = monsterData.UUID;
					cSCatchPet.itemId = m_CatchBallId;
					cSCatchPet.dayWeather = (uint)m_lockTimePeriod;
					cSCatchPet.position = entityPosition;
					NetManager.SendMessage(CSProtoIDType.CSProtoCatchPet, cSCatchPet, callback);
				}
			}
		}
	}

	public void PlayEnterMultipleCatchTimeline()
	{
		EntityManager.entityBirthHandler.Add(OnEntityBirth);
		m_CurPetCatchOperType = EPetCatchOperType.Multiple;
		InitOtherHeroEntity();
		RefreshKiBoBossInfo();
		SetHideEffectAndModel(isIgnore: true);
		if (GetHeroCount() > 1)
		{
			InitMultipleCatchLine();
		}
		CloseLastStepPage();
		AzurWorld.NestCoopKiboDuelMgr.StartStarLinkTimeline(m_AllHeroHandleList, GetKiBoBossEntityHandle, TryEnterMultiplePetCatch);
	}

	public void TryEnterMultiplePetCatch()
	{
		m_IsCatchStepDownTimeExit = false;
		m_IsStartStarLinkEndTimeline = false;
		NoticeCountdownCatch();
		AzurWorld.Instance.worldTimer.Once((float d) =>
		{
			AzurWorld.PetCatchManagerMgr.CheckAndLoadCatchTimeline(isSimple: false, EnterMultiplePetCatchStep, GetHeroEntity);
		}, 4.5f);
	}

	private void EnterMultiplePetCatchStep()
	{
		OnPetcatchListenEvent();
		StartUpdate();
		InitOtherHeroPetCatchData();
	}

	private void EnterMultiplePetCatch()
	{
		EntityHandle getKiBoBossEntityHandle = GetKiBoBossEntityHandle;
		if (getKiBoBossEntityHandle == null || !getKiBoBossEntityHandle.IsValid())
		{
			RefreshKiBoBossInfo();
			getKiBoBossEntityHandle = GetKiBoBossEntityHandle;
			if (getKiBoBossEntityHandle == null || !getKiBoBossEntityHandle.IsValid())
			{
				MJLog.LogError("奇波捕获[流程控制]: 当前主控角色id  {0}, 进入多人奇波捕获状态失败，当前KiBossEntity已经被销毁!", GetHeroData?.entityId, ELogModule.PetCatch);
				return;
			}
		}
		m_SelectMonsterList.Clear();
		m_SelectMonsterList.Add(getKiBoBossEntityHandle);
		GetHeroCatchProperty.SetCurCatchTarget(getKiBoBossEntityHandle);
		AzurWorld.HUDMgr.SetAllVisible(visible: false, "Petcatch");
		m_IsEnterMultipleCatchState = true;
		AzurWorld.NestCoopKiboDuelMgr.SetTimelineCameraEnable(flag: false);
		SetOtherHeroVisiable(isShow: false);
		AudioManager.Play("Play_SFX_System_Catching_Start");
		LookAtCameraTacticsManager.SetForbidLockLook(forbid: true, closeLookAt: true);
		m_lockTimePeriod = GameTime.GetServerPeriod();
		GetHeroEntity.entity.state.ForceChangeState(EFsmStateType.PetCatch);
		TriggerHeroCatchChange(EPetCatchEventType.Catch_EnterCatch);
		NotifyEnterCatchState(m_CachedPetInfos);
	}

	public void ExitMultiplePetCatch()
	{
		if (CheckIsCanExitPetCatch())
		{
			AzurWorld.NestCoopKiboDuelMgr.SetTimelineCameraEnable(flag: true);
			GetHeroEntity.entity.state.ForceChangeState(EFsmStateType.Idle);
			TriggerHeroCatchChange(EPetCatchEventType.Catch_ExitCatch);
			NoticeExitCatchState();
			if (GetHeroCount() > 1)
			{
				RestoreOtherHeroCatchLineVisiable();
			}
			m_lockTimePeriod = ETimePeriod.None;
			StopFrameTaskCreateMonsterSnapShot(destroy: true);
			AudioManager.Play("Play_SFX_System_Catching_End");
			OnReset();
			m_IsStartStarLinkEndTimeline = false;
			if (m_IsCatchStepDownTimeExit)
			{
				ExitMultiplePetCatchStep();
			}
			else if (!CheckMultipleHeroIsCatchSuccess(GetHeroData.entityId))
			{
				SetOtherHeroVisiable(isShow: true, isSettlement: true);
				m_IsEnterMultipleCatchState = false;
			}
		}
	}

	public void ExitMultiplePetCatchStep()
	{
		AzurWorld.HUDMgr.SetAllVisible(visible: true, "Petcatch");
		SetShowEffectAndModel(isIgnore: true);
		ResetMultipleCatchData();
		m_IsStartStarLinkEndTimeline = false;
		m_CurPetCatchOperType = EPetCatchOperType.None;
		AzurWorld.PetCatchManagerMgr.TriggerPetCatchEventHandler(GetHeroEntity, EPetCatchEventType.Catch_ExitCatchStep, EPetCatchTimelineEventType.None);
		OnPetcatchListenEvent(isRemove: true);
		EntityManager.entityBirthHandler.Remove(OnEntityBirth);
	}

	public void MultipleReceivePetCatch(bool success, float randRate, long playerId, uint boolType, bool isNpcEntity = false)
	{
		AudioManager.Play("Play_SFX_System_UI_CatchLens_Probability");
		int num;
		if (!isNpcEntity)
		{
			if (AzurWorld.playerMgr.myPlayerId == playerId)
			{
				num = GetHeroData.entityId;
			}
			else
			{
				EntityHandle playerCurHeroEntity = GetPlayerCurHeroEntity(playerId);
				if (playerCurHeroEntity == null || !playerCurHeroEntity.IsValid())
				{
					return;
				}
				num = playerCurHeroEntity.entity.data.entityId;
			}
		}
		else
		{
			num = (int)playerId;
		}
		m_AllHeroCatchStateDict.set_Item(num, success);
		GetMainPlayer.GetEntity<PlayerEntity>().data.SetSetCDTime();
		NotifyCatchIsSuccess(num, success, playerId, boolType);
		if (num == GetHeroData.entityId)
		{
			TriggerHeroCatchChange(EPetCatchEventType.Catch_StartCatch, new PetCatchEventContext(EPetCatchTimelineEventType.None, success, cameraLock: true, randRate));
		}
	}

	public void MultipleSendPetCatch(OnNetMsgCallback callback = null)
	{
		HeroCatchProperty getHeroCatchProperty = GetHeroCatchProperty;
		if (getHeroCatchProperty == null || getHeroCatchProperty.heroCatchState != HeroCatchState.Catching)
		{
			return;
		}
		GetHeroCatchProperty.SetCurCatchState(HeroCatchState.CatchSend);
		if (GetHeroCatchProperty.curCatchMonster != null)
		{
			CSCatchPet cSCatchPet = ProtoFactory.Get<CSCatchPet>();
			cSCatchPet.itemId = m_CatchBallId;
			cSCatchPet.dayWeather = (uint)m_lockTimePeriod;
			KiBoBossData getKiBoBossData = GetKiBoBossData;
			if (getKiBoBossData != null)
			{
				EntityPosition entityPosition = ProtoFactory.Get<EntityPosition>();
				entityPosition.x = getKiBoBossData.transform.position.x;
				entityPosition.y = getKiBoBossData.transform.position.y;
				entityPosition.z = getKiBoBossData.transform.position.z;
				cSCatchPet.tarId = getKiBoBossData.UUID;
				cSCatchPet.position = entityPosition;
				m_IsStartStarLinkEndTimeline = true;
				NetManager.SendMessage(CSProtoIDType.CSProtoCatchPet, cSCatchPet, callback);
			}
		}
	}

	public void TriggerCatchStepDownTimeExit()
	{
		if (!m_IsStartStarLinkEndTimeline)
		{
			SafeExitMultiplePetCatch();
		}
		m_IsCatchStepDownTimeExit = true;
	}

	private void SafeExitMultiplePetCatch()
	{
		if (CheckIsCanExitPetCatch())
		{
			ExitMultiplePetCatch();
		}
		if (!m_IsCatchStepDownTimeExit)
		{
			ExitMultiplePetCatchStep();
		}
	}

	private void InitPetcatchParams()
	{
		InitHeroTimeline();
		InitHeroCamera();
		ResetVisibilitySweep();
	}

	public void OnReset()
	{
		if (IsSinglePetCatch())
		{
			ResetMonsterData();
			DispaseUpdate();
		}
		m_SnapShotFrameTask = -1L;
		ResetHeroTimeline();
		ResetHeroCamera();
		ResetVisibilitySweep();
		CleanupPetInfoRequest();
		ClearCoroutine();
	}

	public void StartUpdate()
	{
		DispaseUpdate();
		m_PetcatchTimerId = TimerMgr.instance.Repeat(OnUpdate, 0f);
	}

	public void DispaseUpdate()
	{
		if (m_PetcatchTimerId != 0)
		{
			TimerMgr.instance.Stop(m_PetcatchTimerId);
			m_PetcatchTimerId = 0;
		}
	}

	public void OnUpdate(float deltaTime)
	{
		if (IsNestCoopPetCatch())
		{
			if (IsHasNpcHeroData())
			{
				ExecuteRobotBehavior(deltaTime);
			}
			UpdateOtherHeroCatchEffect();
		}
		else
		{
			UpdateSimpleTimeline(deltaTime);
		}
		if (CheckHeroIsCatchState())
		{
			SweepEvaluateNewMonsters();
			UpdateEvaluateTimeline(deltaTime);
			HeroCameraUpdate(deltaTime);
			CheckSelectOnce();
		}
	}

	private void InitHeroCamera()
	{
		m_petCatchEnterCameraDuration = BattleConfigManager.Data.catchBattleToCatchCameraDuration / 1000f;
		fovConfig = BattleConfigManager.Data.catchCameraFov;
		offsetVector3 = BattleConfigManager.Data.catchCameraShoulderOffset;
		float catchfollowCamShift = GetHeroData.unitConfig.catchfollowCamShift;
		offsetVector3.y = catchfollowCamShift;
		cDis = BattleConfigManager.Data.catchCameraDistance;
		rotateAngleVelocity = BattleConfigManager.Data.catchCameraRotAngleVelocity;
		m_changeSelectRoteAngleCurve = BattleConfigManager.Data.catchCameraSelectChangeCurve.ChangeToAnimationCurve();
		m_standardStartDis = BattleConfigManager.Data.catchStandardSizeFocusDis;
		m_standardForwardCatchDis = BattleConfigManager.Data.catchStandardSizeForwardDis;
		m_standardBackCatchDis = BattleConfigManager.Data.catchStandardSizeBackDis;
		m_standardForwardCatchLastDis = BattleConfigManager.Data.catchStandardSizeLastForwardDis;
		m_focusAimDuration = BattleConfigManager.Data.catchFocusOnCameraDuration / 1000f;
		m_focusCurve = BattleConfigManager.Data.catchFocusOnCameraCurve.ChangeToAnimationCurve();
		m_focusHorizonCurve = BattleConfigManager.Data.catchFocusOnHorizonCameraCurve.ChangeToAnimationCurve();
		m_FocusVerticalOffset = BattleConfigManager.Data.catchCameraVerticalOffset;
		m_catchCameraForwardCurve = BattleConfigManager.Data.catchCameraForwardCurve.ChangeToAnimationCurve();
		m_catchCameraBackCurve = BattleConfigManager.Data.catchCameraBackCurve.ChangeToAnimationCurve();
		m_catchCameraLastForwardCurve = BattleConfigManager.Data.catchCameraLastForwardCurve.ChangeToAnimationCurve();
		m_cameraFadeDuration = BattleConfigManager.Data.catchCatchCameraFadeDuration / 1000f;
		m_avatar = GetHeroEntity.GetEntity<AliveEntity>().avatarBehaviour;
	}

	private void OnCatchCameraExit()
	{
		m_isDoBangBangCameraAniamtion = false;
		m_isDoChangeSelectAnimation = false;
		m_isDoEnterCameraAnimtion = false;
		m_isDoFocusCameraAnimation = false;
	}

	private void ResetHeroCamera()
	{
		m_cameraTactic?.SetEnabled(isEnable: false);
		m_cameraTactic = null;
		if ((bool)m_avatar)
		{
			m_avatar.renderBev.CancelFade(ERenderLayer.PetCatchInstance);
			m_avatar = null;
		}
		OnCatchCameraExit();
		m_AimedMonsters.Clear();
	}

	private void TriggerCamera(EPetCatchEventType catchEventType, EPetCatchTimelineEventType catchtTimelineEvent, bool cameraLock)
	{
		switch (catchEventType)
		{
		case EPetCatchEventType.Catch_EnterCatch:
			SetSelectedMonster(GetHeroCatchProperty.curCatchMonster);
			OnPetCatchEnterCamera();
			if (IsSinglePetCatch())
			{
				m_cameraTactic?.OnLockDone();
			}
			else
			{
				m_cameraTactic?.EnterLock();
			}
			break;
		case EPetCatchEventType.Catch_SelectChange:
			SetSelectedMonster(GetHeroCatchProperty.curCatchMonster);
			if (cameraLock)
			{
				OnPetCatchSelectCamera();
			}
			break;
		case EPetCatchEventType.Catch_StartCatch:
			m_cameraTactic?.EnterLock();
			break;
		case EPetCatchEventType.Catch_ExitCatch:
			m_cameraTactic?.EnterLock();
			if (InputManager.currentInputMapType != EInputMapType.PageBag)
			{
				InputManager.ForbidInput(fobid: true, InputManager.EForbidInputReason.PetCatch);
			}
			AzurWorld.Instance.worldTimer.Once((float d) =>
			{
				if (InputManager.currentInputMapType != EInputMapType.PageBag)
				{
					InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.PetCatch);
				}
			}, BattleConfigManager.Data.catchCatchToBattleCameraDuration * 0.001f);
			OnPetCatchEndCamera();
			break;
		case EPetCatchEventType.Catch_TimelineEvent:
			OnTimelineEvnet(catchtTimelineEvent);
			break;
		}
	}

	private void SetSelectedMonster(EntityHandle monster)
	{
		m_monsterEntity = monster;
		m_catchCameraParamCfg = 2.3f;
		int num = 0;
		if (IsSinglePetCatch())
		{
			MonsterEntity monsterEntity = m_monsterEntity?.GetEntity<MonsterEntity>();
			if (monsterEntity != null && monsterEntity.data != null && monsterEntity.IsValid())
			{
				num = monsterEntity.data.config.catchCameraParam;
			}
		}
		else
		{
			KiBoBossEntity kiBoBossEntity = m_monsterEntity?.GetEntity<KiBoBossEntity>();
			if (kiBoBossEntity != null && kiBoBossEntity.data != null && kiBoBossEntity.IsValid())
			{
				num = kiBoBossEntity.data.config.catchCameraParam;
			}
		}
		if (num > 0)
		{
			m_catchCameraParamCfg = (float)num / 10000f;
		}
		else if (BattleConfigManager.Data.catchPetCatchDebugSize != 0f)
		{
			m_catchCameraParamCfg = BattleConfigManager.Data.catchPetCatchDebugSize / 10000f;
		}
		lookAtOffset *= m_catchCameraParamCfg;
		lookAtOffset = 0f;
	}

	public void CheckSelectOnce()
	{
		PetCatchTacticsManager cameraTactic = m_cameraTactic;
		if ((cameraTactic != null && !cameraTactic.enable) || m_MoveInputMode != EPetcatchMoveInputMode.MouseMove || !IsPlayerInPetCatchState())
		{
			return;
		}
		if (IsFrameTaskPetCatchSnapShotDone())
		{
			HeroCatchState heroCatchState = GetHeroCatchProperty.heroCatchState;
			if (heroCatchState >= HeroCatchState.NoSelect && heroCatchState <= HeroCatchState.Catching)
			{
				Vector3 forward = (m_cameraTactic.GetPetCatchLookAtNode().transform.position - GetHeroEntity.entity.transform.position).toXZ();
				GetHeroData.transform.rotation = Quaternion.LookRotation(forward);
				EntityHandle aimedMonster = GetAimedMonster();
				if (aimedMonster != null)
				{
					if (aimedMonster != m_monsterEntity)
					{
						SelectMonster(aimedMonster, cameraLock: false);
						TriggerHeroCatchChange(EPetCatchEventType.Catch_SelectChangeEnd);
					}
					EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.PetCatchCameraLockTarget);
				}
				else
				{
					if (GetHeroCatchProperty.curCatchMonster != null)
					{
						SetPetCatchSelectNull();
					}
					EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.PetCatchCameraLoseTarget);
				}
				return;
			}
		}
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.PetCatchCameraLoseTarget);
	}

	private void OnCameraAnimation(float deltaTime)
	{
		if (m_isDoEnterCameraAnimtion)
		{
			OnEnterCameraAnimtion(deltaTime);
		}
		else if (m_isDoChangeSelectAnimation && !m_isDoEnterCameraAnimtion)
		{
			OnChangeSelectAnimation(deltaTime);
		}
		else if (m_isDoFocusCameraAnimation)
		{
			OnFocusCameraAnimation(deltaTime);
		}
		else if (m_isDoBangBangCameraAniamtion)
		{
			OnBangBangCameraAniamtion(deltaTime);
		}
	}

	private EntityHandle GetAimedMonster()
	{
		m_AimedMonsters.Clear();
		GetRayCastSelect(ref m_AimedMonsters);
		if (m_AimedMonsters.Count == 0)
		{
			ScreenPointSelect(ref m_AimedMonsters);
		}
		if (m_AimedMonsters.Count == 0)
		{
			return null;
		}
		return m_AimedMonsters.get_Item(0);
	}

	private void GetRayCastSelect(ref List<EntityHandle> result)
	{
		LineRaycast raycast = new LineRaycast
		{
			origin = m_cameraTactic.postion,
			dir = m_cameraTactic.cineMachineCamera.transform.forward,
			maxDistance = TDGameTable.QueryFloat(ConstType.PET_CATCH_VALID_RANGE, 2f) + 5f
		};
		CollisionFilter filter = new CollisionFilter
		{
			typeFilter = 16384L,
			campMask = ECampTypeFilter.ALL
		};
		foreach (CollisionInfo item in CollisionManager.Raycast(raycast, filter, 1048576))
		{
			if (item.entity.entity is AliveEntity && IsCanCatchMonster(item.entity))
			{
				result.Add(item.entity);
			}
		}
	}

	private void ScreenPointSelect(ref List<EntityHandle> result)
	{
		List<EntityHandle> canCatchMonsterList = GetCanCatchMonsterList();
		EntityHandle entityHandle = null;
		float x = (float)Screen.width / 2f;
		float num = (float)Screen.height / 2f;
		Vector3 vector = new Vector3(x, num, 0f);
		float num2 = ValidScreenCirclePercent * num * (ValidScreenCirclePercent * num);
		foreach (EntityHandle item in canCatchMonsterList)
		{
			if (!item.IsValid())
			{
				continue;
			}
			AliveEntity entity = item.GetEntity<AliveEntity>();
			if (!entity.IsValid())
			{
				continue;
			}
			Transform transform = entity.model?.GetTransform("HitPoint");
			if (!(transform != null))
			{
				continue;
			}
			Vector3 vector2 = CameraManager.mainCamera.WorldToScreenPoint(transform.position);
			if (!(vector2.z < 0f))
			{
				vector2.z = 0f;
				float sqrMagnitude = (vector2 - vector).sqrMagnitude;
				if (sqrMagnitude < num2 || IsNestCoopPetCatch())
				{
					num2 = sqrMagnitude;
					entityHandle = item;
				}
			}
		}
		if (entityHandle != null)
		{
			result.Add(entityHandle);
		}
	}

	private void OnEnterCameraAnimtion(float deltaTime)
	{
		m_remainPetCatchEnterTime -= deltaTime;
		if (m_remainPetCatchEnterTime <= 0f)
		{
			m_isDoEnterCameraAnimtion = false;
			m_remainPetCatchEnterTime = 0f;
			TriggerHeroCatchChange(EPetCatchEventType.Catch_EnterCatchSucc);
		}
	}

	private void OnChangeSelectAnimation(float deltaTime)
	{
		m_remainSelectChangeTime -= deltaTime;
		if (m_remainSelectChangeTime <= 0f)
		{
			m_isDoChangeSelectAnimation = false;
			m_cameraTactic.OnLockDone();
			m_remainSelectChangeTime = 0f;
			m_cameraTactic.GetPetCatchLookAtNode().transform.position = m_changeSelectEndLookPos;
			Vector3 forward = (m_cameraTactic.GetPetCatchLookAtNode().transform.position - GetHeroEntity.entity.transform.position).toXZ();
			GetHeroData.transform.rotation = Quaternion.LookRotation(forward);
			TriggerHeroCatchChange(EPetCatchEventType.Catch_SelectChangeEnd);
		}
		else
		{
			float time = (m_changeSelectDuration - m_remainSelectChangeTime) / m_changeSelectDuration;
			float t = m_changeSelectRoteAngleCurve.Evaluate(time);
			Vector3 vector = CalculateLerpLookAtPoint(t, m_changeSelectStarLookPos, m_changeSelectEndLookPos, m_changeSelectLerpLookPos);
			m_cameraTactic.GetPetCatchLookAtNode().transform.position = vector;
			Vector3 forward = (vector - GetHeroEntity.entity.transform.position).toXZ();
			GetHeroData.transform.rotation = Quaternion.LookRotation(forward);
		}
	}

	private void OnFocusCameraAnimation(float deltaTime)
	{
		m_remainFocusAniDuration -= deltaTime;
		if (m_remainFocusAniDuration <= 0f)
		{
			m_isDoFocusCameraAnimation = false;
			m_remainFocusAniDuration = 0f;
			m_cameraTactic.cineMachineCamera.transform.position = m_focusEndPos;
			TriggerHeroCatchChange(EPetCatchEventType.Catch_CloseUpCameraSucc);
			m_isDoBangBangCameraAniamtion = true;
			m_bangBangCameraStartPos = m_focusEndPos;
			m_bangBangCameraEndPos = m_focusEndPos;
			float per = m_focusAimDuration / m_focusAimDuration;
			OnFocusHorizonChange(per);
		}
		else
		{
			float num = (m_focusAimDuration - m_remainFocusAniDuration) / m_focusAimDuration;
			float disPer = m_focusCurve.Evaluate(num);
			PlayTranslate(m_cameraTactic.cineMachineCamera.transform, m_focusStartPos, m_focusEndPos, disPer);
			OnFocusHorizonChange(num);
		}
	}

	private void OnBangBangCameraAniamtion(float deltaTime)
	{
		m_remainCamFadeTime -= deltaTime;
		m_PrepareToBangCurTime += deltaTime;
		if ((bool)m_avatar)
		{
			float val = m_remainCamFadeTime / m_cameraFadeDuration;
			float val2 = Math.Max(0f, val);
			m_avatar.renderBev.ApplyFade(val2, ERenderLayer.PetCatchInstance);
		}
		m_remainBangBangCameraAniTime -= deltaTime;
		if (m_remainBangBangCameraAniTime <= 0f)
		{
			if (m_curTimeline_NotifyCameraType != EPetCatchTimelineEventType.None)
			{
				int num = TimelineNotifyCameraTypeParseIdx(m_curTimeline_NotifyCameraType);
				m_cameraTactic.cineMachineCamera.transform.position = m_bangBangCameraEndPos;
				if (num >= 0)
				{
					m_bangBangStageCameraDis[num] = 10000f;
				}
			}
			bool flag = true;
			for (int i = 0; i < m_bangBangStageCameraDis.Length; i++)
			{
				if (!Mathf.Approximately(m_bangBangStageCameraDis[i], 10000f))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				m_isDoBangBangCameraAniamtion = false;
				m_remainBangBangCameraAniTime = 0f;
				m_curTimeline_NotifyCameraType = EPetCatchTimelineEventType.None;
				m_timelineNotifyCameraEventList.Clear();
			}
			else if (m_timelineNotifyCameraEventList.Count > 0)
			{
				TimelineNotifyCameraEvent timelineNotifyCameraEvent = m_timelineNotifyCameraEventList.get_Item(0);
				m_remainBangBangCameraAniTime = timelineNotifyCameraEvent.duration;
				m_bangBangCameraAniTime = timelineNotifyCameraEvent.duration;
				m_curTimeline_NotifyCameraType = timelineNotifyCameraEvent.eventType;
				m_timelineNotifyCameraEventList.RemoveAt(0);
				int num2 = TimelineNotifyCameraTypeParseIdx(m_curTimeline_NotifyCameraType);
				CalculateBangBangCameraEndPos(m_bangBangStageCameraDis[num2]);
			}
		}
		else
		{
			AnimationCurve animationCurve = m_catchCameraForwardCurve;
			if (m_curTimeline_NotifyCameraType == EPetCatchTimelineEventType.Timeline_NotifyCameraFirstMove || m_curTimeline_NotifyCameraType == EPetCatchTimelineEventType.Timeline_NotifyCameraSecondMove || m_curTimeline_NotifyCameraType == EPetCatchTimelineEventType.Timeline_NotifyCameraThirdMove)
			{
				animationCurve = m_catchCameraForwardCurve;
			}
			else if (m_curTimeline_NotifyCameraType == EPetCatchTimelineEventType.Timeline_NotifyCameraFirstBack || m_curTimeline_NotifyCameraType == EPetCatchTimelineEventType.Timeline_NotifyCameraSecondBack || m_curTimeline_NotifyCameraType == EPetCatchTimelineEventType.Timeline_NotifyCameraThridBack)
			{
				animationCurve = m_catchCameraBackCurve;
			}
			else if (m_curTimeline_NotifyCameraType == EPetCatchTimelineEventType.Timeline_NotifyCameraFourMove)
			{
				animationCurve = m_catchCameraLastForwardCurve;
			}
			float time = (m_bangBangCameraAniTime - m_remainBangBangCameraAniTime) / m_bangBangCameraAniTime;
			float disPer = animationCurve.Evaluate(time);
			PlayTranslate(m_cameraTactic.cineMachineCamera.transform, m_bangBangCameraStartPos, m_bangBangCameraEndPos, disPer);
		}
	}

	public void OnFocusHorizonChange(float per)
	{
		per = m_focusHorizonCurve.Evaluate(per);
		Transform transform = m_monsterEntity.GetEntity<AliveEntity>().model.GetTransform("HitPoint");
		Vector3 zero = Vector3.zero;
		zero = ((!(transform == null)) ? (transform.position + Vector3.up * m_FocusVerticalOffset) : (m_monsterEntity.GetEntity<AliveEntity>().data.transform.worldPosition + Vector3.up * lookAtOffset));
		Vector3 position = GetHeroData.transform.position;
		float num = Vector3.Distance(position, zero);
		Vector3 normalized = (zero - position).normalized;
		GetHeroData.transform.rotation = Quaternion.Slerp(Quaternion.LookRotation(m_FocusStartRot), Quaternion.LookRotation(m_FocusEndRot), per);
		Vector3 position2 = GetHeroData.transform.position + normalized * num;
		m_cameraTactic.GetPetCatchLookAtNode().transform.position = position2;
	}

	private void OnPetCatchEnterCamera()
	{
		if (!m_isDoEnterCameraAnimtion)
		{
			m_isEndCamera = false;
			m_isDoEnterCameraAnimtion = true;
			m_remainPetCatchEnterTime = m_petCatchEnterCameraDuration;
			Vector3 position = GetHeroData.transform.position;
			Quaternion rotation = Quaternion.LookRotation((m_monsterEntity.GetEntity<AliveEntity>().data.transform.position - position).toXZ());
			GetHeroData.transform.rotation = rotation;
			CreatPetCatchCamera();
			PlayEnterCameraAni();
			PlayEFOV(fovConfig);
		}
	}

	private void OnPetCatchSelectCamera()
	{
		if (!m_isDoChangeSelectAnimation && !m_isDoEnterCameraAnimtion)
		{
			m_isDoChangeSelectAnimation = true;
			m_cameraTactic.EnterLock();
			m_changeSelectStarLookPos = m_cameraTactic.GetPetCatchLookAtNode().transform.position;
			Transform transform = m_monsterEntity.GetEntity<AliveEntity>().model.GetTransform("HitPoint");
			Vector3 zero = Vector3.zero;
			zero = ((!(transform == null)) ? (transform.position + Vector3.up * lookAtOffset) : (m_monsterEntity.GetEntity<AliveEntity>().data.transform.worldPosition + Vector3.up * lookAtOffset));
			m_changeSelectEndLookPos = zero;
			m_changeSelectEndLookDir = (m_changeSelectEndLookPos - GetHeroData.transform.worldPosition).toXZ();
			Vector3 vector = CameraManager.GetFollowNode().transform.position + Quaternion.LookRotation(m_changeSelectEndLookDir) * offsetVector3;
			m_cDisOffset.z = 0f - cDis;
			vector += Quaternion.LookRotation(m_changeSelectEndLookDir) * m_cDisOffset;
			float num = Quaternion.LookRotation(m_changeSelectEndLookPos - vector).eulerAngles.x;
			if (num > 180f)
			{
				num -= 360f;
			}
			m_startArmL = m_cameraTactic.GetVerticalArmLength();
			m_endArmL = CalculateArmL(num);
			m_changeSelectAngle = Quaternion.Angle(GetHeroData.transform.rotation, Quaternion.LookRotation(m_changeSelectEndLookDir));
			m_changeSelectDuration = m_changeSelectAngle / rotateAngleVelocity;
			m_changeSelectDuration = math.clamp(m_changeSelectDuration, 0.2f, 0.8f);
			m_remainSelectChangeTime = m_changeSelectDuration;
			m_changeSelectAxis = GetHeroData.transform.up;
			if (Vector3.Cross(GetHeroData.transform.rotation * Vector3.forward, m_changeSelectEndLookDir).y < 0f)
			{
				m_changeSelectAxis = -m_changeSelectAxis;
			}
			Vector3 vector2 = (m_changeSelectStarLookPos + m_changeSelectEndLookPos) / 2f;
			Vector3 vector3 = GetHeroData.transform.rotation * Vector3.forward;
			Vector3 vector4 = Quaternion.AngleAxis(m_changeSelectAngle / 2f, m_changeSelectAxis) * vector3;
			m_changeSelectLerpLookPos = vector2 + vector4 * (10f * (m_changeSelectAngle / 180f));
		}
	}

	private void OnPetCatchStartCamera()
	{
		if (!m_isDoFocusCameraAnimation)
		{
			m_isDoFocusCameraAnimation = true;
			m_remainCamFadeTime = m_cameraFadeDuration;
			m_PrepareToBangCurTime = 0f;
			m_cameraTactic.SetTimelineLock();
			EPetCatchResultType petCatchResultType = GetHeroCatchProperty.petCatchResultType;
			float num = m_standardStartDis * m_catchCameraParamCfg;
			float num2 = m_standardForwardCatchDis * m_catchCameraParamCfg;
			float num3 = m_standardBackCatchDis * m_catchCameraParamCfg;
			float num4 = m_standardForwardCatchLastDis * m_catchCameraParamCfg;
			switch (petCatchResultType)
			{
			case EPetCatchResultType.First_Faild:
				m_focusDis = num - num2 * 3f + num3 * 3f;
				m_bangBangStageCameraDis[0] = 10000f;
				m_bangBangStageCameraDis[1] = 10000f;
				m_bangBangStageCameraDis[2] = 10000f;
				m_bangBangStageCameraDis[3] = 10000f;
				m_bangBangStageCameraDis[4] = num4;
				m_bangBangStageCameraDis[5] = 10000f;
				m_bangBangStageCameraDis[6] = 10000f;
				break;
			case EPetCatchResultType.First_Sucess:
				m_focusDis = num - num2 * 2f + num3 * 2f;
				m_bangBangStageCameraDis[0] = 10000f;
				m_bangBangStageCameraDis[1] = 10000f;
				m_bangBangStageCameraDis[2] = 10000f;
				m_bangBangStageCameraDis[3] = 10000f;
				m_bangBangStageCameraDis[4] = num4;
				m_bangBangStageCameraDis[5] = 0f - num3;
				m_bangBangStageCameraDis[6] = num4;
				break;
			case EPetCatchResultType.Second_Faild:
				m_focusDis = num - num2 * 2f + num3 * 2f;
				m_bangBangStageCameraDis[0] = 10000f;
				m_bangBangStageCameraDis[1] = 10000f;
				m_bangBangStageCameraDis[2] = num2;
				m_bangBangStageCameraDis[3] = 0f - num3;
				m_bangBangStageCameraDis[4] = num4;
				m_bangBangStageCameraDis[5] = 10000f;
				m_bangBangStageCameraDis[6] = 10000f;
				break;
			case EPetCatchResultType.Second_Sucess:
				m_focusDis = num - num2 + num3;
				m_bangBangStageCameraDis[0] = 10000f;
				m_bangBangStageCameraDis[1] = 10000f;
				m_bangBangStageCameraDis[2] = num2;
				m_bangBangStageCameraDis[3] = 0f - num3;
				m_bangBangStageCameraDis[4] = num4;
				m_bangBangStageCameraDis[5] = 0f - num3;
				m_bangBangStageCameraDis[6] = num4;
				break;
			case EPetCatchResultType.Third_Faild:
				m_focusDis = num - num2 + num3;
				m_bangBangStageCameraDis[0] = num2;
				m_bangBangStageCameraDis[1] = 0f - num3;
				m_bangBangStageCameraDis[2] = num2;
				m_bangBangStageCameraDis[3] = 0f - num3;
				m_bangBangStageCameraDis[4] = num4;
				m_bangBangStageCameraDis[5] = 10000f;
				m_bangBangStageCameraDis[6] = 10000f;
				break;
			case EPetCatchResultType.Third_Sucess:
				m_focusDis = num;
				m_bangBangStageCameraDis[0] = num2;
				m_bangBangStageCameraDis[1] = 0f - num3;
				m_bangBangStageCameraDis[2] = num2;
				m_bangBangStageCameraDis[3] = 0f - num3;
				m_bangBangStageCameraDis[4] = num4;
				m_bangBangStageCameraDis[5] = 0f - num3;
				m_bangBangStageCameraDis[6] = num4;
				break;
			}
			Vector3 vector = (m_focusStartPos = m_cameraTactic.cineMachineCamera.transform.position);
			Vector3 vector2 = ((m_monsterEntity == null) ? m_cameraTactic.GetPetCatchLookAtNode().transform.position : m_monsterEntity.GetEntity<AliveEntity>().model.GetTransform("HitPoint").position);
			m_FocusStartRot = GetHeroEntity.GetEntity<AliveEntity>().transform.forward;
			m_FocusEndRot = (vector2 - GetHeroEntity.GetEntity<AliveEntity>().transform.position).normalized;
			m_FocusStartRot.y = 0f;
			m_FocusEndRot.y = 0f;
			float num5 = Vector3.Distance(vector, vector2) - m_focusDis;
			m_focusEndPos = vector + num5 * (vector2 - vector).normalized;
			m_remainFocusAniDuration = m_focusAimDuration;
		}
	}

	private void OnTimelineEvnet(EPetCatchTimelineEventType timelineEventType)
	{
		switch (timelineEventType)
		{
		case EPetCatchTimelineEventType.Timeline_NotifyCameraBackGame:
			OnPetCatchEndCamera();
			break;
		case EPetCatchTimelineEventType.Timeline_CameraToTarget:
			OnPetCatchStartCamera();
			break;
		case EPetCatchTimelineEventType.Timeline_NotifyCameraFirstMove:
		case EPetCatchTimelineEventType.Timeline_NotifyCameraSecondMove:
		case EPetCatchTimelineEventType.Timeline_NotifyCameraThirdMove:
		case EPetCatchTimelineEventType.Timeline_NotifyCameraFirstBack:
		case EPetCatchTimelineEventType.Timeline_NotifyCameraSecondBack:
		case EPetCatchTimelineEventType.Timeline_NotifyCameraThridBack:
		case EPetCatchTimelineEventType.Timeline_NotifyCameraFourMove:
		{
			PetCatchTimelineEventArgs petCatchTimelineEventArgs = GetPetCatchTimelineEventArgs();
			TimelineNotifyCameraEvent item = new TimelineNotifyCameraEvent
			{
				eventType = timelineEventType,
				duration = (petCatchTimelineEventArgs?.cameraMoveTime ?? 0f)
			};
			m_timelineNotifyCameraEventList.Add(item);
			break;
		}
		}
	}

	private void CalculateBangBangCameraEndPos(float signedDis)
	{
		if (Mathf.Approximately(10000f, signedDis))
		{
			m_bangBangCameraEndPos = m_bangBangCameraStartPos;
			return;
		}
		m_bangBangCameraStartPos = m_bangBangCameraEndPos;
		Vector3 normalized = (m_cameraTactic.GetPetCatchLookAtNode().transform.position - m_bangBangCameraStartPos).normalized;
		m_bangBangCameraEndPos = m_bangBangCameraStartPos + normalized * signedDis;
	}

	private int TimelineNotifyCameraTypeParseIdx(EPetCatchTimelineEventType changeType)
	{
		int result = -1;
		switch (changeType)
		{
		case EPetCatchTimelineEventType.Timeline_NotifyCameraFirstMove:
			result = 0;
			break;
		case EPetCatchTimelineEventType.Timeline_NotifyCameraFirstBack:
			result = 1;
			break;
		case EPetCatchTimelineEventType.Timeline_NotifyCameraSecondMove:
			result = 2;
			break;
		case EPetCatchTimelineEventType.Timeline_NotifyCameraSecondBack:
			result = 3;
			break;
		case EPetCatchTimelineEventType.Timeline_NotifyCameraThirdMove:
			result = 4;
			break;
		case EPetCatchTimelineEventType.Timeline_NotifyCameraThridBack:
			result = 5;
			break;
		case EPetCatchTimelineEventType.Timeline_NotifyCameraFourMove:
			result = 6;
			break;
		}
		return result;
	}

	private void OnPetCatchEndCamera()
	{
		if (!m_isEndCamera)
		{
			m_isEndCamera = true;
			m_avatar.renderBev.ApplyFade(1f, ERenderLayer.PetCatchInstance);
			m_cameraTactic.SetLookAtNull();
			AzurWorld.NestCoopKiboDuelMgr.SetTimelineCameraEnable(flag: true);
			m_cameraTactic.SetEnabled(isEnable: false);
			CameraManager.GetTactics(ECameraType.NewWorld).pov.m_HorizontalAxis.Value = EntityManager.ControllingEntity.entity.transform.rotation.eulerAngles.y;
			OnCatchCameraExit();
			LookAtCameraTacticsManager.SetForbidLockLook(forbid: false, closeLookAt: false);
		}
	}

	private void CreatPetCatchCamera()
	{
		m_cameraTactic = CameraManager.GetTactics(ECameraType.PetCatch) as PetCatchTacticsManager;
		if (m_cameraTactic == null)
		{
			m_cameraTactic = CameraManager.CreatPetCatchTactics();
		}
	}

	private void PlayEnterCameraAni()
	{
		m_cameraTactic.SetTimelineLock(_lock: false);
		m_cameraTactic.SetLookAt(m_monsterEntity.GetEntity<AliveEntity>(), "HitPoint", lookAtOffset);
		Vector3 position = m_cameraTactic.GetPetCatchLookAtNode().transform.position;
		Vector3 forward = (position - GetHeroData.transform.worldPosition).toXZ();
		Vector3 vector = CameraManager.GetFollowNode().transform.position + Quaternion.LookRotation(forward) * offsetVector3;
		m_cDisOffset.z = 0f - cDis;
		vector += Quaternion.LookRotation(forward) * m_cDisOffset;
		float num = Quaternion.LookRotation(position - vector).eulerAngles.x;
		if (num > 180f)
		{
			num -= 360f;
		}
		CalculateArmL(num);
		m_cameraTactic.CalculateVerticalFix(GetHeroEntity.GetEntity<AliveEntity>().model.GetTransform("Head"), GetHeroEntity.GetEntity<AliveEntity>().characterMovement.height);
		m_cameraTactic.cineMachineCamera.transform.position = CameraManager.mainCamera.transform.position;
		m_cameraTactic.cineMachineCamera.transform.rotation = CameraManager.mainCamera.transform.rotation;
		m_cameraTactic.SetEnabled(isEnable: true);
	}

	public void SetPetcatchMoveInputMode(EPetcatchMoveInputMode mode)
	{
		m_MoveInputMode = mode;
	}

	private Vector3 CalculateLerpLookAtPoint(float t, Vector3 p0, Vector3 p2, Vector3 p1)
	{
		float num = 1f - t;
		float num2 = t * t;
		float num3 = num * num;
		float num4 = num3 * num;
		float num5 = num2 * t;
		return num4 * p0 + 3f * num3 * t * p1 + 3f * num * num2 * p2 + num5 * p2;
	}

	private float CalculateArmL(float rotX)
	{
		return (rotX - 4.4f) * 0.0233f * 2f;
	}

	private void PlayTranslate(Transform target, Vector3 starPos, Vector3 endPos, float disPer)
	{
		Vector3 normalized = (endPos - starPos).normalized;
		float num = Vector3.Distance(starPos, endPos);
		target.position = starPos + num * disPer * normalized;
	}

	private float CalculateXRot(Vector3 dir)
	{
		float num = 0f;
		num = ((!(dir == Vector3.zero)) ? Quaternion.LookRotation(dir).eulerAngles.y : GetHeroData.transform.rotation.eulerAngles.y);
		float num2 = 0f;
		num2 = num + xRot;
		if (num2 < -180f)
		{
			num2 += 360f;
		}
		if (num2 > 180f)
		{
			num2 -= 360f;
		}
		return num2;
	}

	private void PlayERotateX(float rotationX)
	{
		m_cameraTactic.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.ERotateX, isAbsolute: true, rotationX, BattleConfigManager.Data.petUltimateCommonCemeraHRotationCurve, duration, unscaleTime: true);
	}

	private void PlayERotateY(float rotationY)
	{
		m_cameraTactic.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.ERotateY, isAbsolute: true, rotationY, BattleConfigManager.Data.petUltimateCommonCemeraVRotationCurve, duration, unscaleTime: true);
	}

	private void PlayEDis(float dis)
	{
		m_cameraTactic.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.EDis, isAbsolute: true, dis, BattleConfigManager.Data.petUltimateCommonCemeraDisCurve, duration, unscaleTime: true);
	}

	private void PlayEOffset(Vector3 offset)
	{
		m_cameraTactic.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.EOffset, isAbsolute: true, offset, BattleConfigManager.Data.petUltimateCommonCemeraOffsetCurve, duration, unscaleTime: true);
	}

	private void PlayEFOV(float fov)
	{
		m_cameraTactic.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.EFOV, isAbsolute: true, fov, BattleConfigManager.Data.petUltimateCommonCemeraFovCurve, duration, unscaleTime: true);
	}

	private void HeroCameraUpdate(float deltaTime)
	{
		OnCameraAnimation(deltaTime);
	}

	private void SetOutlineRenderEffectClose()
	{
		if (GetHeroEntity != null && GetHeroEntity.IsValid())
		{
			ChararcterOutLineArgs chararcterOutLineArgs = ClassManager.Get<ChararcterOutLineArgs>();
			chararcterOutLineArgs.isOpenOutLine = false;
			GetHeroEntity.entity.Transmit(ETransmitType.OutlineRenderEffect, chararcterOutLineArgs);
			chararcterOutLineArgs.Free();
		}
	}

	private void RefreshOutline()
	{
		if (GetHeroEntity != null && GetHeroEntity.IsValid())
		{
			ChararcterOutLineArgs chararcterOutLineArgs = ClassManager.Get<ChararcterOutLineArgs>();
			chararcterOutLineArgs.isOpenOutLine = true;
			GetHeroEntity.entity.Transmit(ETransmitType.OutlineRenderEffect, chararcterOutLineArgs);
			chararcterOutLineArgs.Free();
		}
	}

	private void TriggerTimeLine(EPetCatchEventType catchEventType, EPetCatchTimelineEventType catchtTimelineEvent, bool catctResult)
	{
		switch (catchEventType)
		{
		case EPetCatchEventType.Catch_DisplayNothingCatch:
			TriggerDisplayNothingCatch();
			break;
		case EPetCatchEventType.Catch_EnterCatch:
			TriggerEnterCatch();
			break;
		case EPetCatchEventType.Catch_EnterCatchSucc:
			TriggerEnterCatchSucc();
			break;
		case EPetCatchEventType.Catch_SelectBallChange:
			TriggerSelectBallChange();
			break;
		case EPetCatchEventType.Catch_StartCatch:
			TriggerStartCatch(catctResult);
			break;
		case EPetCatchEventType.Catch_PauseCatch:
			TriggerPauseCatch();
			break;
		case EPetCatchEventType.Catch_CloseUpCameraSucc:
			TriggerCloseUpCameraSucc();
			break;
		case EPetCatchEventType.Catch_ResumCatch:
			TriggerResumCatch();
			break;
		case EPetCatchEventType.Catch_TimelineEvent:
			TriggerTimelineEvent(catchtTimelineEvent);
			break;
		case EPetCatchEventType.Catch_SelectChange:
			TriggerSelectChange();
			break;
		case EPetCatchEventType.Catch_ExitCatch:
			TriggerExitCatch();
			break;
		case EPetCatchEventType.Catch_SelectChangeEnd:
			TriggerSelectChangeEnd();
			break;
		case EPetCatchEventType.Catch_ResultUIClose:
			TriggerResultUIClose();
			break;
		}
	}

	public PetCatchResultInfo GetPetCatchResultInfo()
	{
		return m_petCatchResultInfo;
	}

	public PetCatchTimelineEventArgs GetPetCatchTimelineEventArgs()
	{
		return m_petCatchTimelineEventArgs;
	}

	private void TriggerDisplayNothingCatch()
	{
		if (null == m_PetCatchSimpleTimelineCtrl || !m_PetCatchSimpleTimelineCtrl.IsPlaying())
		{
			PlaySimpleTimelineCoroutine().Forget();
		}
	}

	private void TriggerEnterCatch()
	{
		AzurWorld.actWaitMgr.DispatchEvent(EActWait.OnPetCatchEnter);
		SwitchMonsterHud(show: false);
		GetHeroCatchProperty.SetStartCatchFlag(startCatch: false);
		GetHeroCatchProperty.SetCurCatchState(HeroCatchState.CameraRun);
		PlayTimeline();
	}

	private void TriggerEnterCatchSucc()
	{
		AzurWorld.actWaitMgr.DispatchEvent(EActWait.OnPetCatchShowStart);
		GetHeroCatchProperty.SetCurCatchState(HeroCatchState.Catching);
		OnSelectMonsterEnd();
		PetCatchPlayVoice();
	}

	private void TriggerStartCatch(bool catctResult)
	{
		RandomCatchResultType(catctResult);
		GetHeroCatchProperty.SetStartCatchFlag(startCatch: true);
		GetHeroCatchProperty.SetCatchResultType(m_petCatchResultInfo.catchResultType);
		if (petCatchTimelineControl != null)
		{
			petCatchTimelineControl.SetResult(m_petCatchResultInfo);
			petCatchTimelineControl.Switch(PetCatchAnimationTimelineState.Continue);
		}
		if (IsSinglePetCatch())
		{
			AliveVoiceManager.PlayVoice(AliveVoiceManager.VoiceType.EVoicePetCatch, GetHeroEntity);
		}
		else if (catctResult)
		{
			LoadCatchSuccessKiBo(GetHeroData.entityId, AzurWorld.playerMgr.myPlayerId);
		}
	}

	private void TriggerSelectChangeEnd()
	{
		EntityHandle curCatchMonster = GetHeroCatchProperty.curCatchMonster;
		if (petCatchTimelineControl != null && curCatchMonster != null && curCatchMonster.IsValid())
		{
			petCatchTimelineControl.HideChooseEffect();
			petCatchTimelineControl.ChooseTarget(curCatchMonster.GetEntity<AliveEntity>().model);
			petCatchTimelineControl.PlayChooseAudio();
		}
		GetHeroCatchProperty.SetCurCatchState(HeroCatchState.Catching);
		OnSelectMonsterEnd();
	}

	private void TriggerSelectBallChange()
	{
		if (petCatchTimelineControl != null)
		{
			petCatchTimelineControl.ChangeBallData();
			m_IsTriggerChangeUpdateCatchBall = true;
		}
	}

	private void TriggerResultUIClose()
	{
		if (!IsNestCoopPetCatch())
		{
			ExitPetCatch();
			CheckPetCatchUiFinish(isResultUiClose: true);
		}
	}

	private void TriggerSelectChange()
	{
		if (petCatchTimelineControl != null)
		{
			petCatchTimelineControl.HideChooseEffect();
			petCatchTimelineControl.HideLineRender();
		}
		if (GetHeroCatchProperty.curCatchMonster != null)
		{
			GetHeroCatchProperty.SetCurCatchState(HeroCatchState.CameraRun);
		}
		else
		{
			GetHeroCatchProperty.SetCurCatchState(HeroCatchState.NoSelect);
		}
	}

	private void TriggerCloseUpCameraSucc()
	{
		if (petCatchTimelineControl != null)
		{
			petCatchTimelineControl.StartCatch();
		}
		AzurWorld.actWaitMgr.DispatchEvent(EActWait.OnPetCatchTimeLineStart);
	}

	private void TriggerPauseCatch()
	{
		petCatchTimelineControl.petCatchDarkEffect?.End();
		petCatchTimelineControl.HideLineRender();
		petCatchTimelineControl.petCatchChooseEffect?.Hide();
		petCatchTimelineControl.PauseTimeLine(_isPause: true);
	}

	private void TriggerResumCatch()
	{
		petCatchTimelineControl.petCatchDarkEffect?.Start();
		petCatchTimelineControl.ShowLineRender();
		petCatchTimelineControl.petCatchChooseEffect?.Show();
		petCatchTimelineControl.PauseTimeLine(_isPause: false);
	}

	private void TriggerExitCatch()
	{
		bool hasStartCatch = GetHeroCatchProperty.hasStartCatch;
		if (IsSinglePetCatch())
		{
			SwitchMonsterHud(show: true);
			EntityHandle curCatchMonster = GetHeroCatchProperty.curCatchMonster;
			if (curCatchMonster != null && curCatchMonster.IsValid())
			{
				MonsterEntity entity = curCatchMonster.GetEntity<MonsterEntity>();
				if (hasStartCatch)
				{
					EnemyGroupUnit enemyGroupUnit = entity?.data.BelongGroup;
					if (enemyGroupUnit != null && !m_IsStartSimpleReconnect)
					{
						WorldHelper.RequestEnterBattle(enemyGroupUnit.FightSetInfo, AzurWorld.playerMgr.myPlayerData.FightSetInfo);
					}
				}
			}
		}
		if (petCatchTimelineControl != null)
		{
			petCatchTimelineControl.HideChooseEffect();
		}
		GetHeroCatchProperty.SetCurCatchState(HeroCatchState.CatchStop);
		AzurWorld.actWaitMgr.DispatchEvent(EActWait.OnPetCatchEnd, VarList.Get() < hasStartCatch);
		StopTimeline();
		AzurWorld.NestCoopKiboDuelMgr.SetTimelineCameraEnable(flag: true);
		GetHeroCatchProperty.SetCurCatchState(HeroCatchState.None);
		m_IsTriggerChangeUpdateCatchBall = false;
		SetPetcatchMoveInputMode(EPetcatchMoveInputMode.MouseMove);
	}

	private void TriggerTimelineEvent(EPetCatchTimelineEventType catchtTimelineEvent)
	{
		bool flag = IsSinglePetCatch();
		switch (catchtTimelineEvent)
		{
		case EPetCatchTimelineEventType.Timeline_NotifyCatchRemoveMonster:
			if (flag)
			{
				(GetHeroCatchProperty.curCatchMonster?.GetEntity<MonsterEntity>())?.SetObjActive(active: false, EntityVisibleData.EEntityVisibleSourceType.MonsterCatch, EEffectHiddenType.ModelHidden);
			}
			break;
		case EPetCatchTimelineEventType.Timeline_CloseUI:
			if (flag)
			{
				ExitPetCatch();
			}
			else if (!m_IsCatchStepDownTimeExit || !CheckMultipleHeroIsCatchSuccess(GetHeroData.entityId))
			{
				ExitMultiplePetCatch();
			}
			break;
		case EPetCatchTimelineEventType.Timeline_ShowPetCatchResult:
			if ((CurCatchPetGuid != 0) & flag)
			{
				NotifyShowPetCatchResult();
			}
			if (null != petCatchTimelineControl)
			{
				petCatchTimelineControl.HideChooseEffect();
			}
			break;
		case EPetCatchTimelineEventType.Timeline_EndDark:
			if (IsNestCoopPetCatch() && CheckMultipleHeroIsCatchSuccess(GetHeroData.entityId))
			{
				NotifyMultipleVisiableUi(isShow: false);
				TriggerStartStarLinkEndTimeline();
			}
			break;
		}
	}

	private void TriggerStartStarLinkEndTimeline()
	{
		int item = AzurWorld.Instance.worldTimer.Once((float dt) =>
		{
			petCatchTimelineControl?.DarkEndImmediately();
			WorldAdapter.ShowBlackMaskPro(0.15f, 0.1f, 0.3f, forbidInput: true, pauseTime: false);
			int item2 = AzurWorld.Instance.worldTimer.Once((float num) =>
			{
				SetOtherHeroVisiable(isShow: false, isSettlement: true);
				if (m_MultipleHeroCatchSuccKiboHandle != null && m_MultipleHeroCatchSuccKiboHandle.IsValid())
				{
					AzurWorld.visbleMgr.SetEntityVisible(show: true, m_MultipleHeroCatchSuccKiboHandle.entity.data.entityId, EEntityHideSource.PetCatchHide);
					AzurWorld.NestCoopKiboDuelMgr.SetTimelineCameraEnable(flag: true);
					AzurWorld.NestCoopKiboDuelMgr.StartStarLinkEndTimeline(GetHeroEntity, m_MultipleHeroCatchSuccKiboHandle, NotifyShowPetCatchResult);
				}
			}, 0.2f);
			m_TimerIds.Add(item2);
		}, 0.15f);
		m_TimerIds.Add(item);
	}

	public void ExecutePetCatchResultCallBack()
	{
		m_IsStartStarLinkEndTimeline = false;
		SetOtherHeroVisiable(isShow: true, isSettlement: true);
		SetPasueKiboBossAi();
		m_IsEnterMultipleCatchState = false;
		NotifyMultipleVisiableUi(isShow: true);
		RemoveHeroPetKibo();
		AzurWorld.NestCoopKiboDuelMgr.StarLinkEndTimelineEnd();
		ExitMultiplePetCatch();
	}

	private void TriggerEffectLineShow(bool show, int heroEntityId)
	{
		if (show)
		{
			petCatchTimelineControl?.ShowLineRender();
		}
		else
		{
			petCatchTimelineControl?.HideLineRender();
		}
	}

	private void InitHeroTimeline()
	{
		TDHeroClothing data = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(AzurWorld.heroMgr.GetUsingClothingId(GetHeroData.UUID, GetHeroData.heroConfig.id));
		m_SphereOffset = new Vector3(data.starlinkParam.get_Item(0), data.starlinkParam.get_Item(1), data.starlinkParam.get_Item(2));
	}

	private void EnsureCrackRuleCacheInitialized()
	{
		if (!Macro.IsBattleSimulator && m_CrackRuleCache == null)
		{
			m_CrackRuleCache = new CrackEffectRuleCache();
			string config = TDGameTable.QueryString(ConstType.STARLINK_BOOM_TIMES_RULE, null);
			m_CrackRuleCache.BuildRuleCache(config);
		}
	}

	private void ResetHeroTimeline()
	{
		m_petCatchResultInfo = null;
		m_petCatchTimelineEventArgs = null;
	}

	private void PetCatchPlayVoice()
	{
		EntityManager.ControllingHeroEntity.entity.Transmit(ETransmitType.PetCatchHoding, null);
	}

	private void RandomCatchResultType(bool success)
	{
		int num = (int)Time.realtimeSinceStartup;
		System.Random random = new System.Random(num);
		int playIndex;
		if (Macro.IsBattleSimulator)
		{
			playIndex = (int)petCatchTimelineControl.catchResultType;
		}
		else
		{
			playIndex = (success ? random.Next(0, 3) : random.Next(3, 6));
		}
		if (!Macro.IsBattleSimulator)
		{
			EnsureCrackRuleCacheInitialized();
			if (m_CrackRuleCache != null)
			{
				float num2 = 0f;
				EntityHandle entityHandle;
				if (IsNestCoopPetCatch())
				{
					entityHandle = GetKiBoBossEntityHandle;
				}
				else
				{
					entityHandle = ((m_selectIndex >= 0 && m_SelectMonsterList.Count > 0) ? m_SelectMonsterList.get_Item(m_selectIndex) : null);
				}
				if (entityHandle != null && entityHandle.IsValid())
				{
					int num3 = entityHandle.entity?.data?.entityId ?? (-1);
					if (num3 >= 0)
					{
						num2 = AzurWorld.PetCatchManagerMgr.GetCachedMonsterSuccessRate(num3);
					}
				}
				float successRate = (success ? num2 : Mathf.Clamp(100f - num2, 0f, 100f));
				int randomValue = random.Next(0, 101);
				int num4 = playIndex;
				if (m_CrackRuleCache.TryPickPlayIndex(successRate, success ? 1 : 0, randomValue, out playIndex))
				{
					playIndex = (success ? (playIndex - 1) : (playIndex + 2));
				}
				else
				{
					playIndex = num4;
				}
			}
		}
		m_petCatchResultInfo = new PetCatchResultInfo
		{
			catchResultType = (EPetCatchResultType)playIndex,
			resultEffectInfos = new List<PetCatchResultEffectInfo>()
		};
		PetCatchResultEffectInfo petCatchResultEffectInfo = new PetCatchResultEffectInfo();
		switch (m_petCatchResultInfo.catchResultType)
		{
		case EPetCatchResultType.First_Sucess:
			m_petCatchResultInfo.resultEffectInfos.Add(petCatchResultEffectInfo);
			m_petCatchResultInfo.resultEffectInfos.Add(petCatchResultEffectInfo);
			petCatchResultEffectInfo.lineRetEffectType = EPetCatchResultEffectType.Small;
			petCatchResultEffectInfo.resultEffectType = EPetCatchResultEffectType.Max;
			m_petCatchResultInfo.resultEffectInfos.Add(petCatchResultEffectInfo);
			break;
		case EPetCatchResultType.Second_Sucess:
		{
			m_petCatchResultInfo.resultEffectInfos.Add(petCatchResultEffectInfo);
			num++;
			int num5 = NextWithSeed(num, 0, 2);
			petCatchResultEffectInfo.lineRetEffectType = EPetCatchResultEffectType.Small;
			petCatchResultEffectInfo.resultEffectType = (EPetCatchResultEffectType)num5;
			m_petCatchResultInfo.resultEffectInfos.Add(petCatchResultEffectInfo);
			petCatchResultEffectInfo.lineRetEffectType = EPetCatchResultEffectType.Middle;
			petCatchResultEffectInfo.resultEffectType = EPetCatchResultEffectType.Max;
			m_petCatchResultInfo.resultEffectInfos.Add(petCatchResultEffectInfo);
			break;
		}
		case EPetCatchResultType.Third_Sucess:
		{
			num++;
			int num5 = NextWithSeed(num, 0, 2);
			petCatchResultEffectInfo.lineRetEffectType = EPetCatchResultEffectType.Small;
			petCatchResultEffectInfo.resultEffectType = (EPetCatchResultEffectType)num5;
			m_petCatchResultInfo.resultEffectInfos.Add(petCatchResultEffectInfo);
			num++;
			num5 = NextWithSeed(num, 0, 2);
			petCatchResultEffectInfo.lineRetEffectType = EPetCatchResultEffectType.Middle;
			petCatchResultEffectInfo.resultEffectType = (EPetCatchResultEffectType)num5;
			m_petCatchResultInfo.resultEffectInfos.Add(petCatchResultEffectInfo);
			petCatchResultEffectInfo.lineRetEffectType = EPetCatchResultEffectType.Max;
			petCatchResultEffectInfo.resultEffectType = EPetCatchResultEffectType.Max;
			m_petCatchResultInfo.resultEffectInfos.Add(petCatchResultEffectInfo);
			break;
		}
		case EPetCatchResultType.First_Faild:
		{
			m_petCatchResultInfo.resultEffectInfos.Add(petCatchResultEffectInfo);
			m_petCatchResultInfo.resultEffectInfos.Add(petCatchResultEffectInfo);
			num++;
			int num5 = NextWithSeed(num, 0, 2);
			petCatchResultEffectInfo.resultEffectType = (EPetCatchResultEffectType)num5;
			m_petCatchResultInfo.resultEffectInfos.Add(petCatchResultEffectInfo);
			break;
		}
		case EPetCatchResultType.Second_Faild:
		{
			m_petCatchResultInfo.resultEffectInfos.Add(petCatchResultEffectInfo);
			num++;
			int num5 = NextWithSeed(num, 0, 3);
			petCatchResultEffectInfo.resultEffectType = (EPetCatchResultEffectType)num5;
			m_petCatchResultInfo.resultEffectInfos.Add(petCatchResultEffectInfo);
			num5 = NextWithSeed(num, 0, 3);
			petCatchResultEffectInfo.resultEffectType = (EPetCatchResultEffectType)num5;
			m_petCatchResultInfo.resultEffectInfos.Add(petCatchResultEffectInfo);
			break;
		}
		case EPetCatchResultType.Third_Faild:
		{
			bool flag = false;
			for (int i = 0; i < 3; i++)
			{
				int num5;
				if (!flag)
				{
					num++;
					num5 = NextWithSeed(num, 0, 3);
				}
				else
				{
					num++;
					num5 = NextWithSeed(num, 0, 2);
				}
				EPetCatchResultEffectType ePetCatchResultEffectType = (EPetCatchResultEffectType)num5;
				flag = ePetCatchResultEffectType == EPetCatchResultEffectType.Max;
				petCatchResultEffectInfo.resultEffectType = ePetCatchResultEffectType;
				m_petCatchResultInfo.resultEffectInfos.Add(petCatchResultEffectInfo);
			}
			break;
		}
		}
		static int NextWithSeed(int seed, int minInclusive, int maxExclusive)
		{
			return new System.Random(seed).Next(minInclusive, maxExclusive);
		}
	}

	private void OnSimpleTimelineOver()
	{
		if (null != m_PetCatchSimpleTimelineCtrl)
		{
			TimelineManager.Free(m_PetCatchSimpleTimelineCtrl);
			m_PetCatchSimpleTimelineCtrl = null;
		}
		WorldAdapter.ShowFlyMsg("notice_pet_catch_none", isWordsKey: true);
		ClearTimelineAsset();
		DispaseUpdate();
		FunctionJumpManager.Instance.Close(40001);
	}

	private void PlayTimeline()
	{
		PlayTimelineCoroutine().Forget();
	}

	private void OnTimelineEvent(EPetCatchTimelineEventType eventType, PetCatchTimelineEventArgs petCatchTimelineEventArgs)
	{
		m_petCatchTimelineEventArgs = petCatchTimelineEventArgs;
		TriggerHeroCatchChange(EPetCatchEventType.Catch_TimelineEvent, eventType);
	}

	private void OnResultTimelineEvent(EPetCatchTimelineEventType eventType, EPetCatchResultType result, PetCatchTimelineEventArgs petCatchTimelineEventArgs)
	{
		if (result == GetHeroCatchProperty.petCatchResultType)
		{
			m_petCatchTimelineEventArgs = petCatchTimelineEventArgs;
			TriggerHeroCatchChange(EPetCatchEventType.Catch_TimelineEvent, eventType);
		}
	}

	private void StopTimeline()
	{
		if (!(petCatchTimelineControl == null))
		{
			GetHeroData.animator.updateMode = Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator.UpdateMode.Manual;
			petCatchTimelineControl.resultTimeLineEvent -= OnResultTimelineEvent;
			petCatchTimelineControl.timeLineEvent -= OnTimelineEvent;
			petCatchTimelineControl.Stop();
			GetHeroCatchProperty.SetCurCatchState(HeroCatchState.None);
			TimelineManager.Free(petCatchTimelineControl);
			petCatchTimelineControl = null;
			petCatchTimelineControlIsPlay = false;
			ClearTimelineAsset();
		}
	}

	private void ClearTimelineAsset()
	{
		AzurWorld.PetCatchManagerMgr.ClearPetCatchTimelineAsset(GetHeroEntity);
		m_IsStartLoadTimelineAsset = false;
	}

	private void UpdateEvaluateTimeline(float deltaTime)
	{
		if (GetHeroData != null && GetHeroCatchProperty != null && GetHeroCatchProperty.heroCatchState != HeroCatchState.None && petCatchTimelineControlIsPlay)
		{
			petCatchTimelineControl?.Evaluate(deltaTime);
		}
	}

	private void UpdateSimpleTimeline(float deltaTime)
	{
		if (!(null == m_PetCatchSimpleTimelineCtrl))
		{
			m_PetCatchSimpleTimelineCtrl?.UpdateTimeline(deltaTime);
		}
	}

	private async UniTask PlaySimpleTimelineCoroutine()
	{
		if (GetHeroData == null || GetHeroData.transform == null)
		{
			m_IsStartLoadTimelineAsset = false;
			return;
		}
		string catchTimelinePathSimple = BattleConfigManager.Data.catchTimelinePathSimple;
		if (!string.IsNullOrEmpty(catchTimelinePathSimple))
		{
			if (await TimelineManager.StoreNGet(catchTimelinePathSimple) is PetCatchSimpleTimelineControl petCatchSimpleTimelineCtrl)
			{
				m_PetCatchSimpleTimelineCtrl = petCatchSimpleTimelineCtrl;
			}
			((ITimeline)m_PetCatchSimpleTimelineCtrl).Bind(GetHeroData.transform.GetRawTransform(), ETimelineBindType.Local, Vector3.zero, Vector3.zero, false, m_cache, (TimelineHandler)null);
			m_PetCatchSimpleTimelineCtrl.onTimelineOver = OnSimpleTimelineOver;
			await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
			m_PetCatchSimpleTimelineCtrl?.Play();
		}
	}

	private async UniTask PlayTimelineCoroutine()
	{
		await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
		string catchTimelinePath = BattleConfigManager.Data.catchTimelinePath;
		if (!string.IsNullOrEmpty(catchTimelinePath))
		{
			if (await TimelineManager.StoreNGet(catchTimelinePath) is PetCatchTimelineControl petCatchTimelineControl)
			{
				this.petCatchTimelineControl = petCatchTimelineControl;
			}
			((ITimeline)this.petCatchTimelineControl).autoFree = false;
			((ITimeline)this.petCatchTimelineControl).Bind(GetHeroData.transform.GetRawTransform(), ETimelineBindType.Local, Vector3.zero, Vector3.zero, false, m_cache, (TimelineHandler)null);
			GetHeroData.animator.updateMode = Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator.UpdateMode.Manual;
			this.petCatchTimelineControl.resultTimeLineEvent += OnResultTimelineEvent;
			this.petCatchTimelineControl.timeLineEvent += OnTimelineEvent;
			this.petCatchTimelineControl.SetMaxCatchDistance(BattleConfigManager.Data.maxCatchDistance);
			this.petCatchTimelineControl.SetIsNeedChooseEffect(isNeedChooseEffect: true);
			this.petCatchTimelineControl.SetOwner(GetHeroEntity.GetEntity<AliveEntity>().model, m_SphereOffset);
			this.petCatchTimelineControl.SetTarget(GetHeroCatchProperty.curCatchMonster?.GetEntity<AliveEntity>().model);
			if (!m_IsTriggerChangeUpdateCatchBall && IsNestCoopPetCatch())
			{
				TriggerSelectBallChange();
			}
			await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
			this.petCatchTimelineControl?.Play();
			petCatchTimelineControlIsPlay = true;
		}
	}

	public List<EntityHandle> GetLeftMonsterList()
	{
		return m_LeftMonsterList;
	}

	public List<EntityHandle> GetRightMonsterList()
	{
		return m_RightMonsterList;
	}

	public int GetCatchCurSelectIndex()
	{
		if (!IsSinglePetCatch())
		{
			return 0;
		}
		return m_selectIndex;
	}

	public List<EntityHandle> GetCanCatchMonsterList()
	{
		return m_CanCatchMonsterList;
	}

	public List<EntityHandle> GetSelectMonsterList()
	{
		return m_SelectMonsterList;
	}

	public void ClearCanCatchMonster()
	{
		for (int i = 0; i < GetCanCatchMonsterCount(); i++)
		{
			EntityHandle monsterEntity = m_CanCatchMonsterList.get_Item(i);
			OnChangeCatchState(MonsterCatchProperty.ECatchState.Normal, monsterEntity);
		}
		m_CanCatchMonsterList.Clear();
		m_CanCatchMonsterSet.Clear();
		m_BreakCatchMonsterList.Clear();
	}

	public int GetCatchMonsterIndex(EntityHandle monsterEntityHandle)
	{
		AliveEntity entity = monsterEntityHandle.GetEntity<AliveEntity>();
		if (entity == null)
		{
			return -1;
		}
		for (int i = 0; i < m_SelectMonsterList.Count; i++)
		{
			AliveEntity aliveEntity = m_SelectMonsterList.get_Item(i)?.GetEntity<AliveEntity>();
			if (aliveEntity != null && aliveEntity.data.entityId == entity.data.entityId)
			{
				return i;
			}
		}
		return -1;
	}

	public bool SelectMonsterIsRage()
	{
		if (IsNestCoopPetCatch())
		{
			return true;
		}
		return !m_SelectMonsterList.get_Item(m_selectIndex).GetEntity<MonsterEntity>().data.catchProperty.skillCatchCatch;
	}

	public MonsterData.ECatchType GetSelectedMonsterCatchableType(EntityHandle monsterEntityHandle = null)
	{
		if (IsNestCoopPetCatch())
		{
			return MonsterData.ECatchType.Normal;
		}
		if (monsterEntityHandle == null)
		{
			monsterEntityHandle = m_SelectMonsterList.get_Item(m_selectIndex);
		}
		return monsterEntityHandle.GetEntity<MonsterEntity>().data.CatchType;
	}

	public bool IsInScreen(EntityHandle monsterEntity)
	{
		if (monsterEntity == null || monsterEntity.GetEntity<AliveEntity>().model == null)
		{
			return false;
		}
		GeometryUtility.CalculateFrustumPlanes(CameraManager.mainCamera, s_mainCameraplanes);
		s_renders.Clear();
		monsterEntity.GetEntity<AliveEntity>().model.Gets(ref s_renders);
		for (int i = 0; i < s_renders.Count; i++)
		{
			Bounds bounds = s_renders.get_Item(i).bounds;
			if (CameraManager.mainCamera.transform.InverseTransformPoint(monsterEntity.GetEntity<AliveEntity>().transform.position).z < 0f)
			{
				return false;
			}
			bounds.size *= 0.48f;
			if (GeometryUtility.TestPlanesAABB(s_mainCameraplanes, bounds))
			{
				return true;
			}
		}
		return false;
	}

	public void SwitchMonsterHud(bool show)
	{
		foreach (EntityHandle canCatchMonster in m_CanCatchMonsterList)
		{
			(canCatchMonster?.GetEntity<AliveEntity>())?.Transmit(show ? ETransmitType.ShowAllHud : ETransmitType.HideAllHud, null);
		}
	}

	public void LeftSelect()
	{
		if (m_CurPetCatchOperType == EPetCatchOperType.Single && CanSelectChange())
		{
			List<EntityHandle> selectMonsterList = m_SelectMonsterList;
			if (selectMonsterList.Count > 1 || m_selectIndex < 0)
			{
				SetSelectIndex((m_selectIndex > 0) ? (m_selectIndex - 1) : (selectMonsterList.Count - 1));
				OnSelectChange();
				SetPetcatchMoveInputMode(EPetcatchMoveInputMode.KeyboardMove);
			}
		}
	}

	public void RightSelect()
	{
		if (m_CurPetCatchOperType == EPetCatchOperType.Single && CanSelectChange())
		{
			List<EntityHandle> selectMonsterList = m_SelectMonsterList;
			if (selectMonsterList.Count > 1 || m_selectIndex < 0)
			{
				SetSelectIndex((m_selectIndex < selectMonsterList.Count - 1) ? (m_selectIndex + 1) : 0);
				OnSelectChange();
				SetPetcatchMoveInputMode(EPetcatchMoveInputMode.KeyboardMove);
			}
		}
	}

	public int GetLeftIndex()
	{
		if (m_selectIndex <= 0)
		{
			return m_SelectMonsterList.Count - 1;
		}
		return m_selectIndex - 1;
	}

	public int GetRightIndex()
	{
		if (m_selectIndex >= m_SelectMonsterList.Count - 1)
		{
			return 0;
		}
		return m_selectIndex + 1;
	}

	public void SelectMonster(EntityHandle monsterEntity, bool cameraLock = true)
	{
		if (CanSelectChange())
		{
			int catchMonsterIndex = GetCatchMonsterIndex(monsterEntity);
			if (catchMonsterIndex >= 0)
			{
				SetSelectIndex(catchMonsterIndex);
				OnSelectChange(cameraLock);
			}
		}
	}

	public void SelectMonsterIdx(int index, bool cameraLock = true)
	{
		if (CanSelectChange() && index >= 0 && index < m_SelectMonsterList.Count)
		{
			SetSelectIndex(index);
			OnSelectChange(cameraLock);
		}
	}

	public void SetPetCatchSelectNull()
	{
		SetSelectIndex(-1);
		OnSelectChange(cameraLock: false);
	}

	public void AddCanCatchMonster(EntityHandle monsterEntity)
	{
		if (monsterEntity == null || !monsterEntity.IsValid() || m_CanCatchMonsterSet.Contains(monsterEntity))
		{
			return;
		}
		RemoveInvalidCanCatchMonsters();
		m_CanCatchMonsterList.Add(monsterEntity);
		m_CanCatchMonsterSet.Add(monsterEntity);
		NotifyCatchMonsterCount(monsterEntity, GetCanCatchMonsterCount());
		using OnCanCatchTriggerParams onCanCatchTriggerParams = ClassManager.Get<OnCanCatchTriggerParams>();
		onCanCatchTriggerParams.entity = monsterEntity;
		SmartTriggerManager.Trigger(ETriggerType.OnCanCatch, onCanCatchTriggerParams);
	}

	public void RemoveCanCatchMonster(EntityHandle monsterEntity)
	{
		if (monsterEntity != null && monsterEntity.IsValid() && m_CanCatchMonsterSet.Contains(monsterEntity) && BattleManager.IsInBattle(monsterEntity))
		{
			m_CanCatchMonsterList.Remove(monsterEntity);
			m_CanCatchMonsterSet.Remove(monsterEntity);
			NotifyCatchMonsterCount(monsterEntity, GetCanCatchMonsterCount());
		}
	}

	public bool CanMonsterBeCatch(EntityHandle monster)
	{
		if (monster == null || !monster.IsValid())
		{
			return false;
		}
		MonsterEntity entity = monster.GetEntity<MonsterEntity>();
		MonsterData monsterData = entity?.data;
		if (monsterData == null || monsterData.catchProperty == null)
		{
			return false;
		}
		bool flag = CheckMonsterIsBreakCatch(monster);
		HeroData heroData = (GetHeroEntity?.GetEntity<HeroEntity>())?.data;
		if (heroData == null || heroData.transform == null)
		{
			return false;
		}
		float num = Vector3.Distance(heroData.transform.position, monsterData.transform.position);
		monsterData.catchProperty.SetCatchDistance(num);
		float num2 = TDGameTable.QueryFloat(ConstType.PET_CATCH_VALID_RANGE, 2f);
		bool hpCondition = GetHpCondition(monsterData);
		bool flag2 = monsterData.aliveProperty.hp > 0f && monsterData.aliveProperty.LocalHp > 0f;
		bool flag3 = num <= num2;
		bool flag4 = monsterData.aliveState == EEntityAliveState.Alive;
		bool flag5 = !flag;
		bool active = monsterData.active;
		bool flag6 = !monsterData.isFading;
		bool flag7 = CheckMonsterIsBackHome(monster);
		bool flag8 = IsTargetPartiallyVisible(entity);
		bool num3 = ((hpCondition & flag2 & flag3 & flag4 & flag5 & active & flag6) && !flag7) & flag8;
		if (num3)
		{
			UpdateCatchAngle(monsterData, null);
			OnChangeCatchState(MonsterCatchProperty.ECatchState.CanCatch, monster);
			return num3;
		}
		OnChangeCatchState(MonsterCatchProperty.ECatchState.Normal, monster);
		return num3;
	}

	private bool IsTargetPartiallyVisible(MonsterEntity monsterEntity)
	{
		Collider collider = (monsterEntity.model as ICollider)?.GetCollider(null);
		if (collider == null)
		{
			return false;
		}
		Bounds bounds = collider.bounds;
		Vector3 position = CameraManager.mainCamera.transform.position;
		m_VisibilityTestPoints[0] = bounds.center;
		m_VisibilityTestPoints[1] = bounds.center + Vector3.up * bounds.extents.y;
		m_VisibilityTestPoints[2] = bounds.center - Vector3.up * bounds.extents.y;
		m_VisibilityTestPoints[3] = bounds.center + Vector3.right * bounds.extents.x;
		m_VisibilityTestPoints[4] = bounds.center - Vector3.right * bounds.extents.x;
		for (int i = 0; i < m_VisibilityTestPoints.Length; i++)
		{
			Vector3 vector = m_VisibilityTestPoints[i] - position;
			float magnitude = vector.magnitude;
			if (magnitude <= Mathf.Epsilon)
			{
				return true;
			}
			if (Physics.RaycastNonAlloc(position, vector / magnitude, m_VisibilityRaycastHits, magnitude, m_VisibilityObstacleLayer) == 0)
			{
				return true;
			}
		}
		return false;
	}

	private bool GetHpCondition(MonsterData monsterData)
	{
		if (monsterData.NotCanBePetcatchType())
		{
			return true;
		}
		return Mathf.Clamp01(monsterData.aliveProperty.hp / monsterData.aliveProperty.maxHp) * 10000f <= (float)monsterData.catchProperty.catchHP;
	}

	public void SortLeftAndRight()
	{
		m_LeftMonsterList.Clear();
		m_RightMonsterList.Clear();
		if (m_SelectMonsterList.Count <= 1)
		{
			return;
		}
		for (int i = 0; i < m_SelectMonsterList.Count; i++)
		{
			EntityHandle entityHandle = m_SelectMonsterList.get_Item(i);
			if (entityHandle != null && entityHandle.GetEntity<AliveEntity>() != null && ((LevelCanMatch(entityHandle) && IsChooseable(entityHandle) && !IsInScreen(entityHandle)) || !entityHandle.GetEntity<AliveEntity>().enable))
			{
				Vector3 normalized = CameraManager.mainCamera.transform.forward.toXZ().normalized;
				Vector3 normalized2 = (entityHandle.GetEntity<AliveEntity>().transform.position - GetHeroEntity.GetEntity<AliveEntity>().transform.position).toXZ().normalized;
				if (Vector3.Cross(normalized, normalized2).y > 0f)
				{
					m_RightMonsterList.Add(entityHandle);
				}
				else
				{
					m_LeftMonsterList.Add(entityHandle);
				}
			}
		}
	}

	public void SetMonsterBreakCatch(EntityHandle monsterEntity)
	{
		if (monsterEntity.IsValid() && monsterEntity.GetEntity<MonsterEntity>().data.catchProperty.IsCatchMonster)
		{
			m_BreakCatchMonsterList.Add(monsterEntity);
			CanMonsterBeCatch(monsterEntity);
		}
	}

	private void SetSelectIndex(int selectIndex)
	{
		m_selectIndex = selectIndex;
	}

	private void OnChangeCatchState(MonsterCatchProperty.ECatchState catchState, EntityHandle monsterEntity)
	{
		if (monsterEntity == null || !monsterEntity.IsValid())
		{
			return;
		}
		if (IsNestCoopPetCatch())
		{
			if (GetKiBoBossData.catchProperty.catchState == catchState)
			{
				return;
			}
			GetKiBoBossData.catchProperty.SetCatchState(catchState);
		}
		else
		{
			MonsterData data = monsterEntity.GetEntity<MonsterEntity>().data;
			if (data.catchProperty.catchState == catchState)
			{
				return;
			}
			data.catchProperty.SetCatchState(catchState);
		}
		switch (catchState)
		{
		case MonsterCatchProperty.ECatchState.CanCatch:
			AddCanCatchMonster(monsterEntity);
			break;
		case MonsterCatchProperty.ECatchState.Normal:
			RemoveCanCatchMonster(monsterEntity);
			break;
		}
	}

	private void OnSelectChange(bool cameraLock = true)
	{
		EntityHandle curCatchTarget = ((m_selectIndex >= 0) ? m_SelectMonsterList.get_Item(m_selectIndex) : null);
		GetHeroCatchProperty.SetCurCatchTarget(curCatchTarget);
		TriggerHeroCatchChange(EPetCatchEventType.Catch_SelectChange, EPetCatchTimelineEventType.None, catctResult: false, cameraLock);
		OnSelectMonsterStart();
	}

	private bool IsChooseable(EntityHandle monsterEntity)
	{
		return (monsterEntity?.GetEntity<MonsterEntity>()?.data)?.CanBeChosen ?? false;
	}

	public bool LevelCanMatch(EntityHandle monsterEntity)
	{
		if (IsNestCoopPetCatch())
		{
			return true;
		}
		return monsterEntity.GetEntity<MonsterEntity>().data.catchProperty.CheckLevelCanCatch(monsterEntity.GetEntity<MonsterEntity>().data.level);
	}

	protected int GetCanCatchMonsterCount()
	{
		return m_CanCatchMonsterList.Count;
	}

	protected void SortSelectMonster()
	{
		m_SelectMonsterList.Clear();
		foreach (EntityHandle canCatchMonster in m_CanCatchMonsterList)
		{
			m_SelectMonsterList.Add(canCatchMonster);
		}
		m_SelectMonsterList.Sort((EntityHandle x, EntityHandle y) =>
		{
			float catchAngle = x.GetEntity<MonsterEntity>().data.catchProperty.catchAngle;
			float catchAngle2 = y.GetEntity<MonsterEntity>().data.catchProperty.catchAngle;
			return catchAngle.CompareTo(catchAngle2);
		});
		int num = TDGameTable.QueryInt(ConstType.PET_CATCH_VALID_ANGLE, 120);
		int num2 = -1;
		int num3 = -1;
		float num4 = float.MaxValue;
		float num5 = float.MaxValue;
		float num6 = float.MaxValue;
		float num7 = float.MaxValue;
		for (int num8 = 0; num8 < m_SelectMonsterList.Count; num8++)
		{
			MonsterData data = m_SelectMonsterList.get_Item(num8).GetEntity<MonsterEntity>().data;
			float catchDistance = data.catchProperty.catchDistance;
			if (catchDistance <= num4)
			{
				num4 = catchDistance;
				num3 = num8;
			}
			if (data.CatchType != MonsterData.ECatchType.Normal)
			{
				continue;
			}
			float num9 = FormatAngle(data.catchProperty.catchAngle);
			if (!(num9 > (float)num))
			{
				float hpPercent = data.aliveProperty.hpPercent;
				if (num2 < 0 || hpPercent < num5 || (hpPercent == num5 && num9 < num6) || (hpPercent == num5 && Mathf.Approximately(num9, num6) && catchDistance <= num7))
				{
					num2 = num8;
					num5 = hpPercent;
					num6 = num9;
					num7 = catchDistance;
				}
			}
		}
		if (num2 >= 0)
		{
			SetSelectIndex(num2);
		}
		else if (num3 >= 0)
		{
			SetSelectIndex(num3);
		}
		SetPetcatchMoveInputMode(EPetcatchMoveInputMode.KeyboardMove);
	}

	private void UpdateCatchAngle(MonsterData monsterData, KiBoBossData kiBoBossData)
	{
		RelativeTransform relativeTransform = ((monsterData != null) ? monsterData.transform : kiBoBossData.transform);
		HeroData heroData = (GetHeroEntity?.GetEntity<HeroEntity>())?.data;
		if (heroData != null && heroData.transform != null)
		{
			Vector3 normalized = CameraManager.mainCamera.transform.forward.toXZ().normalized;
			Vector3 normalized2 = (relativeTransform.position - heroData.transform.position).toXZ().normalized;
			float catchAngle = Vector3.SignedAngle(normalized, normalized2, Vector3.up);
			monsterData?.catchProperty.SetCatchAngle(catchAngle);
			kiBoBossData?.catchProperty.SetCatchAngle(catchAngle);
		}
	}

	private bool CheckMonsterIsBreakCatch(EntityHandle monsterEntity)
	{
		return m_BreakCatchMonsterList.Contains(monsterEntity);
	}

	private bool IsCanCatchMonster(EntityHandle monsterEntity)
	{
		return m_CanCatchMonsterSet.Contains(monsterEntity);
	}

	private void RemoveInvalidCanCatchMonsters()
	{
		for (int num = m_CanCatchMonsterList.Count - 1; num >= 0; num--)
		{
			EntityHandle entityHandle = m_CanCatchMonsterList.get_Item(num);
			if (entityHandle == null || !entityHandle.IsValid())
			{
				m_CanCatchMonsterList.RemoveAt(num);
				if (entityHandle != null)
				{
					m_CanCatchMonsterSet.Remove(entityHandle);
				}
			}
		}
	}

	public void ResetVisibilitySweep()
	{
		m_SweepVisibleMonsters.Clear();
		m_SweepStarted = false;
		m_SweepCompleted = false;
		m_SweepLastYaw = 0f;
		m_SweepAccumulatedYaw = 0f;
		m_SweepLastFrame = -1;
	}

	private void UpdateSweepProgress()
	{
		if (m_SweepCompleted || m_SweepLastFrame == Time.frameCount)
		{
			return;
		}
		m_SweepLastFrame = Time.frameCount;
		Camera mainCamera = CameraManager.mainCamera;
		if (mainCamera == null)
		{
			return;
		}
		float y = mainCamera.transform.eulerAngles.y;
		if (!m_SweepStarted)
		{
			m_SweepStarted = true;
			m_SweepLastYaw = y;
			return;
		}
		float num = Mathf.Abs(Mathf.DeltaAngle(m_SweepLastYaw, y));
		m_SweepAccumulatedYaw += num;
		m_SweepLastYaw = y;
		if (m_SweepAccumulatedYaw >= 360f)
		{
			m_SweepCompleted = true;
		}
	}

	public void SweepEvaluateNewMonsters()
	{
		if (m_SweepCompleted)
		{
			return;
		}
		UpdateSweepProgress();
		foreach (EntityHandle allMonster in EntityManager.GetAllMonsters())
		{
			if (!m_CanCatchMonsterSet.Contains(allMonster) && AzurWorld.visbleMgr.IsEntityVisible(allMonster))
			{
				CanMonsterBeCatch(allMonster);
			}
		}
	}

	private bool CheckMonsterIsBackHome(EntityHandle monsterEntityHandle)
	{
		if (monsterEntityHandle.entity.data.gameplayTagContainer.HasTag("Monster.LosePatience") || monsterEntityHandle.entity.data.gameplayTagContainer.HasTag("Monster.BackHome"))
		{
			return monsterEntityHandle.entity.data.gameplayTagContainer.HasTag("Monster.BackHomeDissove");
		}
		return false;
	}

	private void RefreshKiBoBossInfo()
	{
		EntityHandle getKiBoBossEntityHandle = GetKiBoBossEntityHandle;
		KiBoBossEntity kiBoBossEntity = getKiBoBossEntityHandle?.GetEntity<KiBoBossEntity>();
		if (kiBoBossEntity == null || !kiBoBossEntity.IsValid())
		{
			MJLog.LogError("奇波捕获[流程控制]: 当前主控角色id  {0}, 初始化巢穴Boss失败, 巢穴Boss Entity丢失, 请检查!", GetHeroData?.entityId, ELogModule.PetCatch);
			return;
		}
		if (kiBoBossEntity.data == null)
		{
			MJLog.LogError("奇波捕获[流程控制]: 当前主控角色id  {0}, 初始化巢穴Boss失败, 巢穴BossEntity的data为空, 请检查!", GetHeroData?.entityId, ELogModule.PetCatch);
			return;
		}
		NotifyCatchMonsterCount(getKiBoBossEntityHandle, 1);
		SetPasueKiboBossAi();
		SetEntityEffectVisible(getKiBoBossEntityHandle, isHide: true);
	}

	private void SetPasueKiboBossAi()
	{
		GetKiBoBossEntityHandle?.GetEntity<KiBoBossEntity>()?.ai?.StopGraph();
	}

	public void InitOtherHeroEntity()
	{
		if (m_OtherHeroHandleList == null)
		{
			m_OtherHeroHandleList = new List<EntityHandle>();
		}
		else
		{
			m_OtherHeroHandleList.Clear();
		}
		if (m_AllHeroCatchStateDict == null)
		{
			m_AllHeroCatchStateDict = new Dictionary<int, bool>();
		}
		else
		{
			m_AllHeroCatchStateDict.Clear();
		}
		HashSet<int> hashSet = new HashSet<int>();
		m_AllHeroCatchStateDict.set_Item(GetHeroData.entityId, false);
		hashSet.Add(GetHeroData.entityId);
		List<long> playerIdList = AzurCollectionPool<List<long>, long>.Get();
		if (PlayerUnitHelper.GetPlayerTeamHero(ref playerIdList))
		{
			for (int i = 0; i < playerIdList.Count; i++)
			{
				EntityHandle aliveEntityByUUID = EntityManager.GetAliveEntityByUUID(PlayerHelper.GetInternalData(playerIdList.get_Item(i)).heroGuid);
				if (aliveEntityByUUID != null)
				{
					int entityId = aliveEntityByUUID.entity.data.entityId;
					if (hashSet.Add(entityId))
					{
						m_OtherHeroHandleList.Add(aliveEntityByUUID);
						m_AllHeroCatchStateDict.set_Item(entityId, false);
					}
				}
			}
		}
		List<int> npcHeroIdList = AzurWorld.NestCoopKiboDuelMgr.GetNpcHeroIdList();
		if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.NestCoop_PVE && npcHeroIdList.Count > 0)
		{
			for (int j = 0; j < npcHeroIdList.Count; j++)
			{
				EntityHandle entity = EntityManager.GetEntity(npcHeroIdList.get_Item(j));
				if (entity == null)
				{
					continue;
				}
				KiBoAIFriendEntity entity2 = entity.GetEntity<KiBoAIFriendEntity>();
				if (entity2 != null && entity2.IsValid())
				{
					int entityId2 = entity.entity.data.entityId;
					if (hashSet.Add(entityId2))
					{
						entity2.PauseAI();
						m_OtherHeroHandleList.Add(entity);
						m_AllHeroCatchStateDict.set_Item(entityId2, false);
					}
				}
			}
		}
		m_AllHeroHandleList = new List<EntityHandle> { null, GetHeroEntity, null };
		for (int k = 0; k < m_OtherHeroHandleList.Count; k++)
		{
			int index = ((k != 0) ? 2 : 0);
			m_AllHeroHandleList.set_Item(index, m_OtherHeroHandleList.get_Item(k));
		}
	}

	private void InitOtherHeroPetCatchData()
	{
		m_OtherHeroInfoDict = new Dictionary<int, MultipleRobotPetcatchInfo>();
		foreach (EntityHandle otherHeroHandle in m_OtherHeroHandleList)
		{
			if (otherHeroHandle != null && otherHeroHandle.IsValid())
			{
				int entityId = otherHeroHandle.entity.data.entityId;
				MultipleRobotPetcatchInfo value = new MultipleRobotPetcatchInfo
				{
					randIntervalTime = GetRandIntervalTime(),
					isNpcRobot = CheckIsNpcHero(entityId)
				};
				m_OtherHeroInfoDict.TryAdd(entityId, value);
			}
		}
	}

	private void ExecuteRobotBehavior(float deltaTime)
	{
		if (m_OtherHeroInfoDict == null)
		{
			return;
		}
		foreach (KeyValuePair<int, MultipleRobotPetcatchInfo> item in m_OtherHeroInfoDict)
		{
			MultipleRobotPetcatchInfo value = item.Value;
			int key = item.Key;
			if (!value.isCatching && !value.isFinish && value.isNpcRobot)
			{
				if (value.catchInterval >= value.randIntervalTime)
				{
					MultipleRobotTriggerPetCatch(key);
				}
				else
				{
					m_OtherHeroInfoDict.get_Item(item.Key).catchInterval += deltaTime;
				}
			}
		}
	}

	private void MultipleRobotTriggerPetCatch(int heroId)
	{
		m_OtherHeroInfoDict.get_Item(heroId).isCatching = true;
		float randRate = GetNpcCatchRate(heroId, out var catchBollType);
		bool catchIsSucc = randRate > 0.7f;
		UpdateOtherHeroPerformance(heroId, catchBollType, isCatch: true);
		NotifyMultipleRobotPetCatch(heroId);
		m_OtherHeroInfoDict.get_Item(heroId).curBollType = catchBollType;
		int item = AzurWorld.Instance.worldTimer.Once((float d) =>
		{
			if (m_OtherHeroInfoDict != null)
			{
				UpdateOtherHeroPerformance(heroId, catchBollType, isCatch: false);
				MultipleReceivePetCatch(catchIsSucc, randRate, heroId, (uint)catchBollType, isNpcEntity: true);
				if (m_OtherHeroInfoDict.TryGetValue(heroId, out var value))
				{
					value.catchInterval = 0f;
					value.isCatching = false;
					value.randIntervalTime = GetRandIntervalTime();
					value.isFinish = catchIsSucc;
					value.curBollType = 0;
				}
			}
		}, 3f);
		m_TimerIds.Add(item);
	}

	private float GetRandIntervalTime()
	{
		IReadOnlyList<int> readOnlyList = TDGameTable.QueryList(ConstType.NESTCOOP_STARLINK_NPC_WAITTIME);
		return UnityEngine.Random.Range(readOnlyList.get_Item(0), readOnlyList.get_Item(1));
	}

	private float GetNpcCatchRate(int heroId, out int catchBallType)
	{
		GetNpcHeroInfo(heroId, out var _, out var npcConfigId);
		catchBallType = GetRandomKey(TDBaseTable<TDNestcoopNpcTable, TDNestcoopNpc, int>.GetData((int)npcConfigId).starlinkCardParam);
		TDPetCatchitem petCatchitem = TDPetCatchitemTable.GetPetCatchitem(catchBallType);
		return GetKiBoBossData.catchProperty.GetCatchSucessPer(petCatchitem, GetKiBoBossData, 0) / 100f;
	}

	private int GetRandomKey(Dictionary<int, int> probabilityDict)
	{
		if (probabilityDict == null || probabilityDict.Count == 0)
		{
			return -1;
		}
		float num = UnityEngine.Random.Range(0f, 1f);
		float num2 = 0f;
		foreach (KeyValuePair<int, int> item in probabilityDict)
		{
			num2 += (float)item.Value / 100f;
			if (num <= num2)
			{
				return item.Key;
			}
		}
		using (Dictionary<int, int>.KeyCollection.Enumerator enumerator2 = probabilityDict.Keys.GetEnumerator())
		{
			if (enumerator2.MoveNext())
			{
				return enumerator2.Current;
			}
		}
		return 1;
	}

	private bool CheckOtherHeroInfoValid(int heroId)
	{
		if (m_OtherHeroInfoDict == null)
		{
			return false;
		}
		if (!m_OtherHeroInfoDict.ContainsKey(heroId))
		{
			return false;
		}
		return true;
	}

	private void TriggerOtherHeroCatchLine(int heroId, bool catchIsSucc, int catchBollType = 1)
	{
		if (!CheckOtherHeroInfoValid(heroId))
		{
			return;
		}
		m_OtherHeroInfoDict.get_Item(heroId).isCatching = true;
		m_OtherHeroInfoDict.get_Item(heroId).isFinish = catchIsSucc;
		m_OtherHeroInfoDict.get_Item(heroId).curBollType = catchBollType;
		UpdateOtherHeroPerformance(heroId, catchBollType, isCatch: true);
		int item = AzurWorld.Instance.worldTimer.Once((float d) =>
		{
			if (CheckOtherHeroInfoValid(heroId))
			{
				UpdateOtherHeroPerformance(heroId, catchBollType, isCatch: false);
				m_OtherHeroInfoDict.get_Item(heroId).isCatching = false;
				m_OtherHeroInfoDict.get_Item(heroId).curBollType = 0;
			}
		}, 3f);
		m_TimerIds.Add(item);
	}

	private void ResetMultipleCatchData(bool isStopUpdate = true, bool isResetMonsterData = true)
	{
		if (!m_IsResetMultipleCatchData)
		{
			if (isResetMonsterData)
			{
				ResetMonsterData();
			}
			if (m_OtherHeroHandleList != null)
			{
				m_OtherHeroHandleList.Clear();
				m_OtherHeroHandleList = null;
			}
			if (m_AllHeroHandleList != null)
			{
				m_AllHeroHandleList.Clear();
				m_AllHeroHandleList = null;
			}
			if (m_AllHeroCatchStateDict != null)
			{
				m_AllHeroCatchStateDict.Clear();
				m_AllHeroCatchStateDict = null;
			}
			if (m_OtherHeroInfoDict != null)
			{
				m_OtherHeroInfoDict.Clear();
				m_OtherHeroInfoDict = null;
			}
			RemoveHeroPetKibo();
			m_MultipleHeroCatchSuccKiboHandle = null;
			m_IsStartFullReconnect = false;
			ResetMultipleCatchLineData();
			if (isStopUpdate)
			{
				ClearTimer();
				DispaseUpdate();
			}
			m_IsResetMultipleCatchData = true;
		}
	}

	private bool CheckMultipleHeroIsCatchSuccess(int heroId)
	{
		m_AllHeroCatchStateDict.TryGetValue(heroId, out var value);
		return value;
	}

	private bool CheckMultipleAllHeroIsCatchSuccess()
	{
		if (m_AllHeroCatchStateDict == null)
		{
			return false;
		}
		bool result = true;
		foreach (KeyValuePair<int, bool> item in m_AllHeroCatchStateDict)
		{
			if (!item.Value)
			{
				result = false;
				break;
			}
		}
		return result;
	}

	private bool CheckIsNpcHero(int heroId)
	{
		return EntityManager.GetEntity(heroId).GetEntity<KiBoAIFriendEntity>() != null;
	}

	private bool CheckIsRealHero(int heroId)
	{
		HeroEntity entity = EntityManager.GetEntity(heroId).GetEntity<HeroEntity>();
		if (entity != null)
		{
			return !entity.data.isMainControl;
		}
		return false;
	}

	private void SetOtherHeroVisiable(bool isShow, bool isSettlement = false)
	{
		if (m_OtherHeroHandleList == null)
		{
			return;
		}
		foreach (EntityHandle otherHeroHandle in m_OtherHeroHandleList)
		{
			if (otherHeroHandle.entity != null && otherHeroHandle.entity.data != null)
			{
				int entityId = otherHeroHandle.entity.data.entityId;
				if (!isShow)
				{
					UpdateOtherHeroPerformance(entityId, -1, isCatch: false);
				}
				AzurWorld.visbleMgr.SetEntityVisibleForPetCatchRender(isShow, entityId);
			}
		}
		if (isSettlement)
		{
			AzurWorld.visbleMgr.SetEntityVisible(isShow, GetKiBoBossData.entityId, EEntityHideSource.PetCatchHide);
		}
	}

	private bool IsHasNpcHero()
	{
		bool result = false;
		foreach (EntityHandle otherHeroHandle in m_OtherHeroHandleList)
		{
			int entityId = otherHeroHandle.entity.data.entityId;
			if (CheckIsNpcHero(entityId))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	private bool IsHasNpcHeroData()
	{
		Dictionary<int, MultipleRobotPetcatchInfo> otherHeroInfoDict = m_OtherHeroInfoDict;
		if (otherHeroInfoDict != null)
		{
			return otherHeroInfoDict.Count > 0;
		}
		return false;
	}

	private int GetHeroCount()
	{
		int num = 0;
		foreach (EntityHandle allHeroHandle in m_AllHeroHandleList)
		{
			if (allHeroHandle != null)
			{
				num++;
			}
		}
		return num;
	}

	private int GetNpcHeroCfgId(int npcHeroId)
	{
		int result = 0;
		foreach (EntityHandle otherHeroHandle in m_OtherHeroHandleList)
		{
			int entityId = otherHeroHandle.entity.data.entityId;
			if (npcHeroId == entityId)
			{
				result = otherHeroHandle.GetEntity<KiBoAIFriendEntity>().data.nestCoopNpcId;
				break;
			}
		}
		return result;
	}

	private ulong GetNpcHeroEntityGuid(int npcHeroId)
	{
		ulong result = 0uL;
		foreach (EntityHandle otherHeroHandle in m_OtherHeroHandleList)
		{
			int entityId = otherHeroHandle.entity.data.entityId;
			if (npcHeroId == entityId)
			{
				result = otherHeroHandle.GetEntity<KiBoAIFriendEntity>().data.source_pet_guid;
				break;
			}
		}
		return result;
	}

	private int GetCurStandHeroOrderIndex(int heroId)
	{
		int result = -1;
		if (heroId == GetHeroData.entityId)
		{
			result = 1;
		}
		else
		{
			for (int i = 0; i < m_OtherHeroHandleList.Count; i++)
			{
				if (m_OtherHeroHandleList.get_Item(i).entity.data.entityId == heroId)
				{
					result = i + 2;
					break;
				}
			}
		}
		return result;
	}

	private void GetNpcHeroInfo(int heroId, out ulong npcGuid, out uint npcConfigId)
	{
		ulong num = (ulong)GetNpcHeroCfgId(heroId);
		npcGuid = 0uL;
		npcConfigId = 0u;
		foreach (KeyValuePair<ulong, CNestCoopNpcInfo> item in StoreManager.GetStore<KiBoDuelStore>().GetAllNestNpcInfo())
		{
			if (item.Value.npc_id == num)
			{
				npcGuid = item.Value.npc_guid;
				npcConfigId = item.Value.npc_id;
				break;
			}
		}
	}

	public bool CheckMultipleMainHeroCatchSucc()
	{
		if (IsSinglePetCatch())
		{
			return false;
		}
		int entityId = GetHeroData.entityId;
		return CheckMultipleHeroIsCatchSuccess(entityId);
	}

	public void SetAllNpcHeroCatchSucc()
	{
		if (m_OtherHeroInfoDict == null)
		{
			return;
		}
		foreach (int key in m_OtherHeroInfoDict.Keys)
		{
			if (CheckIsNpcHero(key))
			{
				MultipleReceivePetCatch(success: true, 0.8f, key, 1u, isNpcEntity: true);
			}
		}
	}

	private NestSettlementEndData GetEndSettlementByPlayerId(ulong playerId, int heroId = -1)
	{
		MultiNestExternalData multiTeamExternalData = AzurWorld.MultiTeamMgr.GetMultiTeamExternalData<MultiNestExternalData>();
		if (multiTeamExternalData == null)
		{
			return null;
		}
		NestSettlementEndData data = ClassManager.Get<NestSettlementEndData>();
		if (!multiTeamExternalData.TryGetEndSettlement(playerId, ref data) || data == null || data.petData == null)
		{
			return null;
		}
		return data;
	}

	private EntityHandle GetPlayerCurHeroEntity(long playerId)
	{
		OtherPlayerData otherPlayerData = AzurWorld.playerMgr.GetOtherPlayerData((uint)playerId);
		if (otherPlayerData == null)
		{
			return null;
		}
		return EntityManager.GetAliveEntity(otherPlayerData.mainControlEntityId);
	}

	private void InitMultipleCatchLine()
	{
		m_MultipleCatchLineDict = new Dictionary<int, uint>();
		m_MultipleCatchBallEffectToOtherHero = new Dictionary<int, EffectPool.EffectHandleRef>();
		m_MultipleCatchBallEffectRootDict = new Dictionary<int, GameObject>();
		m_MultipleCatchLeftHandTransDict = new Dictionary<int, Transform>();
		m_PetCatchLineRenderComponetDict = new Dictionary<uint, PetCatchLineRenderComponet>();
		foreach (EntityHandle otherHeroHandle in m_OtherHeroHandleList)
		{
			int entityId = otherHeroHandle.entity.data.entityId;
			uint value = PrefabManager.Instance.InstantiateAsync("Assets/ResourcesAssets/Effect/Timeline/Zhuachong2/pre_zhuachong_line.prefab", EAssetOperationModule.PetCatch, OnInstantiateCatchLineComplete, AzurWorld.Instance.GetWorldNode("[Node-Item]"));
			EntityHandle entity = EntityManager.GetEntity(entityId);
			Transform rawTransform = entity.GetEntity<AliveEntity>().transform.GetRawTransform();
			GameObject gameObject = new GameObject($"BollEffect-{entityId}");
			gameObject.transform.SetParent(rawTransform);
			m_MultipleCatchBallEffectRootDict.Add(entityId, gameObject);
			m_MultipleCatchLeftHandTransDict.Add(entityId, entity.GetEntity<AliveEntity>().model.GetTransform("LeftHand"));
			m_MultipleCatchLineDict.Add(entityId, value);
		}
	}

	private void OnInstantiateCatchLineComplete(uint instanceId, GameObject lineGo)
	{
		PetCatchLineRenderComponet component = lineGo.GetComponent<PetCatchLineRenderComponet>();
		foreach (KeyValuePair<int, uint> item in m_MultipleCatchLineDict)
		{
			if (item.Value == instanceId)
			{
				int key = item.Key;
				m_MultipleCatchLeftHandTransDict.TryGetValue(key, out var value);
				IModel model = GetKiBoBossEntityHandle.GetEntity<AliveEntity>().model;
				int lineEffectHeight = TDGameTable.QueryInt(ConstType.NESTCOOP_STARLINK_EFFECT_HEIGHT);
				component.ChangeTarget(value, model.GetTransform("Body"), 100f, lineEffectHeight);
			}
		}
		component.Hide();
		m_PetCatchLineRenderComponetDict.Add(instanceId, component);
	}

	private void UpdateOtherHeroCatchEffect()
	{
		if (m_OtherHeroInfoDict == null)
		{
			return;
		}
		foreach (KeyValuePair<int, MultipleRobotPetcatchInfo> item in m_OtherHeroInfoDict)
		{
			int key = item.Key;
			if (item.Value.isCatching)
			{
				UpdateOtherHeroCatchLineState(key);
				UpdateOtherHeroCatchBallEffect(key);
			}
		}
	}

	private void UpdateOtherHeroCatchLineState(int heroId)
	{
		if (m_MultipleCatchLineDict.TryGetValue(heroId, out var value) && m_PetCatchLineRenderComponetDict.TryGetValue(value, out var value2))
		{
			value2.Update();
		}
	}

	private void UpdateOtherHeroCatchBallEffect(int heroId)
	{
		if (m_MultipleCatchBallEffectRootDict != null && m_MultipleCatchLeftHandTransDict != null)
		{
			m_MultipleCatchBallEffectRootDict.TryGetValue(heroId, out var value);
			m_MultipleCatchLeftHandTransDict.TryGetValue(heroId, out var value2);
			if (value != null && value2 != null)
			{
				value.transform.position = value2.TransformPoint(Vector3.zero);
			}
		}
	}

	private void RestoreOtherHeroCatchLineVisiable()
	{
		if (m_OtherHeroInfoDict == null)
		{
			return;
		}
		foreach (KeyValuePair<int, MultipleRobotPetcatchInfo> item in m_OtherHeroInfoDict)
		{
			int key = item.Key;
			MultipleRobotPetcatchInfo value = item.Value;
			if (value.isCatching && !value.isFinish)
			{
				UpdateOtherHeroPerformance(key, value.curBollType, isCatch: true);
			}
		}
	}

	private void RemoveBollEffect(int heroId)
	{
		if (m_MultipleCatchBallEffectToOtherHero.TryGetValue(heroId, out var value))
		{
			EffectManager.FreeEffectHandleRef(value, -1);
			m_MultipleCatchBallEffectToOtherHero.Remove(heroId);
		}
	}

	private void ResetMultipleCatchLineData()
	{
		m_IsEnterMultipleCatchState = false;
		m_IsCatchStepDownTimeExit = false;
		if (m_MultipleCatchLineDict == null)
		{
			return;
		}
		m_PetCatchLineRenderComponetDict?.Clear();
		m_PetCatchLineRenderComponetDict = null;
		foreach (uint value in m_MultipleCatchLineDict.Values)
		{
			PrefabManager.Instance.Destroy(value);
		}
		foreach (KeyValuePair<int, EffectPool.EffectHandleRef> item in m_MultipleCatchBallEffectToOtherHero)
		{
			EffectManager.FreeEffectHandleRef(item.Value, -1);
		}
		m_MultipleCatchBallEffectToOtherHero.Clear();
		m_MultipleCatchBallEffectToOtherHero = null;
		foreach (KeyValuePair<int, GameObject> item2 in m_MultipleCatchBallEffectRootDict)
		{
			if (item2.Value != null)
			{
				UnityEngine.Object.DestroyImmediate(item2.Value);
			}
		}
		m_MultipleCatchBallEffectRootDict.Clear();
		m_MultipleCatchBallEffectRootDict = null;
		m_MultipleCatchLeftHandTransDict.Clear();
		m_MultipleCatchLeftHandTransDict = null;
		m_MultipleCatchLineDict.Clear();
		m_MultipleCatchLineDict = null;
	}

	public void SetOtherHeroCatchLine(int heroId, bool isShow)
	{
		if (m_MultipleCatchLineDict.TryGetValue(heroId, out var value) && m_PetCatchLineRenderComponetDict.TryGetValue(value, out var value2) && !(value2 == null))
		{
			if (isShow)
			{
				value2.Show();
			}
			else
			{
				value2.Hide();
			}
		}
	}

	private void SetOtherHeroBollEffect(int heroId, int bollType, bool isShow)
	{
		if (m_MultipleCatchBallEffectToOtherHero == null)
		{
			return;
		}
		RemoveBollEffect(heroId);
		if (!isShow || CheckHeroIsCatchState())
		{
			return;
		}
		bollType = ((bollType < 1) ? 1 : bollType);
		string effectPath = string.Format("{0}{1}.prefab", "Assets/ResourcesAssets/Effect/Timeline/Zhuachong2/pre_card_L", bollType);
		int item = AzurWorld.Instance.worldTimer.Once((float dt) =>
		{
			EffectPool.EffectHandleRef effectHandleRef = EffectManager.GetEffectHandleRef(effectPath, isAsync: false, (IEffect go, EffectPool.EffectHandleRef effectHandleRef2) =>
			{
				EntityHandle entity = EntityManager.GetEntity(heroId);
				effectHandleRef2.effectHandle.RegisterBindEntityHandle(entity);
				m_MultipleCatchBallEffectRootDict.TryGetValue(heroId, out var value);
				go.transform.SetParent(value?.transform);
				go.transform.localPosition = Vector3.zero;
				go.transform.localRotation = Quaternion.identity;
				go.Play();
			});
			m_MultipleCatchBallEffectToOtherHero.Add(heroId, effectHandleRef);
		}, 0.3f);
		m_TimerIds.Add(item);
	}

	private void SetOtherHeroActionState(int heroId, bool isCatch)
	{
		EntityHandle entity = EntityManager.GetEntity(heroId);
		string stateName = (isCatch ? "CatchLoop" : "CatchOver");
		entity?.entity?.data?.animator?.CrossFade(stateName, 0.25f);
	}

	private void UpdateOtherHeroPerformance(int heroId, int bollType, bool isCatch, bool isPlayAction = true)
	{
		if (m_OtherHeroInfoDict == null)
		{
			return;
		}
		m_OtherHeroInfoDict.TryGetValue(heroId, out var value);
		if (value == null)
		{
			return;
		}
		value.mainHeroIsCatching = CheckHeroIsCatching();
		if (value.mainHeroIsCatching)
		{
			return;
		}
		SetOtherHeroCatchLine(heroId, isCatch);
		SetOtherHeroBollEffect(heroId, bollType, isCatch);
		if (isPlayAction && bollType != -1)
		{
			SetOtherHeroActionState(heroId, isCatch);
		}
		if (!isCatch)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < m_OtherHeroHandleList.Count; i++)
		{
			EntityHandle entityHandle = m_OtherHeroHandleList.get_Item(i);
			if (entityHandle != null && entityHandle.IsValid() && entityHandle.entity.data.entityId == heroId)
			{
				flag = i == 0;
				break;
			}
		}
		if (flag)
		{
			GameAudioManager.PlaySound("Play_SFX_System_UI_Nest_Line_Left");
		}
		else
		{
			GameAudioManager.PlaySound("Play_SFX_System_UI_Nest_Line_Right");
		}
	}

	private void LoadCatchSuccessKiBo(int heroId, long playerId)
	{
		EntityHandle entityHandle;
		if (CheckIsNpcHero(heroId))
		{
			playerId = GetNpcHeroCfgId(heroId);
			GetNpcHeroInfo(heroId, out var npcGuid, out var _);
			entityHandle = EntityManager.GetAliveEntityByUUID(npcGuid);
		}
		else
		{
			entityHandle = EntityManager.GetEntity(heroId);
		}
		if (entityHandle != null)
		{
			NestSettlementEndData endSettlementByPlayerId = GetEndSettlementByPlayerId((ulong)playerId, heroId);
			if (endSettlementByPlayerId != null)
			{
				TDBaseTable<TDPetTable, TDPet, int>.GetData(endSettlementByPlayerId.petData.configId);
				CreatePlayerPet(playerId, heroId, endSettlementByPlayerId.petData, entityHandle.entity.transform.position, entityHandle.entity.transform.rotation);
			}
		}
	}

	public static EntityManager.CreatePetData GetPetCreateDataByGuid(Lens.Gameplay.UI.PetData petData, Vector3 position, Quaternion rotation)
	{
		EntityManager.CreatePetData result = new EntityManager.CreatePetData
		{
			uid = petData.guid,
			configID = petData.configId,
			position = position,
			rotation = rotation,
			mounted = false,
			petData = new InjectData.PetData(),
			onlineMode = AzurWorld.Instance.OnlineMode
		};
		MyPlayerHelper.GetInjectPetData(result.petData, petData);
		return result;
	}

	public void CreatePlayerPet(long playerId, int heroId, Lens.Gameplay.UI.PetData petData, Vector3 pos, Quaternion rotation)
	{
		EntityManager.CreatePetData petCreateDataByGuid = GetPetCreateDataByGuid(petData, pos, rotation);
		petCreateDataByGuid.playerNetworkState = EPlayerNetworkState.RemoteControlled;
		petCreateDataByGuid.playerUid = playerId;
		petCreateDataByGuid.heroEntityId = heroId;
		EntityManager.CreatePetEntity(petCreateDataByGuid, OnPetCreate);
	}

	private void OnPetCreate(EntityHandle entityHandle)
	{
		int entityId = entityHandle.GetEntity<PetEntity>().data.heroEntity.entity.data.entityId;
		AzurWorld.Instance.SetEntityAttachToNode(entityHandle, "[World-OtherPlayerPetNode]");
		m_MultipleHeroCatchSuccKiboHandle = entityHandle;
		bool show = !m_IsEnterMultipleCatchState && !m_IsStartStarLinkEndTimeline && entityId != GetHeroData.entityId;
		AzurWorld.visbleMgr.SetEntityVisible(show, entityHandle.entity.data.entityId, EEntityHideSource.PetCatchHide);
	}

	private void RemoveHeroPetKibo()
	{
		if (m_MultipleHeroCatchSuccKiboHandle != null && m_MultipleHeroCatchSuccKiboHandle.IsValid())
		{
			PetEntity entity = m_MultipleHeroCatchSuccKiboHandle.GetEntity<PetEntity>();
			if (entity != null && entity.IsValid())
			{
				EntityManager.RemoveEntityWithEntityId(entity.data.entityId);
			}
		}
	}

	private void OnEvent_GuideEnd(BaseDriveArgs args)
	{
		InputManager.SetInputmap(EInputMapType.PetCatch, enableUI: true);
		DriveManager.RemoveDrive(EExternalDrive.DoGuideEnd, OnEvent_GuideEnd);
	}

	public void ReadLocalSave()
	{
		if (AzurWorld.playerMgr != null)
		{
			long num = AzurWorld.playerMgr.myPlayerId;
			string key = $"{num}_LastUsedPetCatchBallId";
			m_CatchBallId = (uint)PlayerPrefsUtility.GetInt(key, 0, forceNoEncrypt: true);
			CatchBallType = PetCatchManager.GetBallTypeByItemId(m_CatchBallId);
		}
	}

	private void OnEvent_CutWorldStart(EGameFlowEvent id, VarList args = null)
	{
		if (IsSinglePetCatch())
		{
			ExitPetCatch();
		}
		else if (IsNestCoopPetCatch())
		{
			if (CheckIsCanExitPetCatch())
			{
				ExitMultiplePetCatch();
			}
			ExitMultiplePetCatchStep();
		}
	}

	private void StartFullReconnect(EGameConnectStatus id, VarList args)
	{
		if (IsNestCoopPetCatch())
		{
			if (GetKiBoBossData != null)
			{
				GetKiBoBossData.SetCorpseTime(0f);
			}
			m_IsStartFullReconnect = true;
		}
	}

	private void FullReconnected(EGameConnectStatus id, VarList args)
	{
		if (m_FractalPetCatch && IsSinglePetCatch())
		{
			m_FractalPetCatch = false;
			ExitPetCatch();
		}
		else if (IsNestCoopPetCatch() && (GetHeroCatchProperty?.heroCatchState ?? HeroCatchState.None) <= HeroCatchState.CatchSend)
		{
			ExitMultiplePetCatch();
		}
	}

	private void StartSimpleReconnect(EGameConnectStatus id, VarList args)
	{
		m_IsStartSimpleReconnect = true;
	}

	private void SimpleReconnected(EGameConnectStatus id, VarList args)
	{
		m_IsStartSimpleReconnect = false;
	}

	private void OnProto9103WmctSpecialFire(EWorldEvent et, VarList data)
	{
		if (IsNestCoopPetCatch())
		{
			return;
		}
		HeroCatchProperty getHeroCatchProperty = GetHeroCatchProperty;
		if (getHeroCatchProperty != null && getHeroCatchProperty.heroCatchState > HeroCatchState.Catching)
		{
			return;
		}
		bool flag = false;
		if (!BattleRelationUtil.IsInBattle(GetHeroEntity))
		{
			flag = true;
		}
		else
		{
			foreach (EntityHandle canCatchMonster in m_CanCatchMonsterList)
			{
				if (!BattleRelationUtil.IsInBattle(canCatchMonster))
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			WorldAdapter.ShowFlyMsg("notice_the_next_day", isWordsKey: true);
			ExitPetCatch();
		}
	}

	private void OnEntityBirth(EntityHandle entity)
	{
		if (entity.entity is ItemEntity itemEntity && itemEntity.data.owner?.entity.data?.entityId == GetHeroData.entityId)
		{
			itemEntity.SetObjActive(active: false, EntityVisibleData.EEntityVisibleSourceType.MonsterCatch, EEffectHiddenType.AllHidden);
		}
		else if (entity.entity is MonsterEntity monsterEntity)
		{
			monsterEntity.SetObjActive(active: false, EntityVisibleData.EEntityVisibleSourceType.MonsterCatch, EEffectHiddenType.AllHidden);
		}
		else
		{
			TriggerEntityEffectVisible(entity, isVisible: false);
		}
	}

	private void MultiplePetCatchOtherHeroCreate(EWorldEvent id, VarList args)
	{
		int num = args.GetInt(0);
		bool flag = true;
		foreach (EntityHandle allHeroHandle in m_AllHeroHandleList)
		{
			if (allHeroHandle != null && allHeroHandle.IsValid() && allHeroHandle.entity.data.entityId == num)
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			m_IsResetMultipleCatchData = false;
			ResetMultipleCatchData(isStopUpdate: false, isResetMonsterData: false);
			InitOtherHeroEntity();
			InitMultipleCatchLine();
			InitOtherHeroPetCatchData();
			SetOtherHeroVisiable(isShow: false);
			AzurWorld.NestCoopKiboDuelMgr.UpdateStarLinkTimelineHero(m_AllHeroHandleList, GetKiBoBossEntityHandle);
		}
	}

	public void RefreshReconnect()
	{
		m_IsResetMultipleCatchData = false;
		ResetMultipleCatchData();
		InitOtherHeroEntity();
		RefreshKiBoBossInfo();
		InitMultipleCatchLine();
		InitOtherHeroPetCatchData();
		AzurWorld.NestCoopKiboDuelMgr.UpdateStarLinkTimelineHero(m_AllHeroHandleList, GetKiBoBossEntityHandle);
		if (AzurWorld.NestCoopMgr.CurrentPhaseType == ENestCoopPhaseType.Battle)
		{
			AzurWorld.NestCoopKiboDuelMgr.BindHeroRangeEffect(EntityManager.ControllingHeroEntity);
		}
		m_IsEnterMultipleCatchState = false;
		m_IsStartFullReconnect = false;
		StartUpdate();
	}

	private void OnPetcatchListenEvent(bool isRemove = false)
	{
		DriveManager.RemoveDrive(EExternalDrive.DoGuideEnd, OnEvent_GuideEnd);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.CutWorldStart, OnEvent_CutWorldStart);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.MultiplePetCatchOtherHeroCreate, MultiplePetCatchOtherHeroCreate);
		NetManager.UnregisterGameConnectEvent(EGameConnectStatus.FullReconnected, FullReconnected);
		NetManager.UnregisterGameConnectEvent(EGameConnectStatus.StartFullReconnect, StartFullReconnect);
		NetManager.UnregisterGameConnectEvent(EGameConnectStatus.StartSimpleReconnect, StartSimpleReconnect);
		NetManager.UnregisterGameConnectEvent(EGameConnectStatus.SimpleReconnected, SimpleReconnected);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnProto9103WmctSpecialFire, OnProto9103WmctSpecialFire);
		m_IsStartSimpleReconnect = false;
		if (!isRemove)
		{
			DriveManager.AddDrive(EExternalDrive.DoGuideEnd, OnEvent_GuideEnd);
			GameFlow.flowEvent.Listen(EGameFlowEvent.CutWorldStart, OnEvent_CutWorldStart);
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.MultiplePetCatchOtherHeroCreate, MultiplePetCatchOtherHeroCreate);
			NetManager.RegisterGameConnectEvent(EGameConnectStatus.FullReconnected, FullReconnected);
			NetManager.RegisterGameConnectEvent(EGameConnectStatus.StartFullReconnect, StartFullReconnect);
			NetManager.RegisterGameConnectEvent(EGameConnectStatus.StartSimpleReconnect, StartSimpleReconnect);
			NetManager.RegisterGameConnectEvent(EGameConnectStatus.SimpleReconnected, SimpleReconnected);
			EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.OnProto9103WmctSpecialFire, OnProto9103WmctSpecialFire);
		}
	}

	public bool IsSinglePetCatch()
	{
		return m_CurPetCatchOperType == EPetCatchOperType.Single;
	}

	public bool IsNestCoopPetCatch()
	{
		return m_CurPetCatchOperType == EPetCatchOperType.Multiple;
	}

	public EPetCatchOperType GetPetCatchOperType()
	{
		return m_CurPetCatchOperType;
	}

	public void TriggerHeroCatchChange(EPetCatchEventType catchEventType, EPetCatchTimelineEventType catchtTimelineEvent = EPetCatchTimelineEventType.None, bool catctResult = false, bool cameraLock = true, float randRate = -1f)
	{
		TriggerHeroCatchChange(catchEventType, new PetCatchEventContext(catchtTimelineEvent, catctResult, cameraLock, randRate));
	}

	public void TriggerHeroCatchChange(EPetCatchEventType catchEventType, PetCatchEventContext context)
	{
		TriggerCamera(catchEventType, context.timelineEventType, context.cameraLock);
		AzurWorld.PetCatchManagerMgr.TriggerPetCatchEventHandler(GetHeroEntity, catchEventType, context.timelineEventType);
		TriggerTimeLine(catchEventType, context.timelineEventType, context.catchResult);
	}

	public void SetFractalPetCatch(bool value)
	{
		m_FractalPetCatch = value;
	}

	public void SetBattleCatchBall(int ballType, uint ballId)
	{
		CatchBallType = ballType;
		m_CatchBallId = ballId;
		TriggerHeroCatchChange(EPetCatchEventType.Catch_SelectBallChange);
		if (AzurWorld.playerMgr != null)
		{
			long num = AzurWorld.playerMgr.myPlayerId;
			PlayerPrefsUtility.SetInt($"{num}_LastUsedPetCatchBallId", (int)ballId, forceNoEncrypt: true);
			PlayerPrefsUtility.Save();
		}
	}

	public void OnSelectMonsterStart()
	{
		PetCatchNoticeArgs petCatchNoticeArgs = ClassManager.Get<PetCatchNoticeArgs>();
		petCatchNoticeArgs.entityId = GetHeroData.entityId;
		petCatchNoticeArgs.catchCount = GetCanCatchMonsterCount();
		petCatchNoticeArgs.noticeType = "noticeSelectStart";
		GetMainPlayer.entity.DispatchUIEvent(EUIEventType.PetCatchNotice, petCatchNoticeArgs);
	}

	public void OnSelectMonsterEnd()
	{
		AddCoroutine(CoroutineManager.Start(OnSelectMonsterEndCoroutine()));
	}

	public void PressPetCatch(int key = 0)
	{
		if (m_CurPetCatchOperType == EPetCatchOperType.Single)
		{
			PetCatchNoticeArgs petCatchNoticeArgs = ClassManager.Get<PetCatchNoticeArgs>();
			petCatchNoticeArgs.entityId = key;
			petCatchNoticeArgs.noticeType = "noticeCatchPress";
			petCatchNoticeArgs.selectChangeDuration = m_changeSelectDuration;
			GetMainPlayer.entity.DispatchUIEvent(EUIEventType.PetCatchNotice, petCatchNoticeArgs);
		}
	}

	private void StartFrameTaskCreateMonsterSnapShot()
	{
		StopFrameTaskCreateMonsterSnapShot();
		m_SnapShotFrameTask = CoroutineManager.Start(FrameTaskCreateMonsterSnapShot());
	}

	private void StopFrameTaskCreateMonsterSnapShot(bool destroy = false)
	{
		if (m_SnapShotFrameTask != -1)
		{
			CoroutineManager.Stop(m_SnapShotFrameTask);
			m_SnapShotFrameTask = -1L;
		}
		if (!destroy)
		{
			return;
		}
		foreach (EntityHandle selectMonster in m_SelectMonsterList)
		{
			selectMonster?.entity?.Transmit(ETransmitType.PetCatchSnapShotDestroy, null);
		}
	}

	public bool IsFrameTaskPetCatchSnapShotDone()
	{
		return m_SnapShotFrameTask == -1;
	}

	public bool IsPlayerInPetCatchState()
	{
		HeroCatchState heroCatchState = GetHeroCatchProperty?.heroCatchState ?? HeroCatchState.None;
		if (heroCatchState > HeroCatchState.None)
		{
			return heroCatchState <= HeroCatchState.CatchStop;
		}
		return false;
	}

	public void CloseCatchResultUI()
	{
		TriggerHeroCatchChange(EPetCatchEventType.Catch_ResultUIClose);
	}

	public bool CheckInCatchPerform()
	{
		if (GetHeroCatchProperty != null && GetHeroCatchProperty.hasStartCatch)
		{
			return true;
		}
		return false;
	}

	public bool CheckStartCatchInputValid()
	{
		if (IsNestCoopPetCatch())
		{
			return true;
		}
		CheckSelectOnce();
		EntityHandle curCatchMonster = GetHeroData.catchProperty.curCatchMonster;
		if (curCatchMonster == null)
		{
			WorldAdapter.ShowFlyMsg("petcatch_monster_is_null", isWordsKey: true);
			return false;
		}
		if (!curCatchMonster.IsValid())
		{
			WorldAdapter.ShowFlyMsg("petcatch_monster_is_dead", isWordsKey: true);
			return false;
		}
		MonsterData.ECatchType selectedMonsterCatchableType = GetSelectedMonsterCatchableType(curCatchMonster);
		switch (selectedMonsterCatchableType)
		{
		case MonsterData.ECatchType.FierceMonster:
			WorldAdapter.ShowFlyMsg("notice_fierce_monster_can_not_catch", isWordsKey: true);
			return false;
		case MonsterData.ECatchType.StoryEnemy:
			WorldAdapter.ShowFlyMsg("notice_story_monster_can_not_catch", isWordsKey: true);
			return false;
		default:
			if (!AzurWorld.PetCatchManagerMgr.HasMythicalBeastPetCatchCount(selectedMonsterCatchableType))
			{
				WorldAdapter.ShowFlyMsg("notice_god_monster_can_not_catch", isWordsKey: true);
				return false;
			}
			if (SelectMonsterIsRage())
			{
				WorldAdapter.ShowFlyMsg("notice_pet_can_not_catch", isWordsKey: true);
				return false;
			}
			if (!LevelCanMatch(curCatchMonster))
			{
				WorldAdapter.ShowFlyMsg("petcatch_level_not_match", isWordsKey: true);
				return false;
			}
			return true;
		}
	}

	private void NoticeCountdownCatch()
	{
		if (GetMainPlayer.IsValid())
		{
			PetCatchNoticeArgs petCatchNoticeArgs = ClassManager.Get<PetCatchNoticeArgs>();
			petCatchNoticeArgs.entityId = GetHeroData.entityId;
			petCatchNoticeArgs.noticeType = "noticeMultipleCountdown";
			GetMainPlayer.entity.DispatchUIEvent(EUIEventType.PetCatchNotice, petCatchNoticeArgs);
		}
	}

	private void CloseLastStepPage()
	{
		UIManager.Close("pageSocialQuickRoulette");
		UIManager.Close("pagePetDuel");
	}

	public void NotifyEnterCatchState(List<CatchPetInfo> pets = null)
	{
		if (GetMainPlayer.IsValid())
		{
			PetCatchNoticeArgs petCatchNoticeArgs = ClassManager.Get<PetCatchNoticeArgs>();
			petCatchNoticeArgs.entityId = GetHeroData.entityId;
			if (IsSinglePetCatch())
			{
				AzurWorld.InteractMgr.SetAllWorldInteractUIVisible(visible: false, "petCatch");
				int canCatchMonsterCount = GetCanCatchMonsterCount();
				petCatchNoticeArgs.catchCount = ((pets != null) ? canCatchMonsterCount : 0);
				petCatchNoticeArgs.noticeType = "noticeEnterCatch";
			}
			else
			{
				petCatchNoticeArgs.catchCount = 1;
				petCatchNoticeArgs.noticeType = "noticeMultipleEnterCatch";
			}
			petCatchNoticeArgs.petInfos = pets;
			GetMainPlayer.entity.DispatchUIEvent(EUIEventType.PetCatchNotice, petCatchNoticeArgs);
		}
	}

	public void NotifyEnterMsgReceive(List<CatchPetInfo> pets = null)
	{
		if (GetMainPlayer.IsValid())
		{
			PetCatchNoticeArgs petCatchNoticeArgs = ClassManager.Get<PetCatchNoticeArgs>();
			petCatchNoticeArgs.entityId = GetHeroData.entityId;
			if (IsSinglePetCatch())
			{
				int canCatchMonsterCount = GetCanCatchMonsterCount();
				petCatchNoticeArgs.catchCount = ((pets != null) ? canCatchMonsterCount : 0);
				petCatchNoticeArgs.noticeType = "noticeCatchEnterMsgReceive";
			}
			else
			{
				petCatchNoticeArgs.catchCount = 1;
				petCatchNoticeArgs.noticeType = "noticeCatchEnterMsgReceive";
			}
			petCatchNoticeArgs.petInfos = pets;
			GetMainPlayer.entity.DispatchUIEvent(EUIEventType.PetCatchNotice, petCatchNoticeArgs);
		}
	}

	private void NoticeExitCatchState()
	{
		if (GetMainPlayer.IsValid())
		{
			PetCatchNoticeArgs petCatchNoticeArgs = ClassManager.Get<PetCatchNoticeArgs>();
			petCatchNoticeArgs.entityId = GetHeroData.entityId;
			if (IsSinglePetCatch())
			{
				AzurWorld.InteractMgr.SetAllWorldInteractUIVisible(visible: true, "petCatch");
				petCatchNoticeArgs.noticeType = "noticeExitCatch";
			}
			else
			{
				petCatchNoticeArgs.noticeType = "noticeMultipleExitCatch";
			}
			GetMainPlayer.entity.DispatchUIEvent(EUIEventType.PetCatchNotice, petCatchNoticeArgs);
		}
	}

	public void NotifyLuaSendPetCatch()
	{
		HeroCatchProperty getHeroCatchProperty = GetHeroCatchProperty;
		if (getHeroCatchProperty != null && getHeroCatchProperty.heroCatchState == HeroCatchState.Catching)
		{
			PetCatchNoticeArgs petCatchNoticeArgs = ClassManager.Get<PetCatchNoticeArgs>();
			petCatchNoticeArgs.entityId = GetHeroData.entityId;
			petCatchNoticeArgs.catchCount = GetCanCatchMonsterCount();
			petCatchNoticeArgs.noticeType = "noticeSendStartCatch";
			GetMainPlayer.entity.DispatchUIEvent(EUIEventType.PetCatchNotice, petCatchNoticeArgs);
			AzurWorld.WorldElapseMgr.SetGlobalTimeScale(0f, ETimePauseTypeFlag.CatchPet);
			GetHeroCatchProperty.SetStartCatchFlag(startCatch: true);
		}
	}

	public void NotifyMultipleRobotPetCatch(int heroEntityId)
	{
		PetCatchNoticeArgs petCatchNoticeArgs = ClassManager.Get<PetCatchNoticeArgs>();
		petCatchNoticeArgs.entityId = heroEntityId;
		petCatchNoticeArgs.noticeType = "noticeMultipleRobotSendStartCatch";
		GetMainPlayer.entity.DispatchUIEvent(EUIEventType.PetCatchNotice, petCatchNoticeArgs);
	}

	public void NotifyCatchIsSuccess(int heroEntityId, bool catchIsSucc, long playerId = -1L, uint boolType = 1u)
	{
		PetCatchNoticeArgs petCatchNoticeArgs = ClassManager.Get<PetCatchNoticeArgs>();
		petCatchNoticeArgs.entityId = heroEntityId;
		if (IsSinglePetCatch())
		{
			petCatchNoticeArgs.noticeType = "noticeCatchStart";
		}
		else
		{
			petCatchNoticeArgs.noticeType = "noticeMultipleCatchStart";
			if (CheckIsNpcHero(heroEntityId))
			{
				GetNpcHeroEntityGuid(heroEntityId);
				int npcHeroCfgId = GetNpcHeroCfgId(heroEntityId);
				Lens.Gameplay.UI.PetData petData = new Lens.Gameplay.UI.PetData(1uL);
				IReadOnlyDictionary<ulong, CNestCoopNpcInfo> allNestNpcInfo = StoreManager.GetStore<KiBoDuelStore>().GetAllNestNpcInfo();
				CNestCoopNpcInfo cNestCoopNpcInfo = default;
				if (allNestNpcInfo != null && npcHeroCfgId > 0)
				{
					foreach (KeyValuePair<ulong, CNestCoopNpcInfo> item in allNestNpcInfo)
					{
						if (item.Value.npc_id == (uint)npcHeroCfgId)
						{
							cNestCoopNpcInfo = item.Value;
							break;
						}
					}
				}
				if (cNestCoopNpcInfo.npc_id != 0)
				{
					petData.Populate(cNestCoopNpcInfo.catchPetInfo);
					petData.guid = 1uL;
				}
				MultiNestExternalData multiTeamExternalData = AzurWorld.MultiTeamMgr.GetMultiTeamExternalData<MultiNestExternalData>();
				if (catchIsSucc)
				{
					multiTeamExternalData.UpdateSingleEndData((ulong)npcHeroCfgId, ECatchType.Catch, isNpc: true, petData);
				}
				else
				{
					multiTeamExternalData.UpdateSingleEndData((ulong)npcHeroCfgId, ECatchType.NoCatch, isNpc: true, null);
				}
			}
			else if (CheckIsRealHero(heroEntityId))
			{
				TriggerOtherHeroCatchLine(heroEntityId, catchIsSucc, (int)boolType);
			}
		}
		petCatchNoticeArgs.catchIsSucc = catchIsSucc;
		GetMainPlayer.entity.DispatchUIEvent(EUIEventType.PetCatchNotice, petCatchNoticeArgs);
	}

	private void NotifyShowPetCatchResult()
	{
		PetCatchNoticeArgs petCatchNoticeArgs = ClassManager.Get<PetCatchNoticeArgs>();
		petCatchNoticeArgs.GUID = CurCatchPetGuid;
		ExternalManager.DispatchEvent(EExternalEventType.ShowPetCatchResult, petCatchNoticeArgs);
		ClassManager.Free(petCatchNoticeArgs);
	}

	private void NotifyCatchMonsterCount(EntityHandle entityHandle, int monsterCount)
	{
		PetCatchNoticeArgs petCatchNoticeArgs = ClassManager.Get<PetCatchNoticeArgs>();
		petCatchNoticeArgs.entityId = entityHandle.GetEntity<AliveEntity>().data.entityId;
		petCatchNoticeArgs.catchCount = monsterCount;
		petCatchNoticeArgs.noticeType = "noticeCatchMonsterCount";
		GetMainPlayer.entity.DispatchUIEvent(EUIEventType.PetCatchNotice, petCatchNoticeArgs);
	}

	private void NotifyMultipleVisiableUi(bool isShow)
	{
		PetCatchNoticeArgs petCatchNoticeArgs = ClassManager.Get<PetCatchNoticeArgs>();
		petCatchNoticeArgs.noticeType = (isShow ? "noticeMultipleShowUi" : "noticeMultipleHideUi");
		GetMainPlayer.entity.DispatchUIEvent(EUIEventType.PetCatchNotice, petCatchNoticeArgs);
	}

	private bool CheckIsCanExitPetCatch()
	{
		HeroCatchProperty getHeroCatchProperty = GetHeroCatchProperty;
		if ((getHeroCatchProperty == null || getHeroCatchProperty.heroCatchState == HeroCatchState.None) && !m_IsStartLoadTimelineAsset)
		{
			return false;
		}
		return true;
	}

	private void SetHeroEntitySkillStop()
	{
		using SkillEventTransmitArgs skillEventTransmitArgs = ClassManager.Get<SkillEventTransmitArgs>();
		skillEventTransmitArgs.type = ESkillEventType.InterruptSkill;
		skillEventTransmitArgs.inputControlType = EInputEventType.PetCatch;
		GetHeroEntity.entity.Transmit(ETransmitType.SkillEvent, skillEventTransmitArgs);
		using SkillStopTransmitArgs args = ClassManager.Get<SkillStopTransmitArgs>();
		GetHeroEntity.entity.Transmit(ETransmitType.SkillStop, args);
		GetHeroEntity.entity.Transmit(ETransmitType.StopSkillEffect, null);
	}

	private void SetHideEffectAndModel(bool isIgnore = false)
	{
		m_IndependentEntity = EntityManager.GetOwnerIndependent(GetHeroEntity.entity.data.entityId);
		if (m_IndependentEntity != null && m_IndependentEntity.IsValid())
		{
			m_IndependentEntity.entity.Transmit(ETransmitType.SkillStop, null);
			SetEntityEffectVisible(m_IndependentEntity, isHide: true);
		}
		SetEntityEffectVisible(GetHeroEntity, isHide: true);
		HideOtherHeroEntityBulletEffect(isHide: true);
		EntityManager.HideAllBulletsEffect(isHide: true, EEffectHiddenType.KiBoCatch);
		if (!isIgnore)
		{
			AzurWorld.Instance.SetNodeVisible("[Node-NPC]", visible: false);
			AzurWorld.Instance.SetNodeVisible("[Node-AirWall]", visible: false);
		}
		TriggerAllEntityEffectVisible(isVisible: false);
	}

	private void SetShowEffectAndModel(bool isIgnore = false)
	{
		if (!isIgnore)
		{
			AzurWorld.Instance.SetNodeVisible("[Node-NPC]", visible: true);
			AzurWorld.Instance.SetNodeVisible("[Node-AirWall]", visible: true);
		}
		if (GetHeroEntity != null)
		{
			GetHeroEntity.GetEntity<AliveEntity>().SetObjActive(active: true, EntityVisibleData.EEntityVisibleSourceType.MonsterCatch, EEffectHiddenType.AllHidden);
		}
		SetEntityEffectVisible(m_IndependentEntity, isHide: false);
		SetEntityEffectVisible(GetHeroEntity, isHide: false);
		HideOtherHeroEntityBulletEffect(isHide: false);
		EntityManager.HideAllBulletsEffect(isHide: false, EEffectHiddenType.KiBoCatch);
		TriggerAllEntityEffectVisible(isVisible: true);
	}

	private bool CheckCurSelectMonsterValid()
	{
		if (m_selectIndex < 0 || m_selectIndex >= m_SelectMonsterList.Count)
		{
			return false;
		}
		EntityHandle entityHandle = m_SelectMonsterList.get_Item(m_selectIndex);
		if (entityHandle == null || !entityHandle.IsValid() || entityHandle.GetEntity<MonsterEntity>().data.aliveState != EEntityAliveState.Alive || entityHandle.GetEntity<MonsterEntity>().data.aliveProperty.hp <= 0f)
		{
			return false;
		}
		GetHeroCatchProperty.SetCurCatchTarget(entityHandle);
		return true;
	}

	private void SetCatchMonsterGroupLockState(bool isLock)
	{
		foreach (EntityHandle selectMonster in m_SelectMonsterList)
		{
			if (selectMonster != null && selectMonster.IsValid() && !Macro.IsBattleSimulator)
			{
				if (isLock)
				{
					selectMonster.GetEntity<MonsterEntity>().data.BelongGroup.Lock(EEnemyGroupLockSource.Catch);
					continue;
				}
				selectMonster.GetEntity<MonsterEntity>().data.BelongGroup.Unlock(EEnemyGroupLockSource.Catch);
				AzurWorld.ScanMgr.HidePetRankFx(selectMonster.GetEntity<MonsterEntity>());
			}
		}
	}

	private void RemoveCatchSuccessMonster()
	{
		if (GetHeroCatchProperty.hasStartCatch && GetHeroCatchProperty.petCatchResultType <= EPetCatchResultType.Third_Sucess)
		{
			MonsterEntity entity = GetHeroCatchProperty.curCatchMonster.GetEntity<MonsterEntity>();
			GetHeroCatchProperty.SetCurCatchTarget(null);
			if (entity != null && entity.IsValid())
			{
				StoreManager.GetStore<MapStore>().RemoveBattleExploreTraceForCaughtMonster(entity);
				entity.data.BelongUnit?.RemoveEnemy();
				EntityManager.RemoveEntityWithEntityId(entity.data.entityId);
			}
		}
	}

	private bool CanSelectChange()
	{
		if (GetHeroCatchProperty.heroCatchState != HeroCatchState.Catching)
		{
			return GetHeroCatchProperty.heroCatchState == HeroCatchState.NoSelect;
		}
		return true;
	}

	private IEnumerator FrameTaskCreateMonsterSnapShot()
	{
		yield return Yielder.endOfFrame;
		int idx = 0;
		int fameCount = 0;
		int cost = -1;
		int totalVertexNum = 0;
		int totalFrameCount = 0;
		while (IsPlayerInPetCatchState() && idx < m_SelectMonsterList.Count)
		{
			if (fameCount > cost)
			{
				EntityHandle entityHandle = m_SelectMonsterList.get_Item(idx);
				using CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
				entityHandle.entity.Transmit(ETransmitType.PetCatchSnapShotCreate, commonArgs);
				int value = commonArgs.GetValue<int>("SnapShotMeshCount");
				cost = (int)((float)value / 60000f * 60f);
				totalVertexNum += value;
				totalFrameCount += cost;
				idx++;
				fameCount = 0;
			}
			else
			{
				fameCount++;
			}
			yield return null;
		}
		StopFrameTaskCreateMonsterSnapShot();
	}

	private float FormatAngle(float angle)
	{
		return Mathf.Abs(QuaTools.ToBiPolar(angle));
	}

	private void SetEntityEffectVisible(EntityHandle entityHandle, bool isHide)
	{
		if (entityHandle != null && entityHandle.IsValid())
		{
			AliveEntity entity = entityHandle.GetEntity<AliveEntity>();
			if (entity != null && entity.IsValid())
			{
				entity.SetEffectActive(isHide, EEffectHiddenType.AllHidden);
			}
		}
	}

	private void HideOtherHeroEntityBulletEffect(bool isHide)
	{
		if (!IsNestCoopPetCatch())
		{
			return;
		}
		foreach (EntityHandle allHeroHandle in m_AllHeroHandleList)
		{
			if (allHeroHandle != null && allHeroHandle.IsValid() && allHeroHandle.entity.data.entityId != GetHeroData.entityId)
			{
				SetEntityEffectVisible(allHeroHandle, isHide);
			}
		}
	}

	private void TriggerAllEntityEffectVisible(bool isVisible)
	{
		foreach (EntityHandle item in EntityManager.GetAllAliveEntity())
		{
			TriggerEntityEffectVisible(item, isVisible);
		}
	}

	private void TriggerEntityEffectVisible(EntityHandle entityHandle, bool isVisible)
	{
		if (entityHandle == null || !entityHandle.IsValid())
		{
			MJLog.LogError("当前entity不存在,抓宠阶段为{0}", (!isVisible) ? EPetCatchEventType.Catch_EnterCatch : EPetCatchEventType.Catch_ExitCatch);
			return;
		}
		AliveEntity entity = entityHandle.GetEntity<AliveEntity>();
		AliveData data = entityHandle.GetEntity<AliveEntity>().data;
		EEntityType entityType = data.entityType;
		if (!isVisible)
		{
			SetOutlineRenderEffectClose();
			if (data.summonProperty.IsSummon() || CheckVisiableType(entityType))
			{
				if (data.entityType == EEntityType.Pet && data is PetData petData)
				{
					petData.SetIsManualStopBT(isStop: true);
				}
				if (IsNestCoopPetCatch())
				{
					AzurWorld.NestCoopKiboDuelMgr.ShowNeutralAreaHud(isShow: false);
				}
				SetEntityEffectVisible(entityHandle, isHide: true);
				AzurWorld.visbleMgr.SetEntityVisible(show: false, data.entityId, EEntityHideSource.PetCatchHide);
			}
			else if (entity is WorldItemEntity worldItemEntity)
			{
				SetWorldItemEntityVisiable(worldItemEntity, isHide: true);
			}
			return;
		}
		RefreshOutline();
		if (data.summonProperty.IsSummon() || CheckVisiableType(entityType))
		{
			if (data.entityType == EEntityType.Pet && data is PetData petData2)
			{
				petData2.SetIsManualStopBT(isStop: false);
			}
			if (IsNestCoopPetCatch())
			{
				AzurWorld.NestCoopKiboDuelMgr.ShowNeutralAreaHud(isShow: true);
			}
			SetEntityEffectVisible(entityHandle, isHide: false);
			AzurWorld.visbleMgr.SetEntityVisible(show: true, data.entityId, EEntityHideSource.PetCatchHide);
		}
		else if (entity is WorldItemEntity worldItemEntity2)
		{
			SetWorldItemEntityVisiable(worldItemEntity2, isHide: false);
		}
	}

	private void CheckPetCatchUiFinish(bool isResultUiClose)
	{
		if (CurCatchPetGuid != 0)
		{
			bool flag = WorldAdapter.IsFirstGetPet(CurCatchPetGuid);
			if (!((!isResultUiClose && !flag) | isResultUiClose))
			{
				return;
			}
			Lens.Gameplay.UI.PetData pet = StoreManager.GetStore<PetStore>().GetPet(CurCatchPetGuid);
			if (pet != null)
			{
				int configId = pet.configId;
				using CommonIntEventArgs e = ClassManager.Get<CommonIntEventArgs>();
				e.intArg = configId;
				EventManager.Dispatch(EEventType.TriggerSuccessCatchKibo, e);
			}
			AzurWorld.DropItemMgr.TryDropElementDustReward();
			CurCatchPetGuid = 0uL;
			AzurWorld.playerMgr.Dispatch(EPlayerEvent.EPlayerPetCatchFinish);
		}
		else
		{
			AzurWorld.DropItemMgr.TryDropElementDustReward();
		}
	}

	private bool CheckHeroIsCatchState()
	{
		if (GetHeroEntity == null || !GetHeroEntity.IsValid())
		{
			return false;
		}
		if (GetHeroCatchProperty == null || GetHeroCatchProperty.heroCatchState == HeroCatchState.None)
		{
			return false;
		}
		return true;
	}

	private void ResetMonsterData()
	{
		ClearCanCatchMonster();
		m_SelectMonsterList.Clear();
		m_LeftMonsterList.Clear();
		m_RightMonsterList.Clear();
		m_monsterEntity = null;
		m_IndependentEntity = null;
	}

	private bool IsAllZero(ulong[] array)
	{
		if (array == null || array.Length == 0)
		{
			return true;
		}
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != 0L)
			{
				return false;
			}
		}
		return true;
	}

	private void SetPetCatchElapse(bool isPause)
	{
		if (isPause)
		{
			AzurWorld.WorldElapseMgr.SetGlobalTimeScale(0f, ETimePauseTypeFlag.CatchPet);
			AzurWorld.WorldElapseMgr.PauseWorld(ETimePauseTypeFlag.CatchPet);
		}
		else
		{
			AzurWorld.WorldElapseMgr.CancelGlobalTimeScale(ETimePauseTypeFlag.CatchPet);
			AzurWorld.WorldElapseMgr.ResumeWorld(ETimePauseTypeFlag.CatchPet);
		}
	}

	private bool CheckVisiableType(EEntityType entityType)
	{
		if (entityType != EEntityType.Bullet && entityType != EEntityType.Item && entityType != EEntityType.Pet && entityType != EEntityType.NPC && entityType != EEntityType.KiBo && entityType != EEntityType.DefenseTower && entityType != EEntityType.KiBoMonster && entityType != EEntityType.KiBoNpcEntity)
		{
			return entityType == EEntityType.BaseTower;
		}
		return true;
	}

	private bool CheckHeroIsCatching()
	{
		return (GetHeroCatchProperty?.heroCatchState ?? HeroCatchState.None) != HeroCatchState.None;
	}

	private void SetWorldItemEntityVisiable(WorldItemEntity worldItemEntity, bool isHide)
	{
		string value;
		if (AzurWorld.WorldMapMgr.GetWorldMapUnit(worldItemEntity.GetWorldGuid()) is BreakableItem breakableItem)
		{
			breakableItem.HandleBreakableState(isHide);
		}
		else if (!TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(worldItemEntity.data.spawnerId).expandParams.TryGetValue("petcatchShowEffect", out value))
		{
			using (EffectChangeActiveArgs args = ClassManager.Get<EffectChangeActiveArgs>().Init(isHide, EEffectHiddenType.AllHidden))
			{
				worldItemEntity.Transmit(ETransmitType.EffectChangeActive, args);
			}
		}
	}

	private IEnumerator CheckNoResponseExitPetcatch()
	{
		yield return Yielder.GetWaitSeconds(10f);
		AzurWorld.PetCatchManagerMgr.ClearPetCatchTimelineAsset(GetHeroEntity);
		ExitPetCatch();
	}

	private IEnumerator NextFrameTriggerHeroCatchChange(EPetCatchEventType catchEventType)
	{
		yield return Yielder.endOfFrame;
		TriggerHeroCatchChange(catchEventType);
	}

	private IEnumerator SetPetCatchTimePause()
	{
		SetPetCatchElapse(isPause: true);
		yield return Yielder.endOfFrame;
		TryEntrySinglePetCatch();
	}

	private IEnumerator HandleCatchPetInfo()
	{
		yield return Yielder.endOfFrame;
		int canCatchMonsterCount = GetCanCatchMonsterCount();
		if (WorldAdapter.CheckShowScanPet() || IsNestCoopPetCatch())
		{
			CSGetCatchPetInfo cSGetCatchPetInfo = ProtoFactory.Get<CSGetCatchPetInfo>();
			ulong[] array = new ulong[canCatchMonsterCount];
			int num = 0;
			foreach (EntityHandle canCatchMonster in m_CanCatchMonsterList)
			{
				if (IsNestCoopPetCatch())
				{
					array[num++] = canCatchMonster.GetEntity<KiBoBossEntity>().data.UUID;
				}
				else if (canCatchMonster.GetEntity<MonsterEntity>().data.config.petId != 0 && LevelCanMatch(canCatchMonster))
				{
					array[num++] = canCatchMonster.GetEntity<MonsterEntity>().data.UUID;
				}
			}
			cSGetCatchPetInfo.tarIds = array;
			cSGetCatchPetInfo.dayWeather = (uint)GameTime.GetServerPeriod();
			cSGetCatchPetInfo.reason = 2u;
			cSGetCatchPetInfo.petLenId = 0u;
			bool flag = IsAllZero(array);
			if (array.Length != 0 && !flag)
			{
				NetManager.SendMessage(CSProtoIDType.CSProtoGetCatchPetInfo, cSGetCatchPetInfo);
			}
			else
			{
				NotifyEnterCatchState();
			}
		}
		else
		{
			NotifyEnterCatchState();
		}
	}

	private void SendPetInfoRequestEarly()
	{
		if (m_IsPetInfoRequestSent)
		{
			return;
		}
		m_IsPetInfoRequestSent = true;
		m_IsPetInfoReceived = false;
		m_CachedPetInfos = null;
		m_PetInfoWaitTime = 0f;
		int canCatchMonsterCount = GetCanCatchMonsterCount();
		if (!WorldAdapter.CheckShowScanPet() && IsSinglePetCatch())
		{
			m_IsPetInfoReceived = true;
			m_CachedPetInfos = null;
			return;
		}
		CSGetCatchPetInfo cSGetCatchPetInfo = ProtoFactory.Get<CSGetCatchPetInfo>();
		ulong[] array = new ulong[canCatchMonsterCount];
		int num = 0;
		foreach (EntityHandle canCatchMonster in m_CanCatchMonsterList)
		{
			if (IsNestCoopPetCatch())
			{
				KiBoBossEntity entity = canCatchMonster.GetEntity<KiBoBossEntity>();
				if (entity != null && entity.IsValid())
				{
					array[num++] = entity.data.UUID;
				}
			}
			else if (canCatchMonster.GetEntity<MonsterEntity>().data.config.petId != 0 && LevelCanMatch(canCatchMonster))
			{
				MonsterEntity entity2 = canCatchMonster.GetEntity<MonsterEntity>();
				if (entity2 != null && entity2.IsValid())
				{
					array[num++] = entity2.data.UUID;
				}
			}
		}
		cSGetCatchPetInfo.tarIds = array;
		cSGetCatchPetInfo.dayWeather = (uint)GameTime.GetServerPeriod();
		cSGetCatchPetInfo.reason = 2u;
		cSGetCatchPetInfo.petLenId = 0u;
		bool flag = IsAllZero(array);
		if (array.Length != 0 && !flag)
		{
			NetManager.SendMessage(CSProtoIDType.CSProtoGetCatchPetInfo, cSGetCatchPetInfo);
			return;
		}
		m_IsPetInfoReceived = true;
		m_CachedPetInfos = null;
	}

	private void CleanupPetInfoRequest()
	{
		m_IsPetInfoRequestSent = false;
		m_IsPetInfoReceived = false;
		m_CachedPetInfos = null;
		m_PetInfoWaitTime = 0f;
	}

	public void ReceivePetInfoFromServer(List<CatchPetInfo> pets)
	{
		if (m_IsPetInfoRequestSent && !m_IsPetInfoReceived)
		{
			m_IsPetInfoReceived = true;
			m_CachedPetInfos = pets;
		}
	}

	private IEnumerator OnSelectMonsterEndCoroutine()
	{
		SortLeftAndRight();
		yield return Yielder.endOfFrame;
		PetCatchNoticeArgs petCatchNoticeArgs = ClassManager.Get<PetCatchNoticeArgs>();
		petCatchNoticeArgs.entityId = GetHeroData.entityId;
		petCatchNoticeArgs.catchCount = GetCanCatchMonsterCount();
		petCatchNoticeArgs.noticeType = "noticeSelectEnd";
		GetMainPlayer.entity.DispatchUIEvent(EUIEventType.PetCatchNotice, petCatchNoticeArgs);
	}

	private void AddCoroutine(long coroutineId)
	{
		if (!m_CoroutineIds.Contains(coroutineId))
		{
			m_CoroutineIds.Add(coroutineId);
		}
	}

	private void ClearCoroutine()
	{
		if (m_CoroutineIds.Count == 0)
		{
			return;
		}
		foreach (long coroutineId in m_CoroutineIds)
		{
			if (CoroutineManager.IsRunning(coroutineId))
			{
				CoroutineManager.Stop(coroutineId);
			}
		}
		m_CoroutineIds.Clear();
	}

	private void ClearTimer()
	{
		if (m_TimerIds == null)
		{
			return;
		}
		foreach (int timerId in m_TimerIds)
		{
			AzurWorld.Instance.worldTimer.Stop(timerId);
		}
		m_TimerIds.Clear();
	}
}
