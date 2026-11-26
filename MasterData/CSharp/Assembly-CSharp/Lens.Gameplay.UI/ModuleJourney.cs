using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Journey;
using Azur.Gameplay.Jump;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleJourney : UIModule, IGamepadTaskHUDFocus
{
	private struct JourneyAnimQueueData(JourneyStateAnim state, int targetId)
	{
		public JourneyStateAnim state = state;

		public int targetId = targetId;
	}

	protected const string GO_CONTENT = "go_content";

	protected const string TXT_TITLE = "txt_title";

	protected const string TXT_CONTENT = "txt_content";

	protected const string GO_BG = "go_bg";

	protected const string ON_CLICK_BG = "on_ClickBg";

	protected const string TXT_LIMIT = "txt_limit";

	protected const string OBJ_LIMIT = "obj_limit";

	protected const string ALPHA_ROOT = "alpha_root";

	protected const string OBJ_FX_C = "obj_fx_c";

	protected const string OBJ_FX = "obj_fx";

	protected const string OBJ_INTERACTIVE = "obj_Interactive";

	protected const string TXT_TRACE = "txt_trace";

	protected const string OBJ_SELECT = "obj_select";

	protected const string OBJ_TITLE_FX = "obj_title_Fx";

	protected const string OBJ_REWARD_ICON = "obj_reward_icon";

	protected const string OBJ_LOCATION_ICON = "obj_location_icon";

	protected const string IMG_ICON = "img_icon";

	protected const string OBJ_UNDER_LINE = "obj_underLine";

	protected GameObjectBinderWrapBool m_goContent;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	protected LTextMeshProUGUIBinderWrap<string> m_txtContent;

	protected GameObjectBinderWrapBool m_goBg;

	protected LButtonBinderWrap<UnityAction> m_onClickBg;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLimit;

	protected GameObjectBinderWrapBool m_objLimit;

	protected CanvasGroupBinderWrapFloat m_alphaRoot;

	protected GameObjectBinderWrapBool m_objFxC;

	protected GameObjectBinderWrapBool m_objFx;

	protected GameObjectBinderWrapBool m_objInteractive;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTrace;

	protected GameObjectBinderWrapBool m_objSelect;

	protected GameObjectBinderWrapBool m_objTitleFx;

	protected GameObjectBinderWrapBool m_objRewardIcon;

	protected GameObjectBinderWrapBool m_objLocationIcon;

	protected LImageBinderWrap<string> m_imgIcon;

	protected GameObjectBinderWrapBool m_objUnderLine;

	protected const string BTN_TEXT_TARGET = "btn_textTarget";

	protected const string BTN_TEXT_TRACE = "btn_textTrace";

	protected const string HORIZONTAL_TXT_ANDBTN = "horizontal_txtAndbtn";

	protected const string VX = "vx";

	protected const string PART_SHORT_KEY = "partShortKey";

	protected const string TASK_DETAILS = "taskDetails";

	protected const string ANIMATION = "animation";

	protected const string DETAIL_ANIMATION = "detailAnimation";

	protected const string MODULE_JOURNEY = "moduleJourney";

	protected const string VERTICAL_ROOT = "vertical_root";

	protected LButton m_btnTextTarget;

	protected LButton m_btnTextTrace;

	protected RectTransform m_horizontalTxtAndbtn;

	protected RectTransform m_vx;

	protected RectTransform m_partShortKey;

	protected RectTransform m_taskDetails;

	protected Animation m_animation;

	protected Animation m_detailAnimation;

	protected LAnimationChainPlayer m_moduleJourney;

	protected RectTransform m_verticalRoot;

	private const string HOME_BUILD_REFRESH_TIMER = "ModuleJourney.HomeBuildRefresh";

	private AnimPlay defaultAnim;

	private AnimPlay newAnim;

	private AnimPlay endAnim;

	private AnimPlay rewardEndAnim;

	private int curTargetId;

	private int m_playingEntryTargetId;

	private int m_pendingEntryTargetId;

	private float m_entryAnimEndTime;

	private Queue<JourneyAnimQueueData> animQueue = new Queue<JourneyAnimQueueData>();

	private List<int> rewardJourneyIds = new List<int>();

	private bool isCurrentScene;

	private bool notShowRewardTip;

	private bool m_newChallengeTargetShowing;

	private TimerComponent _timerComponent;

	private bool _isAutoGettingReward;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnTextTarget = bind.GetComponent<LButton>("btn_textTarget");
		m_btnTextTrace = bind.GetComponent<LButton>("btn_textTrace");
		m_horizontalTxtAndbtn = bind.GetComponent<RectTransform>("horizontal_txtAndbtn");
		m_vx = bind.GetComponent<RectTransform>("vx");
		m_partShortKey = bind.GetComponent<RectTransform>("partShortKey");
		m_taskDetails = bind.GetComponent<RectTransform>("taskDetails");
		m_animation = bind.GetComponent<Animation>("animation");
		m_detailAnimation = bind.GetComponent<Animation>("detailAnimation");
		m_moduleJourney = bind.GetComponent<LAnimationChainPlayer>("moduleJourney");
		m_verticalRoot = bind.GetComponent<RectTransform>("vertical_root");
		m_goContent = new GameObjectBinderWrapBool("go_content", bind);
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_txtContent = new LTextMeshProUGUIBinderWrap<string>("txt_content", bind);
		m_goBg = new GameObjectBinderWrapBool("go_bg", bind);
		m_onClickBg = new LButtonBinderWrap<UnityAction>("on_ClickBg", bind);
		m_txtLimit = new LTextMeshProUGUIBinderWrap<string>("txt_limit", bind);
		m_objLimit = new GameObjectBinderWrapBool("obj_limit", bind);
		m_alphaRoot = new CanvasGroupBinderWrapFloat("alpha_root", bind);
		m_objFxC = new GameObjectBinderWrapBool("obj_fx_c", bind);
		m_objFx = new GameObjectBinderWrapBool("obj_fx", bind);
		m_objInteractive = new GameObjectBinderWrapBool("obj_Interactive", bind);
		m_txtTrace = new LTextMeshProUGUIBinderWrap<string>("txt_trace", bind);
		m_objSelect = new GameObjectBinderWrapBool("obj_select", bind);
		m_objTitleFx = new GameObjectBinderWrapBool("obj_title_Fx", bind);
		m_objRewardIcon = new GameObjectBinderWrapBool("obj_reward_icon", bind);
		m_objLocationIcon = new GameObjectBinderWrapBool("obj_location_icon", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_objUnderLine = new GameObjectBinderWrapBool("obj_underLine", bind);
	}

	public override void Created()
	{
		int num = TDGameExtend.intVal(TDGameTable.GetData("JOURNEY_TASK_MAINUI_REWARD_GAIN_TYPE"));
		notShowRewardTip = num == 1;
		defaultAnim = new AnimPlay(m_animation, "anim_taskitem_in", 1.1f, CallBackPlayAnim);
		newAnim = new AnimPlay(m_animation, "anim_taskitem_new_in", 1.2f, CallBackPlayAnim);
		endAnim = new AnimPlay(m_animation, "anim_taskitem_out", 0.5f, CallBackPlayAnim);
		m_partShortKey.gameObject.SetActive(!AppConfigManager.IsMobilePlatformForUI && !InputManager.IsEnableGamePad);
		int anchorType = LuaShitManager.LuaConst.Get<LuaTable>("AnchorType")?.Get<int>("Middle") ?? 0;
		AzurWorld.LeftHudFocusMgr.InitFocusKey(this, anchorType, m_horizontalTxtAndbtn, new Vector2(0f, 0f), 0.75f);
	}

	private void OnClickOpen()
	{
		if (TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetInstance().HasKey(curTargetId))
		{
			if (AzurWorld.JourneyMgr.IsCurrentMainTaskNeedFinishJourneyReward())
			{
				ShortCutClick(isPress: true);
				return;
			}
			PageStarJourneyOptions pageStarJourneyOptions = ClassManager.Get<PageStarJourneyOptions>();
			pageStarJourneyOptions.journeyTargetId = curTargetId;
			UIManager.Open("pageStarJourney", pageStarJourneyOptions);
		}
	}

	public override void OnOpen()
	{
		base.OnOpen();
		_timerComponent = AddComponent<TimerComponent>();
		m_moduleJourney.SetOnInterrupted(OnAnimationInterrupted);
		m_onClickBg.Add = OnClickOpen;
		animQueue.Clear();
		m_playingEntryTargetId = 0;
		m_pendingEntryTargetId = 0;
		LuaShitManager.L_HomeStore.DoStoreListenCallFunc("refreshBuildingBag", OnHomeBuildChanged);
		LuaShitManager.L_HomeStore.DoStoreListenCallFunc("refreshBuildPetWorkState", OnHomeBuildChanged);
		AzurWorld.JourneyMgr.RegisterEvent(EJourneyEvent.UpdateJourneyTraceTask, RefreshJourneyTrace);
		AzurWorld.JourneyMgr.RegisterEvent(EJourneyEvent.UpdateJourneyMemtionRefresh, PureRefreshJourneyTrace);
		AzurWorld.ChallengeMgr.RegisterEvent(EChallengeEvent.ChallengeRefresh, OnEventSyncChallengeData);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnChallengeTargetOpen, OnChallengeStart);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnChallengeTargetCloseDone, OnChallengeStop);
		UIManager.RegisterEvent(EUIStatus.Closed, OnPageClosed);
		if (m_btnTextTrace != null)
		{
			m_btnTextTrace.onClick.AddListener(OnClickOnlyGamepad);
			m_btnTextTrace.onSelected.AddListener(OnSelected);
			m_btnTextTrace.onDeselected.AddListener(OnDeselected);
		}
		if (m_btnTextTarget != null)
		{
			m_btnTextTarget.onClick.AddListener(OnClickOnlyGamepad);
			m_btnTextTarget.onSelected.AddListener(OnSelected);
			m_btnTextTarget.onDeselected.AddListener(OnDeselected);
		}
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		AzurWorld.LeftHudFocusMgr?.RegisterEvent(EMainCityLeftHudFocusEvent.Active, OnUpdateFocusState);
		AzurWorld.LeftHudFocusMgr?.RegisterEvent(EMainCityLeftHudFocusEvent.DeActive, OnUpdateFocusState);
		AzurWorld.LeftHudFocusMgr?.RegisterEvent(EMainCityLeftHudFocusEvent.OnFocus, OnUpdateFocusState);
		AzurWorld.LeftHudFocusMgr?.RegisterEvent(EMainCityLeftHudFocusEvent.OnUnFocus, OnUpdateFocusState);
	}

	private void OnHomeBuildChanged()
	{
		if (_timerComponent != null && !_timerComponent.FindTimer("ModuleJourney.HomeBuildRefresh"))
		{
			_timerComponent.AddTimerOnce("ModuleJourney.HomeBuildRefresh", OnDeferredHomeBuildRefresh, 0f);
		}
	}

	private void OnDeferredHomeBuildRefresh(float deltaTime)
	{
		if (gameObject.activeInHierarchy)
		{
			RefreshJourney();
		}
	}

	private void OnCloseHomeBuildRefresh()
	{
		_timerComponent?.RemoveTimer("ModuleJourney.HomeBuildRefresh");
	}

	public override void Destroy()
	{
		defaultAnim = null;
		newAnim = null;
		endAnim = null;
		base.Destroy();
	}

	public override void OnShow()
	{
		base.OnShow();
		SyncChallengeTargetShowing();
		if (!m_moduleJourney.IsPlaying())
		{
			ResetAnimProperty(isInit: true);
		}
		m_partShortKey.gameObject.SetActive(!AppConfigManager.IsMobilePlatformForUI && !InputManager.IsEnableGamePad);
		bool flag = RefreshJourney();
		RetainPendingEntryAnimation(flag);
		SetJourneyModuleActiveByChallengeData();
		if (!flag && !m_moduleJourney.IsPlaying())
		{
			gameObject.SetActive(value: false);
			AzurWorld.LeftHudFocusMgr?.DeactivateFocusTaskUI(EGamepadFocusTaskUI.Journey);
		}
		if (gameObject.activeInHierarchy && m_moduleJourney.isActiveAndEnabled && !m_moduleJourney.IsPlaying() && !TryReplayEntryAnimation() && !PlayNextQueuedAnimation())
		{
			m_moduleJourney.PlayAnimChain(defaultAnim);
		}
		TryAutoGetReward();
	}

	public override void OnClose()
	{
		m_playingEntryTargetId = 0;
		m_pendingEntryTargetId = 0;
		m_moduleJourney.ClearOnInterrupted();
		if (m_btnTextTrace != null)
		{
			m_btnTextTrace.onClick.RemoveListener(OnClickOnlyGamepad);
			m_btnTextTrace.onSelected.RemoveListener(OnSelected);
			m_btnTextTrace.onDeselected.RemoveListener(OnDeselected);
		}
		if (m_btnTextTarget != null)
		{
			m_btnTextTarget.onClick.RemoveListener(OnClickOnlyGamepad);
			m_btnTextTarget.onSelected.RemoveListener(OnSelected);
			m_btnTextTarget.onDeselected.RemoveListener(OnDeselected);
		}
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		LuaShitManager.L_HomeStore.DoStoreUnListenCallFunc("refreshBuildingBag", OnHomeBuildChanged);
		LuaShitManager.L_HomeStore.DoStoreUnListenCallFunc("refreshBuildPetWorkState", OnHomeBuildChanged);
		OnCloseHomeBuildRefresh();
		AzurWorld.LeftHudFocusMgr?.UnregisterEvent(EMainCityLeftHudFocusEvent.Active, OnUpdateFocusState);
		AzurWorld.LeftHudFocusMgr?.UnregisterEvent(EMainCityLeftHudFocusEvent.DeActive, OnUpdateFocusState);
		AzurWorld.LeftHudFocusMgr?.UnregisterEvent(EMainCityLeftHudFocusEvent.OnFocus, OnUpdateFocusState);
		AzurWorld.LeftHudFocusMgr?.UnregisterEvent(EMainCityLeftHudFocusEvent.OnUnFocus, OnUpdateFocusState);
		AzurWorld.LeftHudFocusMgr?.ClearAllKey(this);
		AzurWorld.JourneyMgr.UnregisterEvent(EJourneyEvent.UpdateJourneyTraceTask, RefreshJourneyTrace);
		AzurWorld.JourneyMgr.UnregisterEvent(EJourneyEvent.UpdateJourneyMemtionRefresh, PureRefreshJourneyTrace);
		AzurWorld.ChallengeMgr.UnregisterEvent(EChallengeEvent.ChallengeRefresh, OnEventSyncChallengeData);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnChallengeTargetOpen, OnChallengeStart);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnChallengeTargetCloseDone, OnChallengeStop);
		UIManager.UnregisterEvent(EUIStatus.Closed, OnPageClosed);
		m_onClickBg.Remove = OnClickOpen;
		animQueue.Clear();
		base.OnClose();
	}

	private bool RefreshJourney()
	{
		JourneyDataTarget currentShowTraceInfo = StoreManager.GetStore<JourneyStore>().GetCurrentShowTraceInfo(out var isLimit, out var limitTxt, out var traceSceneTxt, out var flag);
		m_vx.gameObject.SetActive(value: false);
		m_objUnderLine.Value = false;
		if (currentShowTraceInfo == null)
		{
			return false;
		}
		gameObject.SetActive(value: true);
		TDJourneyTaskTarget data = TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetData(currentShowTraceInfo.journeyTargetId);
		if (data == null)
		{
			return false;
		}
		ShowOrHideTip(AzurWorld.JourneyMgr.IsCurrentMainTaskNeedFinishJourneyReward());
		m_imgIcon.Value = StoreManager.GetStore<JourneyStore>().GetJourneyTraceIconPath(currentShowTraceInfo.journeyTargetId);
		m_objInteractive.Value = AzurWorld.JourneyMgr.IsCurrentMainTaskNeedFinishJourneyReward() && data.jumpId > 0;
		curTargetId = currentShowTraceInfo.journeyTargetId;
		m_txtTitle.Value = data.name.value;
		m_objLimit.Value = isLimit;
		m_txtLimit.Value = limitTxt;
		if (string.IsNullOrEmpty(data.hud_desc.value))
		{
			m_txtContent.Value = $"{data.desc.value}({currentShowTraceInfo.journeyTargetProgressNum}/{currentShowTraceInfo.journeyTargetMaxNum})";
		}
		else
		{
			m_txtContent.Value = data.hud_desc.value;
		}
		JourneyDataTarget journeyTargetTask = StoreManager.GetStore<JourneyStore>().GetJourneyTargetTask(curTargetId);
		JourneyTargetState journeyTaskServerTargetState = StoreManager.GetStore<JourneyStore>().GetJourneyTaskServerTargetState(curTargetId);
		StoreManager.GetStore<JourneyStore>().GetJourneyTaskTargetState(curTargetId);
		m_objRewardIcon.Value = false;
		m_objLocationIcon.Value = false;
		isCurrentScene = false;
		if (journeyTaskServerTargetState == JourneyTargetState.CANREWARD)
		{
			m_vx.gameObject.SetActive(value: true);
			m_objUnderLine.Value = true;
			m_objRewardIcon.Value = true;
			m_txtTrace.Value = TDWordsTable.GetData("ui_journeytask_get_rewards").words.value;
			m_objInteractive.Value = AzurWorld.JourneyMgr.IsCurrentMainTaskNeedFinishJourneyReward();
		}
		else if (journeyTargetTask.isTrace)
		{
			m_objLocationIcon.Value = true;
			if (data.traceType <= 0)
			{
				m_txtTrace.Value = TDWordsTable.GetData("ui_journeytask_inspect").words.value;
			}
			else
			{
				isCurrentScene = flag;
				if (flag)
				{
					m_objInteractive.Value = false;
				}
				else
				{
					m_txtTrace.Value = string.Format(TDWordsTable.GetData("ui_journeytask_jump").words.value, traceSceneTxt);
				}
			}
		}
		RectTransform rect = ((!m_objInteractive.Value) ? (m_btnTextTarget?.transform as RectTransform) : (m_btnTextTrace?.transform as RectTransform));
		int anchorType = LuaShitManager.LuaConst.Get<LuaTable>("AnchorType")?.Get<int>("Right") ?? 0;
		AzurWorld.LeftHudFocusMgr.InitSubmitKey(this, anchorType, rect);
		AzurWorld.LeftHudFocusMgr?.TryActivateFocusTaskUI(EGamepadFocusTaskUI.Journey);
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_verticalRoot);
		LButton lButton = (m_objInteractive.Value ? m_btnTextTrace : m_btnTextTarget);
		bool show = lButton != null && lButton.isActiveAndEnabled && EventSystem.current != null && EventSystem.current.currentSelectedGameObject == lButton.gameObject;
		AzurWorld.LeftHudFocusMgr?.SetSubmitKey(this, show);
		return true;
	}

	private void OnEventSyncChallengeData(EChallengeEvent id, VarList args)
	{
		SetJourneyModuleActiveByChallengeData();
	}

	private void OnChallengeStart(EWorldEvent id, VarList args)
	{
		m_newChallengeTargetShowing = !IsInDungeonTaskHudFilterScene() || HasActiveChallengeContent();
		SetJourneyModuleActiveByChallengeData();
	}

	private void OnChallengeStop(EWorldEvent id, VarList args)
	{
		m_newChallengeTargetShowing = false;
		SetJourneyModuleActiveByChallengeData();
	}

	private void OnPageClosed(EUIStatus status, VarList args)
	{
		TryAutoGetReward();
	}

	private void SetJourneyModuleActiveByChallengeData()
	{
		bool flag = IsInDungeonTaskHudFilterScene();
		bool flag2 = HasActiveChallengeContent();
		bool flag3 = AzurWorld.ChallengeMgr != null && AzurWorld.ChallengeMgr.CheckChallengeTargetUIOpened();
		bool flag4 = flag2 && (m_newChallengeTargetShowing | flag3);
		bool flag5;
		if (flag)
		{
			flag5 = !flag4;
		}
		else
		{
			IReadOnlyList<ChallengeItemDungeon> currentDungeonItems = AzurWorld.ChallengeMgr.GetCurrentDungeonItems();
			flag5 = (currentDungeonItems == null || currentDungeonItems.Count == 0) && !m_newChallengeTargetShowing;
		}
		if (!flag5 || (!RefreshJourney() && !m_moduleJourney.IsPlaying()))
		{
			gameObject.SetActive(value: false);
			AzurWorld.LeftHudFocusMgr?.DeactivateFocusTaskUI(EGamepadFocusTaskUI.Journey);
		}
		if (flag5)
		{
			TryReplayEntryAnimation();
		}
	}

	private static bool IsInDungeonTaskHudFilterScene()
	{
		if (AzurWorld.DungeonMgr != null)
		{
			return AzurWorld.DungeonMgr.IsInDungeonTaskHudFilterScene();
		}
		return false;
	}

	private void SyncChallengeTargetShowing()
	{
		m_newChallengeTargetShowing = AzurWorld.ChallengeMgr != null && AzurWorld.ChallengeMgr.CheckChallengeTargetUIOpened();
	}

	private static bool HasActiveChallengeContent()
	{
		if (AzurWorld.ChallengeMgr != null)
		{
			return AzurWorld.ChallengeMgr.HasActiveChallengeContent();
		}
		return false;
	}

	private void RefreshJourneyTrace(EJourneyEvent id, VarList args)
	{
		_isAutoGettingReward = false;
		if (!UselessAnimState((JourneyStateAnim)args.GetInt(0)))
		{
			m_playingEntryTargetId = 0;
			m_pendingEntryTargetId = 0;
		}
		if (TryAutoGetReward())
		{
			return;
		}
		bool flag = RefreshJourney();
		AzurWorld.TaskMgr.Dispatch(ETaskEvent.HasNewTaskComein);
		JourneyStateAnim journeyStateAnim = (JourneyStateAnim)args.GetInt(0);
		if (!flag && journeyStateAnim != JourneyStateAnim.EndAnim)
		{
			HideJourney();
		}
		else if (!UselessAnimState(journeyStateAnim))
		{
			int targetId = curTargetId;
			animQueue.Enqueue(new JourneyAnimQueueData(journeyStateAnim, targetId));
			if (!m_moduleJourney.IsPlaying())
			{
				ResetAnimProperty();
				PlayNextQueuedAnimation();
			}
		}
	}

	private void PureRefreshJourneyTrace(EJourneyEvent id, VarList args)
	{
		RefreshJourney();
	}

	private void ShowOrHideTip(bool isShow)
	{
		m_objInteractive.Value = isShow;
		m_objSelect.Value = isShow;
		if (!AppConfigManager.IsMobilePlatformForUI)
		{
			if (isShow)
			{
				InputManager.RemoveLeftInsertKeyListener(EInputKeyType.ETaskToMap, ShortCutClick);
				InputManager.AddLeftInsertKeyListener(EInputKeyType.ETaskToMap, ShortCutClick);
			}
			else
			{
				InputManager.RemoveLeftInsertKeyListener(EInputKeyType.ETaskToMap, ShortCutClick);
			}
		}
	}

	private void ResetAnimProperty(bool isInit = false)
	{
		m_objFx.Value = false;
		m_objFxC.Value = false;
		m_objTitleFx.Value = true;
		m_alphaRoot.Value = 1f;
	}

	private void OnAnimationInterrupted()
	{
		if (!m_moduleJourney.isActiveAndEnabled && m_playingEntryTargetId > 0 && Time.time < m_entryAnimEndTime)
		{
			m_pendingEntryTargetId = m_playingEntryTargetId;
		}
		m_playingEntryTargetId = 0;
		ResetAnimProperty();
		LImage lImage = m_animation.transform.Find("bg")?.GetComponent<LImage>();
		if (lImage != null)
		{
			Color color = lImage.color;
			color.a = 1f;
			lImage.color = color;
		}
		CanvasGroup component = m_horizontalTxtAndbtn.GetComponent<CanvasGroup>();
		if (component != null)
		{
			component.alpha = 1f;
		}
	}

	private void PlayAnim(JourneyAnimQueueData animData)
	{
		if (animData.state == JourneyStateAnim.NewAnim && HasOtherTraceHudOwner())
		{
			return;
		}
		m_playingEntryTargetId = 0;
		m_pendingEntryTargetId = 0;
		m_moduleJourney.StopPlay();
		ResetAnimProperty(isInit: true);
		RefreshJourney();
		switch (animData.state)
		{
		case JourneyStateAnim.NewAnim:
		{
			gameObject.SetActive(value: true);
			m_moduleJourney.gameObject.SetActive(value: true);
			if (m_moduleJourney.transform.parent != null)
			{
				m_moduleJourney.transform.parent.gameObject.SetActive(value: true);
			}
			AnimationState animationState = m_animation.get_Item(newAnim.animName);
			if (animationState != null)
			{
				animationState.time = 0f;
				animationState.speed = 1f;
				animationState.wrapMode = WrapMode.Once;
				m_playingEntryTargetId = animData.targetId;
				m_entryAnimEndTime = Time.time + animationState.length;
			}
			m_moduleJourney.PlayAnimChain(newAnim, stopAnimFirst: false);
			break;
		}
		case JourneyStateAnim.EndAnim:
			m_moduleJourney.PlayAnimChain(endAnim);
			break;
		}
	}

	public bool TryReplayEntryAnimation()
	{
		if (m_pendingEntryTargetId <= 0 || !bOpen || !gameObject.activeInHierarchy || !m_moduleJourney.isActiveAndEnabled || m_moduleJourney.IsPlaying())
		{
			return false;
		}
		int pendingEntryTargetId = m_pendingEntryTargetId;
		if (StoreManager.GetStore<JourneyStore>().GetCurrentTraceTargetId() != pendingEntryTargetId)
		{
			m_pendingEntryTargetId = 0;
			return false;
		}
		if (HasOtherTraceHudOwner())
		{
			return false;
		}
		m_pendingEntryTargetId = 0;
		int count = animQueue.Count;
		for (int i = 0; i < count; i++)
		{
			JourneyAnimQueueData journeyAnimQueueData = animQueue.Dequeue();
			if (journeyAnimQueueData.state != JourneyStateAnim.NewAnim || journeyAnimQueueData.targetId != pendingEntryTargetId)
			{
				animQueue.Enqueue(journeyAnimQueueData);
			}
		}
		PlayAnim(new JourneyAnimQueueData(JourneyStateAnim.NewAnim, pendingEntryTargetId));
		return true;
	}

	private bool HasOtherTraceHudOwner()
	{
		MainCityTaskUIType currentTraceUIType = StoreManager.GetStore<MainCityTaskUIControlStore>().GetCurrentTraceUIType();
		if (currentTraceUIType != MainCityTaskUIType.Journey)
		{
			return currentTraceUIType != MainCityTaskUIType.None;
		}
		return false;
	}

	private void RetainPendingEntryAnimation(bool hasJourney)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		Enumerator<JourneyAnimQueueData> enumerator = animQueue.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				JourneyAnimQueueData current = enumerator.Current;
				if (hasJourney && current.state == JourneyStateAnim.NewAnim && current.targetId == curTargetId)
				{
					flag = true;
					break;
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		animQueue.Clear();
		if (flag)
		{
			animQueue.Enqueue(new JourneyAnimQueueData(JourneyStateAnim.NewAnim, curTargetId));
		}
	}

	private bool PlayNextQueuedAnimation()
	{
		while (animQueue.Count > 0)
		{
			JourneyAnimQueueData animData = animQueue.Dequeue();
			if (animData.targetId == curTargetId && (animData.state != JourneyStateAnim.NewAnim || !HasOtherTraceHudOwner()))
			{
				PlayAnim(animData);
				return true;
			}
		}
		return false;
	}

	private void HideJourney()
	{
		m_playingEntryTargetId = 0;
		m_pendingEntryTargetId = 0;
		animQueue.Clear();
		m_moduleJourney.StopPlay();
		curTargetId = 0;
		ShowOrHideTip(isShow: false);
		gameObject.SetActive(value: false);
		AzurWorld.LeftHudFocusMgr?.DeactivateFocusTaskUI(EGamepadFocusTaskUI.Journey);
	}

	private void CallBackPlayAnim()
	{
		m_playingEntryTargetId = 0;
		if (StoreManager.GetStore<JourneyStore>().GetCurrentTraceTargetId() <= 0)
		{
			while (animQueue.Count > 0)
			{
				JourneyAnimQueueData animData = animQueue.Dequeue();
				if (animData.state == JourneyStateAnim.EndAnim && animData.targetId == curTargetId)
				{
					PlayAnim(animData);
					return;
				}
			}
			HideJourney();
		}
		else
		{
			ResetAnimProperty();
			PlayNextQueuedAnimation();
		}
	}

	private bool TryAutoGetReward()
	{
		if (_isAutoGettingReward)
		{
			return true;
		}
		if (!(UIManager.GetTopPage(EUIGroup.Stack) is PageMainCity))
		{
			return false;
		}
		if (!AzurWorld.JourneyMgr.IsCurrentMainTaskNeedFinishJourneyReward())
		{
			return false;
		}
		TDJourneyTaskTarget data = TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetData(curTargetId);
		if (data == null || data.isAutoGetReward != 1)
		{
			return false;
		}
		if (StoreManager.GetStore<JourneyStore>().GetJourneyTaskServerTargetState(curTargetId) != JourneyTargetState.CANREWARD)
		{
			return false;
		}
		_isAutoGettingReward = true;
		GetAllCurrentJourneyTaskReward();
		return true;
	}

	private void ShortCutClick(bool isPress)
	{
		if (!isPress)
		{
			return;
		}
		JourneyDataTarget journeyTargetTask = StoreManager.GetStore<JourneyStore>().GetJourneyTargetTask(curTargetId);
		JourneyTargetState journeyTaskServerTargetState = StoreManager.GetStore<JourneyStore>().GetJourneyTaskServerTargetState(curTargetId);
		StoreManager.GetStore<JourneyStore>().GetJourneyTaskTargetState(curTargetId);
		if (journeyTaskServerTargetState == JourneyTargetState.CANREWARD)
		{
			GetAllCurrentJourneyTaskReward();
		}
		else if (journeyTargetTask.isTrace && !isCurrentScene)
		{
			TDJourneyTaskTarget data = TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetData(curTargetId);
			if (data.jumpId > 0 && !JourneyTraceJumpHelper.TryOpenBigMapFromJourneyTrace(data))
			{
				AzurWorld.JumpMgr.JumpToCs(data.jumpId);
			}
		}
		VarList args = VarList.Get() < curTargetId;
		AzurWorld.JourneyMgr.Dispatch(EJourneyEvent.RefreshScreenUIEffect, args);
	}

	private void GetAllCurrentJourneyTaskReward()
	{
		int journeyIdByTargetId = StoreManager.GetStore<JourneyStore>().GetJourneyIdByTargetId(curTargetId);
		rewardJourneyIds.Clear();
		if (journeyIdByTargetId > 0)
		{
			rewardJourneyIds.Add(journeyIdByTargetId);
		}
		if (rewardJourneyIds.Count > 0)
		{
			StoreManager.GetStore<JourneyStore>().GetAllCurrentJourneyTaskReward(rewardJourneyIds, null, notShowRewardTip);
		}
	}

	private bool UselessAnimState(JourneyStateAnim state)
	{
		if (state != JourneyStateAnim.Default)
		{
			return state == JourneyStateAnim.None;
		}
		return true;
	}

	public void GetNavigationSelectable(out List<LSelectable> selectables)
	{
		selectables = new List<LSelectable> { m_objInteractive.Value ? m_btnTextTrace : m_btnTextTarget };
	}

	public bool CanGamepadFocus()
	{
		return gameObject.activeSelf;
	}

	private void OnClickOnlyGamepad()
	{
		if (InputManager.IsEnableGamePad)
		{
			AzurWorld.LeftHudFocusMgr?.UnFocusTaskHUD();
			OnClickOpen();
		}
	}

	private void OnControlSchemeChange(BaseEventArgs _)
	{
		m_partShortKey.gameObject.SetActive(!AppConfigManager.IsMobilePlatformForUI && !InputManager.IsEnableGamePad);
	}

	private void OnSelected()
	{
		AzurWorld.LeftHudFocusMgr?.SetSubmitKey(this, show: true);
	}

	private void OnDeselected()
	{
		AzurWorld.LeftHudFocusMgr?.SetSubmitKey(this, show: false);
	}

	private void OnUpdateFocusState(EMainCityLeftHudFocusEvent focusEvent, VarList args)
	{
		if (args != null && args.count != 0 && args.GetInt(0) == 2)
		{
			bool show;
			switch (focusEvent)
			{
			case EMainCityLeftHudFocusEvent.OnUnFocus:
			case EMainCityLeftHudFocusEvent.Active:
				show = true;
				break;
			default:
				show = false;
				break;
			}
			AzurWorld.LeftHudFocusMgr?.SetFocusKey(this, show);
		}
	}
}
