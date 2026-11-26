using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using DG.Tweening;
using Gameplay.Manager.UIManager;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Story;
using Lens.Gameplay.Tools;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using UnityEngine;

namespace Azur.Gameplay.UI;

[CSPage("dialogWindow_NewStory")]
public class PageStory : Page, IModuleEventSystem<EPageStoryEvent>, IUISystem, ICheckable, IEscSystem, IUpdateSystem
{
	public enum EDialogTextState
	{
		NONE,
		SHOWING,
		WAIT_FOR_CLICK,
		ENDING
	}

	public enum EDialogTextShowType
	{
		TypeWriter,
		Quake
	}

	public class ClipCustomEvent
	{
		public const string bossEntryTip = "bossEntryTip";
	}

	public class Const
	{
		public const string reviewButtonActive = "reviewButtonActive";

		public const string skipButtonActive = "skipButtonActive";

		public const string buttonsActive = "buttonsActive";

		public const string nextToggle = "nextToggle";

		public const string nextToggleActive = "nextToggleActive";

		public const string normalTextUI = "normalTextUI";

		public const string subtitleUI = "subtitleUI";

		public const string subtitleTextName = "subtitleTextName";

		public const string subtitleText = "subtitleText";

		public const string subtitleTalkUI = "subtitleTalkUI";

		public const string subtitleTalkTextName = "subtitleTalkTextName";

		public const string subtitleTalkText = "subtitleTalkText";

		public const string subtitleTalkHeroIcon = "subtitleTalkHeroIcon";

		public const string avatarUI = "avatarUI";

		public const string modulePlotDialog = "modulePlotDialog";

		public const string entryTipActive = "entryTipActive";

		public const string speakerText = "speakerText";

		public const string blackTextUI = "blackTextUI";

		public const string blackNextToggle = "blackNextToggle";

		public const string oldNotepadPos = "oldNotepadPos";

		public const string oldNotepadTextUI = "oldNotepadTextUI";

		public const string oldNotepadPlayText = "oldNotepadPlayText";

		public const string oldNotepadNameText = "oldNotepadNameText";

		public const string oldNotepadNameTextActive = "oldNotepadNameTextActive";

		public const string oldNotepadHaveNameIcon = "oldNotepadHaveNameIcon";

		public const string oldNotepadNoNameIcon = "oldNotepadNoNameIcon";

		public const string oldNotepadNoNamePlaceholder = "oldNotepadNoNamePlaceholder";

		public const string timeLineUI = "timeLineUI";

		public const string timeLineSubtitleText = "timeLineSubtitleText";

		public const string writedSubtitleTextUI = "writedSubtitleTextUI";

		public const string globalMaskActive = "globalMaskActive";

		public const string illustrationActive = "illustrationActive";

		public const string toggle_play = "toggle_play";

		public const string padKeyLocActive = "padKeyLocActive";

		public const string dragBegin = "dragBegin";

		public const string drag = "drag";

		public const string dragEnd = "dragEnd";

		public const string skipOnClick = "skipOnClick";

		public const string nextDialogueClick = "nextDialogueClick";

		public const string autoOn = "autoOn";

		public const string autoOff = "autoOff";

		public const string onLogClick = "onLogClick";

		public const string onHideClick = "onHideClick";

		public const string onDialogWriterPlayComplete = "onDialogWriterPlayComplete";

		public const string onBlackWriterPlayComplete = "onBlackWriterPlayComplete";

		public const string onSubtitleWriterPlayComplete = "onSubtitleWriterPlayComplete";

		public const string BoradClick = "BoradClick";

		public const string display_node = "display_node";

		public const string mask_screen = "displayMask";

		public const string mask_screen_new = "displayMaskNew";

		public const string board = "board";

		public const string node_IconImg = "node_IconImg";

		public const string node_picImg = "node_picImg";

		public const string node_fullImg = "node_fullImg";

		public const string node_live2d = "node_live2d";

		public const string node_bg = "node_bg";

		public const string node_movie = "node_movie";

		public const string node_branch = "node_branch";

		public const string node_gif = "node_gif";

		public const string node_Board = "Board";

		public const string blurBackground = "blurBackground";

		public const string IllustrationImage = "IllustrationImage";

		public const string TextSpeaker = "TextSpeaker";

		public const string CanvasRect = "CanvasRect";

		public const string ContentUITrans = "ContentUITrans";

		public const string ButtonSkip = "ButtonSkip";

		public const string ButtonSkipIcon = "ButtonSkipIcon";

		public const string OldNotePadNoNamePos = "OldNotePadNoNamePos";

		public const string OldNotePadHaveNamePos = "OldNotePadHaveNamePos";

		public const string rectTransAutoBtn = "rectTransAutoBtn";

		public const string rectTransHideBtn = "rectTransHideBtn";

		public const string dialogWriter = "dialogWriter";

		public const string blackWriter = "blackWriter";

		public const string subtitleWriter = "subtitleWriter";

		public const string dialogTxtAnimation = "dialogTxtAnimation";

		public const string moduleEntryTipLoader = "moduleEntryTipLoader";

		public const string subtitleUiTalkLAnimation = "SubtitleUITalkLAnimation";

		public const string rectButtonHide = "rectButtonHide";

		public const string rectButtonLog = "rectButtonLog";

		public const string rectButtonSkip = "rectButtonSkip";

		public const string rectToggleAuto = "rectToggleAuto";
	}

	private TimerComponent m_Timer;

	public const string NAME = "dialogWindow_NewStory";

	private const string NextDialogAudio = "Play_SFX_System_UI_General_Click";

	private const int MAX_STORY_SPEED_ID = 5;

	protected bool m_disableMainBgClick;

	private int m_clickCnt;

	protected EDialogTextState m_currState;

	protected EDialogTextShowType m_TextShowType;

	protected DialogUIStyle m_currDialogUIStyle;

	protected string m_currContentStr;

	private bool m_isCountdown;

	private float m_countdownRemain;

	private Action m_countdownCB;

	private Action m_dialogWriterEndCb;

	private bool m_IsUIPause;

	private AssetOperation textStyleAssetOperation;

	private bool m_ForceHideButtons;

	private float m_DialogWriterInterval;

	private float m_BlackWriterInterval;

	private float m_WritedSubtitleInterval;

	private Animation m_animSpeed;

	protected LTextMeshProWriter m_DialogWriter;

	protected LTextMeshProWriter m_BlackWriter;

	protected LTextMeshProWriter m_SubtitleWriter;

	protected LAnimation m_DialogTxtAnimation;

	protected RectTransform m_ModuleEntryTipLoader;

	private int m_SpeedId;

	private List<int> m_SpeedIdList = new List<int>();

	private bool m_IsFirstClose = true;

	protected CanvasGroup m_NormalTextUI;

	protected CanvasGroup m_SubtitleUI;

	protected CanvasGroup m_AvatarUI;

	protected CanvasGroup m_SubtitleTalkUI;

	private Dictionary<StoryCustomEventBehaviour.StoryCustomEventParam, PageStoryModuleEntryTip> m_CurEntryTipParamList = new Dictionary<StoryCustomEventBehaviour.StoryCustomEventParam, PageStoryModuleEntryTip>();

	private const float BlackScreenFadeDuration = 0.5f;

	private bool m_BlackFadeIn;

	private bool m_BlackFadeOut;

	private bool m_IsBlackFadeInPending;

	private bool m_IsBlackFadingOut;

	private Tween m_BlackFadeTween;

	private CanvasGroup m_BlackCanvasGroup;

	private Action m_HidingOnClosed;

	private LAnimation m_HideAnimation;

	private float m_deltaX;

	private float m_deltaY;

	private float m_oldDragX;

	private float m_oldDragY;

	private bool m_disableClick;

	protected bool m_hiding;

	private bool m_recordUIActive;

	private bool m_recordSubtitleActive;

	private bool m_recordAvatarActive;

	private bool m_recordSubtitleTalkActive;

	private bool m_isButtonsActive = true;

	private bool m_isBlackScreen;

	private bool m_isAvatarUI;

	private bool m_HideBeforeSkipOn;

	private bool m_AutoPlayBeforeSkipOn;

	private int m_SkipPageState;

	protected bool m_ExternalForbidSkip;

	protected bool m_canSkip;

	protected bool m_isSkipStory;

	private PageStoryBranch m_BranchModule;

	private bool m_IsBranchOpen;

	private bool m_IsBranchVisible;

	private PageStoryParams opt => options as PageStoryParams;

	public float playSpeed { get; private set; } = 1f;

	public bool canSkip
	{
		get
		{
			if (!StoryManager.IsDebugForceCanSkip)
			{
				if (m_canSkip)
				{
					return !m_ExternalForbidSkip;
				}
				return false;
			}
			return true;
		}
	}

	public PageStoryBranch branchModule
	{
		get
		{
			if (!m_IsBranchOpen)
			{
				return null;
			}
			return m_BranchModule;
		}
	}

	public override void Created()
	{
		m_Timer = AddComponent<TimerComponent>();
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_DialogWriter = bind.GetComponent<LTextMeshProWriter>("dialogWriter");
		m_DialogWriter.onPlayComplete.AddListener(OnDialogWriterPlayComplete);
		m_BlackWriter = bind.GetComponent<LTextMeshProWriter>("blackWriter");
		m_BlackWriter.onPlayComplete.AddListener(OnBlackWriterPlayComplete);
		m_SubtitleWriter = bind.GetComponent<LTextMeshProWriter>("subtitleWriter");
		m_SubtitleWriter.onPlayComplete.AddListener(OnSubtitleWriterPlayComplete);
		m_DialogTxtAnimation = bind.GetComponent<LAnimation>("dialogTxtAnimation");
		m_ModuleEntryTipLoader = bind.GetComponent<RectTransform>("moduleEntryTipLoader");
		m_NormalTextUI = bind.GetComponent<CanvasGroup>("normalTextUI");
		m_SubtitleUI = bind.GetComponent<CanvasGroup>("subtitleUI");
		m_AvatarUI = bind.GetComponent<CanvasGroup>("avatarUI");
		m_SubtitleTalkUI = bind.GetComponent<CanvasGroup>("subtitleTalkUI");
		InitBlackCanvasGroup();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		SetupBind();
		InitPlaySpeed();
		bind.SetBool("globalMaskActive", val: false);
		bind.SetBool("writedSubtitleTextUI", val: false);
		m_clickCnt = 0;
		m_isSkipStory = false;
		if (opt.hideStoryUIButtons)
		{
			m_ForceHideButtons = true;
			RefreshButtonsActive();
		}
		if (AzurWorld.StoryMgr.IsAutoPlay())
		{
			SetAutoPlay(isEnable: true);
			CheckAuto();
		}
		else
		{
			SetAutoPlay(isEnable: false);
		}
		StartStory();
		ApplyDisplayAspect();
		InputManager.SetGamepadUIInputMap("PageDialogue", isEnable: true);
	}

	public override void OnClose()
	{
		CancelHideAnimation();
		if (UIManager.GetPage(UIPageName.pageCommonTip) is PageCommonTip { isShowed: not false, options: PageCommonTipParams { OpenSourceType: EOpenSourceType.Story } })
		{
			UIManager.Close(UIPageName.pageCommonTip);
		}
		InputManager.SetGamepadUIInputMap("PageDialogue", isEnable: false);
		SetPlaySpeed(1f);
		CloseBranchModule();
		UIManager.Close<PageStorySkip>();
		if (UIManager.GetPage("pageStoryReview") is PageStoryReview)
		{
			UIManager.Close<PageStoryReview>();
		}
		if (textStyleAssetOperation.IsValid)
		{
			textStyleAssetOperation.Dispose();
		}
		ClearCountdown();
		m_Timer.ClearTimer();
		m_DialogWriter.ClearText();
		HideBlackScreenImmediate();
		m_isSkipStory = false;
		m_SkipPageState = 0;
		m_clickCnt = 0;
		m_hiding = false;
		ResetButtonHideStates();
		ShoOrHideShortcut(isShow: false);
		m_DialogWriter.onPlayComplete.RemoveListener(OnDialogWriterPlayComplete);
		m_BlackWriter.onPlayComplete.RemoveListener(OnBlackWriterPlayComplete);
		m_SubtitleWriter.onPlayComplete.RemoveListener(OnSubtitleWriterPlayComplete);
		base.OnClose();
	}

	public override void OnShow()
	{
		base.OnShow();
		BlurBackgroundFeatureStack.SetBlurRadius(0f);
		UIManager.RegisterEvent(EUIStatus.Opened, OnPageOpened);
		UIManager.RegisterEvent(EUIStatus.Showed, OnPageShowed);
		UIManager.RegisterEvent(EUIStatus.Hide, OnPageHide);
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		InputManager.AddKeyListener(EInputKeyType.EPageDialogueContinue, OnPageDialogueContinue);
		InputManager.AddKeyListener(EInputKeyType.EPageDialogueAutoPlay, OnPageDialogueAutoPlay);
		InputManager.AddKeyListener(EInputKeyType.EPageDialogueHideUI, OnPageDialogueHideUI);
		RefreshPadKeyLoc();
		InputManager.AddAxisListener(InputManager.EInputAxisType.ECommonRStickMove, OnGamepadRStick);
		EventAdapter<EStoryEvent>.instance.Listen(EStoryEvent.TimelineClipCustomEvent, OnTimelineClipCustomEvent);
		EventAdapter<EStoryEvent>.instance.Listen(EStoryEvent.BoradClickEnabledChanged, OnBoradClickEnabledChanged);
		RefreshBoradClickEnabled();
		InputManager.AddKeyListener(EInputKeyType.EDialogSelectConfirm, OnShortCut);
		ConfigTouch(isAdd: true);
		if (!AppConfigManager.IsPcPlatformForUI)
		{
			LTextMeshProUGUI component = bind.GetComponent<LTextMeshProUGUI>("txt_content");
			if (component != null)
			{
				component.fontSize = 30f;
			}
			LTextMeshProUGUI component2 = bind.GetComponent<LTextMeshProUGUI>("txt_subtitle");
			if (component2 != null)
			{
				component2.fontSize = 30f;
			}
		}
	}

	public override void OnHide()
	{
		base.OnHide();
		UIManager.UnregisterEvent(EUIStatus.Opened, OnPageOpened);
		UIManager.UnregisterEvent(EUIStatus.Showed, OnPageShowed);
		UIManager.UnregisterEvent(EUIStatus.Hide, OnPageHide);
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		InputManager.RemoveKeyListener(EInputKeyType.EPageDialogueContinue, OnPageDialogueContinue);
		InputManager.RemoveKeyListener(EInputKeyType.EPageDialogueAutoPlay, OnPageDialogueAutoPlay);
		InputManager.RemoveKeyListener(EInputKeyType.EPageDialogueHideUI, OnPageDialogueHideUI);
		InputManager.RemoveAxisListener(InputManager.EInputAxisType.ECommonRStickMove, OnGamepadRStick);
		EventAdapter<EStoryEvent>.instance.Cancel(EStoryEvent.TimelineClipCustomEvent, OnTimelineClipCustomEvent);
		EventAdapter<EStoryEvent>.instance.Cancel(EStoryEvent.BoradClickEnabledChanged, OnBoradClickEnabledChanged);
		InputManager.RemoveKeyListener(EInputKeyType.EDialogSelectConfirm, OnShortCut);
		ConfigTouch(isAdd: false);
	}

	public bool Check(UIOptions options)
	{
		return true;
	}

	public void OnEsc()
	{
		if (!InputManager.IsEnableGamePad)
		{
			OnSkipOnClick();
		}
	}

	public void OnModuleEvent(UIEntity sender, EPageStoryEvent evt, BaseModuleEventArgs args)
	{
	}

	private void OnPageOpened(EUIStatus id, VarList args)
	{
		args.GetString(0);
	}

	private void OnPageShowed(EUIStatus id, VarList args)
	{
		if (args.GetString(0) == "pageCommonTip")
		{
			AzurWorld.StoryMgr.SetBlockAutoNext(EStoryAutoNextBlockReason.OpenStorySkipUI, isBlock: true);
		}
	}

	private void OnPageHide(EUIStatus id, VarList args)
	{
		if (args.GetString(0) == "pageCommonTip")
		{
			AzurWorld.StoryMgr.SetBlockAutoNext(EStoryAutoNextBlockReason.OpenStorySkipUI, isBlock: false);
		}
	}

	private void SetSkipState(bool isActive)
	{
		isActive = true;
		m_canSkip = isActive;
		RefreshSkipButtonColor();
	}

	private void RefreshSkipButtonColor()
	{
		float a = (canSkip ? 1f : 0.3f);
		bind.GetComponent<LImage>("ButtonSkipIcon").color = new Color(1f, 1f, 1f, a);
		bind.GetComponent<LImage>("ButtonSkip").color = new Color(1f, 1f, 1f, a);
	}

	private void CheckAndCloseSkipPage()
	{
		if (!canSkip && m_SkipPageState != 0)
		{
			if (m_SkipPageState == 1)
			{
				UIManager.Close("pageCommonTip");
			}
			else if (m_SkipPageState == 2)
			{
				UIManager.Close<PageStorySkip>();
			}
		}
	}

	public void SetExternalForbidSkip(bool isForbid)
	{
		if (isForbid != m_ExternalForbidSkip)
		{
			m_ExternalForbidSkip = isForbid;
			RefreshSkipButtonColor();
			CheckAndCloseSkipPage();
		}
	}

	public void OnSkipChanged(bool canSkip)
	{
		canSkip = true;
		SetSkipState(canSkip);
		if (m_currState == EDialogTextState.WAIT_FOR_CLICK)
		{
			bool valueOrDefault = AzurWorld.StoryMgr.Section?.CurrentFragment?.IsCanSkip() == true;
			bind.SetBool("nextToggle", valueOrDefault);
			bind.SetBool("blackNextToggle", valueOrDefault);
		}
	}

	public void OnPlayFragment()
	{
		ResetButtonHideStates();
		RefreshButtonsActive();
		HideBlackScreenPanel();
		SetNodeActive(m_NormalTextUI, active: false);
		SetNodeActive(m_SubtitleUI, active: false);
		SetNodeActive(m_SubtitleTalkUI, active: false);
		SetNodeActive(m_AvatarUI, active: false);
		bind.SetBool("entryTipActive", val: false);
		bind.SetBool("oldNotepadTextUI", val: false);
		bind.SetBool("writedSubtitleTextUI", val: false);
		bind.SetBool("illustrationActive", val: false);
	}

	public void ClearText()
	{
		ResetButtonHideStates();
		RefreshButtonsActive();
		HideBlackScreenPanel();
		SetNodeActive(m_NormalTextUI, active: false);
		SetNodeActive(m_SubtitleUI, active: false);
		SetNodeActive(m_SubtitleTalkUI, active: false);
		SetNodeActive(m_AvatarUI, active: false);
		bind.SetBool("entryTipActive", val: false);
		bind.SetBool("oldNotepadTextUI", val: false);
		bind.SetBool("writedSubtitleTextUI", val: false);
		bind.SetBool("illustrationActive", val: false);
	}

	public void UpdateText(string speakerName, string contentStr, bool canSkip, DialogUIStyle textShowType, int heroId = 0, Action dialogWriterEndCb = null, string heroEmotionId = "", DialogUpdateExtParams extParams = default(DialogUpdateExtParams))
	{
		CancelHideAnimation();
		m_currContentStr = contentStr;
		if (textShowType == DialogUIStyle.kBlackScreen)
		{
			m_BlackFadeIn = extParams.isBlackFadeIn;
			m_BlackFadeOut = extParams.isBlackFadeOut;
		}
		m_disableMainBgClick = false;
		SetSkipState(canSkip);
		m_TextShowType = EDialogTextShowType.TypeWriter;
		m_currState = EDialogTextState.SHOWING;
		m_dialogWriterEndCb = dialogWriterEndCb;
		ResetButtonHideStates();
		ApplyDialogStyle(textShowType, speakerName, contentStr, heroId, heroEmotionId);
		RefreshButtonsActive();
	}

	private void OnShortCut(bool isPress)
	{
		if (OnMainClick())
		{
			AudioManager.Play("Play_SFX_System_UI_General_Click");
		}
	}

	protected virtual bool OnMainClick()
	{
		if (m_disableMainBgClick)
		{
			return false;
		}
		if (m_hiding)
		{
			UnsetHiding();
			return true;
		}
		ClearCountdown();
		if (!canSkip)
		{
			return true;
		}
		if (m_currState == EDialogTextState.SHOWING)
		{
			FinishDialogTxtImmediately();
			return true;
		}
		if (AzurWorld.DialogueInteractMgr.HasDialogueInteract())
		{
			return false;
		}
		DoPlayNextDialog();
		return true;
	}

	protected virtual void DoPlayNextDialog()
	{
		AzurWorld.StoryMgr.PlayNextDialog();
	}

	private void OnDialogTxtShowEnd(bool forceNext = false)
	{
		m_currState = EDialogTextState.WAIT_FOR_CLICK;
		if (Application.isPlaying)
		{
			if (m_dialogWriterEndCb != null)
			{
				m_dialogWriterEndCb();
				m_dialogWriterEndCb = null;
			}
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnStoryDialogueShowEnd);
			bool valueOrDefault = AzurWorld.StoryMgr.Section?.CurrentFragment?.IsCanSkip() == true;
			bind.SetBool("nextToggle", valueOrDefault);
			bind.SetBool("blackNextToggle", valueOrDefault);
			CheckAuto();
		}
	}

	protected void FinishDialogTxtImmediately()
	{
		if (m_TextShowType == EDialogTextShowType.Quake)
		{
			m_DialogTxtAnimation.Stop();
		}
		if (m_currDialogUIStyle == DialogUIStyle.kBlackScreen)
		{
			if (m_IsBlackFadeInPending)
			{
				FinishBlackFadeInImmediately();
			}
			m_BlackWriter.ShowText();
		}
		else if (m_currDialogUIStyle == DialogUIStyle.writedSubtitle)
		{
			m_SubtitleWriter.ShowText();
		}
		else
		{
			m_DialogWriter.ShowText();
		}
	}

	protected void UnsetHiding()
	{
		if (m_hiding)
		{
			m_hiding = false;
			RefreshButtonsActive();
			SetNodeActive(m_NormalTextUI, m_recordUIActive, record: false);
			SetNodeActive(m_SubtitleUI, m_recordSubtitleActive, record: false);
			SetNodeActive(m_AvatarUI, m_recordAvatarActive, record: false);
			SetNodeActive(m_SubtitleTalkUI, m_recordSubtitleTalkActive, record: false);
			ShowBranchModule();
		}
	}

	private void ConfigTouch(bool isAdd)
	{
		ScreenTouch.OnUI_Click -= OnScreenTouchUIClickHandle;
		ScreenTouch.On_Click -= OnScreenTouchClickHandle;
		if (isAdd)
		{
			ScreenTouch.OnUI_Click += OnScreenTouchUIClickHandle;
			ScreenTouch.On_Click += OnScreenTouchClickHandle;
		}
	}

	private void OnScreenTouchUIClickHandle(Gesture gesture)
	{
		m_clickCnt++;
		SyncClickCountToStore();
		if (!m_isSkipStory)
		{
			AzurWorld.StoryMgr.controller?.SetDataAnalysisContent(m_isSkipStory, m_clickCnt);
		}
	}

	private void OnScreenTouchClickHandle(Gesture gesture)
	{
		m_clickCnt++;
		SyncClickCountToStore();
		if (!m_isSkipStory)
		{
			AzurWorld.StoryMgr.controller?.SetDataAnalysisContent(m_isSkipStory, m_clickCnt);
		}
	}

	private void SyncClickCountToStore()
	{
		StoryStore store = StoreManager.GetStore<StoryStore>();
		if (store != null)
		{
			store.StoryUIClickCount = m_clickCnt;
		}
	}

	private void StartStory()
	{
		bind.SetBool("globalMaskActive", val: false);
		TDStory data = TDBaseTable<TDStoryTable, TDStory, int>.GetData(opt.id);
		if (data != null)
		{
			bind.SetBool("skipButtonActive", data.isSkip != 0);
			if (StoryManager.IsDebugForceCanSkip)
			{
				bind.SetBool("skipButtonActive", val: true);
			}
			int storyType = data.storyType;
			bool val = (storyType == 0 || storyType == 1) && data.isViewLog != 0;
			bind.SetBool("reviewButtonActive", val);
		}
		m_currState = EDialogTextState.NONE;
	}

	private void ApplyDisplayAspect()
	{
		DialogScreenFitter component = bind.GetComponent<DialogScreenFitter>("display_node");
		if (!(component == null))
		{
			StoryMovieController storyMovieController = AzurWorld.StoryMgr.Section?.FindMovieController();
			if (storyMovieController != null && storyMovieController.TryGetAspect(out var aspectRatio))
			{
				component.SetNodeAspect("node_movie", aspectRatio);
			}
			else
			{
				component.ResetNodeResolution("node_movie");
			}
		}
	}

	public virtual void CheckAuto()
	{
		if (AzurWorld.StoryMgr.IsAutoPlay())
		{
			float duration = 0f;
			if (AzurWorld.StoryMgr.storyType == StoryType.NpcDialog)
			{
				duration = (float)TDGameTable.GetDataByDefaultInt("PLOT_AUTOPLAY_TIME", 1000) / 1000f;
			}
			SetCountdown(duration, () =>
			{
				if (branchModule == null && AzurWorld.StoryMgr.IsWaitToNextFragment() && !AzurWorld.DialogueInteractMgr.HasDialogueInteract())
				{
					AzurWorld.StoryMgr.PlayNextDialog();
				}
			});
		}
		else
		{
			ClearCountdown();
		}
	}

	public void HideDialogWindow()
	{
		ResetButtonHideStates();
		RefreshButtonsActive();
		m_DialogWriter.StopText();
		bind.SetBool("nextToggleActive", val: false);
		SetNodeActive(m_NormalTextUI, active: false);
		SetNodeActive(m_SubtitleUI, active: false);
		SetNodeActive(m_SubtitleTalkUI, active: false);
		HideBlackScreenPanel();
		bind.SetBool("oldNotepadTextUI", val: false);
		bind.SetBool("writedSubtitleTextUI", val: false);
		bind.SetBool("illustrationActive", val: false);
		bind.SetBool("timeLineUI", val: false);
		m_disableMainBgClick = false;
	}

	private void SetAutoPlay(bool isEnable)
	{
		AzurWorld.StoryMgr.SetAutoPlay(isEnable);
		bind.SetBool("toggle_play", isEnable);
		CheckAuto();
	}

	public void StoryScreenMaskOn()
	{
		bind.GetComponent<LImage>("displayMask")?.gameObject.SetActive(value: true);
	}

	public void StoryScreenMaskOff()
	{
		bind.GetComponent<LImage>("displayMask")?.gameObject.SetActive(value: false);
	}

	public void StoryScreenNewMaskOn()
	{
		bind.GetComponent<LImage>("displayMaskNew")?.gameObject.SetActive(value: true);
	}

	public void StoryScreenNewMaskOff()
	{
		bind.GetComponent<LImage>("displayMaskNew")?.gameObject.SetActive(value: false);
	}

	public void SetStoryScreenNewMaskColorAlpha(float a)
	{
		LImage component = bind.GetComponent<LImage>("displayMaskNew");
		if ((object)component != null)
		{
			component.color = component.color.SetA(a);
		}
	}

	public void SetStoryScreenNewMaskColor(Color c)
	{
		LImage component = bind.GetComponent<LImage>("displayMaskNew");
		if ((object)component != null)
		{
			component.color = c;
		}
	}

	public void SetPlaySpeed(float speed)
	{
		if (!Mathf.Approximately(speed, playSpeed) && !(speed <= 0f))
		{
			playSpeed = speed;
			m_DialogWriter.timeInterval = m_DialogWriterInterval / playSpeed;
			m_BlackWriter.timeInterval = m_BlackWriterInterval / playSpeed;
			m_SubtitleWriter.timeInterval = m_WritedSubtitleInterval / playSpeed;
			branchModule?.SetPlaySpeed(speed);
		}
	}

	public void SetUIPause(bool isPause)
	{
		m_IsUIPause = isPause;
		m_DialogWriter.SetPause(isPause);
		m_BlackWriter.SetPause(isPause);
		m_SubtitleWriter.SetPause(isPause);
		if (m_BlackFadeTween != null && m_BlackFadeTween.IsActive())
		{
			if (isPause)
			{
				m_BlackFadeTween.Pause();
			}
			else
			{
				m_BlackFadeTween.Play();
			}
		}
		branchModule?.SetUIPause(isPause);
	}

	protected void SetCountdown(float duration, Action cb)
	{
		m_isCountdown = true;
		m_countdownRemain = duration;
		m_countdownCB = cb;
	}

	protected void ClearCountdown()
	{
		m_isCountdown = false;
		m_countdownCB = null;
		m_countdownRemain = 0f;
	}

	private void InitPlaySpeed()
	{
		m_DialogWriterInterval = m_DialogWriter.timeInterval;
		m_BlackWriterInterval = m_BlackWriter.timeInterval;
		m_WritedSubtitleInterval = m_SubtitleWriter.timeInterval;
		playSpeed = 1f;
		float currentStoryPlaySpeed = AzurWorld.StoryMgr.GetCurrentStoryPlaySpeed();
		SetPlaySpeed(currentStoryPlaySpeed);
		m_SpeedId = AzurWorld.StoryMgr.GetPlaySpeedId();
		m_SpeedIdList.Clear();
		if (m_SpeedId > 0)
		{
			m_SpeedIdList.Add(m_SpeedId);
		}
		ShoOrHideShortcut(isShow: true);
	}

	protected void ShoOrHideShortcut(bool isShow)
	{
		ModuleShortcutGuidePcUiPanelEventArgs e = new ModuleShortcutGuidePcUiPanelEventArgs();
		e.m_shortcutGuidePcUiPanel = ShortcutGuidePcUIPanel.DialogWindow;
		if (isShow)
		{
			ExternalManager.DispatchEvent(EExternalEventType.ShortcutGuidePcShowUiPanel, e);
		}
		else
		{
			ExternalManager.DispatchEvent(EExternalEventType.ShortcutGuidePcHideUiPanel, e);
		}
	}

	public void OnUpdate(float deltaTime)
	{
		if (m_isCountdown)
		{
			m_countdownRemain -= deltaTime;
			if (m_countdownRemain <= 0f)
			{
				m_isCountdown = false;
				m_countdownCB?.Invoke();
				m_countdownCB = null;
			}
		}
	}

	private void OnTimelineClipCustomEvent(EStoryEvent evtId, VarList varList)
	{
		string text = varList.GetString(0);
		StoryCustomEventBehaviour.StoryCustomEventParam param = varList.GetObject(1) as StoryCustomEventBehaviour.StoryCustomEventParam;
		bool flag = varList.GetBool(2);
		if (text == "bossEntryTip")
		{
			if (flag)
			{
				ShowEntryTip(param);
			}
			else
			{
				HideEntryTip(param);
			}
		}
	}

	private void ShowEntryTip(StoryCustomEventBehaviour.StoryCustomEventParam param)
	{
		if (!m_CurEntryTipParamList.ContainsKey(param))
		{
			bind.SetBool("entryTipActive", val: true);
			UISubModuleCfg subModuleConfig = UIManager.moduleConfigMap.GetSubModuleConfig("moduleEntryTip");
			GameObject gameObject = UIManager.uiLoader.Spawn(subModuleConfig.pfPath, m_ModuleEntryTipLoader.transform, defaultActive: true, EAssetOperationModule.Story);
			if (!(gameObject == null))
			{
				PageStoryModuleEntryTip pageStoryModuleEntryTip = AddModuleMulti<PageStoryModuleEntryTip, GameObject>(this, gameObject);
				pageStoryModuleEntryTip.InitEntryTip(param, OnHideEntryTipEnd);
				m_CurEntryTipParamList.Add(param, pageStoryModuleEntryTip);
			}
		}
	}

	private void HideEntryTip(StoryCustomEventBehaviour.StoryCustomEventParam param)
	{
		if (m_CurEntryTipParamList.TryGetValue(param, out var value))
		{
			value.HideEntryTip();
			m_CurEntryTipParamList.Remove(param);
		}
	}

	private void OnHideEntryTipEnd(PageStoryModuleEntryTip moduleEntryTip)
	{
		GameObject go = moduleEntryTip.gameObject;
		RemoveModuleMulti<PageStoryModuleEntryTip>(go);
		UIManager.uiLoader.Recycle(go);
		if (m_CurEntryTipParamList.Count == 0)
		{
			bind.SetBool("entryTipActive", val: false);
		}
	}

	public void SetMovieObj(Transform movieObj)
	{
		RectTransform component = bind.GetComponent<RectTransform>("node_movie");
		if (!(movieObj.parent == component))
		{
			movieObj.SetParent(component);
			movieObj.transform.SetScale(1f, 1f, 1f);
			movieObj.transform.SetLocalPosition(0f, 0f, 0f);
			movieObj.transform.localRotation = Quaternion.identity;
			(movieObj.transform as RectTransform).offsetMin = new Vector2(0f, 0f);
			(movieObj.transform as RectTransform).offsetMax = new Vector2(0f, 0f);
		}
	}

	public void SetObjToNode(Transform obj, string nodeName)
	{
		RectTransform component = bind.GetComponent<RectTransform>(nodeName);
		if (!(component == null) && !(obj.parent == component))
		{
			obj.SetParent(component, worldPositionStays: false);
			obj.transform.SetScale(1f, 1f, 1f);
			obj.transform.SetLocalPosition(obj.transform.localPosition.x, obj.transform.localPosition.y, 0f);
			obj.transform.localRotation = Quaternion.identity;
		}
	}

	private void InitBlackCanvasGroup()
	{
		GameObject gameObject = bind.Get<GameObject>("blackTextUI");
		if (gameObject == null)
		{
			m_BlackCanvasGroup = null;
			return;
		}
		m_BlackCanvasGroup = gameObject.GetComponent<CanvasGroup>();
		if (m_BlackCanvasGroup == null)
		{
			m_BlackCanvasGroup = gameObject.AddComponent<CanvasGroup>();
		}
		m_BlackCanvasGroup.enabled = true;
		m_BlackCanvasGroup.alpha = 1f;
	}

	private void KillBlackFadeTween()
	{
		m_IsBlackFadingOut = false;
		if (m_BlackFadeTween != null)
		{
			if (m_BlackFadeTween.IsActive())
			{
				m_BlackFadeTween.Kill();
			}
			m_BlackFadeTween = null;
		}
	}

	private void HideBlackScreenImmediate()
	{
		KillBlackFadeTween();
		m_IsBlackFadeInPending = false;
		bind.SetBool("blackTextUI", val: false);
		if (m_BlackCanvasGroup != null)
		{
			m_BlackCanvasGroup.alpha = 1f;
		}
	}

	private void HideBlackScreenPanel()
	{
		if (m_IsBlackFadingOut)
		{
			return;
		}
		GameObject gameObject = bind.Get<GameObject>("blackTextUI");
		if (gameObject == null)
		{
			return;
		}
		if (!Application.isPlaying || !m_BlackFadeOut || !gameObject.activeSelf || m_IsBlackFadeInPending || m_BlackCanvasGroup == null)
		{
			HideBlackScreenImmediate();
			return;
		}
		KillBlackFadeTween();
		m_IsBlackFadingOut = true;
		bind.SetBool("blackNextToggle", val: false);
		m_BlackFadeTween = m_BlackCanvasGroup.DOFade(0f, 0.5f).SetEase(Ease.Linear);
		m_BlackFadeTween.onComplete = () =>
		{
			m_BlackFadeTween = null;
			m_IsBlackFadingOut = false;
			bind.SetBool("blackTextUI", val: false);
			m_BlackCanvasGroup.alpha = 1f;
		};
	}

	private void OnBlackFadeInComplete()
	{
		m_BlackFadeTween = null;
		m_IsBlackFadeInPending = false;
		m_BlackWriter.PlayText(m_currContentStr);
		if (m_IsUIPause)
		{
			m_BlackWriter.SetPause(pause: true);
		}
	}

	private void FinishBlackFadeInImmediately()
	{
		KillBlackFadeTween();
		m_IsBlackFadeInPending = false;
		if (m_BlackCanvasGroup != null)
		{
			m_BlackCanvasGroup.alpha = 1f;
		}
		m_BlackWriter.PlayText(m_currContentStr);
	}

	private void ResetAllDialogStyleUI()
	{
		SetNodeActive(m_NormalTextUI, active: false);
		SetNodeActive(m_SubtitleUI, active: false);
		bind.SetBool("oldNotepadTextUI", val: false);
		bind.SetBool("writedSubtitleTextUI", val: false);
		bind.SetBool("timeLineUI", val: false);
		SetNodeActive(m_AvatarUI, active: false);
		SetNodeActive(m_SubtitleTalkUI, active: false);
	}

	private void ApplyDialogStyle(DialogUIStyle textShowType, string speakerName, string contentStr, int heroId, string heroEmotionId = "")
	{
		if (textShowType != DialogUIStyle.kBlackScreen)
		{
			HideBlackScreenPanel();
		}
		ResetAllDialogStyleUI();
		m_currDialogUIStyle = textShowType;
		switch (textShowType)
		{
		case DialogUIStyle.kNormal:
			ApplyNormalStyle(speakerName, contentStr);
			break;
		case DialogUIStyle.kBlackScreen:
			ApplyBlackScreenStyle(contentStr);
			break;
		case DialogUIStyle.textSubtitle:
			ApplySubtitleStyle(speakerName, contentStr);
			break;
		case DialogUIStyle.textOldNotePad:
			ApplyOldNotePadStyle(speakerName, contentStr);
			break;
		case DialogUIStyle.writedSubtitle:
			ApplyWritedSubtitleStyle(contentStr);
			break;
		case DialogUIStyle.subtitleText7:
			ApplySubtitleText7Style(speakerName, contentStr);
			break;
		case DialogUIStyle.timeLineText:
			ApplyTimeLineTextStyle(contentStr);
			break;
		case DialogUIStyle.textAvatar:
			ApplyAvatarStyle(speakerName, contentStr, heroId);
			break;
		case DialogUIStyle.subtitleTalk:
			ApplySubtitleTalkStyle(speakerName, contentStr, heroId, heroEmotionId);
			break;
		case (DialogUIStyle)2:
		case (DialogUIStyle)3:
			break;
		}
	}

	private void ApplyNormalStyle(string speakerName, string contentStr)
	{
		SetNodeActive(m_NormalTextUI, active: true);
		bind.SetBool("nextToggleActive", val: true);
		bind.SetBool("nextToggle", val: false);
		bind.SetString("speakerText", speakerName);
		m_DialogTxtAnimation.Stop();
		m_DialogTxtAnimation.onEnd.RemoveListener(OnDialogTxtAnimationEnd);
		if (contentStr.StartsWith("<quake>") && contentStr.EndsWith("</quake>"))
		{
			m_TextShowType = EDialogTextShowType.Quake;
			m_DialogWriter.SetText(contentStr.Substring(7, contentStr.Length - 15));
			if (m_DialogTxtAnimation.Animation != null && m_DialogTxtAnimation.Animation.clip != null)
			{
				m_DialogTxtAnimation.playAnimation = m_DialogTxtAnimation.Animation.clip.name;
				m_DialogTxtAnimation.onEnd.AddListener(OnDialogTxtAnimationEnd);
			}
		}
		else
		{
			m_DialogWriter.PlayText(contentStr);
		}
	}

	private void ApplyBlackScreenStyle(string contentStr)
	{
		m_isBlackScreen = true;
		GameObject gameObject = bind.Get<GameObject>("blackTextUI");
		bool flag = gameObject != null && gameObject.activeSelf && !m_IsBlackFadingOut;
		KillBlackFadeTween();
		m_IsBlackFadeInPending = false;
		bind.SetBool("blackTextUI", val: true);
		bind.SetBool("blackNextToggle", val: false);
		if (Application.isPlaying && m_BlackFadeIn && !flag && m_BlackCanvasGroup != null)
		{
			m_IsBlackFadeInPending = true;
			m_BlackWriter.ClearText();
			m_BlackCanvasGroup.alpha = 0f;
			m_BlackFadeTween = m_BlackCanvasGroup.DOFade(1f, 0.5f).SetEase(Ease.Linear);
			m_BlackFadeTween.onComplete = OnBlackFadeInComplete;
			if (m_IsUIPause)
			{
				m_BlackFadeTween.Pause();
			}
		}
		else
		{
			if (m_BlackCanvasGroup != null)
			{
				m_BlackCanvasGroup.alpha = 1f;
			}
			m_BlackWriter.PlayText(contentStr);
		}
	}

	private void ApplySubtitleStyle(string speakerName, string contentStr)
	{
		m_currState = EDialogTextState.ENDING;
		SetNodeActive(m_SubtitleUI, active: true);
		bind.SetString("subtitleTextName", speakerName);
		bind.SetString("subtitleText", contentStr);
	}

	private void ApplyOldNotePadStyle(string speakerName, string contentStr)
	{
		m_currState = EDialogTextState.ENDING;
		bind.SetBool("oldNotepadTextUI", val: true);
		bind.SetString("oldNotepadPlayText", contentStr);
		bool flag = !string.IsNullOrEmpty(speakerName);
		if (flag)
		{
			bind.SetString("oldNotepadNameText", speakerName);
			bind.SetVector2("oldNotepadPos", bind.GetComponent<RectTransform>("OldNotePadNoNamePos").anchoredPosition);
		}
		else
		{
			bind.SetVector2("oldNotepadPos", bind.GetComponent<RectTransform>("OldNotePadHaveNamePos").anchoredPosition);
		}
		bind.SetBool("oldNotepadHaveNameIcon", flag);
		bind.SetBool("oldNotepadNoNameIcon", !flag);
		bind.SetBool("oldNotepadNoNamePlaceholder", !flag);
	}

	private void ApplyWritedSubtitleStyle(string contentStr)
	{
		bind.SetBool("writedSubtitleTextUI", val: true);
		m_SubtitleWriter.PlayText(contentStr);
	}

	private void ApplySubtitleText7Style(string speakerName, string contentStr)
	{
		m_currState = EDialogTextState.ENDING;
		SetNodeActive(m_SubtitleUI, active: true);
		bind.SetString("subtitleTextName", speakerName);
		bind.SetString("subtitleText", contentStr);
		m_disableMainBgClick = true;
	}

	private void ApplyTimeLineTextStyle(string contentStr)
	{
		bind.SetBool("timeLineUI", val: true);
		bind.SetString("timeLineSubtitleText", contentStr);
	}

	private void ApplyAvatarStyle(string speakerName, string contentStr, int heroId)
	{
		m_isAvatarUI = true;
		SetNodeActive(m_AvatarUI, active: true);
		GetModule<PageStoryModulePlotDialog>().InitModulePlotDialog(heroId, contentStr, speakerName);
	}

	private void ApplySubtitleTalkStyle(string speakerName, string contentStr, int heroId, string heroEmotionId = "")
	{
		m_currState = EDialogTextState.ENDING;
		SetNodeActive(m_SubtitleTalkUI, active: true);
		LAnimation component = bind.GetComponent<LAnimation>("SubtitleUITalkLAnimation");
		if (component != null)
		{
			component.playAnimation = "anim_dialogue_subtitletalk_show";
		}
		bind.GetComponent<LTextMeshProUGUI>("subtitleTalkTextName").text = speakerName;
		LTextMeshProUGUI component2 = bind.GetComponent<LTextMeshProUGUI>("subtitleTalkText");
		component2.fontSize = 22f;
		component2.text = contentStr;
		component2.ForceMeshUpdate();
		if (component2.textInfo.lineCount >= 3)
		{
			component2.fontSize = 18f;
			component2.ForceMeshUpdate();
		}
		LImage component3 = bind.GetComponent<LImage>("subtitleTalkHeroIcon");
		string empty = string.Empty;
		if (heroId == 199002 || heroId == 199001)
		{
			string text = (AzurWorld.StoryMgr.IsMale ? "default_malehead1" : "default_femalehead1");
			empty = (string.IsNullOrEmpty(heroEmotionId) ? ("UI/Texture/Mod/" + text + ".png") : $"Assets/Arts/UI/Icon/HeroS/tex_icon_hero_s_{heroId}_{heroEmotionId}.png");
			component3.LoadSprite(empty, isAtlas: false);
		}
		else
		{
			empty = (string.IsNullOrEmpty(heroEmotionId) ? $"UI/Atlas/HeroS/tex_icon_hero_s_{heroId}.png" : $"UI/Atlas/HeroS/tex_icon_hero_s_{heroId}_{heroEmotionId}.png");
			component3.LoadSprite(empty);
		}
	}

	public void PlayHideAnimAndClose(Action onClosed = null)
	{
		CancelHideAnimation();
		if (!GetHideAnim(m_currDialogUIStyle, out var nodeKey, out var animName))
		{
			UIManager.Close(name, null, onClosed);
			return;
		}
		LAnimation component = bind.GetComponent<LAnimation>(nodeKey);
		if (component == null)
		{
			UIManager.Close(name, null, onClosed);
			return;
		}
		m_HideAnimation = component;
		m_HidingOnClosed = onClosed;
		component.onEnd.AddListener(OnHideAnimEnd);
		component.playAnimation = animName;
	}

	private void CancelHideAnimation()
	{
		LAnimation hideAnimation = m_HideAnimation;
		m_HideAnimation = null;
		m_HidingOnClosed = null;
		if (!(hideAnimation == null))
		{
			hideAnimation.onEnd.RemoveListener(OnHideAnimEnd);
			hideAnimation.Stop();
		}
	}

	private void OnHideAnimEnd(string animName)
	{
		LAnimation hideAnimation = m_HideAnimation;
		if (!(hideAnimation == null) && GetHideAnim(m_currDialogUIStyle, out var _, out var animName2) && !(animName != animName2))
		{
			Action hidingOnClosed = m_HidingOnClosed;
			m_HideAnimation = null;
			m_HidingOnClosed = null;
			hideAnimation.onEnd.RemoveListener(OnHideAnimEnd);
			if (UIManager.GetPage(name) == this)
			{
				UIManager.Close(name, null, hidingOnClosed);
			}
		}
	}

	protected virtual bool GetHideAnim(DialogUIStyle style, out string nodeKey, out string animName)
	{
		if (style == DialogUIStyle.subtitleTalk)
		{
			nodeKey = "SubtitleUITalkLAnimation";
			animName = "anim_dialogue_subtitletalk_hide";
			return true;
		}
		nodeKey = null;
		animName = null;
		return false;
	}

	private void SetupBind()
	{
		bind.SetBool("skipButtonActive", val: true);
		bind.SetBool("buttonsActive", val: true);
		bind.SetBool("nextToggle", val: false);
		bind.SetBool("nextToggleActive", val: false);
		SetNodeActive(m_NormalTextUI, active: false);
		SetNodeActive(m_SubtitleUI, active: false);
		bind.SetString("subtitleTextName", "");
		bind.SetString("subtitleText", "");
		SetNodeActive(m_SubtitleTalkUI, active: false);
		bind.GetComponent<LTextMeshProUGUI>("subtitleTalkTextName").text = "";
		bind.GetComponent<LTextMeshProUGUI>("subtitleTalkText").text = "";
		SetNodeActive(m_AvatarUI, active: false);
		AddModule<PageStoryModulePlotDialog, GameObject>(this, bind.Get<UIBinding>("modulePlotDialog").gameObject);
		bind.SetBool("entryTipActive", val: false);
		bind.SetString("speakerText", "");
		bind.SetBool("blackTextUI", val: false);
		bind.SetBool("blackNextToggle", val: false);
		bind.SetVector2("oldNotepadPos", new Vector2(10f, -48f));
		bind.SetBool("oldNotepadTextUI", val: false);
		bind.SetString("oldNotepadPlayText", "");
		bind.SetString("oldNotepadNameText", "");
		bind.SetBool("oldNotepadNameTextActive", val: false);
		bind.SetBool("oldNotepadHaveNameIcon", val: false);
		bind.SetBool("oldNotepadNoNameIcon", val: false);
		bind.SetBool("oldNotepadNoNamePlaceholder", val: false);
		bind.SetBool("timeLineUI", val: false);
		bind.SetString("timeLineSubtitleText", "");
		bind.SetBool("writedSubtitleTextUI", val: false);
		bind.SetBool("globalMaskActive", val: false);
		bind.SetBool("illustrationActive", val: false);
		bind.SetBool("toggle_play", val: false);
		bind.SetBool("padKeyLocActive", val: false);
		if (Application.isPlaying)
		{
			bind.SetSetActionVector2("dragBegin", OnDragBegin);
			bind.SetSetActionVector2("drag", OnDrag);
			bind.SetSetActionVector2("dragEnd", OnDragEnd);
			bind.SetAction("skipOnClick", OnSkipOnClick);
			bind.SetAction("nextDialogueClick", OnNextDialogueClick);
			bind.SetActionBool("autoOn", OnAutoOn);
			bind.SetAction("onLogClick", OnLogClick);
			bind.SetAction("onHideClick", OnHideClick);
			bind.SetAction("onDialogWriterPlayComplete", OnDialogWriterPlayComplete);
			bind.SetAction("onBlackWriterPlayComplete", OnBlackWriterPlayComplete);
			bind.SetAction("onSubtitleWriterPlayComplete", OnSubtitleWriterPlayComplete);
		}
	}

	protected void OnDragBegin(Vector2 pos)
	{
		m_deltaX = 0f;
		m_deltaY = 0f;
		if (CameraManager.GetTacticsType() == ECameraType.Story)
		{
			(CameraManager.GetTactics() as StoryCameraTacticsManager)?.SetCameraInputDrag(m_deltaX, m_deltaY);
		}
		m_oldDragX = pos.x;
		m_oldDragY = pos.y;
		m_disableClick = true;
	}

	protected void OnDrag(Vector2 pos)
	{
		m_deltaX = m_oldDragX - pos.x;
		m_deltaY = m_oldDragY - pos.y;
		if (CameraManager.GetTacticsType() == ECameraType.Story)
		{
			(CameraManager.GetTactics() as StoryCameraTacticsManager)?.SetCameraInputDrag(0f - m_deltaX, m_deltaY);
		}
		m_oldDragX = pos.x;
		m_oldDragY = pos.y;
	}

	protected void OnDragEnd(Vector2 pos)
	{
		if (CameraManager.GetTacticsType() == ECameraType.Story)
		{
			(CameraManager.GetTactics() as StoryCameraTacticsManager)?.SetCameraInputDrag(0f, 0f);
		}
	}

	protected void OnGamepadRStick(Vector2 axis)
	{
		if (InputManager.IsEnableGamePad && UIManager.GetTopPage(EUIGroup.Stack) == this && CameraManager.GetTacticsType() == ECameraType.Story && (AzurWorld.NpcDialogMgr == null || !AzurWorld.NpcDialogMgr.IsPlaying()))
		{
			(CameraManager.GetTactics() as StoryCameraTacticsManager)?.ApplyGamepadRotate(axis.x, axis.y);
		}
	}

	private void OnSkipPageOpen()
	{
		if (m_SkipPageState != 0)
		{
			if (!m_HideBeforeSkipOn)
			{
				OnHideClick();
			}
			if (m_AutoPlayBeforeSkipOn)
			{
				SetAutoPlay(isEnable: false);
			}
		}
	}

	private void OnSkipPageClose()
	{
		if (m_SkipPageState != 0)
		{
			m_SkipPageState = 0;
			if (m_AutoPlayBeforeSkipOn)
			{
				SetAutoPlay(isEnable: true);
			}
			if (!m_HideBeforeSkipOn)
			{
				UnsetHiding();
			}
		}
	}

	protected virtual void OnSkipOnClick()
	{
		if (AzurWorld.StoryMgr.CanSkipStory() && canSkip && !AzurWorld.StoryMgr.TryRedirectSkipAction())
		{
			int playFragCnt = AzurWorld.StoryMgr.GetPlayFragCnt();
			AzurWorld.StoryMgr.controller.SetDataAnalysisContent(isSkip: true, playFragCnt);
			OpenSkipPage();
		}
	}

	protected void OpenSkipPage()
	{
		m_isSkipStory = true;
		TDStory data = TDBaseTable<TDStoryTable, TDStory, int>.GetData(opt.id);
		int num = ((!(data != null)) ? 1 : data.isSkip);
		if (StoryManager.IsDebugForceCanSkip && num == 0)
		{
			num = 1;
		}
		m_SkipPageState = num;
		m_AutoPlayBeforeSkipOn = AzurWorld.StoryMgr.IsAutoPlay();
		m_HideBeforeSkipOn = m_hiding;
		switch (num)
		{
		case 1:
		{
			OnSkipPageOpen();
			PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
			pageCommonTipParams.txtContent = TDWordsTable.GetValue("ui_plot_skip");
			pageCommonTipParams.OpenSourceType = EOpenSourceType.Story;
			pageCommonTipParams.showNoMoreType = EShowNoMoreType.CurLogin;
			pageCommonTipParams.showNoMoreKey = "PageStorySkipConFirm";
			pageCommonTipParams.overrideSortingOrder = 2000;
			pageCommonTipParams.pageClosedCallback = OnSkipPageClose;
			pageCommonTipParams.useStaticBackGround = false;
			pageCommonTipParams.confirmCallback = () =>
			{
				if (canSkip)
				{
					OnSkipPageClose();
					DoSkipStory();
				}
			};
			GameUtil.ShowCommonTip(pageCommonTipParams);
			break;
		}
		case 2:
		{
			PageStorySkipParams pageStorySkipParams = ClassManager.Get<PageStorySkipParams>();
			pageStorySkipParams.id = opt.id;
			pageStorySkipParams.openCb = OnSkipPageOpen;
			pageStorySkipParams.cancelCb = OnSkipPageClose;
			UIManager.Open<PageStorySkip>(pageStorySkipParams);
			break;
		}
		}
	}

	protected virtual void DoSkipStory()
	{
		AzurWorld.StoryMgr.SkipStory();
	}

	public void SkipCurrentStory()
	{
		DoSkipStory();
	}

	protected void OnNextDialogueClick()
	{
		OnNextDialogueClick(playAudio: false);
	}

	private void OnNextDialogueClick(bool playAudio)
	{
		if (m_disableClick)
		{
			m_disableClick = false;
		}
		else if (OnMainClick() & playAudio)
		{
			AudioManager.Play("Play_SFX_System_UI_General_Click");
		}
	}

	protected virtual void OnAutoOn(bool val)
	{
		AzurWorld.StoryMgr.SetAutoPlay(!AzurWorld.StoryMgr.IsAutoPlay());
		bind.SetBool("toggle_play", AzurWorld.StoryMgr.IsAutoPlay());
		if (AzurWorld.StoryMgr.IsAutoPlay())
		{
			CheckAuto();
		}
	}

	protected void OnLogClick()
	{
		UIManager.Open<PageStoryReview>();
	}

	public void OnShowStoryReview()
	{
		HideBranchModule();
		bind.GetComponent<RectTransform>("board").gameObject.SetActive(value: false);
	}

	public void OnHideStoryReview()
	{
		ShowBranchModule();
		bind.GetComponent<RectTransform>("board").gameObject.SetActive(value: true);
	}

	private void OnBoradClickEnabledChanged(EStoryEvent evtId, VarList varList)
	{
		RefreshBoradClickEnabled();
	}

	private void RefreshBoradClickEnabled()
	{
		RectTransform component = bind.GetComponent<RectTransform>("BoradClick");
		if (component != null)
		{
			component.gameObject.SetActive(AzurWorld.StoryMgr.GetBoradClickEnabled());
		}
	}

	protected virtual void OnHideClick()
	{
		m_hiding = true;
		RefreshButtonsActive();
		SetNodeActive(m_NormalTextUI, active: false, record: false);
		SetNodeActive(m_SubtitleUI, active: false, record: false);
		SetNodeActive(m_AvatarUI, active: false, record: false);
		SetNodeActive(m_SubtitleTalkUI, active: false, record: false);
		HideBranchModule();
	}

	protected virtual void OnDialogWriterPlayComplete()
	{
		OnDialogTxtShowEnd();
	}

	protected virtual void OnBlackWriterPlayComplete()
	{
		OnDialogTxtShowEnd();
	}

	protected virtual void OnSubtitleWriterPlayComplete()
	{
		OnDialogTxtShowEnd(forceNext: true);
	}

	protected virtual void OnDialogTxtAnimationEnd(string clipName)
	{
		OnDialogTxtShowEnd();
	}

	public void OpenBranchModule(PageStoryBranchParams options)
	{
		if (m_BranchModule == null)
		{
			m_BranchModule = AddModule<PageStoryBranch, GameObject>(this, bind.GetComponent<RectTransform>("node_branch").gameObject);
			m_BranchModule.DoPreOpen();
		}
		m_IsBranchOpen = true;
		m_BranchModule.SetOptions(options);
		m_BranchModule.DoOpen();
		m_IsBranchVisible = true;
		bind.SetBool("nextToggleActive", val: false);
		bind.SetBool("blackNextToggle", val: false);
		RefreshPadKeyLoc();
		UnsetHiding();
	}

	public void CloseBranchModule(Action callback = null)
	{
		HideBranchModule();
		branchModule?.DoClose();
		m_IsBranchOpen = false;
		callback?.Invoke();
		RefreshPadKeyLoc();
	}

	public void ShowBranchModule()
	{
		if (branchModule != null)
		{
			branchModule.SetPageActive(active: true);
			m_IsBranchVisible = true;
		}
	}

	public void HideBranchModule()
	{
		if (branchModule != null)
		{
			branchModule.SetPageActive(active: false);
			m_IsBranchVisible = false;
		}
	}

	private void RefreshButtonsActive()
	{
		bool flag = m_hiding || m_isBlackScreen || m_isAvatarUI || !Application.isPlaying || m_ForceHideButtons;
		bind.SetBool("buttonsActive", !flag);
		m_isButtonsActive = !flag;
		Singleton<UIEventManager>.Instance.DispatchEvent("OnPageStoryRefreshButtonsActive");
	}

	private void ResetButtonHideStates()
	{
		m_isBlackScreen = false;
		m_isAvatarUI = false;
	}

	public bool GetIsButtonsActive()
	{
		return m_isButtonsActive;
	}

	private void OnControlSchemeChange(BaseEventArgs param)
	{
		RefreshPadKeyLoc();
	}

	private void RefreshPadKeyLoc()
	{
		bind.SetBool("padKeyLocActive", InputManager.IsEnableGamePad && !m_IsBranchOpen);
		if (InputManager.IsEnableGamePad)
		{
			bind.GetComponent<RectTransform>("rectButtonHide").anchoredPosition = new Vector2(127f, -57.40015f);
			bind.GetComponent<RectTransform>("rectButtonLog").anchoredPosition = new Vector2(287f, -57.40015f);
			bind.GetComponent<RectTransform>("rectButtonSkip").anchoredPosition = new Vector2(-77.19995f, -56.80005f);
			bind.GetComponent<RectTransform>("rectToggleAuto").anchoredPosition = new Vector2(-261f, -56.9f);
		}
		else
		{
			bind.GetComponent<RectTransform>("rectButtonHide").anchoredPosition = new Vector2(69.90039f, -57.40015f);
			bind.GetComponent<RectTransform>("rectButtonLog").anchoredPosition = new Vector2(157.9004f, -57.40015f);
			bind.GetComponent<RectTransform>("rectButtonSkip").anchoredPosition = new Vector2(-77.19995f, -56.80005f);
			bind.GetComponent<RectTransform>("rectToggleAuto").anchoredPosition = new Vector2(-203f, -56.9f);
		}
	}

	private void OnPageDialogueContinue(bool isPress)
	{
		if (isPress && !m_IsBranchOpen)
		{
			OnNextDialogueClick(playAudio: true);
		}
	}

	private void OnPageDialogueAutoPlay(bool isPress)
	{
		if (isPress)
		{
			bind.GetComponent<RectTransform>("rectToggleAuto")?.GetComponent<LToggle>()?.TryPlayDownAudio();
			SetAutoPlay(!AzurWorld.StoryMgr.IsAutoPlay());
		}
	}

	private void OnPageDialogueHideUI(bool isPress)
	{
		if (isPress)
		{
			LButton lButton = bind.GetComponent<RectTransform>("rectButtonHide")?.GetComponent<LButton>();
			if (lButton != null)
			{
				lButton.TryPlayAudio(lButton.m_triggerAudioType);
			}
			if (m_hiding)
			{
				UnsetHiding();
			}
			else
			{
				OnHideClick();
			}
		}
	}

	protected void SetNodeActive(CanvasGroup cs, bool active, bool record = true)
	{
		if (cs == m_NormalTextUI)
		{
			InternalSetNodeActive(cs, ref m_recordUIActive, active, record);
		}
		else if (cs == m_SubtitleUI)
		{
			InternalSetNodeActive(cs, ref m_recordSubtitleActive, active, record);
		}
		else if (cs == m_AvatarUI)
		{
			InternalSetNodeActive(cs, ref m_recordAvatarActive, active, record);
		}
		else if (cs == m_SubtitleTalkUI)
		{
			InternalSetNodeActive(cs, ref m_recordSubtitleTalkActive, active, record);
		}
		else
		{
			MJLog.LogError("不支持 调用这个方法", ELogModule.Story);
		}
	}

	private void InternalSetNodeActive(CanvasGroup cs, ref bool recordActive, bool active, bool record)
	{
		if (!(cs == null) && !(cs.gameObject == null))
		{
			if (record)
			{
				recordActive = active;
			}
			if (active && !cs.gameObject.activeSelf)
			{
				cs.gameObject.SetActive(value: true);
			}
			cs.alpha = ((active && !m_hiding) ? 1 : 0);
		}
	}
}
