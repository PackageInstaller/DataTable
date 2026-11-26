using System.Collections.Generic;
using System.Linq;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using CriWare;
using Gameplay.Modules.Integrate;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Scenario;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.Playables;

namespace Lens.Gameplay.UI.Scenario;

public abstract class PageRaisingScenarioMainBase<TDayActionCell, TTrainReadyModule> : Page, IEscSystem, IUISystem, ITopBarRefreshable where TDayActionCell : CellRaisingDayActionItem where TTrainReadyModule : UIModule, IRaisingTrainReadyModule
{
	public enum PageState
	{
		None = 0,
		Normal = 1,
		Trial = 2,
		TrainReady = 4,
		Training = 8,
		TrainResult = 0x10,
		Rest = 0x20,
		HeadPat = 0x40
	}

	private PageState m_CurrentState;

	private const string NORMAL_DIALOG_TIMER = "NormalDialogTimer";

	private const string REFRESH_ACTION_LEFT_TIMER = "RefreshActionLeftTimer";

	private const string AREA_TRAINNING = "AreaTrainning";

	private const string AREA_TRAINNINGLEFT = "AreaTrainningLeft";

	private const string PAGE_IN_ANIMATION = "anim_scenario_raisingmain_in";

	private const string ACTOR_INFO_IN_ANIMATION = "anim_scenario_raisingmain_actorinfo_in";

	private const string ACTOR_INFO_OUT_ANIMATION = "anim_scenario_raisingmain_actorinfo_out";

	private const string PAGE_ANIMATION_TIMER = "PageRaisingScenarioMainAnimationTimer";

	private const string MAIN_PAGE_FOCUS_TIMER = "PageRaisingScenarioMainFocusTimer";

	private const string PAGE_SCENARIO_REST = "pageScenarioRest";

	private const string PAGE_SCENARIO_TIP_BAR = "PageScenarioTipBar";

	private const string PAGE_SCENARIO_TIP_BAR_QIANDAI = "PageScenarioTipBar_Qiandai";

	private const string TOP_BAR_ROOT_PATH = "topBarRoot";

	private const float NORMAL_DIALOG_INTERVAL = 20f;

	private bool m_IsShown;

	private bool m_IsRestDialogActive;

	private bool _dialogFirstEnter;

	private bool _dialogNewDay;

	private bool _dialogNewAction;

	private int _allActionCount;

	private int _actionLeft;

	private bool _hasAsChar;

	private ScenarioTimelineTrain timelineTrain;

	private TimerComponent m_Timer;

	private bool m_IsTrainCutscene;

	protected int dayLeft;

	private static readonly int CollaborationHash = Animator.StringToHash("Collaboration");

	protected abstract TTrainReadyModule ModuleTrainReady { get; }

	protected abstract ModuleRaisingResult ModuleTrainResult { get; }

	protected abstract Animator AnimatorBtnTrain { get; }

	protected abstract Animation AimeRoot { get; }

	protected abstract CriManaMovieControllerForUI Video { get; }

	protected abstract LImage BgVideo { get; }

	protected abstract PlayableDirector Director { get; }

	protected abstract LStatusCtrl StatusCtrl { get; }

	protected abstract int Dialog_FirstEnter { get; }

	protected abstract int Dialog_Normal { get; }

	protected abstract int Dialog_LowStamina { get; }

	public override Transform topBarRoot
	{
		get
		{
			Transform transform = gameObject.transform;
			Transform transform2 = transform.Find("topBarRoot");
			if (!(transform2 != null))
			{
				return transform;
			}
			return transform2;
		}
	}

	protected abstract ref LListBinderModuleWrap<TDayActionCell> ListDayActions();

	protected abstract ref LButtonBinderWrap<UnityAction> BtnSkill();

	protected abstract ref LButtonBinderWrap<UnityAction> BtnTrain();

	protected abstract ref LButtonBinderWrap<UnityAction> BtnRest();

	protected abstract ref LButtonBinderWrap<UnityAction> BtnCharacter();

	protected abstract ref LButtonBinderWrap<UnityAction> BtnTrainEnter();

	protected abstract ref LButtonBinderWrap<UnityAction> BtnRestEnter();

	protected abstract ref LButtonBinderWrap<UnityAction> BtnTrainExit();

	protected abstract ref LButtonBinderWrap<UnityAction> BtnRestExit();

	protected abstract ref GameObjectBinderWrapBool GoBoard();

	protected abstract ref GameObjectBinderWrapBool GoBgPc();

	protected abstract ref GameObjectBinderWrapBool GoBgMobile();

	protected abstract ref LTextMeshProUGUIBinderWrap<string> TxtLeftAction();

	protected abstract ref LTextMeshProUGUIBinderWrap<string> TxtDayActionLeftDesc();

	protected abstract ref LTextMeshProUGUIBinderWrap<string> TxtDayDesc();

	protected abstract ref LTextMeshProUGUIBinderWrap<string> TxtSkillBtnDesc();

	protected abstract ref UIBindingBinderWrap<ModuleRaisingActorTip> ModuleActorTip();

	protected abstract ref UIBindingBinderWrap<ModuleAssistHeroDisplayPanel> AssistPanel();

	public override void Created()
	{
		m_Timer = AddComponent<TimerComponent>();
		BtnSkill().Add = BtnHandle_Skill;
		BtnTrain().Add = BtnHandle_Train;
		BtnRest().Add = BtnHandle_Rest;
		BtnCharacter().Add = BtnHandle_Character;
		BtnRestEnter().Add = BtnEnter_Rest;
		BtnTrainEnter().Add = BtnEnter_Train;
		BtnRestExit().Add = BtnExit_Rest;
		BtnTrainExit().Add = BtnExit_Train;
		GoBoard().Value = false;
		ListDayActions().SetOnAddAction(ListHandle_DayAction);
		timelineTrain = new ScenarioTimelineTrain();
		timelineTrain.Bind(Director, Video, BgVideo);
		TxtDayDesc().Value = TDWordsTable.GetValue("ui_cul_101010_trail_desc_23");
		if (AzurWorld.scenarioManager.RuntimeData.ActivityID == 60001)
		{
			TxtSkillBtnDesc().Value = TDWordsTable.GetValue("ui_cul_101010_trail_desc_08");
		}
		bool isMobilePlatformForUI = AppConfigManager.IsMobilePlatformForUI;
		GoBgPc().Value = !isMobilePlatformForUI;
		GoBgMobile().Value = isMobilePlatformForUI;
		AnimatorBtnTrain.keepAnimatorStateOnDisable = true;
	}

	public override void Destroy()
	{
		base.Destroy();
		timelineTrain.Destroy();
		timelineTrain = null;
		StopNormalDialogTimer();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_IsRestDialogActive = false;
		StopMainPageAnimation();
		AliveVoiceManager.EnableVoice--;
		StatusCtrl.Bind(bind);
		RegisterEvents();
		InitData();
		InitView();
		UIPageAreaStateMachine.instance.AddKeyListener(name, "AreaTrainning", EInputKeyType.EBack, OnEBack);
	}

	public override void OnShow()
	{
		base.OnShow();
		m_IsShown = true;
		RefreshView_CharActive();
		PlayPageEnterAnimation();
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCanvasSortOrderOffset(8);
		navigationBinding?.EnsurePageAreaStateRegistered();
		RestoreMainPageFocus();
	}

	public override void OnHide()
	{
		m_IsShown = false;
		m_Timer?.RemoveTimer("PageRaisingScenarioMainFocusTimer");
		RefreshBoardVisible();
		base.OnHide();
		StopNormalDialogTimer();
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCanvasSortOrderOffset(9);
	}

	public override void OnClose()
	{
		m_IsShown = false;
		m_Timer?.RemoveTimer("PageRaisingScenarioMainFocusTimer");
		RefreshBoardVisible();
		base.OnClose();
		AliveVoiceManager.EnableVoice++;
		StopNormalDialogTimer();
		UnRegisterEvents();
		EndTrainCutscene();
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "AreaTrainning", EInputKeyType.EBack, OnEBack);
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCanvasSortOrderOffset(9);
	}

	private void OnEBack(bool isPress)
	{
		if (isPress)
		{
			OnEsc();
		}
	}

	public void OnEsc()
	{
		StateMachine stateMachine = AzurWorld.scenarioManager.StateMachine;
		switch (stateMachine.curStateType)
		{
		case EStateType.StateTrainReady:
			UIPageAreaStateMachine.instance.PopArea(name, "AreaTrainningLeft");
			UIPageAreaStateMachine.instance.PopArea(name, "AreaTrainning");
			stateMachine.ChangeState(EStateType.StateRaisingMainTrain);
			break;
		case EStateType.StateRaisingMainTrain:
		case EStateType.StateRaisingMainTrial:
		{
			TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(AzurWorld.scenarioManager.RuntimeData.ActivityID);
			PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
			if (AzurWorld.scenarioManager.RuntimeData.ActivityID == 60001)
			{
				pageCommonTipParams.txtContent = TDWordsTable.Get("ui_cul_esc_doublecheck", (data != null) ? data.name.value : string.Empty);
			}
			else
			{
				pageCommonTipParams.txtContent = TDWordsTable.GetValue("Cul104001_pageScenarioTravel_cul104001_1024");
			}
			pageCommonTipParams.confirmCallback = () =>
			{
				AzurWorld.scenarioManager.LeaveScenario();
			};
			GameUtil.ShowCommonTip(pageCommonTipParams);
			break;
		}
		}
	}

	public void OnRefreshTopBar()
	{
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseFunc(OnEsc);
	}

	private void InitData()
	{
		_allActionCount = TDBaseTable<TDGameEventsCulTable, TDGameEventsCul, int>.GetData(AzurWorld.scenarioManager.RuntimeData.ActivityID).actionCount;
		_actionLeft = _allActionCount - AzurWorld.scenarioManager.RuntimeData.ActionDoCount;
		dayLeft = AzurWorld.scenarioManager.RuntimeData.LeftDay;
		_dialogFirstEnter = true;
		_dialogNewAction = true;
		_dialogNewDay = true;
	}

	protected virtual void InitView()
	{
		TxtDayActionLeftDesc().Value = TDWordsTable.GetValue("ui_cul_step");
		InitCurState();
		RefreshView_DayLeft();
		RefreshView_ActionLeft(delay: false);
	}

	private void RegisterEvents()
	{
		ModuleTrainResult.onContinueAvailable += OnTrainContinueAvailable;
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVStateChanged, OnStateChanged);
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVDataChange, OnDataChange);
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVTrainReadyPreChoose, OnTrainReady);
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVTrainChoose, OnTrainChoose);
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVTrainResult, OnTrainResult);
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVCutWorldCpt, OnCutWorldCpt);
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.VCLeftTipShow, OnLeftTipStateChanged);
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.VCLeftTipEnd, OnLeftTipStateChanged);
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVPlayDialog, OnPlayDialog);
		UIManager.RegisterEvent(EUIStatus.PreOpen, OnRestDialogPreOpen);
		UIManager.RegisterEvent(EUIStatus.Showed, OnRestDialogShowed);
		UIManager.RegisterEvent(EUIStatus.Hide, OnRestDialogHidden);
		UIManager.RegisterEvent(EUIStatus.Closed, OnRestDialogClosed);
		InputManager.AddKeyListener(EInputKeyType.EBack, OnEscArea);
	}

	private void UnRegisterEvents()
	{
		ModuleTrainResult.onContinueAvailable -= OnTrainContinueAvailable;
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVStateChanged, OnStateChanged);
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVDataChange, OnDataChange);
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVTrainReadyPreChoose, OnTrainReady);
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVTrainChoose, OnTrainChoose);
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVTrainResult, OnTrainResult);
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVCutWorldCpt, OnCutWorldCpt);
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.VCLeftTipShow, OnLeftTipStateChanged);
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.VCLeftTipEnd, OnLeftTipStateChanged);
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVPlayDialog, OnPlayDialog);
		UIManager.UnregisterEvent(EUIStatus.PreOpen, OnRestDialogPreOpen);
		UIManager.UnregisterEvent(EUIStatus.Showed, OnRestDialogShowed);
		UIManager.UnregisterEvent(EUIStatus.Hide, OnRestDialogHidden);
		UIManager.UnregisterEvent(EUIStatus.Closed, OnRestDialogClosed);
		InputManager.RemoveKeyListener(EInputKeyType.EBack, OnEscArea);
	}

	private void InitCurState()
	{
		switch (AzurWorld.scenarioManager.StateMachine.curStateType)
		{
		case EStateType.StateTrainReady:
			ChangeState(PageState.TrainReady);
			break;
		case EStateType.StateRaisingMainTrain:
			ChangeState(PageState.Normal);
			break;
		case EStateType.StateRaisingMainTrial:
			ChangeState(PageState.Trial);
			break;
		case EStateType.StateResting:
			ChangeState(PageState.Rest);
			break;
		}
	}

	private void OnDataChange(EScenarioEvent id, VarList args)
	{
		int num = _allActionCount - AzurWorld.scenarioManager.RuntimeData.ActionDoCount;
		if (num != _actionLeft)
		{
			_actionLeft = num;
			_dialogNewAction = true;
		}
		int leftDay = AzurWorld.scenarioManager.RuntimeData.LeftDay;
		if (leftDay != dayLeft)
		{
			dayLeft = leftDay;
			_dialogNewDay = true;
		}
	}

	private void OnStateChanged(EScenarioEvent id, VarList args)
	{
		EStateType curStateType = AzurWorld.scenarioManager.StateMachine.curStateType;
		OnStateChanged(curStateType);
		if (m_IsShown && CanAnimateActorInfo())
		{
			SampleMainPagePose();
		}
		RestoreMainPageFocus();
	}

	private void OnRestDialogPreOpen(EUIStatus state, VarList args)
	{
		SetRestDialogActive(args.GetString(0), active: true);
	}

	private void OnRestDialogShowed(EUIStatus state, VarList args)
	{
		SetRestDialogActive(args.GetString(0), active: true);
	}

	private void OnRestDialogHidden(EUIStatus state, VarList args)
	{
		SetRestDialogActive(args.GetString(0), active: false);
	}

	private void OnRestDialogClosed(EUIStatus state, VarList args)
	{
		SetRestDialogActive(args.GetString(0), active: false);
	}

	private void SetRestDialogActive(string pageName, bool active)
	{
		if (IsRestDialog(pageName) && (!active || m_CurrentState == PageState.Rest))
		{
			m_IsRestDialogActive = active;
			RefreshBoardVisible();
			if (!active)
			{
				RestoreMainPageFocus();
			}
		}
	}

	private void RestoreMainPageFocus(bool deferRestore = true)
	{
		if (!m_IsShown || m_IsRestDialogActive)
		{
			return;
		}
		PageState currentState = m_CurrentState;
		if ((currentState != PageState.Normal && currentState != PageState.Trial) || !InputManager.IsEnableGamePad || !EventSystem.current)
		{
			return;
		}
		if (deferRestore)
		{
			m_Timer.AddTimerOnce("PageRaisingScenarioMainFocusTimer", OnDeferredMainPageFocusRestore, 0f);
		}
		if (EventSystem.current.alreadySelecting || !(UIPageAreaStateMachine.instance.CurrentState is PageAreaState pageAreaState) || pageAreaState.pageName != name)
		{
			return;
		}
		GameObject currentSelectedGameObject = EventSystem.current.currentSelectedGameObject;
		if ((bool)currentSelectedGameObject && currentSelectedGameObject.activeInHierarchy && currentSelectedGameObject.TryGetComponent<LSelectable>(out var component) && component.IsInteractable() && component.IsNavigationEnabled())
		{
			UINavigationBinding.NavigationArea navigationPageArea = pageAreaState.navigationPageArea;
			if ((navigationPageArea != null && navigationPageArea.CheckSelectedIsInArea()) || pageAreaState.navigationModuleAreas.Any((UINavigationBinding.NavigationArea area) => area.CheckSelectedIsInArea()))
			{
				return;
			}
		}
		if (TryRestoreMainPageAreaFocus(pageAreaState.navigationPageArea) || UIPageAreaStateMachine.instance.CurrentState != pageAreaState)
		{
			return;
		}
		using List<UINavigationBinding.NavigationArea>.Enumerator enumerator = pageAreaState.navigationModuleAreas.ToList().GetEnumerator();
		while (enumerator.MoveNext() && !TryRestoreMainPageAreaFocus(enumerator.Current) && UIPageAreaStateMachine.instance.CurrentState == pageAreaState)
		{
		}
	}

	private void OnDeferredMainPageFocusRestore(float _)
	{
		RestoreMainPageFocus(deferRestore: false);
	}

	private static bool TryRestoreMainPageAreaFocus(UINavigationBinding.NavigationArea area)
	{
		if (area == null || !area.navigationEnabled || area.parent == null || !area.parent.isActiveAndEnabled || !area.parent.navigationEnabled)
		{
			return false;
		}
		bool skipAutoSubmitOnRestoreSelected = area.skipAutoSubmitOnRestoreSelected;
		area.skipAutoSubmitOnRestoreSelected = true;
		try
		{
			area.RestoreSelected();
		}
		finally
		{
			area.skipAutoSubmitOnRestoreSelected = skipAutoSubmitOnRestoreSelected;
		}
		GameObject currentSelectedGameObject = EventSystem.current.currentSelectedGameObject;
		if ((bool)currentSelectedGameObject && currentSelectedGameObject.activeInHierarchy && currentSelectedGameObject.TryGetComponent<LSelectable>(out var component) && component.IsInteractable() && component.IsNavigationEnabled())
		{
			return area.CheckSelectedIsInArea();
		}
		return false;
	}

	protected virtual void OnStateChanged(EStateType currentState)
	{
		switch (currentState)
		{
		case EStateType.StateTrainReady:
			ChangeState(PageState.TrainReady);
			break;
		case EStateType.StateTraining:
			ChangeState(PageState.Training);
			break;
		case EStateType.StateRaisingMainTrain:
			ChangeState(PageState.Normal);
			break;
		case EStateType.StateRaisingMainTrial:
			ChangeState(PageState.Trial);
			break;
		case EStateType.StateResting:
			ChangeState(PageState.Rest);
			break;
		}
	}

	private void OnTrainReady(EScenarioEvent id, VarList args)
	{
		TrainingData trainingData = args.GetObject(0) as TrainingData;
		ModuleTrainReady.SetTrainPercent(trainingData);
		timelineTrain.CurTrainID = trainingData.TrainID;
		timelineTrain.Play(ScenarioTimelineTrain.TrainState.Pre);
	}

	private void OnTrainChoose(EScenarioEvent id, VarList args)
	{
		SCActivityGrowUpTrainRsp obj = args.GetObject(0) as SCActivityGrowUpTrainRsp;
		_ = obj.trainOptionId;
		BeginTrainCutscene();
		switch (obj.trainProbResult)
		{
		case 1u:
			timelineTrain.Play(ScenarioTimelineTrain.TrainState.Failure);
			break;
		case 2u:
			timelineTrain.Play(ScenarioTimelineTrain.TrainState.Success);
			break;
		case 3u:
			timelineTrain.Play(ScenarioTimelineTrain.TrainState.Great);
			break;
		}
	}

	private void OnTrainContinueAvailable()
	{
		EndTrainCutscene();
	}

	private void BeginTrainCutscene()
	{
		m_IsTrainCutscene = true;
		if (inputActionBinding != null)
		{
			inputActionBinding.inputEnabled = false;
		}
	}

	private void EndTrainCutscene()
	{
		if (m_IsTrainCutscene)
		{
			m_IsTrainCutscene = false;
			if (inputActionBinding != null)
			{
				inputActionBinding.inputEnabled = true;
			}
		}
	}

	public override bool GamepadEsc()
	{
		if (m_IsTrainCutscene)
		{
			return true;
		}
		return base.GamepadEsc();
	}

	private void OnTrainResult(EScenarioEvent id, VarList args)
	{
		ChangeState(PageState.TrainResult);
	}

	private void OnCutWorldCpt(EScenarioEvent id, VarList args)
	{
		RefreshBoardVisible();
		RefreshView_CharActive();
		UINavigationBinding navBinding = gameObject.GetComponent<UINavigationBinding>();
		TimerMgr.instance.Once((float _) =>
		{
			if (!(navBinding == null))
			{
				navBinding.navigationEnabled = true;
				navBinding.ResetCurrentArea(0, 0);
			}
		}, 0.5f);
	}

	private void OnLeftTipStateChanged(EScenarioEvent id, VarList args)
	{
		if (m_IsShown)
		{
			PlayTipStateAnimation();
		}
	}

	private void PlayPageEnterAnimation()
	{
		if (RefreshBoardVisible())
		{
			if (ShouldSampleTipShowPose())
			{
				SampleMainPagePose();
			}
			else
			{
				PlayPageInAnimation();
			}
		}
	}

	private void PlayPageInAnimation()
	{
		PlayAnimation("anim_scenario_raisingmain_in", OnPageInAnimationComplete);
	}

	private void SampleMainPagePose()
	{
		bool tipShow = AzurWorld.scenarioManager.DataHelper.TipShow;
		SampleAnimationAtEnd("anim_scenario_raisingmain_in");
		SampleAnimationAtEnd(tipShow ? "anim_scenario_raisingmain_actorinfo_out" : "anim_scenario_raisingmain_actorinfo_in");
	}

	private bool ShouldSampleTipShowPose()
	{
		if (AzurWorld.scenarioManager.DataHelper.TipShow)
		{
			return CanAnimateActorInfo();
		}
		return false;
	}

	private void PlayActorInfoInAnimation()
	{
		PlayAnimation("anim_scenario_raisingmain_actorinfo_in", OnActorInfoInAnimationComplete);
	}

	private void PlayActorInfoOutAnimation()
	{
		UIManager.Close<PageTipBubbleNew>();
		PlayAnimation("anim_scenario_raisingmain_actorinfo_out", OnActorInfoOutAnimationComplete);
	}

	private void PlayTipStateAnimation()
	{
		if (m_IsShown && !IsMainPageAnimationPlaying() && CanAnimateActorInfo())
		{
			if (AzurWorld.scenarioManager.DataHelper.TipShow)
			{
				PlayActorInfoOutAnimation();
			}
			else
			{
				PlayActorInfoInAnimation();
			}
		}
	}

	private void PlayAnimation(string animationName, OnTimer onComplete)
	{
		Animation aimeRoot = AimeRoot;
		if (!(aimeRoot == null))
		{
			AnimationState animationState = aimeRoot.get_Item(animationName);
			if (!(animationState == null))
			{
				StopAnimationTimer();
				aimeRoot.enabled = true;
				aimeRoot.Play(animationName, PlayMode.StopAll);
				animationState.enabled = true;
				animationState.weight = 1f;
				animationState.speed = 1f;
				animationState.time = 0f;
				aimeRoot.Sample();
				m_Timer.AddTimerOnce("PageRaisingScenarioMainAnimationTimer", onComplete, animationState.length);
			}
		}
	}

	private void OnPageInAnimationComplete(float _)
	{
		if (m_IsShown)
		{
			SampleAnimationAtEnd("anim_scenario_raisingmain_in");
			if (AzurWorld.scenarioManager.DataHelper.TipShow && CanAnimateActorInfo())
			{
				PlayActorInfoOutAnimation();
			}
		}
	}

	private void OnActorInfoInAnimationComplete(float _)
	{
		if (m_IsShown)
		{
			SampleAnimationAtEnd("anim_scenario_raisingmain_actorinfo_in");
			if (AzurWorld.scenarioManager.DataHelper.TipShow && CanAnimateActorInfo())
			{
				PlayActorInfoOutAnimation();
			}
		}
	}

	private void OnActorInfoOutAnimationComplete(float _)
	{
		if (m_IsShown)
		{
			SampleAnimationAtEnd("anim_scenario_raisingmain_actorinfo_out");
			if (!AzurWorld.scenarioManager.DataHelper.TipShow && CanAnimateActorInfo())
			{
				PlayActorInfoInAnimation();
			}
		}
	}

	private void StopMainPageAnimation()
	{
		StopAnimationTimer();
		StopAimeRootAnimation();
	}

	private void StopAnimationTimer()
	{
		if (m_Timer != null && m_Timer.FindTimer("PageRaisingScenarioMainAnimationTimer"))
		{
			m_Timer.RemoveTimer("PageRaisingScenarioMainAnimationTimer");
		}
	}

	private void SampleAnimationAtEnd(string animationName)
	{
		StopAnimationTimer();
		Animation aimeRoot = AimeRoot;
		if (!(aimeRoot == null))
		{
			AnimationState animationState = aimeRoot.get_Item(animationName);
			if (!(animationState == null))
			{
				float speed = animationState.speed;
				WrapMode wrapMode = animationState.wrapMode;
				StopAimeRootAnimation();
				aimeRoot.enabled = true;
				animationState.wrapMode = WrapMode.ClampForever;
				animationState.enabled = true;
				animationState.weight = 1f;
				animationState.speed = 0f;
				animationState.time = animationState.length;
				aimeRoot.Sample();
				animationState.enabled = false;
				animationState.weight = 0f;
				animationState.speed = speed;
				animationState.wrapMode = wrapMode;
			}
		}
	}

	private bool IsMainPageAnimationPlaying()
	{
		Animation aimeRoot = AimeRoot;
		if (aimeRoot != null)
		{
			return aimeRoot.isPlaying;
		}
		return false;
	}

	private void StopAimeRootAnimation()
	{
		Animation aimeRoot = AimeRoot;
		if (aimeRoot == null)
		{
			return;
		}
		aimeRoot.Stop();
		foreach (AnimationState item in aimeRoot)
		{
			item.enabled = false;
			item.weight = 0f;
		}
	}

	private bool CanAnimateActorInfo()
	{
		EStateType curStateType = AzurWorld.scenarioManager.StateMachine.curStateType;
		if (curStateType != EStateType.StateRaisingMainTrain)
		{
			return curStateType == EStateType.StateRaisingMainTrial;
		}
		return true;
	}

	protected abstract void RefreshView_DayLeft();

	private void RefreshView_ActionLeft(bool delay)
	{
		if (delay)
		{
			m_Timer.AddTimerOnce("RefreshActionLeftTimer", (float d) =>
			{
				_refreshView();
			}, 0.3f);
		}
		else
		{
			_refreshView();
		}
		void _refreshView()
		{
			if (ListDayActions().ModuleTable != null)
			{
				TxtLeftAction().Value = string.Format($"{_actionLeft}/{_allActionCount}");
				ListDayActions().Count = _allActionCount;
				StopFXAnim_LeftActionCell();
			}
		}
	}

	private void RefreshView_CharActive()
	{
		_hasAsChar = false;
		foreach (KeyValuePair<int, uint[]> trainOptionAssit in AzurWorld.scenarioManager.RuntimeData.trainOptionAssits)
		{
			uint[] value = trainOptionAssit.Value;
			for (int i = 0; i < value.Length; i++)
			{
				int key = (int)value[i];
				if (AzurWorld.scenarioManager.RuntimeData.assistCharData.TryGetValue(key, out var value2) && value2.isBondTrain)
				{
					_hasAsChar = true;
					break;
				}
			}
			if (_hasAsChar)
			{
				break;
			}
		}
		AnimatorBtnTrain.SetBool(CollaborationHash, _hasAsChar);
	}

	private void BtnHandle_Skill()
	{
		switch (AzurWorld.scenarioManager.RuntimeData.ActivityID)
		{
		case 60001:
			UIManager.Open<PageScenarioSkillTree>();
			break;
		case 60002:
			UIManager.Open<PageScenarioSkillTree_Qiandai>();
			break;
		}
	}

	private void BtnHandle_Character()
	{
		AssistPanel().Value?.ShowPanel();
	}

	private void BtnHandle_Train()
	{
		AzurWorld.scenarioManager.StateMachine.ChangeState(EStateType.StateTrainReady);
		UIPageAreaStateMachine.instance.RequireSwitchArea(name, "TrainArea", isReplace: false, 0);
	}

	private void BtnHandle_Rest()
	{
		AzurWorld.scenarioManager.Dispatch(EScenarioEvent.VCRestGo);
	}

	private void ListHandle_DayAction(GameObject go, int index, bool isReload, TDayActionCell cell)
	{
		cell.Init(index);
	}

	private void BtnEnter_Train()
	{
		PlayFXAnim_LeftActionCellLoop();
	}

	private void BtnEnter_Rest()
	{
		PlayFXAnim_LeftActionCellLoop();
	}

	private void BtnExit_Train()
	{
		StopFXAnim_LeftActionCell();
	}

	private void BtnExit_Rest()
	{
		StopFXAnim_LeftActionCell();
	}

	protected void ChangeState(PageState newState)
	{
		if (m_CurrentState != newState)
		{
			PageState currentState = m_CurrentState;
			if (currentState == PageState.Normal)
			{
				StopNormalDialogTimer();
			}
			m_CurrentState = newState;
			RefreshBoardVisible();
			OnEnterState(newState);
			if (currentState == PageState.Rest && (newState == PageState.Normal || newState == PageState.Trial))
			{
				PlayFXAnim_LeftActionCellCost();
			}
		}
	}

	private bool RefreshBoardVisible()
	{
		bool flag = m_IsShown && m_CurrentState != PageState.Rest && !m_IsRestDialogActive;
		GoBoard().Value = flag;
		return flag;
	}

	private static bool IsRestDialog(string pageName)
	{
		if (!(pageName == "pageScenarioRest") && !(pageName == "PageScenarioTipBar"))
		{
			return pageName == "PageScenarioTipBar_Qiandai";
		}
		return true;
	}

	protected virtual void PlayPersonalAnim()
	{
	}

	protected virtual void OnEnterState(PageState newState)
	{
		RuntimeData runtimeData = AzurWorld.scenarioManager.RuntimeData;
		switch (newState)
		{
		case PageState.Normal:
			StatusCtrl.ChangeStatus(0);
			RefreshView_ActionLeft(delay: true);
			RefreshView_DayLeft();
			RefreshView_CharActive();
			timelineTrain.Reset();
			EndTrainCutscene();
			PlayPersonalAnim();
			PlayNormalStateEnterDialog(runtimeData);
			StartNormalDialogTimer();
			break;
		case PageState.Trial:
			StatusCtrl.ChangeStatus(1);
			break;
		case PageState.TrainReady:
			StatusCtrl.ChangeStatus(2);
			ModuleTrainReady.OnTrainReady();
			break;
		case PageState.Training:
			StatusCtrl.ChangeStatus(3);
			break;
		case PageState.TrainResult:
			StatusCtrl.ChangeStatus(4);
			break;
		}
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarVisible((newState & (PageState)0x58) == 0);
	}

	private void OnPlayDialog(EScenarioEvent id, VarList args)
	{
		int id2 = args.GetInt(0);
		PlayDialog(id2);
	}

	private void PlayDialog(int id)
	{
		TDGameEventsCulDialogue data = TDBaseTable<TDGameEventsCulDialogueTable, TDGameEventsCulDialogue, int>.GetData(id);
		ModuleRaisingActorTip value = ModuleActorTip().Value;
		if (!(data == null) && value != null)
		{
			value.SetTip(data.character.value, data.dialogueText.value);
			AudioManager.Play(data.voice);
		}
	}

	private void PlayNormalStateEnterDialog(RuntimeData runtimeData)
	{
		if (_dialogFirstEnter)
		{
			PlayDialog(Dialog_FirstEnter);
			_dialogFirstEnter = false;
			_dialogNewDay = false;
		}
		else if (_dialogNewAction && IsLowStamina(runtimeData))
		{
			PlayDialog(Dialog_LowStamina);
			_dialogNewAction = false;
			_dialogNewDay = false;
		}
		else if (_dialogNewDay)
		{
			PlayDialog(Dialog_Normal);
			_dialogNewDay = false;
		}
	}

	private static bool IsLowStamina(RuntimeData runtimeData)
	{
		return runtimeData.Stamina * 5 <= runtimeData.StaminaMax;
	}

	private void StartNormalDialogTimer()
	{
		if (m_IsShown && m_CurrentState == PageState.Normal && !m_Timer.FindTimer("NormalDialogTimer"))
		{
			m_Timer.AddTimerOnce("NormalDialogTimer", OnNormalDialogTimer, 20f);
		}
	}

	private void StopNormalDialogTimer()
	{
		if (m_Timer != null && m_Timer.FindTimer("NormalDialogTimer"))
		{
			m_Timer.RemoveTimer("NormalDialogTimer");
		}
	}

	private void OnNormalDialogTimer(float _)
	{
		if (m_CurrentState == PageState.Normal)
		{
			RuntimeData runtimeData = AzurWorld.scenarioManager.RuntimeData;
			PlayDialog(IsLowStamina(runtimeData) ? Dialog_LowStamina : Dialog_Normal);
			StartNormalDialogTimer();
		}
	}

	private void PlayFXAnim_LeftActionCellLoop()
	{
		_ = _allActionCount;
		int num = _allActionCount - AzurWorld.scenarioManager.RuntimeData.ActionDoCount;
		if (ListDayActions().Count > 0 && num > 0 && ListDayActions().ModuleTable.TryGetCell(num - 1, out var cell))
		{
			cell.PlayAnimBtnOn();
		}
	}

	private void StopFXAnim_LeftActionCell()
	{
		if (m_CurrentState == PageState.Normal)
		{
			for (int i = 0; i < ListDayActions().ModuleTable.Count(); i++)
			{
				ListDayActions().ModuleTable.GetCellByIndex(i).StopAnim();
			}
		}
	}

	private void PlayFXAnim_LeftActionCellCost()
	{
		_ = _allActionCount;
		int num = _allActionCount - AzurWorld.scenarioManager.RuntimeData.ActionDoCount;
		if (ListDayActions().Count > 0 && num > 0 && ListDayActions().ModuleTable.TryGetCell(num, out var cell))
		{
			cell.PlayAnimCost();
		}
	}

	private void OnEscArea(bool isPress)
	{
		StateMachine stateMachine = AzurWorld.scenarioManager.StateMachine;
		if (stateMachine.curStateType == EStateType.StateTrainReady && UIPageAreaStateMachine.instance.IsCurrentArea("PageRaisingScenarioMain_Qiandai", "Default"))
		{
			stateMachine.ChangeState(EStateType.StateRaisingMainTrain);
		}
	}
}
