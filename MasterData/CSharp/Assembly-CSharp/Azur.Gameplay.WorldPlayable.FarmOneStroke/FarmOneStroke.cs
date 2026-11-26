using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Core.VM;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.FunctionModuleForbid;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Manager.UIManager;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Runtime.Collision;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Azur.Gameplay.WorldPlayable.FarmOneStroke;

public class FarmOneStroke : IUpdatablePlayableModule, IPlayableModule, IClass
{
	[Flags]
	private enum EShovelDiagBlock
	{
		Ready = 0,
		NotRunning = 1,
		CameraCut = 2,
		FinalShow = 4,
		WateringGrowLocked = 8,
		NoActiveGrid = 0x10,
		NoPlayer = 0x20,
		NoController = 0x40,
		WrongInputMap = 0x80,
		MissingGridCenter = 0x100,
		OutsideRange = 0x200
	}

	private enum EFarmOneStrokeCameraType
	{
		Start,
		A
	}

	private sealed class LandBorderVisual
	{
		public Transform root;

		public readonly Transform[] corners = new Transform[4];

		public readonly Transform[] edges = new Transform[16];

		public readonly Transform[] turns = new Transform[8];
	}

	private FarmOneStrokeInitData m_Init;

	private FarmOneStrokeController m_Controller;

	private FarmOneStrokeKiBoController m_KiBoController;

	private FarmOneStrokeHomeCropPlayer _mHomeCropPlayer;

	private FarmOneStrokeWoodKiBoController m_WoodKiBoController;

	private Transform m_EntryNpcTransform;

	private bool m_HasEntryNpcSnapshot;

	private Vector3 m_EntryNpcOriginalPos;

	private Quaternion m_EntryNpcOriginalRot;

	private readonly Dictionary<int2, Vector3> m_GridCenterCache = new Dictionary<int2, Vector3>();

	private readonly Dictionary<int2, string> m_GridTagCache = new Dictionary<int2, string>();

	private readonly Dictionary<int, int2> m_FieldEntityIdToGrid = new Dictionary<int, int2>();

	private readonly Dictionary<int, Action<ICollisionProbe>> m_ProbeEnterHandlerByFieldEntityId = new Dictionary<int, Action<ICollisionProbe>>();

	private readonly Dictionary<int, Action<ICollisionProbe>> m_ProbeStayHandlerByFieldEntityId = new Dictionary<int, Action<ICollisionProbe>>();

	private readonly Dictionary<int, Action<ICollisionProbe>> m_ProbeExitHandlerByFieldEntityId = new Dictionary<int, Action<ICollisionProbe>>();

	private bool m_HasActiveShovelGrid;

	private int2 m_ActiveShovelGrid = new int2(-1, -1);

	private readonly Dictionary<int2, LandBorderVisual> m_LandBorderByGrid = new Dictionary<int2, LandBorderVisual>();

	private readonly HashSet<int2> m_LandBorderGridSet = new HashSet<int2>();

	private readonly HashSet<int2> m_QueuedSowVisualGrids = new HashSet<int2>();

	private readonly List<AudioSourceWrap> m_AudioWraps = new List<AudioSourceWrap>();

	private const string LevelSimulatorPageName = "pageLevelSimulator";

	private const string MainInputGamepadUIInputMapName = "MainInput";

	private bool m_GamepadUIInputBlocked;

	private bool m_GameplayUIStateActive;

	private string m_GameplayInputPageName;

	private EInputMapType m_PreviousGameplayInputMap;

	private string m_FormationForbidReason;

	private GameObject m_FormationUIRoot;

	private bool m_FormationUIWasActive;

	private int m_WateringGrowShovelLockCount;

	private Transform m_PlayerTrans;

	private const float CameraExitBlendSeconds = 0.2f;

	private Transform m_CameraStartAnchor;

	private Transform m_CameraAAnchor;

	private Transform m_WrongFlagTrans;

	private float m_WrongFlagY;

	private bool m_Running;

	private bool m_Initialized;

	private bool m_StartPending;

	private float m_StartWaitSeconds;

	private float m_StartPollSeconds;

	private const float StartFieldLoadTimeoutSeconds = 15f;

	private bool m_AudioEnabled;

	private bool m_InCameraCut;

	private bool m_CameraCutInputForbid;

	private int m_CameraCutGuardTimerId = -1;

	private bool m_CameraCutGuardFinished;

	private string m_PendingCameraCutName;

	private Action m_PendingCameraCutOnDone;

	private EFarmOneStrokeCameraType m_CurrentCameraType;

	private bool m_CameraCircleEnabled;

	private bool m_CameraCirclesIntersect;

	private Vector3 m_StartCameraCircleCenter;

	private Vector3 m_ACameraCircleCenter;

	private bool m_WasInStartCameraCircle;

	private bool m_WasInACameraCircle;

	private const float CameraCutGuardExtraSeconds = 0.5f;

	private static readonly InputManager.EForbidInputReason CameraCutForbidReason = InputManager.EForbidInputReason.Playable;

	private bool m_HasCurrentField;

	private int2 m_CurrentFieldGrid;

	private bool m_bFinalShowStart;

	private int m_FinalSequenceTimerId = -1;

	private int m_FinalMatureDelayTimerId = -1;

	private int m_WaitFinalShowTimerId = -1;

	private const float ShovelUseRange = 1f;

	private const string ShovelDiagVersion = "20261008_CL2482811";

	private float m_ShovelDiagPollSeconds;

	private bool m_ShovelDiagInputListening;

	private bool m_ShovelDiagHasAvailability;

	private int m_ShovelDiagLastBlockMask;

	private int2 m_ShovelDiagLastGrid;

	private EInputMapType m_ShovelDiagLastInputMap;

	private bool m_ShovelDiagHasSnapshot;

	private int m_ShovelDiagLastVisualHash;

	private readonly List<CanvasGroup> m_ShovelDiagCanvasGroups = new List<CanvasGroup>(4);

	private readonly List<Image> m_ShovelDiagImages = new List<Image>(8);

	private const float FarmOneStrokeLandOriginalScaleXZ = 0.5f;

	private const string FarmOneStrokeLandVisualNode = "fbx_homeland_land_dry_06_lod0";

	private const string WoodPetSpawnAnchorTag = "interact";

	private const string PlantingAudioEvent = "Play_SFX_World_GPO_Puzzle_ZTYBH_Planting";

	private const string CorrectAudioEvent = "Play_SFX_World_GPO_Puzzle_ZTYBH_Correct";

	private const string ErrorAudioEvent = "Play_SFX_World_GPO_Puzzle_ZTYBH_Error";

	private const string WateringAudioEvent = "Play_SFX_World_GPO_Puzzle_ZTYBH_Pet_Watering";

	private const string SproutingAudioEvent = "Play_SFX_World_GPO_Puzzle_ZTYBH_Sprouting";

	private const string ClearAudioEvent = "Play_SFX_World_GPO_Puzzle_ZTYBH_Clear";

	private const string PetSkillAudioEvent = "Play_SFX_World_GPO_Puzzle_ZTYBH_Pet_Skill";

	private const string RipeAudioEvent = "Play_SFX_World_GPO_Puzzle_ZTYBH_Ripe";

	public const float WaitToPlayFinalShow = 2f;

	private bool m_ControlLimitActive;

	private InputManager.KeyCallback m_OnFunctionKeyBlocked;

	private static readonly EInputKeyType[] s_FunctionKeys = new EInputKeyType[53]
	{
		EInputKeyType.EMainJump,
		EInputKeyType.EMainEvade,
		EInputKeyType.EMainAttack,
		EInputKeyType.EMainSkill,
		EInputKeyType.EMainUltimateSkill,
		EInputKeyType.ECancel,
		EInputKeyType.EMainBack,
		EInputKeyType.EMainOpenBag,
		EInputKeyType.EMainOpenTeam,
		EInputKeyType.EMainOpenMap,
		EInputKeyType.EMainOpenHero,
		EInputKeyType.EMainOpenHome,
		EInputKeyType.EMainOpenHomeBag,
		EInputKeyType.EMainOpenTasks,
		EInputKeyType.EMainOpenPet,
		EInputKeyType.EMainOpenActivity,
		EInputKeyType.EMainOpenGameAct,
		EInputKeyType.EMainOpenEntrustTask,
		EInputKeyType.EMainOpenTutorial,
		EInputKeyType.EMainOpenNoviceTask,
		EInputKeyType.EMainOpenAchieve,
		EInputKeyType.EMainOpenGacha,
		EInputKeyType.EMainOpenBattlePass,
		EInputKeyType.EMainOpenMall,
		EInputKeyType.EMainNowTask,
		EInputKeyType.ETaskToMap,
		EInputKeyType.EMainTalking,
		EInputKeyType.EMainTutorial,
		EInputKeyType.EMainProductQuick,
		EInputKeyType.EMainPetCatalog,
		EInputKeyType.EMainJourneyShow,
		EInputKeyType.EMainLibraryBook,
		EInputKeyType.EMainAchievement,
		EInputKeyType.EMainHomeTechnology,
		EInputKeyType.EPageHomeCenter,
		EInputKeyType.EMainRestartGuide,
		EInputKeyType.EMainShowRoulette,
		EInputKeyType.EMainShowRouletteEdit,
		EInputKeyType.EMainSocialRoulette,
		EInputKeyType.EMainInputControllerQuickRoulette,
		EInputKeyType.EMainQuickItemBar,
		EInputKeyType.EMainQuickItemBarSubmit,
		EInputKeyType.EMainQuickItemBarCancel,
		EInputKeyType.EMainAutoBattle,
		EInputKeyType.EMainAutoBattleSetting,
		EInputKeyType.ELeftMsgKeyI,
		EInputKeyType.EleftMsgKeyY,
		EInputKeyType.EleftMsgKeyN,
		EInputKeyType.EleftMsgKeyP,
		EInputKeyType.ETopMsgKeyK,
		EInputKeyType.SwitchSkillTip,
		EInputKeyType.SwitchPetTagTip,
		EInputKeyType.SwitchSkillDetail
	};

	PlayableUnit IPlayableModule.playableUnit { get; set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	bool IPlayableModule.isUnique => true;

	private PlayableUnit Playable => ((IPlayableModule)this).playableUnit;

	public bool Initialized => m_Initialized;

	public bool StartPending => m_StartPending;

	private event Action<IPlayableModule> m_OnStartEvent;

	private event Action<IPlayableModule, bool> m_OnStopEvent;

	private event Action<IPlayableModule> m_OnSuccessConfirmedEvent;

	public void SetControlLimit(bool limit, string reason)
	{
		if (!limit && !m_ControlLimitActive)
		{
			return;
		}
		if (InputManager.GetSelfInstance() == null)
		{
			if (!limit)
			{
				m_ControlLimitActive = false;
			}
			return;
		}
		if (m_OnFunctionKeyBlocked == null)
		{
			m_OnFunctionKeyBlocked = OnFunctionKeyBlocked;
		}
		if (limit)
		{
			m_ControlLimitActive = true;
		}
		for (int i = 0; i < s_FunctionKeys.Length; i++)
		{
			if (limit)
			{
				InputManager.HookKey(s_FunctionKeys[i], m_OnFunctionKeyBlocked);
			}
			else
			{
				InputManager.UnhookKey(s_FunctionKeys[i], m_OnFunctionKeyBlocked);
			}
		}
		m_ControlLimitActive = limit;
		EntityManager.MainPlayer?.entity?.Transmit(ETransmitType.ResetPreInputCache, null);
	}

	private void OnFunctionKeyBlocked(bool isPress)
	{
	}

	public void OnCreate()
	{
	}

	public void OnPlayableStart()
	{
		StartGame();
	}

	public void OnPlayableStop()
	{
		StopGame(finished: false);
	}

	public void OnReset()
	{
		SetControlLimit(limit: false, "模块回收");
		EntityManager.RemoveEntityOnRemoveHandler(OnFieldEntityRemoved);
		m_AudioEnabled = false;
		StopAllAudio();
		m_KiBoController?.Stop();
		RestoreEntryNpcAndDestroyWoodKiBo();
		CleanupRuntime();
		ReleaseCameraAnchors();
		ClearHomeCropPlayerAll();
		_mHomeCropPlayer = null;
		m_WoodKiBoController = null;
		m_EntryNpcTransform = null;
		m_HasEntryNpcSnapshot = false;
		m_Controller = null;
		m_Init = default;
		m_Initialized = false;
		m_GridCenterCache.Clear();
		m_GridTagCache.Clear();
		m_FieldEntityIdToGrid.Clear();
		m_LandBorderByGrid.Clear();
		m_LandBorderGridSet.Clear();
		m_OnStartEvent = null;
		m_OnStopEvent = null;
		m_OnSuccessConfirmedEvent = null;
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

	public void RegisterOnSuccessConfirmedEvent(Action<IPlayableModule> cb)
	{
		m_OnSuccessConfirmedEvent += cb;
	}

	public void UnregisterOnSuccessConfirmedEvent(Action<IPlayableModule> cb)
	{
		m_OnSuccessConfirmedEvent -= cb;
	}

	public void OnUpdate(float deltaTime)
	{
	}

	public void OnWorldUpdate(float deltaTime)
	{
		TickPendingStart(Time.unscaledDeltaTime);
		if (m_Running || m_StartPending)
		{
			HideFormationUI();
		}
		m_KiBoController?.OnUpdate(deltaTime);
		TickCameraCircleSwitch();
		TickShovelDiagnostics(Time.unscaledDeltaTime);
	}

	public void OnRenderUpdate(float deltaTime)
	{
	}

	public void Init(FarmOneStrokeInitData initData)
	{
		if (m_Running)
		{
			return;
		}
		m_Init = initData;
		m_Initialized = false;
		if (m_StartPending || !AreStartEntitiesReady(out var _))
		{
			return;
		}
		if (m_Controller == null)
		{
			m_Controller = new FarmOneStrokeController();
		}
		m_Controller.onNormalFieldStateChanged = OnNormalFieldStateChanged;
		m_Controller.onFieldMarkStateChanged = OnFieldMarkStateChanged;
		m_Controller.onCellLegalChanged = OnCellLegalChanged;
		m_Controller.onPlayerActionStateChanged = OnPlayerActionStateChanged;
		m_Controller.onReachedA = OnReachedA;
		m_Controller.onPlayFinalSequence = OnPlayFinalSequence;
		m_Controller.onSuccess = OnSuccess;
		m_Controller.onFail = OnFail;
		m_Controller.onWrongReturnFlagChanged = OnWrongReturnFlagChanged;
		m_Controller.onShovelInteractStateChanged = OnShovelInteractStateChanged;
		m_Controller.onFieldShovelTriggered = (int2 grid) =>
		{
			PlayFieldAudio("Play_SFX_World_GPO_Puzzle_ZTYBH_Clear", grid);
		};
		m_Controller.TempDecorateInit = OnDecorateInit;
		m_Controller.onFieldSowStarted = OnFieldSowStarted;
		RebuildGridCache(initData.cells);
		RebuildLandBorderCache(initData.cells);
		ClearAllRuntimeVisuals();
		EntityManager.RemoveEntityOnRemoveHandler(OnFieldEntityRemoved);
		EntityManager.AddEntityOnRemoveHandler(OnFieldEntityRemoved);
		List<FarmOneStrokeCellRuntime> list = new List<FarmOneStrokeCellRuntime>(m_GridCenterCache.Count);
		foreach (KeyValuePair<int2, Vector3> item in m_GridCenterCache)
		{
			int2 key = item.Key;
			FarmOneStrokeCellInit? farmOneStrokeCellInit = FindCellInit(initData.cells, key);
			list.Add(new FarmOneStrokeCellRuntime
			{
				grid = key,
				fieldType = (farmOneStrokeCellInit?.fieldType ?? EFarmFieldType.NormalField),
				isStart = key.Equals(initData.startGrid),
				isEnd = key.Equals(initData.endGrid),
				blocked = (farmOneStrokeCellInit?.blocked ?? false),
				sowable = (farmOneStrokeCellInit?.sowable ?? true)
			});
		}
		m_Controller.Init(list, initData.startGrid, initData.endGrid, initData.triggerAGrid);
		RefreshLandBorders();
		ResolveCameraAnchorByTag(initData.cameraAnchorStartTag, ref m_CameraStartAnchor, "FarmOneStrokeCameraStart", usePlayableRoot: true);
		ResolveCameraAnchorByTag(initData.cameraAnchorATag, ref m_CameraAAnchor, "FarmOneStrokeCameraA");
		InitCameraCircleRuntime(initData.cameraCircleConfig);
		ResolveWrongFlagAnchor();
		SetWrongFlagVisible(show: false);
		InitHomeCropPlayer(initData);
		InitKiBoController(initData);
		InitWoodKiBoController(initData);
		m_Initialized = m_Controller.Initialized;
	}

	public void StartGame()
	{
		if (m_Running || m_StartPending || (!m_Initialized && (m_Init.cells == null || m_Init.cells.Count == 0)))
		{
			return;
		}
		m_PlayerTrans = EntityManager.ControllingEntity?.entity?.transform?.GetRawTransform();
		if (m_PlayerTrans == null)
		{
			MJLog.LogError("[播种一笔画] Start失败，找不到主控玩家Transform", ELogModule.Playable);
			return;
		}
		if (m_Initialized)
		{
			m_PlayerTrans.position = TryGetGridCenter(m_Init.startGrid);
		}
		m_StartPending = true;
		m_StartWaitSeconds = 0f;
		m_StartPollSeconds = 0f;
		BeginFormationLimit();
		TickPendingStart(0f);
		_ = m_StartPending;
	}

	private void TickPendingStart(float deltaTime)
	{
		if (!m_StartPending)
		{
			return;
		}
		float num = Mathf.Max(0f, deltaTime);
		m_StartWaitSeconds += num;
		if (m_PlayerTrans == null)
		{
			m_StartPending = false;
			m_PlayerTrans = null;
			EndFormationLimit();
			MJLog.LogError("[播种一笔画] Start失败，等待田地加载期间玩家失效", ELogModule.Playable);
			m_Init.onFail?.Invoke();
			return;
		}
		m_StartPollSeconds -= num;
		if (m_StartPollSeconds > 0f && m_StartWaitSeconds < 15f)
		{
			return;
		}
		m_StartPollSeconds = 0.1f;
		if (!AreStartEntitiesReady(out var pendingCount))
		{
			if (!(m_StartWaitSeconds < 15f))
			{
				m_StartPending = false;
				m_PlayerTrans = null;
				EndFormationLimit();
				MJLog.LogError("[播种一笔画] Start失败，等待田地实体超时 playableId={0} pending={1}", Playable?.id ?? 0, pendingCount, ELogModule.Playable);
				m_Init.onFail?.Invoke();
			}
			return;
		}
		_ = m_StartWaitSeconds;
		m_StartPending = false;
		Init(m_Init);
		if (!m_Initialized)
		{
			m_PlayerTrans = null;
			EndFormationLimit();
			MJLog.LogError("[播种一笔画] Start失败，补初始化未完成 playableId={0}", Playable?.id ?? 0, ELogModule.Playable);
			m_Init.onFail?.Invoke();
		}
		else
		{
			CompleteStartGame();
		}
	}

	private bool AreStartEntitiesReady(out int pendingCount)
	{
		pendingCount = 0;
		if (m_Init.cells == null || m_Init.cells.Count == 0)
		{
			pendingCount = 1;
			return false;
		}
		foreach (FarmOneStrokeCellInit cell in m_Init.cells)
		{
			if (!TryResolveCellEntity(cell.tag, out var eh) || eh?.entity?.transform?.GetRawTransform() == null || !(eh.GetEntity<AliveEntity>()?.model is ICollider))
			{
				pendingCount++;
			}
		}
		if (!string.IsNullOrEmpty(m_Init.cameraAnchorStartTag) && !TryResolveCameraAnchorPose(m_Init.cameraAnchorStartTag, out var position, out var rotation))
		{
			pendingCount++;
		}
		if (m_Init.triggerAGrid.x >= 0 && m_Init.triggerAGrid.y >= 0 && !string.IsNullOrEmpty(m_Init.cameraAnchorATag) && !TryResolveCameraAnchorPose(m_Init.cameraAnchorATag, out position, out rotation))
		{
			pendingCount++;
		}
		return pendingCount == 0;
	}

	private void CompleteStartGame()
	{
		ResetWateringGrowShovelLock();
		m_Controller.ResetRound();
		RegisterAllFieldColliderListener();
		m_Running = true;
		SetGamepadShortcutRHidden(hidden: true);
		m_AudioEnabled = true;
		m_HasCurrentField = false;
		EnterGameplayUIState();
		StartShovelInputAndUI();
		HideFormationUI();
		m_PlayerTrans.position = TryGetGridCenter(m_Init.startGrid);
		m_KiBoController?.SetPlayerTransform(m_PlayerTrans);
		m_KiBoController?.Start();
		BeginEntryNpcAndWoodKiBo();
		ResetCameraCircleState();
		ForceEnterStartGrid();
		CutToStartCamera(TrySyncCurrentFieldFromGroundCollider);
		if (m_Init.followPetConfigId <= 0)
		{
			string.IsNullOrEmpty(m_Init.followPetTag);
		}
		m_OnStartEvent?.Invoke(this);
		m_bFinalShowStart = false;
	}

	public void StopGame(bool finished)
	{
		SetControlLimit(limit: false, "玩法停止");
		if (m_StartPending)
		{
			m_StartPending = false;
			m_StartWaitSeconds = 0f;
			m_StartPollSeconds = 0f;
			m_PlayerTrans = null;
			EndFormationLimit();
			m_OnStopEvent?.Invoke(this, finished);
			if (!finished)
			{
				m_Init.onCancel?.Invoke();
			}
		}
		else if (!m_Running)
		{
			EndFormationLimit();
		}
		else
		{
			CleanupRuntime();
			if (!finished)
			{
				RestoreEntryNpcOriginalTransform();
			}
			m_OnStopEvent?.Invoke(this, finished);
			if (!finished)
			{
				m_Init.onCancel?.Invoke();
			}
		}
	}

	public void ResetGame()
	{
		if (m_Controller != null && m_Controller.Initialized)
		{
			m_AudioEnabled = false;
			StopAllAudio();
			ResetWateringGrowShovelLock();
			ClearAllRuntimeVisuals();
			ClearShovelState();
			RestoreEntryNpcAndDestroyWoodKiBo();
			m_Controller.ResetRound();
			RefreshLandBorders();
			EndCameraCutGuard(null);
			m_HasCurrentField = false;
			m_CurrentFieldGrid = int2.zero;
			ResetCameraCircleState();
			m_bFinalShowStart = false;
			StopWaitFinalShowTimer();
			StopFinalMatureDelayTimer();
			StopFinalSequenceTimer();
			if (m_Running)
			{
				RegisterAllFieldColliderListener();
				m_KiBoController?.SetPlayerTransform(m_PlayerTrans);
				m_KiBoController?.ResetFollowState();
			}
			m_AudioEnabled = m_Running;
		}
	}

	private void OnNormalFieldStateChanged(int2 grid, EFarmNormalFieldState from, EFarmNormalFieldState to)
	{
		HandleFieldStateEffect(grid, from, to);
	}

	private void OnCellLegalChanged(int2 grid, bool isLegal)
	{
		HandleCellLegalEffect(grid, isLegal);
	}

	private void OnPlayerActionStateChanged(EFarmPlayerActionState from, EFarmPlayerActionState to)
	{
		HandlePlayerStateEffect(from, to);
		m_KiBoController?.OnPlayerStateChanged(from, to);
	}

	private void OnPlayFinalSequence(List<int2> order)
	{
		ClearShovelState();
		if (m_KiBoController != null && m_KiBoController.HasPendingSowWork())
		{
			m_KiBoController.RunWhenSowQueueComplete(() =>
			{
				ScheduleStartFinalSequence(order);
			});
		}
		else
		{
			ScheduleStartFinalSequence(order);
		}
	}

	private void ScheduleStartFinalSequence(List<int2> order)
	{
		StopWaitFinalShowTimer();
		m_WaitFinalShowTimerId = TimerMgr.instance.Once((float _) =>
		{
			m_WaitFinalShowTimerId = -1;
			StartFinalSequence(order);
		}, 2f);
	}

	private void StartFinalSequence(List<int2> order)
	{
		HideAllFieldGreenMarks();
		CutToStartCamera(null);
		if (m_WoodKiBoController != null && m_Init.woodPetConfigId > 0)
		{
			m_WoodKiBoController.PlayFinalWoodSkill(null);
		}
		PlayFinalSequenceAfterWoodDelay(order);
	}

	private void OnFieldMarkStateChanged(int2 grid, EFarmFieldMarkState from, EFarmFieldMarkState to)
	{
		HandleFieldMarkEffect(grid, from, to);
	}

	private void OnReachedA()
	{
	}

	private void OnSuccess()
	{
		m_OnSuccessConfirmedEvent?.Invoke(this);
	}

	private void DoOnSuccess()
	{
		StopWaitFinalShowTimer();
		StopFinalMatureDelayTimer();
		StopFinalSequenceTimer();
		StopGame(finished: true);
		m_Init.onSuccess?.Invoke();
	}

	private void OnFail()
	{
		ClearShovelState();
		RestoreEntryNpcAndDestroyWoodKiBo();
		m_Init.onFail?.Invoke();
	}

	private void OnDecorateInit(int2 grid, bool show)
	{
		EntityHandle entityByGrid = GetEntityByGrid(grid);
		SetChildTrans(entityByGrid, "DecorateGroup", show);
	}

	private void OnWrongReturnFlagChanged(int2 targetGrid, bool show)
	{
		if (!show)
		{
			SetWrongFlagVisible(show: false);
		}
		else if (!(m_WrongFlagTrans == null))
		{
			Vector3 position = TryGetGridCenter(targetGrid);
			position.y = m_WrongFlagY;
			m_WrongFlagTrans.position = position;
			SetWrongFlagVisible(show: true);
		}
	}

	private void OnShovelInteractStateChanged(int2 grid, bool active)
	{
		if (active)
		{
			bool num = !m_HasActiveShovelGrid || !m_ActiveShovelGrid.Equals(grid);
			m_ActiveShovelGrid = grid;
			m_HasActiveShovelGrid = true;
			if (num)
			{
				m_GridCenterCache.TryGetValue(grid, out var _);
				if (m_PlayerTrans != null)
				{
					m_PlayerTrans.position.ToString("F3");
				}
				TraceShovelAvailability(force: true);
				TraceShovelPageSnapshot("PositionRequest", force: true);
				UIManager.GetPage<PageFarmOneStroke>("PageFarmOneStroke")?.RequestShovelPositionRefresh(grid.x, grid.y);
			}
		}
		else if (m_HasActiveShovelGrid && m_ActiveShovelGrid.Equals(grid))
		{
			ClearShovelState();
		}
	}

	private void StartShovelInputAndUI()
	{
		ClearShovelState();
		string text = (string.IsNullOrEmpty(m_Init.shovelInteractBtnName) ? TDWordsTable.Get("azurworld_farm_remove") : m_Init.shovelInteractBtnName);
		PageFarmOneStrokeOptions pageFarmOneStrokeOptions = ClassManager.Get<PageFarmOneStrokeOptions>();
		pageFarmOneStrokeOptions.buttonText = (string.IsNullOrEmpty(text) ? "铲除" : text);
		pageFarmOneStrokeOptions.canShovel = CanUseShovel;
		pageFarmOneStrokeOptions.getWorldPosition = GetShovelButtonWorldPosition;
		pageFarmOneStrokeOptions.horizontalOffsetPixels = m_Init.shovelUiHorizontalOffsetPixels;
		pageFarmOneStrokeOptions.onShovel = TryShovelActiveGrid;
		TraceShovelOpenRequest();
		UIManager.Open<PageFarmOneStroke>(pageFarmOneStrokeOptions, (bool success) =>
		{
			TraceShovelPageSnapshot("OpenResult", force: true);
			if (success && !m_Running)
			{
				UIManager.Close("PageFarmOneStroke");
			}
		});
		InputManager.SetInputmap(EInputMapType.FarmOneStrokeInputMap, enableUI: true);
		BlockMainInputGamepadUI();
		if (!m_ShovelDiagInputListening)
		{
			m_ShovelDiagInputListening = true;
			InputManager.AddKeyListener(EInputKeyType.EInteract, OnShovelDiagInteractKey);
			InputManager.AddKeyListener(EInputKeyType.ETriggerPlayableInteraction, OnShovelDiagGamepadKey);
		}
		TraceShovelAvailability(force: true);
		TraceShovelPageSnapshot("InputReady", force: true);
	}

	private void StopShovelInputAndUI()
	{
		TraceShovelPageSnapshot("CloseRequest", force: true);
		if (m_ShovelDiagInputListening)
		{
			InputManager.RemoveKeyListener(EInputKeyType.EInteract, OnShovelDiagInteractKey);
			InputManager.RemoveKeyListener(EInputKeyType.ETriggerPlayableInteraction, OnShovelDiagGamepadKey);
			m_ShovelDiagInputListening = false;
		}
		m_ShovelDiagCanvasGroups.Clear();
		m_ShovelDiagImages.Clear();
		UIManager.Close("PageFarmOneStroke");
		ExitGameplayUIState();
		if (InputManager.currentInputMapType == EInputMapType.FarmOneStrokeInputMap)
		{
			InputManager.SetInputmap(EInputMapType.MainInputMap, enableUI: true);
		}
		RestoreMainInputGamepadUI();
	}

	private void BlockMainInputGamepadUI()
	{
		InputManager.SetGamepadUIInputMap("MainInput", isEnable: false);
		if (!m_GamepadUIInputBlocked)
		{
			InputManager selfInstance = InputManager.GetSelfInstance();
			if (!(selfInstance == null))
			{
				selfInstance.OnGamepadAnyKeyPressed += OnGamepadAnyKeyPressed;
				m_GamepadUIInputBlocked = true;
			}
		}
	}

	private void RestoreMainInputGamepadUI()
	{
		if (m_GamepadUIInputBlocked)
		{
			InputManager selfInstance = InputManager.GetSelfInstance();
			if (selfInstance != null)
			{
				selfInstance.OnGamepadAnyKeyPressed -= OnGamepadAnyKeyPressed;
			}
			m_GamepadUIInputBlocked = false;
		}
		InputManager.SetGamepadUIInputMap("MainInput", isEnable: true);
	}

	private void OnGamepadAnyKeyPressed(InputControl _)
	{
		InputManager.SetGamepadUIInputMap("MainInput", isEnable: false);
	}

	private void EnterGameplayUIState()
	{
		if (!m_GameplayUIStateActive)
		{
			m_GameplayUIStateActive = true;
			string text = "pageLevelSimulator";
			Page page = UIManager.GetPage(text);
			if (page == null || !page.isShowed)
			{
				text = UIPageName.pageMainCity;
				page = UIManager.GetPage(text);
			}
			if (page != null)
			{
				m_GameplayInputPageName = text;
				m_PreviousGameplayInputMap = page.overrideInputMap;
				page.overrideInputMap = EInputMapType.FarmOneStrokeInputMap;
			}
			AzurWorld.PlayableUnitMgr?.Dispatch(EPlayableEvent.OnMainCityModuleStateChanged, VarList.Get() < value: true);
		}
	}

	private void ExitGameplayUIState()
	{
		if (!m_GameplayUIStateActive)
		{
			return;
		}
		m_GameplayUIStateActive = false;
		if (!string.IsNullOrEmpty(m_GameplayInputPageName))
		{
			Page page = UIManager.GetPage(m_GameplayInputPageName);
			if (page != null && page.overrideInputMap == EInputMapType.FarmOneStrokeInputMap)
			{
				page.overrideInputMap = m_PreviousGameplayInputMap;
			}
		}
		m_GameplayInputPageName = null;
		m_PreviousGameplayInputMap = EInputMapType.BlanketInputMap;
		AzurWorld.PlayableUnitMgr?.Dispatch(EPlayableEvent.OnMainCityModuleStateChanged, VarList.Get() < value: false);
	}

	private void BeginFormationLimit()
	{
		HideFormationUI();
		if (!string.IsNullOrEmpty(m_FormationForbidReason))
		{
			return;
		}
		FunctionModuleForbidManager functionModuleForbidMgr = AzurWorld.FunctionModuleForbidMgr;
		if (functionModuleForbidMgr != null)
		{
			string text = StringTool.Format("FarmOneStroke_Formation_{0}_{1}_{2}", Playable?.id ?? 0, objIndex, version);
			ForbidReasonBuilder reasonBuilder = functionModuleForbidMgr.reasonBuilder;
			reasonBuilder.StartBuild(isCustomReason: true, EForbidReasonType.Common, text);
			reasonBuilder.AddShowFlyMsgForbidAction(EForbidModuleType.SwitchHero, "notice_transform_01");
			reasonBuilder.AddShowFlyMsgForbidAction(EForbidModuleType.Formation, "notice_transform_02");
			ForbidReason forbidReason = reasonBuilder.FinishBuild();
			if (!functionModuleForbidMgr.TryRegisterForbidReason(forbidReason))
			{
				ClassManager.Free(forbidReason);
				return;
			}
			m_FormationForbidReason = text;
			functionModuleForbidMgr.Forbid(EForbidModuleType.SwitchHero, text);
			functionModuleForbidMgr.Forbid(EForbidModuleType.Formation, text);
		}
	}

	private void HideFormationUI()
	{
		if (m_FormationUIRoot == null)
		{
			m_FormationUIRoot = UIManager.GetPage(UIPageName.pageMainCity)?.moduleCtrl?.GetSubModule("moduleHero")?.obj;
			if (m_FormationUIRoot == null)
			{
				return;
			}
			m_FormationUIWasActive = m_FormationUIRoot.activeSelf;
		}
		if (m_FormationUIRoot.activeSelf)
		{
			m_FormationUIRoot.SetActive(value: false);
		}
	}

	private void EndFormationLimit()
	{
		if (!string.IsNullOrEmpty(m_FormationForbidReason))
		{
			AzurWorld.FunctionModuleForbidMgr?.UnRegisterForbidReason(m_FormationForbidReason);
			m_FormationForbidReason = null;
		}
		if (m_FormationUIRoot != null)
		{
			m_FormationUIRoot.SetActive(m_FormationUIWasActive);
		}
		m_FormationUIRoot = null;
		m_FormationUIWasActive = false;
	}

	private bool CanUseShovel()
	{
		TraceShovelAvailability(force: false);
		if (!m_Running || m_InCameraCut || m_bFinalShowStart || m_WateringGrowShovelLockCount > 0 || !m_HasActiveShovelGrid || m_PlayerTrans == null || m_Controller == null || InputManager.currentInputMapType != EInputMapType.FarmOneStrokeInputMap)
		{
			return false;
		}
		if (!m_GridCenterCache.TryGetValue(m_ActiveShovelGrid, out var value))
		{
			return false;
		}
		Vector3 vector = m_PlayerTrans.position - value;
		return vector.x * vector.x + vector.z * vector.z <= 1f;
	}

	private Vector3 GetShovelButtonWorldPosition()
	{
		return m_GridCenterCache.get_Item(m_ActiveShovelGrid);
	}

	private void TryShovelActiveGrid()
	{
		TraceShovelAvailability(force: true);
		if (CanUseShovel())
		{
			int2 activeShovelGrid = m_ActiveShovelGrid;
			if (m_Controller.OnShovelInteractTriggered(activeShovelGrid))
			{
				m_QueuedSowVisualGrids.Remove(activeShovelGrid);
				m_KiBoController?.RemovePendingSow(activeShovelGrid);
				m_KiBoController?.OnShovelTriggered();
			}
		}
	}

	private void ClearShovelState()
	{
		m_HasActiveShovelGrid = false;
		m_ActiveShovelGrid = new int2(-1, -1);
		UIManager.GetPage<PageFarmOneStroke>("PageFarmOneStroke")?.HideShovel();
	}

	private void TraceShovelOpenRequest()
	{
		m_ShovelDiagPollSeconds = 0f;
		m_ShovelDiagHasAvailability = false;
		m_ShovelDiagHasSnapshot = false;
		UIManager.GetPageConfig<PageFarmOneStroke>();
		UIManager.GetPageConfig("PageFarmOneStroke");
		Type[] types = VirtualMachineManager.GetTypes(PageConfigMapTypesGetter.GroupId);
		if (types != null)
		{
			for (int i = 0; i < types.Length && types[i] != typeof(PageFarmOneStroke); i++)
			{
			}
		}
	}

	private void TickShovelDiagnostics(float deltaTime)
	{
		if (m_Running)
		{
			m_ShovelDiagPollSeconds += Mathf.Max(0f, deltaTime);
			if (!(m_ShovelDiagPollSeconds < 1f))
			{
				m_ShovelDiagPollSeconds = 0f;
				TraceShovelAvailability(force: false);
				TraceShovelPageSnapshot("Poll", force: false);
			}
		}
	}

	private void TraceShovelAvailability(bool force)
	{
		EShovelDiagBlock eShovelDiagBlock = EShovelDiagBlock.Ready;
		if (!m_Running)
		{
			eShovelDiagBlock |= EShovelDiagBlock.NotRunning;
		}
		if (m_InCameraCut)
		{
			eShovelDiagBlock |= EShovelDiagBlock.CameraCut;
		}
		if (m_bFinalShowStart)
		{
			eShovelDiagBlock |= EShovelDiagBlock.FinalShow;
		}
		if (m_WateringGrowShovelLockCount > 0)
		{
			eShovelDiagBlock |= EShovelDiagBlock.WateringGrowLocked;
		}
		if (!m_HasActiveShovelGrid)
		{
			eShovelDiagBlock |= EShovelDiagBlock.NoActiveGrid;
		}
		if (m_PlayerTrans == null)
		{
			eShovelDiagBlock |= EShovelDiagBlock.NoPlayer;
		}
		if (m_Controller == null)
		{
			eShovelDiagBlock |= EShovelDiagBlock.NoController;
		}
		EInputMapType currentInputMapType = InputManager.currentInputMapType;
		if (currentInputMapType != EInputMapType.FarmOneStrokeInputMap)
		{
			eShovelDiagBlock |= EShovelDiagBlock.WrongInputMap;
		}
		bool flag = m_GridCenterCache.TryGetValue(m_ActiveShovelGrid, out var value);
		if (!flag)
		{
			eShovelDiagBlock |= EShovelDiagBlock.MissingGridCenter;
		}
		Vector3 vector = ((m_PlayerTrans != null) ? m_PlayerTrans.position : Vector3.zero);
		if (flag && m_PlayerTrans != null)
		{
			Vector3 vector2 = vector - value;
			if (vector2.x * vector2.x + vector2.z * vector2.z > 1f)
			{
				eShovelDiagBlock |= EShovelDiagBlock.OutsideRange;
			}
		}
		if (force || !m_ShovelDiagHasAvailability || m_ShovelDiagLastBlockMask != (int)eShovelDiagBlock || !m_ShovelDiagLastGrid.Equals(m_ActiveShovelGrid) || m_ShovelDiagLastInputMap != currentInputMapType)
		{
			m_ShovelDiagHasAvailability = true;
			m_ShovelDiagLastBlockMask = (int)eShovelDiagBlock;
			m_ShovelDiagLastGrid = m_ActiveShovelGrid;
			m_ShovelDiagLastInputMap = currentInputMapType;
		}
	}

	private void OnShovelDiagInteractKey(bool pressed)
	{
		if (pressed)
		{
			TraceShovelInput("F");
		}
	}

	private void OnShovelDiagGamepadKey(bool pressed)
	{
		if (pressed)
		{
			TraceShovelInput("Gamepad");
		}
	}

	private void TraceShovelInput(string key)
	{
		TraceShovelAvailability(force: true);
		TraceShovelPageSnapshot("InputReceived", force: true);
	}

	private static ModuleCommonInteract GetShovelDiagModule(Page page)
	{
		if (page == null)
		{
			return null;
		}
		if (page.modules != null)
		{
			foreach (KeyValuePair<Type, UIEntity> module in page.modules)
			{
				if (module.Value is ModuleCommonInteract result)
				{
					return result;
				}
			}
		}
		if (page.multiModules == null)
		{
			return null;
		}
		foreach (KeyValuePair<int, Dictionary<Type, UIEntity>> multiModule in page.multiModules)
		{
			if (multiModule.Value == null)
			{
				continue;
			}
			foreach (KeyValuePair<Type, UIEntity> item in multiModule.Value)
			{
				if (item.Value is ModuleCommonInteract result2)
				{
					return result2;
				}
			}
		}
		return null;
	}

	private static CellInteractItem GetShovelDiagCell(ModuleCommonInteract module)
	{
		if (module == null)
		{
			return null;
		}
		if (module.components != null)
		{
			foreach (KeyValuePair<Type, UIComponent> component in module.components)
			{
				if (component.Value is TableComponent<CellInteractItem> tableComponent && tableComponent.TryGetCell(0, out var cell))
				{
					return cell;
				}
			}
		}
		if (module.multiComponents == null)
		{
			return null;
		}
		foreach (KeyValuePair<int, Dictionary<Type, UIComponent>> multiComponent in module.multiComponents)
		{
			if (multiComponent.Value == null)
			{
				continue;
			}
			foreach (KeyValuePair<Type, UIComponent> item in multiComponent.Value)
			{
				if (item.Value is TableComponent<CellInteractItem> tableComponent2 && tableComponent2.TryGetCell(0, out var cell2))
				{
					return cell2;
				}
			}
		}
		return null;
	}

	private void TraceShovelPageSnapshot(string stage, bool force)
	{
		PageConfig pageConfig = UIManager.GetPageConfig("PageFarmOneStroke");
		Page page = ((pageConfig.isValid && UIManager.HasGroup(pageConfig.group)) ? UIManager.GetPage("PageFarmOneStroke") : null);
		GameObject gameObject = page?.gameObject;
		Canvas canvas = page?.canvas;
		ModuleCommonInteract shovelDiagModule = GetShovelDiagModule(page);
		CellInteractItem shovelDiagCell = GetShovelDiagCell(shovelDiagModule);
		bool flag = (page?.options as PageFarmOneStrokeOptions)?.canShovel?.Target == this;
		m_ShovelDiagCanvasGroups.Clear();
		m_ShovelDiagImages.Clear();
		if (gameObject != null)
		{
			gameObject.GetComponentsInChildren(includeInactive: true, m_ShovelDiagCanvasGroups);
			gameObject.GetComponentsInChildren(includeInactive: true, m_ShovelDiagImages);
			Transform parent = gameObject.transform.parent;
			int num = 0;
			while (parent != null && num < 8)
			{
				if (parent.TryGetComponent<CanvasGroup>(out var component))
				{
					m_ShovelDiagCanvasGroups.Add(component);
				}
				num++;
				parent = parent.parent;
			}
		}
		int num2 = ((gameObject != null) ? gameObject.GetInstanceID() : 0);
		num2 = (int)(num2 * 31 + (page?.status ?? EUIStatus.None));
		num2 = num2 * 31 + (flag ? 1 : 0);
		num2 = num2 * 31 + ((gameObject != null && gameObject.activeInHierarchy) ? 1 : 0);
		num2 = num2 * 31 + ((canvas != null && canvas.enabled) ? 1 : 0);
		num2 = (int)(num2 * 31 + ((shovelDiagModule != null) ? (shovelDiagModule.status + 1) : EUIStatus.None));
		num2 = (int)(num2 * 31 + ((shovelDiagCell != null) ? (shovelDiagCell.status + 1) : EUIStatus.None));
		num2 = num2 * 31 + ((shovelDiagCell != null && shovelDiagCell.IsIconReady) ? 1 : 0);
		for (int i = 0; i < m_ShovelDiagCanvasGroups.Count; i++)
		{
			CanvasGroup canvasGroup = m_ShovelDiagCanvasGroups.get_Item(i);
			num2 = num2 * 31 + canvasGroup.alpha.GetHashCode();
			num2 = num2 * 31 + (canvasGroup.gameObject.activeInHierarchy ? 1 : 0);
		}
		for (int j = 0; j < m_ShovelDiagImages.Count; j++)
		{
			Image image = m_ShovelDiagImages.get_Item(j);
			num2 = num2 * 31 + ((image.sprite != null) ? image.sprite.GetInstanceID() : 0);
			num2 = num2 * 31 + image.color.a.GetHashCode();
			num2 = num2 * 31 + ((image.enabled && image.gameObject.activeInHierarchy) ? 1 : 0);
			num2 = num2 * 31 + ((image is LImage { IsLoading: not false }) ? 1 : 0);
			num2 = num2 * 31 + (image.canvasRenderer.cull ? 1 : 0);
		}
		if (force || !m_ShovelDiagHasSnapshot || num2 != m_ShovelDiagLastVisualHash)
		{
			m_ShovelDiagHasSnapshot = true;
			m_ShovelDiagLastVisualHash = num2;
			Camera cam = ((canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay) ? canvas.worldCamera : null);
			if (m_GridCenterCache.TryGetValue(m_ActiveShovelGrid, out var value))
			{
				Camera mainCamera = CameraManager.mainCamera;
				Vector3 vector = ((mainCamera != null) ? mainCamera.WorldToScreenPoint(value) : Vector3.zero);
				vector.x += m_Init.shovelUiHorizontalOffsetPixels;
			}
			for (int k = 0; k < m_ShovelDiagCanvasGroups.Count; k++)
			{
				m_ShovelDiagCanvasGroups.get_Item(k);
			}
			for (int l = 0; l < m_ShovelDiagImages.Count; l++)
			{
				RectTransform rectTransform = m_ShovelDiagImages.get_Item(l).rectTransform;
				RectTransformUtility.WorldToScreenPoint(cam, rectTransform.TransformPoint(rectTransform.rect.center));
			}
		}
	}

	private void BeginCameraCutSession(string cutName, float blendTimeSec, Action onDone)
	{
		m_CameraCutGuardFinished = false;
		m_PendingCameraCutName = cutName;
		m_PendingCameraCutOnDone = onDone;
		BeginCameraCutGuard(cutName);
		float interval = Mathf.Max(1f, blendTimeSec + 0.5f);
		StopCameraCutGuardTimer();
		m_CameraCutGuardTimerId = TimerMgr.instance.Once(OnCameraCutGuardTimeout, interval, "FarmOneStroke_CameraCut_" + cutName);
	}

	private void OnCameraCutGuardComplete()
	{
		if (!m_CameraCutGuardFinished)
		{
			m_CameraCutGuardFinished = true;
			string pendingCameraCutName = m_PendingCameraCutName;
			Action pendingCameraCutOnDone = m_PendingCameraCutOnDone;
			m_PendingCameraCutOnDone = null;
			EndCameraCutGuard(pendingCameraCutName);
			pendingCameraCutOnDone?.Invoke();
		}
	}

	private void OnCameraCutGuardTimeout(float _)
	{
		if (!m_CameraCutGuardFinished)
		{
			OnCameraCutGuardComplete();
		}
	}

	private void BeginCameraCutGuard(string cutName)
	{
		StopCameraCutGuardTimer();
		m_InCameraCut = true;
		SetCameraCutInputForbid(forbid: true);
	}

	private void EndCameraCutGuard(string cutName)
	{
		StopCameraCutGuardTimer();
		m_InCameraCut = false;
		m_CameraCutGuardFinished = true;
		m_PendingCameraCutOnDone = null;
		SetCameraCutInputForbid(forbid: false);
		string.IsNullOrEmpty(cutName);
	}

	private void StopCameraCutGuardTimer()
	{
		if (m_CameraCutGuardTimerId >= 0)
		{
			TimerMgr.instance.Stop(m_CameraCutGuardTimerId);
			m_CameraCutGuardTimerId = -1;
		}
	}

	private void SetCameraCutInputForbid(bool forbid)
	{
		if (m_CameraCutInputForbid != forbid)
		{
			if (forbid)
			{
				InputManager.ForbidInput(fobid: true, CameraCutForbidReason);
				InputManager.SetUIActionEnabled(v: false);
				(AzurWorld.playerMgr.myPlayerData?.playerEntity)?.entity?.Transmit(ETransmitType.ResetPreInputCache, null);
			}
			else
			{
				InputManager.ForbidInput(fobid: false, CameraCutForbidReason);
				InputManager.SetUIActionEnabled(v: true);
			}
			m_CameraCutInputForbid = forbid;
		}
	}

	private void InitCameraCircleRuntime(FarmOneStrokeCameraCircleConfig config)
	{
		m_CameraCircleEnabled = config.enabled && m_GridCenterCache.ContainsKey(config.startCameraGrid) && m_GridCenterCache.ContainsKey(config.aCameraGrid);
		if (!m_CameraCircleEnabled)
		{
			m_CameraCirclesIntersect = false;
			return;
		}
		m_StartCameraCircleCenter = TryGetGridCenter(config.startCameraGrid);
		m_ACameraCircleCenter = TryGetGridCenter(config.aCameraGrid);
		float num = HorizontalDistance(m_StartCameraCircleCenter, m_ACameraCircleCenter);
		m_CameraCirclesIntersect = num <= config.startCameraRadius + config.aCameraRadius;
	}

	private void ResetCameraCircleState()
	{
		m_CurrentCameraType = EFarmOneStrokeCameraType.Start;
		if (!m_CameraCircleEnabled || m_PlayerTrans == null)
		{
			m_WasInStartCameraCircle = false;
			m_WasInACameraCircle = false;
		}
		else
		{
			Vector3 position = m_PlayerTrans.position;
			m_WasInStartCameraCircle = IsInStartCameraCircle(position);
			m_WasInACameraCircle = IsInACameraCircle(position);
		}
	}

	private void TickCameraCircleSwitch()
	{
		if (m_Running && !m_InCameraCut && !m_bFinalShowStart && m_CameraCircleEnabled && !(m_PlayerTrans == null))
		{
			Vector3 position = m_PlayerTrans.position;
			bool flag = IsInStartCameraCircle(position);
			bool flag2 = IsInACameraCircle(position);
			if (m_CameraCirclesIntersect)
			{
				TickIntersectCameraCircles(flag, flag2);
			}
			else
			{
				TickSeparatedCameraCircles(flag, flag2);
			}
			m_WasInStartCameraCircle = flag;
			m_WasInACameraCircle = flag2;
		}
	}

	private void TickSeparatedCameraCircles(bool isInStart, bool isInA)
	{
		if (m_CurrentCameraType == EFarmOneStrokeCameraType.Start)
		{
			if (!m_WasInACameraCircle & isInA)
			{
				SwitchFarmCamera(EFarmOneStrokeCameraType.A);
			}
		}
		else if (!m_WasInStartCameraCircle & isInStart)
		{
			SwitchFarmCamera(EFarmOneStrokeCameraType.Start);
		}
	}

	private void TickIntersectCameraCircles(bool isInStart, bool isInA)
	{
		if (m_CurrentCameraType == EFarmOneStrokeCameraType.Start)
		{
			if ((m_WasInStartCameraCircle && !isInStart) & isInA)
			{
				SwitchFarmCamera(EFarmOneStrokeCameraType.A);
			}
		}
		else if ((m_WasInACameraCircle && !isInA) & isInStart)
		{
			SwitchFarmCamera(EFarmOneStrokeCameraType.Start);
		}
	}

	private void SwitchFarmCamera(EFarmOneStrokeCameraType cameraType)
	{
		if (m_CurrentCameraType != cameraType)
		{
			if (cameraType == EFarmOneStrokeCameraType.Start)
			{
				CutToStartCamera(null);
			}
			else
			{
				CutToACamera(null);
			}
		}
	}

	private bool IsInStartCameraCircle(Vector3 pos)
	{
		float num = Mathf.Max(0f, m_Init.cameraCircleConfig.startCameraRadius);
		return HorizontalDistance(pos, m_StartCameraCircleCenter) <= num;
	}

	private bool IsInACameraCircle(Vector3 pos)
	{
		float num = Mathf.Max(0f, m_Init.cameraCircleConfig.aCameraRadius);
		return HorizontalDistance(pos, m_ACameraCircleCenter) <= num;
	}

	private static float HorizontalDistance(Vector3 a, Vector3 b)
	{
		a.y = 0f;
		b.y = 0f;
		return Vector3.Distance(a, b);
	}

	private void CutToStartCamera(Action onDone)
	{
		Transform transform = ResolveCameraAnchorByTag(m_Init.cameraAnchorStartTag, ref m_CameraStartAnchor, "FarmOneStrokeCameraStart", usePlayableRoot: true) ?? m_PlayerTrans;
		if (transform == null)
		{
			onDone?.Invoke();
			return;
		}
		float num = Mathf.Max(0f, m_Init.cameraBlendStart);
		BeginCameraCutSession("开始机位", num, onDone);
		CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
		commonArgs.SetValue("LookAt", transform);
		commonArgs.SetValue("BlendStyle", m_Init.cameraBlendStyle);
		AzurWorld.WorldCameraMgr.ChangeToCamera(transform, m_Init.cameraConfigIdStart, num, OnCameraCutGuardComplete, commonArgs);
		commonArgs.Free();
		m_CurrentCameraType = EFarmOneStrokeCameraType.Start;
	}

	private void CutToACamera(Action onDone)
	{
		Transform transform = ResolveCameraAnchorByTag(m_Init.cameraAnchorATag, ref m_CameraAAnchor, "FarmOneStrokeCameraA") ?? ResolveCameraAnchorByTag(m_Init.cameraAnchorStartTag, ref m_CameraStartAnchor, "FarmOneStrokeCameraStart", usePlayableRoot: true);
		if (transform == null)
		{
			onDone?.Invoke();
			return;
		}
		float num = Mathf.Max(0f, m_Init.cameraBlendA);
		BeginCameraCutSession("A地块机位", num, onDone);
		CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
		commonArgs.SetValue("LookAt", transform);
		commonArgs.SetValue("BlendStyle", m_Init.cameraBlendStyle);
		AzurWorld.WorldCameraMgr.ChangeToCamera(transform, m_Init.cameraConfigIdA, num, OnCameraCutGuardComplete, commonArgs);
		commonArgs.Free();
		m_CurrentCameraType = EFarmOneStrokeCameraType.A;
	}

	private void RegisterAllFieldColliderListener()
	{
		RemoveAllFieldColliderListener();
		foreach (KeyValuePair<int, int2> item in m_FieldEntityIdToGrid)
		{
			int key = item.Key;
			int2 value = item.Value;
			if (!(EntityManager.GetEntity(key)?.GetEntity<AliveEntity>()?.model is ICollider collider))
			{
				continue;
			}
			if (!m_ProbeEnterHandlerByFieldEntityId.TryGetValue(key, out var value2))
			{
				int2 captureGrid = value;
				value2 = (ICollisionProbe detector) =>
				{
					OnCollisionProbeEnter(detector, captureGrid);
				};
				m_ProbeEnterHandlerByFieldEntityId.set_Item(key, value2);
			}
			if (!m_ProbeStayHandlerByFieldEntityId.TryGetValue(key, out var value3))
			{
				int2 captureGrid2 = value;
				value3 = (ICollisionProbe detector) =>
				{
					OnRangeDetectorStay(detector, captureGrid2);
				};
				m_ProbeStayHandlerByFieldEntityId.set_Item(key, value3);
			}
			if (!m_ProbeExitHandlerByFieldEntityId.TryGetValue(key, out var value4))
			{
				int2 captureGrid3 = value;
				value4 = (ICollisionProbe detector) =>
				{
					OnRangeDetectorExit(detector, captureGrid3);
				};
				m_ProbeExitHandlerByFieldEntityId.set_Item(key, value4);
			}
			collider.AddCollisionProbeEnterHandler(null, isTrigger: true, ECollisionMask.Hero, value2);
			collider.AddCollisionProbeStayHandler(null, isTrigger: true, ECollisionMask.Hero, value3);
			collider.AddCollisionProbeExitHandler(null, isTrigger: true, ECollisionMask.Hero, value4);
		}
	}

	private void RemoveAllFieldColliderListener()
	{
		foreach (KeyValuePair<int, int2> item in m_FieldEntityIdToGrid)
		{
			int key = item.Key;
			if (EntityManager.GetEntity(key)?.GetEntity<AliveEntity>()?.model is ICollider collider)
			{
				if (m_ProbeEnterHandlerByFieldEntityId.TryGetValue(key, out var value))
				{
					collider.RemoveCollisionProbeEnterHandler(null, ECollisionMask.Hero, value);
				}
				if (m_ProbeStayHandlerByFieldEntityId.TryGetValue(key, out var value2))
				{
					collider.RemoveCollisionProbeStayHandler(null, ECollisionMask.Hero, value2);
				}
				if (m_ProbeExitHandlerByFieldEntityId.TryGetValue(key, out var value3))
				{
					collider.RemoveCollisionProbeExitHandler(null, ECollisionMask.Hero, value3);
				}
			}
		}
		m_ProbeEnterHandlerByFieldEntityId.Clear();
		m_ProbeStayHandlerByFieldEntityId.Clear();
		m_ProbeExitHandlerByFieldEntityId.Clear();
	}

	private void OnCollisionProbeEnter(ICollisionProbe probe, int2 grid)
	{
		if (!m_Running || !IsMainControlDetector(probe) || m_Controller == null || !m_Controller.Initialized)
		{
			return;
		}
		if (!m_HasCurrentField)
		{
			m_HasCurrentField = true;
			m_CurrentFieldGrid = grid;
			m_Controller.OnEnterField(grid, m_Init.startGrid, hasFromGrid: false);
			HandleKiBoFieldEnter(grid);
			if (m_Controller.PlayerState == EFarmPlayerActionState.ProcessState)
			{
				m_Controller.RefreshShovelForGrid(grid);
			}
		}
		else if (!m_CurrentFieldGrid.Equals(grid))
		{
			int2 currentFieldGrid = m_CurrentFieldGrid;
			m_Controller.OnExitField(currentFieldGrid);
			HandleKiBoFieldExit(currentFieldGrid);
			m_CurrentFieldGrid = grid;
			m_Controller.OnEnterField(grid, currentFieldGrid, hasFromGrid: true);
			HandleKiBoFieldEnter(grid);
			if (m_Controller.PlayerState == EFarmPlayerActionState.ProcessState)
			{
				m_Controller.RefreshShovelForGrid(grid);
			}
		}
	}

	private void OnRangeDetectorStay(ICollisionProbe probe, int2 grid)
	{
		if (m_Running && IsMainControlDetector(probe) && m_Controller != null && m_Controller.Initialized && m_HasCurrentField && m_CurrentFieldGrid.Equals(grid))
		{
			m_Controller.OnStayField(grid);
			if (m_Controller.PlayerState == EFarmPlayerActionState.ProcessState)
			{
				m_Controller.RefreshShovelForGrid(grid);
			}
		}
	}

	private void OnRangeDetectorExit(ICollisionProbe probe, int2 grid)
	{
		if (m_Running && IsMainControlDetector(probe) && m_Controller != null && m_Controller.Initialized && m_HasCurrentField && m_CurrentFieldGrid.Equals(grid))
		{
			m_Controller.OnExitField(grid);
			HandleKiBoFieldExit(grid);
			m_HasCurrentField = false;
		}
	}

	private bool IsMainControlDetector(ICollisionProbe probe)
	{
		EntityHandle entityHandle = (probe as IEntityCollisionProbe)?.entityHandle;
		if (entityHandle == null || !entityHandle.IsValid())
		{
			return false;
		}
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null || !controllingEntity.IsValid() || controllingEntity.entity == null)
		{
			return false;
		}
		return entityHandle.entity?.data?.entityId == controllingEntity.entity.data.entityId;
	}

	private void TrySyncCurrentFieldFromGroundCollider()
	{
		if (TryGetCurrentGroundFieldGrid(out var grid) && (!m_HasCurrentField || !m_CurrentFieldGrid.Equals(grid)))
		{
			m_HasCurrentField = true;
			m_CurrentFieldGrid = grid;
			m_Controller?.OnEnterField(grid, m_Init.startGrid, hasFromGrid: false);
		}
	}

	private void ForceEnterStartGrid()
	{
		m_HasCurrentField = true;
		m_CurrentFieldGrid = m_Init.startGrid;
		m_Controller?.OnEnterField(m_Init.startGrid, m_Init.startGrid, hasFromGrid: false);
		HandleKiBoFieldEnter(m_Init.startGrid);
		FarmOneStrokeController controller = m_Controller;
		if (controller != null && controller.PlayerState == EFarmPlayerActionState.ProcessState)
		{
			m_Controller.RefreshShovelForGrid(m_Init.startGrid);
		}
	}

	private bool TryGetCurrentGroundFieldGrid(out int2 grid)
	{
		grid = int2.zero;
		HeroEntity heroEntity = EntityManager.ControllingEntity?.GetEntity<HeroEntity>();
		if (heroEntity == null || !heroEntity.IsValid())
		{
			return false;
		}
		Collider collider = heroEntity.characterMovement?.currentGround.collider;
		if (collider == null)
		{
			return false;
		}
		int valueOrDefault = (CollisionManager.GetEntityFromCollider(collider).entityHandle?.entity?.data?.entityId).GetValueOrDefault();
		if (valueOrDefault <= 0)
		{
			return false;
		}
		if (!m_FieldEntityIdToGrid.TryGetValue(valueOrDefault, out var value))
		{
			return false;
		}
		grid = value;
		return true;
	}

	private void RebuildGridCache(List<FarmOneStrokeCellInit> cells)
	{
		m_GridCenterCache.Clear();
		m_GridTagCache.Clear();
		m_FieldEntityIdToGrid.Clear();
		m_LandBorderByGrid.Clear();
		m_LandBorderGridSet.Clear();
		m_QueuedSowVisualGrids.Clear();
		if (cells == null)
		{
			return;
		}
		for (int i = 0; i < cells.Count; i++)
		{
			FarmOneStrokeCellInit farmOneStrokeCellInit = cells.get_Item(i);
			if (!TryResolveCellEntity(farmOneStrokeCellInit.tag, out var eh) || eh == null || !eh.IsValid())
			{
				MJLog.LogError("[播种一笔画] 解析格子实体失败 grid=({0},{1}) tag={2}", farmOneStrokeCellInit.grid.x, farmOneStrokeCellInit.grid.y, farmOneStrokeCellInit.tag, ELogModule.Playable);
				continue;
			}
			Transform transform = eh.entity?.transform?.GetRawTransform();
			if (transform == null)
			{
				MJLog.LogError("[播种一笔画] 格子实体Transform为空 grid=({0},{1}) tag={2}", farmOneStrokeCellInit.grid.x, farmOneStrokeCellInit.grid.y, farmOneStrokeCellInit.tag, ELogModule.Playable);
				continue;
			}
			m_GridCenterCache.set_Item(farmOneStrokeCellInit.grid, transform.position);
			m_GridTagCache.set_Item(farmOneStrokeCellInit.grid, farmOneStrokeCellInit.tag);
			int valueOrDefault = (eh.entity?.data?.entityId).GetValueOrDefault();
			if (valueOrDefault > 0)
			{
				m_FieldEntityIdToGrid.set_Item(valueOrDefault, farmOneStrokeCellInit.grid);
			}
		}
	}

	private bool TryResolveCellEntity(string tag, out EntityHandle eh)
	{
		eh = null;
		if (Playable == null || string.IsNullOrEmpty(tag))
		{
			return false;
		}
		List<PlayableObjectBase> resultList = new List<PlayableObjectBase>();
		if (!Playable.TryGetPlayableObjects(tag, ref resultList) || resultList.Count == 0)
		{
			return false;
		}
		PlayableObjectBase playableObjectBase = resultList.get_Item(0);
		if (playableObjectBase == null)
		{
			return false;
		}
		if (!playableObjectBase.TryGetWorldEntity(out var entityHandle) || entityHandle == null || !entityHandle.IsValid())
		{
			return false;
		}
		eh = entityHandle;
		return true;
	}

	private void ResolveWrongFlagAnchor()
	{
		m_WrongFlagTrans = null;
		m_WrongFlagY = 0f;
		if (TryResolveCellEntity("wrongflag", out var eh) && eh != null && eh.IsValid())
		{
			Transform transform = eh.entity?.transform?.GetRawTransform();
			if (!(transform == null))
			{
				m_WrongFlagTrans = transform;
				m_WrongFlagY = transform.position.y;
			}
		}
	}

	private bool TryResolveCameraAnchorPose(string tag, out Vector3 position, out Quaternion rotation)
	{
		position = Vector3.zero;
		rotation = Quaternion.identity;
		if (string.IsNullOrEmpty(tag) || Playable == null || !Playable.TryGetFirstPlayableObject(tag, out var target) || target?.Cfg == null)
		{
			return false;
		}
		position = target.GetWorldPosition();
		rotation = target.GetWorldRotation();
		return true;
	}

	private Transform ResolveCameraAnchorByTag(string tag, ref Transform anchor, string anchorName, bool usePlayableRoot = false)
	{
		if (!TryResolveCameraAnchorPose(tag, out var position, out var rotation))
		{
			Transform transform = Playable?.node?.RootTrans;
			if (!usePlayableRoot || !string.IsNullOrEmpty(tag) || transform == null)
			{
				return null;
			}
			position = transform.position;
			rotation = transform.rotation;
		}
		if (anchor == null)
		{
			anchor = new GameObject(anchorName).transform;
			anchor.SetParent(Playable?.node?.RootTrans, worldPositionStays: false);
		}
		anchor.SetPositionAndRotation(position, rotation);
		return anchor;
	}

	private void ReleaseCameraAnchors()
	{
		if (m_CameraStartAnchor != null)
		{
			m_CameraStartAnchor.SetParent(null, worldPositionStays: true);
			UnityEngine.Object.Destroy(m_CameraStartAnchor.gameObject, 0.2f);
		}
		if (m_CameraAAnchor != null)
		{
			m_CameraAAnchor.SetParent(null, worldPositionStays: true);
			UnityEngine.Object.Destroy(m_CameraAAnchor.gameObject, 0.2f);
		}
		m_CameraStartAnchor = null;
		m_CameraAAnchor = null;
	}

	private Transform ResolveAnchorByTag(string tag)
	{
		if (string.IsNullOrEmpty(tag))
		{
			return null;
		}
		if (Playable == null)
		{
			return null;
		}
		List<PlayableObjectBase> resultList = new List<PlayableObjectBase>();
		if (!Playable.TryGetPlayableObjects(tag, ref resultList) || resultList.Count == 0)
		{
			return null;
		}
		PlayableObjectBase playableObjectBase = resultList.get_Item(0);
		if (playableObjectBase == null)
		{
			return null;
		}
		if (!playableObjectBase.TryGetWorldEntity(out var entityHandle) || entityHandle == null || !entityHandle.IsValid())
		{
			return null;
		}
		return entityHandle.entity?.transform?.GetRawTransform();
	}

	private static FarmOneStrokeCellInit? FindCellInit(List<FarmOneStrokeCellInit> cells, int2 grid)
	{
		if (cells == null)
		{
			return null;
		}
		for (int i = 0; i < cells.Count; i++)
		{
			if (cells.get_Item(i).grid.Equals(grid))
			{
				return cells.get_Item(i);
			}
		}
		return null;
	}

	private Vector3 TryGetGridCenter(int2 grid)
	{
		if (m_GridCenterCache.TryGetValue(grid, out var value))
		{
			return value;
		}
		return new Vector3(-1f, -1f, -1f);
	}

	private void RebuildLandBorderCache(List<FarmOneStrokeCellInit> cells)
	{
		m_LandBorderByGrid.Clear();
		m_LandBorderGridSet.Clear();
		if (cells == null)
		{
			return;
		}
		for (int i = 0; i < cells.Count; i++)
		{
			FarmOneStrokeCellInit farmOneStrokeCellInit = cells.get_Item(i);
			EntityHandle entityByGrid = GetEntityByGrid(farmOneStrokeCellInit.grid);
			Transform childTrans = GetChildTrans(entityByGrid, "LandBorder");
			if (!(childTrans == null))
			{
				LandBorderVisual landBorderVisual = new LandBorderVisual
				{
					root = childTrans
				};
				for (int j = 0; j < landBorderVisual.corners.Length; j++)
				{
					landBorderVisual.corners[j] = childTrans.Find($"corner{j}");
				}
				for (int k = 0; k < landBorderVisual.edges.Length; k++)
				{
					landBorderVisual.edges[k] = childTrans.Find($"edge{k}");
				}
				for (int l = 0; l < landBorderVisual.turns.Length; l++)
				{
					landBorderVisual.turns[l] = childTrans.Find($"turn{l}");
				}
				m_LandBorderByGrid.set_Item(farmOneStrokeCellInit.grid, landBorderVisual);
				m_LandBorderGridSet.Add(farmOneStrokeCellInit.grid);
			}
		}
	}

	private void ApplyLandBorderScale(EntityHandle entityHandle, Transform borderRoot)
	{
		Transform childTrans = GetChildTrans(entityHandle, "fbx_homeland_land_dry_06_lod0");
		if (!(childTrans == null))
		{
			Vector3 localScale = borderRoot.localScale;
			Vector3 localScale2 = childTrans.localScale;
			localScale.x = Mathf.Abs(localScale2.x) / 0.5f;
			localScale.z = Mathf.Abs(localScale2.z) / 0.5f;
			borderRoot.localScale = localScale;
		}
	}

	private void RefreshLandBorders()
	{
		foreach (KeyValuePair<int2, LandBorderVisual> item in m_LandBorderByGrid)
		{
			RefreshLandBorder(item.Key, item.Value);
		}
	}

	private void RefreshLandBorder(int2 grid, LandBorderVisual visual)
	{
		if (!(visual?.root == null))
		{
			visual.root.gameObject.SetActive(value: true);
			for (int i = 0; i < visual.corners.Length; i++)
			{
				SetActive(visual.corners[i], !CheckFarmLandExist(grid, i * 3) && !CheckFarmLandExist(grid, i * 3 + 1) && !CheckFarmLandExist(grid, i * 3 + 2));
			}
			for (int j = 0; j < visual.edges.Length; j++)
			{
				SetActive(visual.edges[j], !CheckFarmLandExist(grid, j / 4 * 3 - 1 + j % 4) && !CheckFarmLandExist(grid, j / 4 * 3 + j % 4));
			}
			for (int k = 0; k < visual.turns.Length; k++)
			{
				SetActive(visual.turns[k], !CheckFarmLandExist(grid, k / 4 * 6 + k % 4 / 2 + 2) && CheckFarmLandExist(grid, k / 2 + 1 + k / 4 * 4 + k % 2 * 2));
			}
		}
	}

	private bool CheckFarmLandExist(int2 grid, int id)
	{
		while (id < 0)
		{
			id += 12;
		}
		while (id > 11)
		{
			id -= 12;
		}
		int2 homeCropLandCheckOffset = GetHomeCropLandCheckOffset(id);
		int2 int5 = new int2(grid.x * 2 + homeCropLandCheckOffset.x, grid.y * 2 + homeCropLandCheckOffset.y);
		int2 item = new int2(FloorDiv(int5.x, 2), FloorDiv(int5.y, 2));
		if (!m_LandBorderGridSet.Contains(item))
		{
			return false;
		}
		int num = int5.x - item.x * 2;
		int num2 = int5.y - item.y * 2;
		if (num >= 0 && num <= 1 && num2 >= 0)
		{
			return num2 <= 1;
		}
		return false;
	}

	private static int2 GetHomeCropLandCheckOffset(int id)
	{
		return id switch
		{
			0 => new int2(1, 2), 
			1 => new int2(2, 2), 
			2 => new int2(2, 1), 
			3 => new int2(2, 0), 
			4 => new int2(2, -1), 
			5 => new int2(1, -1), 
			6 => new int2(0, -1), 
			7 => new int2(-1, -1), 
			8 => new int2(-1, 0), 
			9 => new int2(-1, 1), 
			10 => new int2(-1, 2), 
			11 => new int2(0, 2), 
			_ => int2.zero, 
		};
	}

	private static int FloorDiv(int value, int divisor)
	{
		int num = value / divisor;
		if (value < 0 && value % divisor != 0)
		{
			num--;
		}
		return num;
	}

	private static void SetActive(Transform trans, bool active)
	{
		if (trans != null && trans.gameObject.activeSelf != active)
		{
			trans.gameObject.SetActive(active);
		}
	}

	private void HandleFieldStateEffect(int2 grid, EFarmNormalFieldState from, EFarmNormalFieldState to)
	{
		switch (to)
		{
		case EFarmNormalFieldState.FinalState:
			return;
		case EFarmNormalFieldState.GrowState:
			if (m_QueuedSowVisualGrids.Contains(grid))
			{
				return;
			}
			break;
		}
		if (IsHomeCropPlayerEnabled())
		{
			HandleHomeCropFieldStateEffect(grid, from, to);
			return;
		}
		EntityHandle entityByGrid = GetEntityByGrid(grid);
		SetChildTrans(entityByGrid, "SeedGroup", to == EFarmNormalFieldState.SeedState);
		SetChildTrans(entityByGrid, "GrowGroup", to == EFarmNormalFieldState.GrowState);
	}

	private void ShowFieldFinal(int2 grid)
	{
		PlayFieldAudio("Play_SFX_World_GPO_Puzzle_ZTYBH_Ripe", grid);
		if (IsHomeCropPlayerEnabled())
		{
			Transform cropRootTransform = GetCropRootTransform(grid);
			_mHomeCropPlayer.PlayGrowToHarvestable(grid, cropRootTransform);
			return;
		}
		EntityHandle entityByGrid = GetEntityByGrid(grid);
		SetChildTrans(entityByGrid, "SeedGroup", show: false);
		SetChildTrans(entityByGrid, "GrowGroup", show: false);
		SetChildTrans(entityByGrid, "FinalGroup", show: true);
	}

	private void HandleCellLegalEffect(int2 grid, bool isLegal)
	{
	}

	private void HandlePlayerStateEffect(EFarmPlayerActionState from, EFarmPlayerActionState to)
	{
	}

	private void PlayFinalSequenceAfterWoodDelay(List<int2> order)
	{
		float num = Mathf.Max(0f, m_Init.growToMatureDelayAfterWoodSkillSeconds);
		if (num <= 0f)
		{
			HandleFinalSequenceEffect(order);
			return;
		}
		StopFinalMatureDelayTimer();
		m_FinalMatureDelayTimerId = TimerMgr.instance.Once((float _) =>
		{
			m_FinalMatureDelayTimerId = -1;
			HandleFinalSequenceEffect(order);
		}, num);
	}

	private void HandleFinalSequenceEffect(List<int2> order)
	{
		if (order != null)
		{
			for (int i = 0; i < order.Count; i++)
			{
				ShowFieldFinal(order.get_Item(i));
			}
		}
		m_bFinalShowStart = true;
		float interval = 2f;
		StopFinalSequenceTimer();
		m_FinalSequenceTimerId = TimerMgr.instance.Once((float _) =>
		{
			m_FinalSequenceTimerId = -1;
			m_bFinalShowStart = false;
			DoOnSuccess();
		}, interval);
	}

	private void StopFinalMatureDelayTimer()
	{
		if (m_FinalMatureDelayTimerId >= 0)
		{
			TimerMgr.instance.Stop(m_FinalMatureDelayTimerId);
			m_FinalMatureDelayTimerId = -1;
		}
	}

	private void StopFinalSequenceTimer()
	{
		if (m_FinalSequenceTimerId >= 0)
		{
			TimerMgr.instance.Stop(m_FinalSequenceTimerId);
			m_FinalSequenceTimerId = -1;
		}
	}

	private void StopWaitFinalShowTimer()
	{
		if (m_WaitFinalShowTimerId >= 0)
		{
			TimerMgr.instance.Stop(m_WaitFinalShowTimerId);
			m_WaitFinalShowTimerId = -1;
		}
	}

	private void HandleFieldMarkEffect(int2 grid, EFarmFieldMarkState from, EFarmFieldMarkState to)
	{
		EntityHandle entityByGrid = GetEntityByGrid(grid);
		if (to == EFarmFieldMarkState.None)
		{
			SetChildTrans(entityByGrid, "RightEffect", show: false);
			SetChildTrans(entityByGrid, "WrongEffect", show: false);
		}
		else
		{
			SetChildTrans(entityByGrid, "RightEffect", to == EFarmFieldMarkState.GreenMark);
			SetChildTrans(entityByGrid, "WrongEffect", to == EFarmFieldMarkState.RedMark);
		}
		switch (to)
		{
		case EFarmFieldMarkState.GreenMark:
			PlayFieldAudio("Play_SFX_World_GPO_Puzzle_ZTYBH_Correct", grid);
			break;
		case EFarmFieldMarkState.RedMark:
			PlayFieldAudio("Play_SFX_World_GPO_Puzzle_ZTYBH_Error", grid);
			break;
		}
	}

	private void HideAllFieldGreenMarks()
	{
		foreach (KeyValuePair<int, int2> item in m_FieldEntityIdToGrid)
		{
			EntityHandle entity = EntityManager.GetEntity(item.Key);
			SetChildTrans(entity, "RightEffect", show: false);
		}
	}

	private bool SetChildTrans(EntityHandle entityHandle, string transName, bool show)
	{
		Transform childTrans = GetChildTrans(entityHandle, transName);
		childTrans?.gameObject.SetActive(show);
		return childTrans != null;
	}

	private Transform GetChildTrans(EntityHandle entityHandle, string transName)
	{
		if (!(entityHandle?.entity is AliveEntity { model: var model }))
		{
			return null;
		}
		return model?.Get(transName);
	}

	private void SetWrongFlagVisible(bool show)
	{
		if (!(m_WrongFlagTrans == null) && m_WrongFlagTrans.gameObject.activeSelf != show)
		{
			m_WrongFlagTrans.gameObject.SetActive(show);
		}
	}

	private void ClearAllRuntimeVisuals()
	{
		m_QueuedSowVisualGrids.Clear();
		foreach (KeyValuePair<int, int2> item in m_FieldEntityIdToGrid)
		{
			EntityHandle entity = EntityManager.GetEntity(item.Key);
			ClearFieldRuntimeVisuals(entity);
		}
		ClearHomeCropPlayerAll();
		SetWrongFlagVisible(show: false);
	}

	private void ClearFieldRuntimeVisuals(EntityHandle entityHandle)
	{
		SetChildTrans(entityHandle, "DecorateGroup", show: false);
		SetChildTrans(entityHandle, "SeedGroup", show: false);
		SetChildTrans(entityHandle, "GrowGroup", show: false);
		SetChildTrans(entityHandle, "FinalGroup", show: false);
		SetChildTrans(entityHandle, "RightEffect", show: false);
		SetChildTrans(entityHandle, "WrongEffect", show: false);
	}

	private void InitHomeCropPlayer(FarmOneStrokeInitData initData)
	{
		if (initData.cropSeedId == 0)
		{
			_mHomeCropPlayer = null;
			return;
		}
		if (_mHomeCropPlayer == null)
		{
			_mHomeCropPlayer = new FarmOneStrokeHomeCropPlayer();
		}
		float num = ((initData.seedToGrowVisualFallbackSeconds > 0f) ? initData.seedToGrowVisualFallbackSeconds : 1.5f);
		float growToMatureFallbackSeconds = ((initData.growToMatureVisualFallbackSeconds > 0f) ? initData.growToMatureVisualFallbackSeconds : num);
		_mHomeCropPlayer.Configure(initData.cropSeedId, num, growToMatureFallbackSeconds);
	}

	private bool IsHomeCropPlayerEnabled()
	{
		if (_mHomeCropPlayer != null)
		{
			return m_Init.cropSeedId != 0;
		}
		return false;
	}

	private void HandleHomeCropFieldStateEffect(int2 grid, EFarmNormalFieldState from, EFarmNormalFieldState to)
	{
		Transform cropRootTransform = GetCropRootTransform(grid);
		switch (to)
		{
		case EFarmNormalFieldState.EmptyState:
			_mHomeCropPlayer.ClearGrid(grid);
			break;
		case EFarmNormalFieldState.SeedState:
			_mHomeCropPlayer.ShowSeed(grid, cropRootTransform);
			break;
		case EFarmNormalFieldState.GrowState:
			_mHomeCropPlayer.EnsureGrowState(grid, cropRootTransform);
			break;
		}
	}

	private void PlayQueuedSeedToGrowVisual(int2 grid, Action<bool> onComplete)
	{
		PlayFieldAudio("Play_SFX_World_GPO_Puzzle_ZTYBH_Sprouting", grid);
		if (!IsHomeCropPlayerEnabled())
		{
			PlayLegacySeedToGrowVisual(grid, OnSeedToGrowComplete);
			return;
		}
		Transform cropRootTransform = GetCropRootTransform(grid);
		if (cropRootTransform == null)
		{
			OnSeedToGrowComplete(success: true);
		}
		else
		{
			_mHomeCropPlayer.PlaySeedToGrow(grid, cropRootTransform, OnSeedToGrowComplete);
		}
		void OnSeedToGrowComplete(bool success)
		{
			EndWateringGrowShovelLock();
			onComplete?.Invoke(success);
		}
	}

	private void ShowQueuedSeedVisual(int2 grid)
	{
		if (IsHomeCropPlayerEnabled())
		{
			Transform cropRootTransform = GetCropRootTransform(grid);
			_mHomeCropPlayer.ShowSeed(grid, cropRootTransform);
		}
		else
		{
			EntityHandle entityByGrid = GetEntityByGrid(grid);
			SetChildTrans(entityByGrid, "SeedGroup", show: true);
			SetChildTrans(entityByGrid, "GrowGroup", show: false);
		}
	}

	private void PlayLegacySeedToGrowVisual(int2 grid, Action<bool> onComplete)
	{
		EntityHandle entityByGrid = GetEntityByGrid(grid);
		SetChildTrans(entityByGrid, "SeedGroup", show: false);
		SetChildTrans(entityByGrid, "GrowGroup", show: true);
		onComplete?.Invoke(obj: true);
	}

	private Transform GetCropRootTransform(int2 grid)
	{
		EntityHandle entityByGrid = GetEntityByGrid(grid);
		Transform transform = GetChildTrans(entityByGrid, "CropRoot");
		if ((object)transform == null)
		{
			if (entityByGrid == null)
			{
				return null;
			}
			Entity entity = entityByGrid.entity;
			if (entity == null)
			{
				return null;
			}
			RelativeTransform transform2 = entity.transform;
			if (transform2 == null)
			{
				return null;
			}
			transform = transform2.GetRawTransform();
		}
		return transform;
	}

	private void ClearHomeCropPlayerAll()
	{
		_mHomeCropPlayer?.ClearAll();
	}

	private void OnFieldEntityRemoved(EntityHandle entityHandle)
	{
		if (entityHandle == null || !entityHandle.IsValid())
		{
			return;
		}
		int entityId = entityHandle.entity.data.entityId;
		if (m_FieldEntityIdToGrid.TryGetValue(entityId, out var value))
		{
			if ((object)GetChildTrans(entityHandle, "CropRoot") == null)
			{
				entityHandle.entity.transform.GetRawTransform();
			}
			_mHomeCropPlayer?.ClearGrid(value);
			ClearFieldRuntimeVisuals(entityHandle);
			m_QueuedSowVisualGrids.Remove(value);
			m_FieldEntityIdToGrid.Remove(entityId);
		}
	}

	private void BeginWateringGrowShovelLock()
	{
		m_WateringGrowShovelLockCount++;
		m_Controller?.SetShovelInteractionLocked(locked: true);
	}

	private void EndWateringGrowShovelLock()
	{
		if (m_WateringGrowShovelLockCount > 0)
		{
			m_WateringGrowShovelLockCount--;
		}
		if (m_WateringGrowShovelLockCount > 0)
		{
			return;
		}
		m_Controller?.SetShovelInteractionLocked(locked: false);
		if (m_HasCurrentField)
		{
			FarmOneStrokeController controller = m_Controller;
			if (controller != null && controller.PlayerState == EFarmPlayerActionState.ProcessState)
			{
				m_Controller.RefreshShovelForGrid(m_CurrentFieldGrid);
			}
		}
	}

	private void ResetWateringGrowShovelLock()
	{
		m_WateringGrowShovelLockCount = 0;
		m_Controller?.SetShovelInteractionLocked(locked: false);
	}

	private void InitKiBoController(FarmOneStrokeInitData initData)
	{
		if (initData.followPetConfigId <= 0 && string.IsNullOrEmpty(initData.followPetTag))
		{
			m_KiBoController = null;
			return;
		}
		if (m_KiBoController == null)
		{
			m_KiBoController = new FarmOneStrokeKiBoController();
		}
		m_KiBoController.Init(new FarmOneStrokeKiBoInit
		{
			petConfigId = initData.followPetConfigId,
			petTag = initData.followPetTag,
			followDistance = ((initData.followPetDistance > 0f) ? initData.followPetDistance : 1f),
			followMoveSpeed = ((initData.followPetMoveSpeed > 0f) ? initData.followPetMoveSpeed : 2f),
			sowMoveSpeed = ((initData.followPetSowMoveSpeed > 0f) ? initData.followPetSowMoveSpeed : 2f),
			waterPuzzleTimelineName = initData.waterPuzzleTimelineName,
			waterPuzzleFallbackSeconds = ((initData.waterPuzzleFallbackSeconds > 0f) ? initData.waterPuzzleFallbackSeconds : 1.2f),
			waterPuzzleEffectScale = ((initData.effectScale_Q1 > 0f) ? initData.effectScale_Q1 : 1f),
			seedToGrowDelayAfterWaterSkillSeconds = Mathf.Max(0f, initData.seedToGrowDelayAfterWaterSkillSeconds),
			seedToGrowVisualFallbackSeconds = ((initData.seedToGrowVisualFallbackSeconds > 0f) ? initData.seedToGrowVisualFallbackSeconds : 1.5f),
			playableUnit = Playable,
			playerTransform = m_PlayerTrans,
			getGridCenter = TryGetGridCenter,
			getGridTag = TryGetGridTag,
			getFieldEntity = GetEntityByGrid,
			hasSeedPendingWatering = (int2 grid) => m_QueuedSowVisualGrids.Contains(grid),
			onWateringStarted = (GameObject gameObject) =>
			{
				BeginWateringGrowShovelLock();
				PlayAudio("Play_SFX_World_GPO_Puzzle_ZTYBH_Pet_Watering", gameObject);
			},
			onFieldSeedToGrowVisual = PlayQueuedSeedToGrowVisual,
			onFieldGrowConfirmed = (int2 grid) =>
			{
				m_QueuedSowVisualGrids.Remove(grid);
				if (m_HasCurrentField && m_CurrentFieldGrid.Equals(grid))
				{
					FarmOneStrokeController controller = m_Controller;
					if (controller != null && controller.PlayerState == EFarmPlayerActionState.ProcessState)
					{
						m_Controller.RefreshShovelForGrid(grid);
					}
				}
			},
			getLatestLegalGrid = () => m_Controller?.LatestProcessLegalGrid ?? m_Init.startGrid,
			getPlayerState = () => m_Controller?.PlayerState ?? EFarmPlayerActionState.ProcessState
		});
	}

	private void OnFieldSowStarted(int2 grid)
	{
		PlayFieldAudio("Play_SFX_World_GPO_Puzzle_ZTYBH_Planting", grid);
		if (m_KiBoController != null)
		{
			m_QueuedSowVisualGrids.Add(grid);
			ShowQueuedSeedVisual(grid);
		}
		m_KiBoController?.OnFieldSowStarted(grid);
	}

	private void HandleKiBoFieldEnter(int2 grid)
	{
		if (m_KiBoController != null && m_Controller != null)
		{
			FarmOneStrokeCellInit? farmOneStrokeCellInit = FindCellInit(m_Init.cells, grid);
			if (farmOneStrokeCellInit.HasValue && farmOneStrokeCellInit.Value.fieldType == EFarmFieldType.DecorateField && m_Controller.PlayerState == EFarmPlayerActionState.ProcessState)
			{
				m_KiBoController.OnDecorateFieldEnter();
			}
		}
	}

	private void HandleKiBoFieldExit(int2 grid)
	{
		if (m_KiBoController != null)
		{
			FarmOneStrokeCellInit? farmOneStrokeCellInit = FindCellInit(m_Init.cells, grid);
			if (farmOneStrokeCellInit.HasValue && farmOneStrokeCellInit.Value.fieldType == EFarmFieldType.DecorateField)
			{
				m_KiBoController.OnDecorateFieldExit();
			}
		}
	}

	private string TryGetGridTag(int2 grid)
	{
		if (!m_GridTagCache.TryGetValue(grid, out var value))
		{
			return null;
		}
		return value;
	}

	private void InitWoodKiBoController(FarmOneStrokeInitData initData)
	{
		if (initData.woodPetConfigId <= 0)
		{
			m_WoodKiBoController = null;
			return;
		}
		if (m_WoodKiBoController == null)
		{
			m_WoodKiBoController = new FarmOneStrokeWoodKiBoController();
		}
		m_WoodKiBoController.Init(new FarmOneStrokeWoodKiBoInit
		{
			petConfigId = initData.woodPetConfigId,
			spawnLocalOffset = initData.woodPetSpawnLocalOffset,
			spawnRotationY = initData.woodPetSpawnRotationY,
			getSpawnAnchor = () => ResolveAnchorByTag("interact"),
			getTargetWorldPos = () => GetFinTarWorldPosition(m_Init.finTarTag),
			getTargetEntity = () => (!TryResolvePlayableEntity(m_Init.finTarTag, out var entityHandle)) ? null : entityHandle,
			onFinalSkillStarted = (GameObject gameObject) =>
			{
				PlayAudio("Play_SFX_World_GPO_Puzzle_ZTYBH_Pet_Skill", gameObject);
			}
		});
	}

	private void BeginEntryNpcAndWoodKiBo()
	{
		TryCaptureEntryNpcOriginalTransform();
		m_WoodKiBoController?.Start();
	}

	private void RestoreEntryNpcAndDestroyWoodKiBo()
	{
		m_WoodKiBoController?.Stop();
		RestoreEntryNpcOriginalTransform();
	}

	private Vector3 GetFinTarWorldPosition(string finTarTag)
	{
		if (TryResolvePlayableTransform(finTarTag, out var transform) && transform != null)
		{
			return transform.position;
		}
		return TryGetGridCenter(m_Init.endGrid);
	}

	private void TryCaptureEntryNpcOriginalTransform()
	{
		if (!m_HasEntryNpcSnapshot && !string.IsNullOrEmpty(m_Init.entryNpcTag) && TryResolvePlayableTransform(m_Init.entryNpcTag, out var transform) && !(transform == null))
		{
			m_EntryNpcTransform = transform;
			m_EntryNpcOriginalPos = transform.position;
			m_EntryNpcOriginalRot = transform.rotation;
			m_HasEntryNpcSnapshot = true;
		}
	}

	private void RestoreEntryNpcOriginalTransform()
	{
		if (m_HasEntryNpcSnapshot && !(m_EntryNpcTransform == null))
		{
			m_EntryNpcTransform.position = m_EntryNpcOriginalPos;
			m_EntryNpcTransform.rotation = m_EntryNpcOriginalRot;
		}
	}

	private bool TryResolvePlayableTransform(string tag, out Transform transform)
	{
		transform = ResolveAnchorByTag(tag);
		return transform != null;
	}

	private bool TryResolvePlayableEntity(string tag, out EntityHandle entityHandle)
	{
		entityHandle = null;
		if (Playable == null || string.IsNullOrEmpty(tag))
		{
			return false;
		}
		List<PlayableObjectBase> resultList = new List<PlayableObjectBase>();
		if (!Playable.TryGetPlayableObjects(tag, ref resultList) || resultList.Count == 0)
		{
			return false;
		}
		PlayableObjectBase playableObjectBase = resultList.get_Item(0);
		if (playableObjectBase == null)
		{
			return false;
		}
		if (!playableObjectBase.TryGetWorldEntity(out var entityHandle2) || entityHandle2 == null || !entityHandle2.IsValid())
		{
			return false;
		}
		entityHandle = entityHandle2;
		return true;
	}

	private void PlayFieldAudio(string eventName, int2 grid)
	{
		GameObject gameObject = GetEntityByGrid(grid)?.entity?.transform?.GetRawTransform()?.gameObject;
		PlayAudio(eventName, gameObject);
	}

	private void PlayAudio(string eventName, GameObject gameObject)
	{
		if (m_AudioEnabled && !string.IsNullOrEmpty(eventName) && !(gameObject == null))
		{
			AudioSourceWrap item = AudioManager.Play(eventName, gameObject);
			m_AudioWraps.Add(item);
		}
	}

	private void StopAllAudio()
	{
		for (int num = m_AudioWraps.Count - 1; num >= 0; num--)
		{
			AudioSourceWrap audioSourceWrap = m_AudioWraps.get_Item(num);
			if (audioSourceWrap.IsValid())
			{
				audioSourceWrap.Stop();
			}
		}
		m_AudioWraps.Clear();
	}

	private void CleanupRuntime()
	{
		m_StartPending = false;
		m_StartWaitSeconds = 0f;
		m_StartPollSeconds = 0f;
		m_AudioEnabled = false;
		StopAllAudio();
		m_KiBoController?.Stop();
		m_WoodKiBoController?.Stop();
		ResetWateringGrowShovelLock();
		ClearShovelState();
		RemoveAllFieldColliderListener();
		AzurWorld.WorldCameraMgr.ExitCamera(0.2f);
		EndCameraCutGuard(null);
		StopShovelInputAndUI();
		EndFormationLimit();
		m_HasCurrentField = false;
		m_CurrentFieldGrid = int2.zero;
		SetWrongFlagVisible(show: false);
		m_Running = false;
		SetGamepadShortcutRHidden(hidden: false);
		m_PlayerTrans = null;
		m_bFinalShowStart = false;
		StopWaitFinalShowTimer();
		StopFinalMatureDelayTimer();
		StopFinalSequenceTimer();
	}

	private static void SetGamepadShortcutRHidden(bool hidden)
	{
		PageShortcutGuidePc.IsGamepadShortcutRHidden = hidden;
		if (UIManager.GetPage("pageShortcutGuidePc") is PageShortcutGuidePc pageShortcutGuidePc)
		{
			pageShortcutGuidePc.RefreshAll();
		}
	}

	private EntityHandle GetEntityByGrid(int2 grid)
	{
		foreach (KeyValuePair<int, int2> item in m_FieldEntityIdToGrid)
		{
			if (item.Value.Equals(grid))
			{
				return EntityManager.GetEntity(item.Key);
			}
		}
		return null;
	}
}
