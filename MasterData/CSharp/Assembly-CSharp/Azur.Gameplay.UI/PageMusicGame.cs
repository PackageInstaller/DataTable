using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Azur.Gameplay.MusicGame;
using Azur.Gameplay.Table;
using Cysharp.Text;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

[CSPage("pageMusicGame")]
public class PageMusicGame : Page, IUpdateSystem, IEscSystem, IUISystem
{
	private enum EGamepadInputArea
	{
		Game,
		GameSettings,
		GameLagSettings
	}

	private enum EGameStage
	{
		PreStart,
		Game
	}

	protected const string ON_DOWN_LEFT = "onDownLeft";

	protected const string ON_DOWN_RIGHT = "onDownRight";

	protected const string BTN_PAUSE = "btnPause";

	protected const string SCORE_BAR_FILL_AMOUNT = "scoreBarFillAmount";

	protected const string ON_UP_LEFT = "onUpLeft";

	protected const string ON_UP_RIGHT = "onUpRight";

	protected const string SCORE_PERCENTAGE = "scorePercentage";

	protected const string SCORE_BAR_STAR = "scoreBarStar";

	protected const string GAME_MAIN = "gameMain";

	protected const string PRE_START = "preStart";

	protected const string HIDE_BEFORE_START = "hideBeforeStart";

	protected const string HINT_BLUE_BUTTON = "hintBlueButton";

	protected const string HINT_PINK_BUTTON = "hintPinkButton";

	protected const string HINT_PURPLE_BUTTON = "hintPurpleButton";

	protected const string PC_ONLY_HINT = "pcOnlyHint";

	protected const string PC_ONLY_HINT1 = "pcOnlyHint1";

	protected const string PC_ONLY_HINT2 = "pcOnlyHint2";

	protected LButtonBinderWrap<UnityAction> m_onDownLeft;

	protected LButtonBinderWrap<UnityAction> m_onDownRight;

	protected LButtonBinderWrap<UnityAction> m_btnPause;

	protected LImageBinderWrapFloat m_scoreBarFillAmount;

	protected LButtonBinderWrap<UnityAction> m_onUpLeft;

	protected LButtonBinderWrap<UnityAction> m_onUpRight;

	protected LTextMeshProUGUIBinderWrap<string> m_scorePercentage;

	protected GameObjectBinderWrapBool m_scoreBarStar;

	protected GameObjectBinderWrapBool m_gameMain;

	protected GameObjectBinderWrapBool m_preStart;

	protected GameObjectBinderWrapBool m_hideBeforeStart;

	protected LTextMeshProUGUIBinderWrap<string> m_hintBlueButton;

	protected LTextMeshProUGUIBinderWrap<string> m_hintPinkButton;

	protected LTextMeshProUGUIBinderWrap<string> m_hintPurpleButton;

	protected GameObjectBinderWrapBool m_pcOnlyHint;

	protected GameObjectBinderWrapBool m_pcOnlyHint1;

	protected GameObjectBinderWrapBool m_pcOnlyHint2;

	protected const string INPUT_BINDING = "inputBinding";

	protected const string NOTE_PARENT = "noteParent";

	protected const string BLUE_LONG_NOTE_TEMPLATE = "blueLongNoteTemplate";

	protected const string PINK_LONG_NOTE_TEMPLATE = "pinkLongNoteTemplate";

	protected const string PURPLE_LONG_NOTE_TEMPLATE = "purpleLongNoteTemplate";

	protected const string BLUE_NOTE_TEMPLATE = "blueNoteTemplate";

	protected const string PINK_NOTE_TEMPLATE = "pinkNoteTemplate";

	protected const string PURPLE_NOTE_TEMPLATE = "purpleNoteTemplate";

	protected const string NOTE_POOL = "notePool";

	protected const string NOTE_START = "noteStart";

	protected const string NOTE_END = "noteEnd";

	protected const string SETTINGS = "settings";

	protected const string CONTROL_POINTS = "controlPoints";

	protected const string LINES = "lines";

	protected const string TARGET_FRAME = "targetFrame";

	protected const string BLUE_LOOP_VFX = "blueLoopVFX";

	protected const string PINK_LOOP_VFX = "pinkLoopVFX";

	protected const string PURPLE_LOOP_VFX = "purpleLoopVFX";

	protected const string BLUE_SINGLE_VFX = "blueSingleVFX";

	protected const string BLUE_SINGLE_VFX_GOOD = "blueSingleVFXGood";

	protected const string BLUE_SINGLE_VFX_NORMAL = "blueSingleVFXNormal";

	protected const string PINK_SINGLE_VFX = "pinkSingleVFX";

	protected const string PINK_SINGLE_VFX_GOOD = "pinkSingleVFXGood";

	protected const string PINK_SINGLE_VFX_NORMAL = "pinkSingleVFXNormal";

	protected const string PURPLE_SINGLE_VFX = "purpleSingleVFX";

	protected const string PURPLE_SINGLE_VFX_GOOD = "purpleSingleVFXGood";

	protected const string PURPLE_SINGLE_VFX_NORMAL = "purpleSingleVFXNormal";

	protected const string BTN_LEFT_ANIMATOR = "btnLeftAnimator";

	protected const string BTN_RIGHT_ANIMATOR = "btnRightAnimator";

	protected const string BTN_LEFT_PARTICLE = "btnLeftParticle";

	protected const string BTN_RIGHT_PARTICLE = "btnRightParticle";

	protected const string TARGET_FRAME_PARTICLE = "targetFrameParticle";

	protected const string BLUE_SINGLE_VFX_BUBBLE = "blueSingleVFXBubble";

	protected const string PINK_SINGLE_VFX_BUBBLE = "pinkSingleVFXBubble";

	protected const string PURPLE_SINGLE_VFX_BUBBLE = "purpleSingleVFXBubble";

	protected const string SCORE_VFX_PARENT = "scoreVFXParent";

	protected const string SCORE_TIPS_PARENT = "scoreTipsParent";

	protected const string SCORE_TIP_TEMPLATE_PERFECT = "scoreTipTemplatePerfect";

	protected const string SCORE_TIP_TEMPLATE_GOOD = "scoreTipTemplateGood";

	protected const string SCORE_TIP_TEMPLATE_NORMAL = "scoreTipTemplateNormal";

	protected const string SCORE_TIP_TEMPLATE_WRONG = "scoreTipTemplateWrong";

	protected const string SCORE_TIP_TEMPLATE_MISS = "scoreTipTemplateMiss";

	protected const string FEVER_TIME_VFX_PARENT = "feverTimeVFXParent";

	protected const string FEVER_TIME_VFX_ANIM = "feverTimeVFXAnim";

	protected const string PRE_START_COUNTDOWN = "preStartCountdown";

	protected const string COMBO_CONTROLLER = "comboController";

	protected const string ROOT_ANIMATION = "rootAnimation";

	protected UIInputActionBinding m_inputBinding;

	protected RectTransform m_noteParent;

	protected RectTransform m_blueLongNoteTemplate;

	protected RectTransform m_pinkLongNoteTemplate;

	protected RectTransform m_purpleLongNoteTemplate;

	protected RectTransform m_blueNoteTemplate;

	protected RectTransform m_pinkNoteTemplate;

	protected RectTransform m_purpleNoteTemplate;

	protected RectTransform m_notePool;

	protected RectTransform m_noteStart;

	protected RectTransform m_noteEnd;

	protected RectTransform m_settings;

	protected MusicGameCurveController m_controlPoints;

	protected MusicGameLinesController m_lines;

	protected RectTransform m_targetFrame;

	protected RectTransform m_blueLoopVFX;

	protected RectTransform m_pinkLoopVFX;

	protected RectTransform m_purpleLoopVFX;

	protected MusicGameVFXController m_blueSingleVFX;

	protected MusicGameVFXController m_blueSingleVFXGood;

	protected RectTransform m_blueSingleVFXNormal;

	protected MusicGameVFXController m_pinkSingleVFX;

	protected MusicGameVFXController m_pinkSingleVFXGood;

	protected MusicGameVFXController m_pinkSingleVFXNormal;

	protected MusicGameVFXController m_purpleSingleVFX;

	protected MusicGameVFXController m_purpleSingleVFXGood;

	protected MusicGameVFXController m_purpleSingleVFXNormal;

	protected Animator m_btnLeftAnimator;

	protected Animator m_btnRightAnimator;

	protected ParticleSystem m_btnLeftParticle;

	protected ParticleSystem m_btnRightParticle;

	protected ParticleSystem m_targetFrameParticle;

	protected MusicGameAnimVFXController m_blueSingleVFXBubble;

	protected MusicGameAnimVFXController m_pinkSingleVFXBubble;

	protected MusicGameAnimVFXController m_purpleSingleVFXBubble;

	protected RectTransform m_scoreVFXParent;

	protected RectTransform m_scoreTipsParent;

	protected RectTransform m_scoreTipTemplatePerfect;

	protected RectTransform m_scoreTipTemplateGood;

	protected RectTransform m_scoreTipTemplateNormal;

	protected RectTransform m_scoreTipTemplateWrong;

	protected RectTransform m_scoreTipTemplateMiss;

	protected RectTransform m_feverTimeVFXParent;

	protected Animation m_feverTimeVFXAnim;

	protected StartCountdownController m_preStartCountdown;

	protected ComboTextController m_comboController;

	protected Animation m_rootAnimation;

	private bool m_IsActive;

	private EGamepadInputArea m_GamepadInputArea;

	private string m_MusicTrackName;

	private string m_MusicName;

	private const int INIT_NOTE_POOL_COUNT = 5;

	private Dictionary<EMusicGameNoteUIType, Queue<CellMusicGameNote>> m_NoteUIPool;

	private Dictionary<int, CellMusicGameNote> m_ActiveNotes;

	private HashSet<int> m_HoldingLongNotes;

	private List<CellMusicGameNote> m_RecyclingNotes;

	private Action<CellMusicGameNoteDelayRecycleData> m_RecycleNoteFunc;

	private bool m_IsPausing;

	private bool m_IsPlaying;

	private float m_UpdateTimer;

	private float m_MusicStartTime;

	private bool m_MusicPlayed;

	private MusicGameLogicManager m_LogicMgr;

	private bool m_isLeftPressed;

	private bool m_isRightPressed;

	private float m_NoteTrackLength;

	private float m_WindowDuration;

	private float m_OneOverWindowDuration;

	private float m_NoteStartX;

	private float m_NoteEndX;

	private ModuleMusicGameSettings m_ModuleSettings;

	private const string BTN_DOWN_ANIMATOR_PARAM = "Down";

	private static readonly int Down = Animator.StringToHash("Down");

	private const string UI_OUT_ANIM = "anim_musicgame_out";

	private const float UI_OUT_ANIM_DURATION = 0.5f;

	private const float FEVER_TIME_VFX_DURATION = 0.7f;

	private TimerComponent m_TimerComponent;

	private EGameStage m_GameStage;

	private const int INIT_SOCRE_VFX_POOL_COUNT = 1;

	private const int INIT_SCORE_NOTE_TYPE_COUNT = 3;

	private const int INIT_SINGLE_SCORE_COUNT = 3;

	private Dictionary<EMusicGameNoteUIType, Dictionary<EMusicGameSingleScore, Queue<MusicGameVFXController>>> m_SingleNoteVFXPool;

	private MusicGameVFXController m_CurrentActiveSingleVFX;

	private const int INIT_SCORE_BUBBLE_POOL_COUNT = 5;

	private Dictionary<EMusicGameNoteUIType, Queue<MusicGameAnimVFXController>> m_ScoreBubbleVFXPool;

	private const int INIT_SCORE_TIP_POOL_COUNT = 3;

	private Dictionary<EMusicGameSingleScore, Queue<MusicGameAnimVFXController>> m_ScoreTipVFXPool;

	private Queue<MusicGameAnimVFXController> m_ScoreTipVFXQueue;

	private bool m_IsFeverTime;

	private const string FEVER_TIME_IN_ANIM = "anim_musicgame_screen_in";

	private const string FEVER_TIME_OUT_ANIM = "anim_musicgame_screen_out";

	private Vector3[] m_ScoreCurvePoints;

	private string PRESS_BLUE_BUTTON_KEY = "music_game_press_blue_button";

	private string PRESS_PINK_BUTTON_KEY = "music_game_press_pink_button";

	private string PRESS_PURPLE_BUTTON_KEY = "music_game_press_purple_button";

	private const string GUIDE_UI_NAME = "pageGuideInfoWindow";

	public override void BindComponent()
	{
		base.BindComponent();
		m_inputBinding = bind.GetComponent<UIInputActionBinding>("inputBinding");
		m_noteParent = bind.GetComponent<RectTransform>("noteParent");
		m_blueLongNoteTemplate = bind.GetComponent<RectTransform>("blueLongNoteTemplate");
		m_pinkLongNoteTemplate = bind.GetComponent<RectTransform>("pinkLongNoteTemplate");
		m_purpleLongNoteTemplate = bind.GetComponent<RectTransform>("purpleLongNoteTemplate");
		m_blueNoteTemplate = bind.GetComponent<RectTransform>("blueNoteTemplate");
		m_pinkNoteTemplate = bind.GetComponent<RectTransform>("pinkNoteTemplate");
		m_purpleNoteTemplate = bind.GetComponent<RectTransform>("purpleNoteTemplate");
		m_notePool = bind.GetComponent<RectTransform>("notePool");
		m_noteStart = bind.GetComponent<RectTransform>("noteStart");
		m_noteEnd = bind.GetComponent<RectTransform>("noteEnd");
		m_settings = bind.GetComponent<RectTransform>("settings");
		m_controlPoints = bind.GetComponent<MusicGameCurveController>("controlPoints");
		m_lines = bind.GetComponent<MusicGameLinesController>("lines");
		m_targetFrame = bind.GetComponent<RectTransform>("targetFrame");
		m_blueLoopVFX = bind.GetComponent<RectTransform>("blueLoopVFX");
		m_pinkLoopVFX = bind.GetComponent<RectTransform>("pinkLoopVFX");
		m_purpleLoopVFX = bind.GetComponent<RectTransform>("purpleLoopVFX");
		m_blueSingleVFX = bind.GetComponent<MusicGameVFXController>("blueSingleVFX");
		m_blueSingleVFXGood = bind.GetComponent<MusicGameVFXController>("blueSingleVFXGood");
		m_blueSingleVFXNormal = bind.GetComponent<RectTransform>("blueSingleVFXNormal");
		m_pinkSingleVFX = bind.GetComponent<MusicGameVFXController>("pinkSingleVFX");
		m_pinkSingleVFXGood = bind.GetComponent<MusicGameVFXController>("pinkSingleVFXGood");
		m_pinkSingleVFXNormal = bind.GetComponent<MusicGameVFXController>("pinkSingleVFXNormal");
		m_purpleSingleVFX = bind.GetComponent<MusicGameVFXController>("purpleSingleVFX");
		m_purpleSingleVFXGood = bind.GetComponent<MusicGameVFXController>("purpleSingleVFXGood");
		m_purpleSingleVFXNormal = bind.GetComponent<MusicGameVFXController>("purpleSingleVFXNormal");
		m_btnLeftAnimator = bind.GetComponent<Animator>("btnLeftAnimator");
		m_btnRightAnimator = bind.GetComponent<Animator>("btnRightAnimator");
		m_btnLeftParticle = bind.GetComponent<ParticleSystem>("btnLeftParticle");
		m_btnRightParticle = bind.GetComponent<ParticleSystem>("btnRightParticle");
		m_targetFrameParticle = bind.GetComponent<ParticleSystem>("targetFrameParticle");
		m_blueSingleVFXBubble = bind.GetComponent<MusicGameAnimVFXController>("blueSingleVFXBubble");
		m_pinkSingleVFXBubble = bind.GetComponent<MusicGameAnimVFXController>("pinkSingleVFXBubble");
		m_purpleSingleVFXBubble = bind.GetComponent<MusicGameAnimVFXController>("purpleSingleVFXBubble");
		m_scoreVFXParent = bind.GetComponent<RectTransform>("scoreVFXParent");
		m_scoreTipsParent = bind.GetComponent<RectTransform>("scoreTipsParent");
		m_scoreTipTemplatePerfect = bind.GetComponent<RectTransform>("scoreTipTemplatePerfect");
		m_scoreTipTemplateGood = bind.GetComponent<RectTransform>("scoreTipTemplateGood");
		m_scoreTipTemplateNormal = bind.GetComponent<RectTransform>("scoreTipTemplateNormal");
		m_scoreTipTemplateWrong = bind.GetComponent<RectTransform>("scoreTipTemplateWrong");
		m_scoreTipTemplateMiss = bind.GetComponent<RectTransform>("scoreTipTemplateMiss");
		m_feverTimeVFXParent = bind.GetComponent<RectTransform>("feverTimeVFXParent");
		m_feverTimeVFXAnim = bind.GetComponent<Animation>("feverTimeVFXAnim");
		m_preStartCountdown = bind.GetComponent<StartCountdownController>("preStartCountdown");
		m_comboController = bind.GetComponent<ComboTextController>("comboController");
		m_rootAnimation = bind.GetComponent<Animation>("rootAnimation");
		m_onDownLeft = new LButtonBinderWrap<UnityAction>("onDownLeft", bind);
		m_onDownRight = new LButtonBinderWrap<UnityAction>("onDownRight", bind);
		m_btnPause = new LButtonBinderWrap<UnityAction>("btnPause", bind);
		m_scoreBarFillAmount = new LImageBinderWrapFloat("scoreBarFillAmount", bind);
		m_onUpLeft = new LButtonBinderWrap<UnityAction>("onUpLeft", bind);
		m_onUpRight = new LButtonBinderWrap<UnityAction>("onUpRight", bind);
		m_scorePercentage = new LTextMeshProUGUIBinderWrap<string>("scorePercentage", bind);
		m_scoreBarStar = new GameObjectBinderWrapBool("scoreBarStar", bind);
		m_gameMain = new GameObjectBinderWrapBool("gameMain", bind);
		m_preStart = new GameObjectBinderWrapBool("preStart", bind);
		m_hideBeforeStart = new GameObjectBinderWrapBool("hideBeforeStart", bind);
		m_hintBlueButton = new LTextMeshProUGUIBinderWrap<string>("hintBlueButton", bind);
		m_hintPinkButton = new LTextMeshProUGUIBinderWrap<string>("hintPinkButton", bind);
		m_hintPurpleButton = new LTextMeshProUGUIBinderWrap<string>("hintPurpleButton", bind);
		m_pcOnlyHint = new GameObjectBinderWrapBool("pcOnlyHint", bind);
		m_pcOnlyHint1 = new GameObjectBinderWrapBool("pcOnlyHint1", bind);
		m_pcOnlyHint2 = new GameObjectBinderWrapBool("pcOnlyHint2", bind);
	}

	public override void Created()
	{
		m_TimerComponent = AddComponent<TimerComponent>();
		InitNotePool();
		InitSettings();
		InitScoreCurve();
		m_comboController.Init();
	}

	private void RegisterInputListener()
	{
		InputManager.AddKeyListener(EInputKeyType.EMusicGameKeyInputLeft, UpdateLeftInput);
		InputManager.AddKeyListener(EInputKeyType.EMusicGameKeyInputRight, UpdateRightInput);
	}

	private void UnRegisterInputListener()
	{
		InputManager.RemoveKeyListener(EInputKeyType.EMusicGameKeyInputLeft, UpdateLeftInput);
		InputManager.RemoveKeyListener(EInputKeyType.EMusicGameKeyInputRight, UpdateRightInput);
	}

	public override void Destroy()
	{
		ReleaseNotePool();
		ClearScoreCurve();
		UnRegisterInputListener();
		m_TimerComponent.ClearTimer();
		m_TimerComponent = null;
		base.Destroy();
	}

	public override void OnPreOpen()
	{
		InitWordsText();
		CameraManager.SetUIVisibleByCameraCulling(b: true);
		if (options is PageMusicGameOptions pageMusicGameOptions)
		{
			m_MusicTrackName = pageMusicGameOptions.trackName;
			m_MusicName = pageMusicGameOptions.musicName;
		}
		else
		{
			MJLog.LogError("PageMusicGame | PageMusicGameOptions类型不符合");
		}
		InitUI();
		BindUIEvents();
	}

	public override void OnOpen()
	{
		m_ActiveNotes = new Dictionary<int, CellMusicGameNote>();
		m_HoldingLongNotes = new HashSet<int>();
		m_RecyclingNotes = new List<CellMusicGameNote>();
		m_RecycleNoteFunc = RecycleCallback;
		RegisterInputListener();
		ListenGuideUI();
		StartCountdown();
	}

	public override void OnShow()
	{
		base.OnShow();
		if (!m_IsActive)
		{
			m_IsActive = true;
			OnActivated();
		}
	}

	public override void OnHide()
	{
		base.OnHide();
		if (m_IsActive)
		{
			m_IsActive = false;
			OnDeactivated();
		}
	}

	public override void OnTopChange()
	{
		base.OnTopChange();
		if (m_IsActive)
		{
			if (!isOnTop)
			{
				m_IsActive = false;
				OnDeactivated();
			}
		}
		else if (isOnTop)
		{
			m_IsActive = true;
			OnActivated();
		}
	}

	public override void OnClose()
	{
		UnListenGuideUI();
		FreeTrack();
		m_ActiveNotes = null;
		m_HoldingLongNotes = null;
		m_RecyclingNotes = null;
		m_RecycleNoteFunc = null;
		UnRegisterInputListener();
		OnCloseCallback();
	}

	public void OnUpdate(float time)
	{
		m_ModuleSettings?.Update(time);
		if (m_IsPausing)
		{
			return;
		}
		UpdateScoreCurve(time);
		if (m_GameStage == EGameStage.PreStart)
		{
			if ((bool)m_preStartCountdown)
			{
				m_preStartCountdown.UpdateCountdown(time);
			}
		}
		else
		{
			UpdateAllSingleVFX(time);
			UpdateGame(time);
			UpdateTryPlayMusic();
		}
	}

	private void UpdateTryPlayMusic()
	{
		if (!m_MusicPlayed && m_UpdateTimer >= m_MusicStartTime)
		{
			TryPlayMusic();
		}
	}

	private void UpdateGame(float dt)
	{
		if (m_IsPlaying)
		{
			UpdateLogicTrack(dt);
			UpdateActiveNotes();
			m_UpdateTimer += dt;
		}
	}

	private void PauseGame()
	{
		m_IsPausing = true;
		AzurWorld.MusicGameMgr.PauseMusic();
		AzurWorld.MusicGameMgr.StopPressingSound();
		if (m_IsFeverTime)
		{
			AzurWorld.MusicGameMgr.StopFeverSound();
		}
		AzurWorld.MusicGameMgr.DispatchEvent(EMusicGameEvents.TrackPause);
	}

	private void ResumeGame()
	{
		m_IsPausing = false;
		AzurWorld.MusicGameMgr.ResumeMusic();
		if (m_IsFeverTime)
		{
			AzurWorld.MusicGameMgr.PlayFeverSound();
		}
		AzurWorld.MusicGameMgr.DispatchEvent(EMusicGameEvents.TrackResume);
	}

	private void SetGameMainActive(bool active)
	{
		if (active != m_gameMain.Value)
		{
			if (!active)
			{
				DeactivateAllVFX();
			}
			else
			{
				TryResumeVFX();
			}
			m_gameMain.Value = active;
		}
	}

	private void StartCountdown()
	{
		m_GameStage = EGameStage.PreStart;
		m_preStart.Value = true;
		m_hideBeforeStart.Value = false;
		DeactivateAllVFX();
		ResetScoreUI();
		InitInput();
		m_preStartCountdown.StartCountdown(StartTrack);
	}

	private void StartTrack()
	{
		m_GameStage = EGameStage.Game;
		m_preStart.Value = false;
		m_hideBeforeStart.Value = true;
		m_MusicPlayed = false;
		m_LogicMgr = ClassManager.Get<MusicGameLogicManager>();
		m_LogicMgr.Init(m_MusicTrackName, m_WindowDuration, OnNoteGetScoreAndNextNote, OnLongNoteGetExtraScore, OnNewNoteGetIntoWindow, OnLongNoteDown);
		float lagAdjust = AzurWorld.MusicGameMgr.GetLagAdjust();
		if (lagAdjust < 0f)
		{
			TryPlayMusic();
			m_UpdateTimer = lagAdjust;
			m_IsPlaying = true;
		}
		else if (Mathf.Approximately(lagAdjust, 0f))
		{
			TryPlayMusic();
			m_UpdateTimer = 0f;
			m_IsPlaying = true;
		}
		else
		{
			m_UpdateTimer = 0f;
			m_IsPlaying = true;
			m_MusicStartTime = lagAdjust;
		}
		AzurWorld.MusicGameMgr.DispatchEvent(EMusicGameEvents.TrackStart);
	}

	private void TryStopPlay()
	{
		m_IsPlaying = false;
		if ((bool)m_rootAnimation)
		{
			m_rootAnimation.Play("anim_musicgame_out");
		}
		if (m_IsFeverTime)
		{
			m_TimerComponent?.AddTimerOnce("HideSomeUI", HideHideBeforeStart, 0.5f);
			TryFadeFeverTime();
			m_TimerComponent?.AddTimerOnce("StopPlay", StopPlay, Mathf.Max(0.5f, 0.7f));
		}
		else
		{
			m_TimerComponent?.AddTimerOnce("StopPlay", StopPlay, 0.5f);
		}
	}

	private void HideHideBeforeStart(float dt)
	{
		m_hideBeforeStart.Value = false;
	}

	private void StopPlay(float dt)
	{
		m_IsPlaying = false;
		DeactivateFeverTime();
		AzurWorld.MusicGameMgr.DispatchEvent(EMusicGameEvents.TrackStop);
		MusicGameResultParam result = new MusicGameResultParam
		{
			Score = m_LogicMgr.CurrentScore,
			MaxScore = m_LogicMgr.MaxScore,
			MaxCombo = m_LogicMgr.MaxCombo,
			PerfectCount = m_LogicMgr.PerfectCount,
			GoodCount = m_LogicMgr.GoodCount,
			BadCount = m_LogicMgr.BadCount,
			WrongCount = m_LogicMgr.WrongCount,
			MissCount = m_LogicMgr.MissCount
		};
		AzurWorld.MusicGameMgr.ShowMusicGameResult(in result);
	}

	private void FreeTrack()
	{
		AzurWorld.MusicGameMgr.StopMusic();
		AzurWorld.MusicGameMgr.StopPressingSound();
		if (m_LogicMgr != null)
		{
			ClassManager.Free(m_LogicMgr);
		}
		m_IsPlaying = false;
		if (m_ActiveNotes != null)
		{
			foreach (KeyValuePair<int, CellMusicGameNote> activeNote in m_ActiveNotes)
			{
				RecycleNoteUI(activeNote.Value);
			}
			m_ActiveNotes.Clear();
		}
		if (m_RecyclingNotes != null)
		{
			foreach (CellMusicGameNote recyclingNote in m_RecyclingNotes)
			{
				RecycleNoteUI(recyclingNote, isInRecyclingList: true);
			}
			m_RecyclingNotes.Clear();
		}
		m_HoldingLongNotes?.Clear();
	}

	private void TryPlayMusic()
	{
		if (!m_MusicPlayed)
		{
			m_MusicPlayed = true;
			AzurWorld.MusicGameMgr.PlayMusic(m_MusicName);
		}
	}

	private void UpdateLogicTrack(float dt)
	{
		if (m_UpdateTimer > m_LogicMgr.TotalDuration)
		{
			TryStopPlay();
		}
		else
		{
			m_LogicMgr.Update(dt, m_UpdateTimer, m_isLeftPressed, m_isRightPressed);
		}
	}

	private void UpdateActiveNotes()
	{
		if (m_ActiveNotes == null)
		{
			return;
		}
		foreach (KeyValuePair<int, CellMusicGameNote> activeNote in m_ActiveNotes)
		{
			CellMusicGameNote value = activeNote.Value;
			if (value.IsLongNote)
			{
				float num = 0f;
				float num2 = 0f;
				if (m_HoldingLongNotes.Contains(activeNote.Key))
				{
					num = m_NoteEndX;
					num2 = value.NoteEndTime - m_UpdateTimer;
				}
				else
				{
					float t = (value.NoteTime - m_UpdateTimer) * m_OneOverWindowDuration;
					num = Mathf.LerpUnclamped(m_NoteEndX, m_NoteStartX, t);
					num2 = value.NoteDuration;
				}
				float a = num2 * m_OneOverWindowDuration * m_NoteTrackLength;
				a = Mathf.Max(a, 0f);
				float x = num;
				float x2 = num + a;
				m_controlPoints.SampleByLocalPositionX(x, out var pos);
				m_controlPoints.SampleByLocalPositionX(x2, out var pos2);
				int curvePointIndexByX = GetCurvePointIndexByX(x);
				int curvePointIndexByX2 = GetCurvePointIndexByX(x2);
				value.SetLongNoteTransform(num, pos.y, pos2.y, a, in m_ScoreCurvePoints, curvePointIndexByX, curvePointIndexByX2);
			}
			else
			{
				float t2 = (value.NoteTime - m_UpdateTimer) * m_OneOverWindowDuration;
				float x3 = Mathf.LerpUnclamped(m_NoteEndX, m_NoteStartX, t2);
				m_controlPoints.SampleByLocalPositionX(x3, out var pos3);
				value.SetSingleNoteTransform(x3, pos3.y);
			}
		}
		for (int i = 0; i < m_RecyclingNotes.Count; i++)
		{
			CellMusicGameNote cellMusicGameNote = m_RecyclingNotes.get_Item(i);
			if (cellMusicGameNote.IsLongNote)
			{
				float lastPosX = cellMusicGameNote.LastPosX;
				float lastLength = cellMusicGameNote.LastLength;
				float x4 = lastPosX;
				float x5 = lastPosX + lastLength;
				m_controlPoints.SampleByLocalPositionX(x4, out var pos4);
				m_controlPoints.SampleByLocalPositionX(x5, out var pos5);
				int curvePointIndexByX3 = GetCurvePointIndexByX(x4);
				int curvePointIndexByX4 = GetCurvePointIndexByX(x5);
				cellMusicGameNote.SetLongNoteTransform(lastPosX, pos4.y, pos5.y, lastLength, in m_ScoreCurvePoints, curvePointIndexByX3, curvePointIndexByX4);
			}
			else
			{
				float lastPosX2 = cellMusicGameNote.LastPosX;
				m_controlPoints.SampleByLocalPositionX(lastPosX2, out var pos6);
				cellMusicGameNote.SetSingleNoteTransform(lastPosX2, pos6.y);
			}
		}
	}

	private void OnNewNoteGetIntoWindow(in MusicGameNoteConfig noteConfig)
	{
		EMusicGameNoteUIType noteUIType = GetNoteUIType(noteConfig.noteType, noteConfig.IsLongNote);
		if (!GetOrAddNoteUI(noteUIType, out var noteUI))
		{
			MJLog.LogError("PageMusicGame | OnNewNoteGetIntoWindow | 无法获取到池子里的音符UI");
			return;
		}
		noteUI.SetNoteTimeAndDuration(noteConfig.time, noteConfig.duration);
		if (noteConfig.IsLongNote)
		{
			noteUI.SetLength(noteConfig.duration * m_OneOverWindowDuration * m_NoteTrackLength);
		}
		noteUI.SetParent(m_noteParent, lastSibling: true);
		m_ActiveNotes.Add(noteConfig.uIndex, noteUI);
	}

	private void OnNoteGetScoreAndNextNote(in MusicGameNoteConfig noteConfig, EMusicGameSingleScore score)
	{
		int uIndex = noteConfig.uIndex;
		if (!m_ActiveNotes.TryGetValue(uIndex, out var value))
		{
			MJLog.LogError("PageMusicGame | OnNoteGetScore | 在激活的音符中找不到对应的音符: {0}", uIndex);
			return;
		}
		EMusicGameNoteUIType noteUIType = GetNoteUIType(noteConfig.noteType, noteConfig.IsLongNote);
		ActivateASingleVFX(noteUIType, score);
		if (noteConfig.IsLongNote)
		{
			ActivateLoopVFX(noteUIType, active: false);
		}
		else
		{
			ActivateASingleBubbleVFX(noteUIType, score, value.LastAnchoredPosition);
		}
		m_ActiveNotes.Remove(uIndex);
		if (value.IsLongNote)
		{
			m_HoldingLongNotes.Remove(uIndex);
			AzurWorld.MusicGameMgr.StopPressingSound();
		}
		if (score == EMusicGameSingleScore.Miss || score == EMusicGameSingleScore.Wrong)
		{
			m_RecyclingNotes.Add(value);
			value.PlayWrongMissAnim(m_RecycleNoteFunc);
		}
		else
		{
			RecycleNoteUI(value);
		}
		ActivateAScoreTipVFX(score);
		string scoreSoundName = AzurWorld.MusicGameMgr.GetScoreSoundName(score, noteConfig.noteType);
		if (!string.IsNullOrEmpty(scoreSoundName))
		{
			AudioManager.Play(scoreSoundName, null, null, loadAsync: false);
		}
		float num = m_LogicMgr.CurrentScore / m_LogicMgr.MaxScore;
		TryActivateFeverTime(num);
		SetTotalScore(num);
		SetCombo(m_LogicMgr.CurrentCombo);
	}

	private void OnLongNoteDown(in MusicGameNoteConfig noteConfig, EMusicGameSingleScore score)
	{
		m_HoldingLongNotes.Add(noteConfig.uIndex);
		EMusicGameNoteUIType noteUIType = GetNoteUIType(noteConfig.noteType, noteConfig.IsLongNote);
		ActivateLoopVFX(noteUIType, active: true);
		AzurWorld.MusicGameMgr.PlayPressingSound(noteConfig.noteType);
		if (m_ActiveNotes.TryGetValue(noteConfig.uIndex, out var value))
		{
			value.PlayLongPressAnim();
		}
		ActivateASingleVFX(noteUIType, score);
		ActivateASingleBubbleVFX(noteUIType, score, value.FirstNoteAnchoredPosition);
		ActivateAScoreTipVFX(score);
		string scoreSoundName = AzurWorld.MusicGameMgr.GetScoreSoundName(score, noteConfig.noteType);
		if (!string.IsNullOrEmpty(scoreSoundName))
		{
			AudioManager.Play(scoreSoundName, null, null, loadAsync: false);
		}
		float num = m_LogicMgr.CurrentScore / m_LogicMgr.MaxScore;
		TryActivateFeverTime(num);
		SetTotalScore(num);
		SetCombo(m_LogicMgr.CurrentCombo);
	}

	private void OnLongNoteGetExtraScore(in MusicGameNoteConfig noteConfig)
	{
		float num = m_LogicMgr.CurrentScore / m_LogicMgr.MaxScore;
		TryActivateFeverTime(num);
		SetTotalScore(num);
		SetCombo(m_LogicMgr.CurrentCombo);
	}

	private void RecycleCallback(CellMusicGameNoteDelayRecycleData data)
	{
		RecycleNoteUI(data.note);
		m_RecyclingNotes.Remove(data.note);
	}

	private void InitNotePool()
	{
		m_NoteUIPool = new Dictionary<EMusicGameNoteUIType, Queue<CellMusicGameNote>>(5);
		for (int i = 0; i < 6; i++)
		{
			EMusicGameNoteUIType eMusicGameNoteUIType = (EMusicGameNoteUIType)i;
			Queue<CellMusicGameNote> value = new Queue<CellMusicGameNote>(5);
			m_NoteUIPool.Add(eMusicGameNoteUIType, value);
			for (int j = 0; j < 5; j++)
			{
				AddNewNoteUIIntoPool(eMusicGameNoteUIType);
			}
		}
		InitVFX();
	}

	private void ReleaseNotePool()
	{
		ReleaseNoteVFXPool();
		m_NoteUIPool.Clear();
		m_NoteUIPool = null;
	}

	private void AddNewNoteUIIntoPool(EMusicGameNoteUIType type)
	{
		if (m_NoteUIPool.TryGetValue(type, out var value))
		{
			GameObject noteUITemplate = GetNoteUITemplate(type);
			if (!(noteUITemplate == null))
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(noteUITemplate, m_notePool, worldPositionStays: false);
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.localScale = Vector3.one;
				CellMusicGameNote cellMusicGameNote = UIEntityRegistry.CreateAndAddEntity<CellMusicGameNote, GameObject>(gameObject, this);
				cellMusicGameNote.SetParent(m_notePool);
				cellMusicGameNote.SetNoteType(type);
				cellMusicGameNote.SetActive(active: false);
				value.Enqueue(cellMusicGameNote);
			}
		}
	}

	private bool GetOrAddNoteUI(EMusicGameNoteUIType type, out CellMusicGameNote noteUI)
	{
		noteUI = null;
		if (!m_NoteUIPool.TryGetValue(type, out var value))
		{
			return false;
		}
		if (value.Count == 0)
		{
			AddNewNoteUIIntoPool(type);
		}
		noteUI = value.Dequeue();
		noteUI.SetActive(active: true);
		noteUI.PlayInitAnim();
		return true;
	}

	private bool RecycleNoteUI(CellMusicGameNote noteUI, bool isInRecyclingList = false)
	{
		if (!m_NoteUIPool.TryGetValue(noteUI.NoteUIType, out var value))
		{
			return false;
		}
		value.Enqueue(noteUI);
		noteUI.SetParent(m_notePool);
		noteUI.SetActive(active: false);
		noteUI.OnRecycle(isInRecyclingList);
		return true;
	}

	private EMusicGameNoteUIType GetNoteUIType(EMusicGameNoteType type, bool isLongNote)
	{
		switch (type)
		{
		case EMusicGameNoteType.Left:
			if (!isLongNote)
			{
				return EMusicGameNoteUIType.Left;
			}
			return EMusicGameNoteUIType.LeftLong;
		case EMusicGameNoteType.Right:
			if (!isLongNote)
			{
				return EMusicGameNoteUIType.Right;
			}
			return EMusicGameNoteUIType.RightLong;
		case EMusicGameNoteType.Both:
			if (!isLongNote)
			{
				return EMusicGameNoteUIType.Both;
			}
			return EMusicGameNoteUIType.BothLong;
		default:
			MJLog.LogError("PageMusicGame | GetNoteUIType | 未知的NoteType");
			return EMusicGameNoteUIType.Max;
		}
	}

	private GameObject GetNoteUITemplate(EMusicGameNoteUIType type)
	{
		switch (type)
		{
		case EMusicGameNoteUIType.Right:
			return m_pinkNoteTemplate.gameObject;
		case EMusicGameNoteUIType.RightLong:
			return m_pinkLongNoteTemplate.gameObject;
		case EMusicGameNoteUIType.Left:
			return m_blueNoteTemplate.gameObject;
		case EMusicGameNoteUIType.LeftLong:
			return m_blueLongNoteTemplate.gameObject;
		case EMusicGameNoteUIType.Both:
			return m_purpleNoteTemplate.gameObject;
		case EMusicGameNoteUIType.BothLong:
			return m_purpleLongNoteTemplate.gameObject;
		default:
			MJLog.LogError("PageMusicGame | GetNoteUITemplate | 未知的NoteType");
			return null;
		}
	}

	private void InitVFX()
	{
		m_SingleNoteVFXPool = new Dictionary<EMusicGameNoteUIType, Dictionary<EMusicGameSingleScore, Queue<MusicGameVFXController>>>(3)
		{
			[EMusicGameNoteUIType.Left] = new Dictionary<EMusicGameSingleScore, Queue<MusicGameVFXController>>(3),
			[EMusicGameNoteUIType.Right] = new Dictionary<EMusicGameSingleScore, Queue<MusicGameVFXController>>(3),
			[EMusicGameNoteUIType.Both] = new Dictionary<EMusicGameSingleScore, Queue<MusicGameVFXController>>(3),
			[EMusicGameNoteUIType.LeftLong] = new Dictionary<EMusicGameSingleScore, Queue<MusicGameVFXController>>(3),
			[EMusicGameNoteUIType.RightLong] = new Dictionary<EMusicGameSingleScore, Queue<MusicGameVFXController>>(3),
			[EMusicGameNoteUIType.BothLong] = new Dictionary<EMusicGameSingleScore, Queue<MusicGameVFXController>>(3)
		};
		for (int i = 0; i < 1; i++)
		{
			AddNewNoteVFXIntoPool(EMusicGameNoteUIType.Left, EMusicGameSingleScore.Perfect);
			AddNewNoteVFXIntoPool(EMusicGameNoteUIType.Left, EMusicGameSingleScore.Good);
			AddNewNoteVFXIntoPool(EMusicGameNoteUIType.Left, EMusicGameSingleScore.Normal);
			AddNewNoteVFXIntoPool(EMusicGameNoteUIType.Right, EMusicGameSingleScore.Perfect);
			AddNewNoteVFXIntoPool(EMusicGameNoteUIType.Right, EMusicGameSingleScore.Good);
			AddNewNoteVFXIntoPool(EMusicGameNoteUIType.Right, EMusicGameSingleScore.Normal);
			AddNewNoteVFXIntoPool(EMusicGameNoteUIType.Both, EMusicGameSingleScore.Perfect);
			AddNewNoteVFXIntoPool(EMusicGameNoteUIType.Both, EMusicGameSingleScore.Good);
			AddNewNoteVFXIntoPool(EMusicGameNoteUIType.Both, EMusicGameSingleScore.Normal);
			AddNewNoteVFXIntoPool(EMusicGameNoteUIType.LeftLong, EMusicGameSingleScore.Perfect);
			AddNewNoteVFXIntoPool(EMusicGameNoteUIType.LeftLong, EMusicGameSingleScore.Good);
			AddNewNoteVFXIntoPool(EMusicGameNoteUIType.LeftLong, EMusicGameSingleScore.Normal);
			AddNewNoteVFXIntoPool(EMusicGameNoteUIType.RightLong, EMusicGameSingleScore.Perfect);
			AddNewNoteVFXIntoPool(EMusicGameNoteUIType.RightLong, EMusicGameSingleScore.Good);
			AddNewNoteVFXIntoPool(EMusicGameNoteUIType.RightLong, EMusicGameSingleScore.Normal);
			AddNewNoteVFXIntoPool(EMusicGameNoteUIType.BothLong, EMusicGameSingleScore.Perfect);
			AddNewNoteVFXIntoPool(EMusicGameNoteUIType.BothLong, EMusicGameSingleScore.Good);
			AddNewNoteVFXIntoPool(EMusicGameNoteUIType.BothLong, EMusicGameSingleScore.Normal);
		}
		m_blueLoopVFX.SetParent(m_targetFrame);
		m_blueLoopVFX.gameObject.SetActive(value: false);
		m_blueLoopVFX.localPosition = Vector3.zero;
		m_pinkLoopVFX.SetParent(m_targetFrame);
		m_pinkLoopVFX.gameObject.SetActive(value: false);
		m_pinkLoopVFX.localPosition = Vector3.zero;
		m_purpleLoopVFX.SetParent(m_targetFrame);
		m_purpleLoopVFX.gameObject.SetActive(value: false);
		m_purpleLoopVFX.localPosition = Vector3.zero;
		m_ScoreBubbleVFXPool = new Dictionary<EMusicGameNoteUIType, Queue<MusicGameAnimVFXController>>(3)
		{
			{
				EMusicGameNoteUIType.Left,
				new Queue<MusicGameAnimVFXController>(5)
			},
			{
				EMusicGameNoteUIType.Right,
				new Queue<MusicGameAnimVFXController>(5)
			},
			{
				EMusicGameNoteUIType.Both,
				new Queue<MusicGameAnimVFXController>(5)
			},
			{
				EMusicGameNoteUIType.LeftLong,
				new Queue<MusicGameAnimVFXController>(5)
			},
			{
				EMusicGameNoteUIType.RightLong,
				new Queue<MusicGameAnimVFXController>(5)
			},
			{
				EMusicGameNoteUIType.BothLong,
				new Queue<MusicGameAnimVFXController>(5)
			}
		};
		for (int j = 0; j < 5; j++)
		{
			AddNewScoreBubbleVFXIntoPool(EMusicGameNoteUIType.Left);
			AddNewScoreBubbleVFXIntoPool(EMusicGameNoteUIType.Right);
			AddNewScoreBubbleVFXIntoPool(EMusicGameNoteUIType.Both);
			AddNewScoreBubbleVFXIntoPool(EMusicGameNoteUIType.LeftLong);
			AddNewScoreBubbleVFXIntoPool(EMusicGameNoteUIType.RightLong);
			AddNewScoreBubbleVFXIntoPool(EMusicGameNoteUIType.BothLong);
		}
		m_ScoreTipVFXPool = new Dictionary<EMusicGameSingleScore, Queue<MusicGameAnimVFXController>>(3)
		{
			{
				EMusicGameSingleScore.Perfect,
				new Queue<MusicGameAnimVFXController>(3)
			},
			{
				EMusicGameSingleScore.Good,
				new Queue<MusicGameAnimVFXController>(3)
			},
			{
				EMusicGameSingleScore.Normal,
				new Queue<MusicGameAnimVFXController>(3)
			},
			{
				EMusicGameSingleScore.Miss,
				new Queue<MusicGameAnimVFXController>(3)
			},
			{
				EMusicGameSingleScore.Wrong,
				new Queue<MusicGameAnimVFXController>(3)
			}
		};
		for (int k = 0; k < 3; k++)
		{
			AddNewScoreTipVFXIntoPool(EMusicGameSingleScore.Perfect);
			AddNewScoreTipVFXIntoPool(EMusicGameSingleScore.Good);
			AddNewScoreTipVFXIntoPool(EMusicGameSingleScore.Normal);
			AddNewScoreTipVFXIntoPool(EMusicGameSingleScore.Miss);
			AddNewScoreTipVFXIntoPool(EMusicGameSingleScore.Wrong);
		}
		m_ScoreTipVFXQueue = new Queue<MusicGameAnimVFXController>(3);
		InitFeverTime();
	}

	private void ReleaseNoteVFXPool()
	{
		m_SingleNoteVFXPool.Clear();
		m_SingleNoteVFXPool = null;
		m_CurrentActiveSingleVFX = null;
		m_ScoreBubbleVFXPool.Clear();
		m_ScoreBubbleVFXPool = null;
		m_ScoreTipVFXPool.Clear();
		m_ScoreTipVFXPool = null;
		m_ScoreTipVFXQueue.Clear();
		m_ScoreTipVFXQueue = null;
	}

	private void DeactivateAllVFX()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		if ((bool)m_CurrentActiveSingleVFX)
		{
			m_CurrentActiveSingleVFX.Stop();
		}
		Enumerator<MusicGameAnimVFXController> enumerator2;
		foreach (Queue<MusicGameAnimVFXController> value in m_ScoreBubbleVFXPool.Values)
		{
			enumerator2 = value.GetEnumerator();
			try
			{
				while (enumerator2.MoveNext())
				{
					enumerator2.Current.Stop();
				}
			}
			finally
			{
				((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
			}
		}
		enumerator2 = m_ScoreTipVFXQueue.GetEnumerator();
		try
		{
			while (enumerator2.MoveNext())
			{
				enumerator2.Current.Stop();
			}
		}
		finally
		{
			((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
		}
		DeactivateAllLoopVFX();
		DeactivateFeverTime();
		AzurWorld.MusicGameMgr.StopPressingSound();
	}

	private void TryResumeVFX()
	{
		if (m_IsFeverTime)
		{
			ActivateFeverTime();
		}
		ResetComboState();
	}

	private void AddNewNoteVFXIntoPool(EMusicGameNoteUIType type, EMusicGameSingleScore score)
	{
		GameObject noteVFXTemplate = GetNoteVFXTemplate(type, score);
		if (!(noteVFXTemplate == null) && m_SingleNoteVFXPool.TryGetValue(type, out var value))
		{
			if (!value.TryGetValue(score, out var value2))
			{
				value2 = new Queue<MusicGameVFXController>(1);
				value.set_Item(score, value2);
			}
			MusicGameVFXController component = UnityEngine.Object.Instantiate(noteVFXTemplate, m_targetFrame, worldPositionStays: false).GetComponent<MusicGameVFXController>();
			component.transform.SetParent(m_targetFrame);
			component.transform.localPosition = Vector3.zero;
			component.transform.localScale = Vector3.one;
			component.gameObject.SetActive(value: true);
			component.Stop();
			value2.Enqueue(component);
		}
	}

	private void ActivateASingleVFX(EMusicGameNoteUIType type, EMusicGameSingleScore score)
	{
		if (score != EMusicGameSingleScore.Miss && score != EMusicGameSingleScore.Wrong && m_SingleNoteVFXPool.TryGetValue(type, out var value) && value.TryGetValue(score, out var value2))
		{
			if ((bool)m_CurrentActiveSingleVFX)
			{
				m_CurrentActiveSingleVFX.Stop();
			}
			MusicGameVFXController musicGameVFXController = value2.Dequeue();
			musicGameVFXController.Play();
			value2.Enqueue(musicGameVFXController);
			m_CurrentActiveSingleVFX = musicGameVFXController;
		}
	}

	private void ActivateLoopVFX(EMusicGameNoteUIType type, bool active)
	{
		switch (type)
		{
		case EMusicGameNoteUIType.LeftLong:
			m_blueLoopVFX.gameObject.SetActive(active);
			break;
		case EMusicGameNoteUIType.RightLong:
			m_pinkLoopVFX.gameObject.SetActive(active);
			break;
		case EMusicGameNoteUIType.BothLong:
			m_purpleLoopVFX.gameObject.SetActive(active);
			break;
		default:
			MJLog.LogError("PageMusicGame | ActivateLoopVFX | 没有LoopVFX的Type");
			break;
		}
	}

	private void DeactivateAllLoopVFX()
	{
		m_blueLoopVFX.gameObject.SetActive(value: false);
		m_pinkLoopVFX.gameObject.SetActive(value: false);
		m_purpleLoopVFX.gameObject.SetActive(value: false);
	}

	private void ActivateLeftBtnVFX(bool active)
	{
		m_btnLeftAnimator.SetBool(Down, active);
		if (active)
		{
			m_btnLeftParticle.Emit(1);
			m_btnLeftParticle.Play();
		}
		else
		{
			m_btnLeftParticle.Stop();
		}
	}

	private void ActivateRightBtnVFX(bool active)
	{
		m_btnRightAnimator.SetBool(Down, active);
		if (active)
		{
			m_btnRightParticle.Emit(1);
			m_btnRightParticle.Play();
		}
		else
		{
			m_btnRightParticle.Stop();
		}
	}

	private void ActiveTargetFramePressVFX(bool active)
	{
		if (active)
		{
			if (!m_targetFrameParticle.isPlaying)
			{
				m_targetFrameParticle.Emit(1);
				m_targetFrameParticle.Play();
			}
		}
		else
		{
			m_targetFrameParticle.Stop();
		}
	}

	private void AddNewScoreBubbleVFXIntoPool(EMusicGameNoteUIType type)
	{
		GameObject scoreBubbleVFXTemplate = GetScoreBubbleVFXTemplate(type);
		if (!(scoreBubbleVFXTemplate == null) && m_ScoreBubbleVFXPool.TryGetValue(type, out var value))
		{
			MusicGameAnimVFXController component = UnityEngine.Object.Instantiate(scoreBubbleVFXTemplate, m_scoreVFXParent, worldPositionStays: false).GetComponent<MusicGameAnimVFXController>();
			component.transform.SetParent(m_scoreVFXParent);
			component.transform.localScale = Vector3.one;
			component.Stop();
			value.Enqueue(component);
		}
	}

	private void ActivateASingleBubbleVFX(EMusicGameNoteUIType type, EMusicGameSingleScore score, Vector2 anchoredPosition)
	{
		if (score != EMusicGameSingleScore.Miss && score != EMusicGameSingleScore.Wrong && m_ScoreBubbleVFXPool.TryGetValue(type, out var value))
		{
			MusicGameAnimVFXController musicGameAnimVFXController = value.Dequeue();
			musicGameAnimVFXController.Play(anchoredPosition);
			value.Enqueue(musicGameAnimVFXController);
		}
	}

	private void AddNewScoreTipVFXIntoPool(EMusicGameSingleScore score)
	{
		GameObject scoreTipTemplate = GetScoreTipTemplate(score);
		if (!(scoreTipTemplate == null) && m_ScoreTipVFXPool.TryGetValue(score, out var value))
		{
			MusicGameAnimVFXController component = UnityEngine.Object.Instantiate(scoreTipTemplate, m_scoreTipsParent, worldPositionStays: false).GetComponent<MusicGameAnimVFXController>();
			component.transform.SetParent(m_scoreTipsParent);
			component.transform.localScale = Vector3.one;
			component.Stop();
			value.Enqueue(component);
		}
	}

	private void ActivateAScoreTipVFX(EMusicGameSingleScore score)
	{
		if (m_ScoreTipVFXPool.TryGetValue(score, out var value))
		{
			MusicGameAnimVFXController musicGameAnimVFXController = value.Dequeue();
			m_ScoreTipVFXQueue.Enqueue(musicGameAnimVFXController);
			if (m_ScoreTipVFXQueue.Count > 3)
			{
				m_ScoreTipVFXQueue.Dequeue().Stop();
			}
			musicGameAnimVFXController.Play();
			value.Enqueue(musicGameAnimVFXController);
		}
	}

	private void InitFeverTime()
	{
		m_IsFeverTime = false;
	}

	private void TryActivateFeverTime(float scorePercentage)
	{
		if (!m_IsFeverTime && !(scorePercentage < AzurWorld.MusicGameMgr.FeverThreshold))
		{
			ActivateFeverTime();
			AzurWorld.MusicGameMgr.PlayFeverSound();
			m_IsFeverTime = true;
			AzurWorld.MusicGameMgr.DispatchEvent(EMusicGameEvents.FeverTimeStart);
		}
	}

	private void TryFadeFeverTime()
	{
		if (m_IsFeverTime)
		{
			m_feverTimeVFXAnim.Play("anim_musicgame_screen_out");
			AzurWorld.MusicGameMgr.StopFeverSound();
			m_IsFeverTime = false;
		}
	}

	private void DeactivateFeverTime()
	{
		m_feverTimeVFXParent.gameObject.SetActive(value: false);
	}

	private void ActivateFeverTime()
	{
		m_feverTimeVFXParent.gameObject.SetActive(value: true);
		m_feverTimeVFXAnim.Play("anim_musicgame_screen_in");
	}

	private void PauseAllSingleVFX()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		foreach (Dictionary<EMusicGameSingleScore, Queue<MusicGameVFXController>> value in m_SingleNoteVFXPool.Values)
		{
			foreach (Queue<MusicGameVFXController> value2 in value.Values)
			{
				Enumerator<MusicGameVFXController> enumerator3 = value2.GetEnumerator();
				try
				{
					while (enumerator3.MoveNext())
					{
						enumerator3.Current.Pause();
					}
				}
				finally
				{
					((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
				}
			}
		}
		foreach (KeyValuePair<EMusicGameNoteUIType, Queue<MusicGameAnimVFXController>> item in m_ScoreBubbleVFXPool)
		{
			Enumerator<MusicGameAnimVFXController> enumerator5 = item.Value.GetEnumerator();
			try
			{
				while (enumerator5.MoveNext())
				{
					enumerator5.Current.Pause();
				}
			}
			finally
			{
				((IDisposable)enumerator5/*cast due to constrained. prefix*/).Dispose();
			}
		}
	}

	private void ResumeAllSingleVFX()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		foreach (Dictionary<EMusicGameSingleScore, Queue<MusicGameVFXController>> value in m_SingleNoteVFXPool.Values)
		{
			foreach (Queue<MusicGameVFXController> value2 in value.Values)
			{
				Enumerator<MusicGameVFXController> enumerator3 = value2.GetEnumerator();
				try
				{
					while (enumerator3.MoveNext())
					{
						enumerator3.Current.Resume();
					}
				}
				finally
				{
					((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
				}
			}
		}
		foreach (KeyValuePair<EMusicGameNoteUIType, Queue<MusicGameAnimVFXController>> item in m_ScoreBubbleVFXPool)
		{
			Enumerator<MusicGameAnimVFXController> enumerator5 = item.Value.GetEnumerator();
			try
			{
				while (enumerator5.MoveNext())
				{
					enumerator5.Current.Resume();
				}
			}
			finally
			{
				((IDisposable)enumerator5/*cast due to constrained. prefix*/).Dispose();
			}
		}
	}

	private void UpdateAllSingleVFX(float dt)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		if (m_SingleNoteVFXPool == null || m_ScoreBubbleVFXPool == null)
		{
			return;
		}
		foreach (Dictionary<EMusicGameSingleScore, Queue<MusicGameVFXController>> value in m_SingleNoteVFXPool.Values)
		{
			foreach (Queue<MusicGameVFXController> value2 in value.Values)
			{
				Enumerator<MusicGameVFXController> enumerator3 = value2.GetEnumerator();
				try
				{
					while (enumerator3.MoveNext())
					{
						enumerator3.Current.UpdateLifeTime(dt);
					}
				}
				finally
				{
					((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
				}
			}
		}
		foreach (KeyValuePair<EMusicGameNoteUIType, Queue<MusicGameAnimVFXController>> item in m_ScoreBubbleVFXPool)
		{
			Enumerator<MusicGameAnimVFXController> enumerator5 = item.Value.GetEnumerator();
			try
			{
				while (enumerator5.MoveNext())
				{
					enumerator5.Current.UpdateLifeTime(dt);
				}
			}
			finally
			{
				((IDisposable)enumerator5/*cast due to constrained. prefix*/).Dispose();
			}
		}
	}

	private GameObject GetNoteVFXTemplate(EMusicGameNoteUIType type, EMusicGameSingleScore score)
	{
		switch (type)
		{
		case EMusicGameNoteUIType.LeftLong:
		case EMusicGameNoteUIType.Left:
			switch (score)
			{
			case EMusicGameSingleScore.Perfect:
				return m_blueSingleVFX.gameObject;
			case EMusicGameSingleScore.Good:
				return m_blueSingleVFXGood.gameObject;
			case EMusicGameSingleScore.Normal:
				return m_blueSingleVFXNormal.gameObject;
			}
			break;
		case EMusicGameNoteUIType.RightLong:
		case EMusicGameNoteUIType.Right:
			switch (score)
			{
			case EMusicGameSingleScore.Perfect:
				return m_pinkSingleVFX.gameObject;
			case EMusicGameSingleScore.Good:
				return m_pinkSingleVFXGood.gameObject;
			case EMusicGameSingleScore.Normal:
				return m_pinkSingleVFXNormal.gameObject;
			}
			break;
		case EMusicGameNoteUIType.BothLong:
		case EMusicGameNoteUIType.Both:
			switch (score)
			{
			case EMusicGameSingleScore.Perfect:
				return m_purpleSingleVFX.gameObject;
			case EMusicGameSingleScore.Good:
				return m_purpleSingleVFXGood.gameObject;
			case EMusicGameSingleScore.Normal:
				return m_purpleSingleVFXNormal.gameObject;
			}
			break;
		}
		MJLog.LogError("PageMusicGame | GetNoteVFXTemplate | 没有SingleVFX的Type");
		return null;
	}

	private GameObject GetScoreBubbleVFXTemplate(EMusicGameNoteUIType type)
	{
		switch (type)
		{
		case EMusicGameNoteUIType.LeftLong:
		case EMusicGameNoteUIType.Left:
			return m_blueSingleVFXBubble.gameObject;
		case EMusicGameNoteUIType.RightLong:
		case EMusicGameNoteUIType.Right:
			return m_pinkSingleVFXBubble.gameObject;
		case EMusicGameNoteUIType.BothLong:
		case EMusicGameNoteUIType.Both:
			return m_purpleSingleVFXBubble.gameObject;
		default:
			MJLog.LogError("PageMusicGame | GetNoteVFXTemplate | 没有BubbleVFX的Type");
			return null;
		}
	}

	private GameObject GetScoreTipTemplate(EMusicGameSingleScore score)
	{
		switch (score)
		{
		case EMusicGameSingleScore.Perfect:
			return m_scoreTipTemplatePerfect.gameObject;
		case EMusicGameSingleScore.Good:
			return m_scoreTipTemplateGood.gameObject;
		case EMusicGameSingleScore.Normal:
			return m_scoreTipTemplateNormal.gameObject;
		case EMusicGameSingleScore.Wrong:
			return m_scoreTipTemplateWrong.gameObject;
		case EMusicGameSingleScore.Miss:
			return m_scoreTipTemplateMiss.gameObject;
		default:
			MJLog.LogError("PageMusicGame | GetScoreTipTemplate | 没有Tip的Type");
			return null;
		}
	}

	private void BindUIEvents()
	{
		m_onDownLeft.Add = OnLeftDown;
		m_onUpLeft.Add = OnLeftUp;
		m_onDownRight.Add = OnRightDown;
		m_onUpRight.Add = OnRightUp;
	}

	private void OnLeftDown()
	{
		m_isLeftPressed = true;
		ActivateLeftBtnVFX(active: true);
		ActiveTargetFramePressVFX(m_isLeftPressed || m_isRightPressed);
	}

	private void OnLeftUp()
	{
		m_isLeftPressed = false;
		ActivateLeftBtnVFX(active: false);
		ActiveTargetFramePressVFX(m_isLeftPressed || m_isRightPressed);
	}

	private void OnRightDown()
	{
		m_isRightPressed = true;
		ActivateRightBtnVFX(active: true);
		ActiveTargetFramePressVFX(m_isLeftPressed || m_isRightPressed);
	}

	private void OnRightUp()
	{
		m_isRightPressed = false;
		ActivateRightBtnVFX(active: false);
		ActiveTargetFramePressVFX(m_isLeftPressed || m_isRightPressed);
	}

	private void UpdateInput(bool isPressed)
	{
		if (Input.GetKeyDown(KeyCode.Q))
		{
			OnLeftDown();
		}
		if (Input.GetKeyUp(KeyCode.Q))
		{
			OnLeftUp();
		}
		if (Input.GetKeyDown(KeyCode.E))
		{
			OnRightDown();
		}
		if (Input.GetKeyUp(KeyCode.E))
		{
			OnRightUp();
		}
	}

	private void UpdateLeftInput(bool isPressed)
	{
		if (isPressed)
		{
			OnLeftDown();
		}
		else
		{
			OnLeftUp();
		}
	}

	private void UpdateRightInput(bool isPressed)
	{
		if (isPressed)
		{
			OnRightDown();
		}
		else
		{
			OnRightUp();
		}
	}

	private void InitInput()
	{
		m_isLeftPressed = false;
		m_isRightPressed = false;
	}

	private void InitUI()
	{
		m_NoteStartX = m_noteStart.localPosition.x;
		m_NoteEndX = m_noteEnd.localPosition.x;
		m_NoteTrackLength = m_NoteStartX - m_NoteEndX;
		m_WindowDuration = AzurWorld.MusicGameMgr.DefaultNoteCreateWindow;
		m_OneOverWindowDuration = 1f / m_WindowDuration;
		ResetScoreUI();
	}

	private void ResetScoreUI()
	{
		SetTotalScore(0f);
		SetCombo(0);
	}

	private void SetTotalScore(float percentage)
	{
		m_scoreBarStar.Value = !Mathf.Approximately(percentage, 0f);
		m_scoreBarFillAmount.Value = percentage;
		m_scorePercentage.Value = ZString.Format("{0:P0}", percentage);
	}

	private void SetCombo(int combo)
	{
		m_comboController.SetNumber(combo);
	}

	private void ResetComboState()
	{
		m_comboController.ResetNumber();
	}

	private void InitSettings()
	{
		m_btnPause.Add = OpenSettings;
		m_ModuleSettings = UIEntityRegistry.CreateAndAddEntity<ModuleMusicGameSettings, GameObject>(m_settings.gameObject, this);
		m_ModuleSettings.SetButtons(ExitGame, RestartGame, CloseSettings);
		m_ModuleSettings.SetNavigationCallback(OnInputAreaChanged);
		m_ModuleSettings.Close();
		SetGameMainActive(active: true);
	}

	private void OpenSettings()
	{
		PauseGame();
		m_ModuleSettings.Open();
		SetGameMainActive(active: false);
	}

	private void CloseSettings()
	{
		SetGameMainActive(active: true);
		m_ModuleSettings.Close();
		ResumeGame();
	}

	private void ExitGame()
	{
		AzurWorld.MusicGameMgr.ExitMusicGame();
	}

	private void RestartGame()
	{
		SetGameMainActive(active: true);
		m_ModuleSettings.Close();
		m_IsPausing = false;
		m_IsFeverTime = false;
		AzurWorld.MusicGameMgr.DispatchEvent(EMusicGameEvents.GameRestart);
		FreeTrack();
		StartCountdown();
	}

	private void InitScoreCurve()
	{
		m_controlPoints.InitPoints();
		m_lines.Init();
		m_ScoreCurvePoints = new Vector3[100];
	}

	private void ClearScoreCurve()
	{
		m_ScoreCurvePoints = null;
		m_lines.Clear();
	}

	private void UpdateScoreCurve(float dt)
	{
		if ((bool)m_controlPoints && (bool)m_lines && m_ScoreCurvePoints != null)
		{
			m_controlPoints.UpdatePoints(dt);
			m_controlPoints.SamplePositionsByOffsetX(ref m_ScoreCurvePoints);
			m_lines.SetPositions(m_ScoreCurvePoints);
			Vector3 localPosition = m_targetFrame.localPosition;
			if (m_controlPoints.SampleByLocalPositionX(localPosition.x, out var pos))
			{
				m_targetFrame.localPosition = new Vector3(localPosition.x, pos.y, 0f);
			}
		}
	}

	private int GetCurvePointIndexByX(float x)
	{
		if (!m_controlPoints)
		{
			return 0;
		}
		int num = 0;
		int num2 = 99;
		while (num <= num2)
		{
			int num3 = (num + num2 + 1) / 2;
			if (m_ScoreCurvePoints[num3].x <= x)
			{
				num = num3 + 1;
			}
			else
			{
				num2 = num3 - 1;
			}
		}
		return num;
	}

	public void OnEsc()
	{
		if (m_GameStage == EGameStage.Game)
		{
			OpenSettings();
		}
	}

	private void InitWordsText()
	{
		SetTextInternal(m_hintBlueButton, PRESS_BLUE_BUTTON_KEY);
		SetTextInternal(m_hintPinkButton, PRESS_PINK_BUTTON_KEY);
		SetTextInternal(m_hintPurpleButton, PRESS_PURPLE_BUTTON_KEY);
	}

	private void SetTextInternal(LTextMeshProUGUIBinderWrap<string> text, string key)
	{
		string value = TDWordsTable.Get(key);
		if (!string.IsNullOrEmpty(value))
		{
			text.Value = value;
		}
	}

	private void ListenGuideUI()
	{
		UIManager.RegisterEvent(EUIStatus.PreOpen, OnGuideUIPause);
		UIManager.RegisterEvent(EUIStatus.Closed, OnGuideUIResume);
	}

	private void UnListenGuideUI()
	{
		UIManager.UnregisterEvent(EUIStatus.PreOpen, OnGuideUIPause);
		UIManager.UnregisterEvent(EUIStatus.Closed, OnGuideUIResume);
	}

	private void OnGuideUIPause(EUIStatus status, VarList varList)
	{
		if (!(varList.GetString(0) != "pageGuideInfoWindow"))
		{
			PauseGame();
		}
	}

	private void OnGuideUIResume(EUIStatus status, VarList varList)
	{
		if (!(varList.GetString(0) != "pageGuideInfoWindow"))
		{
			ResumeGame();
		}
	}

	private void OnActivated()
	{
		UIPageAreaStateMachine.instance.ReplaceArea(name, m_GamepadInputArea.ToString("F"));
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_L1_Down, OnGamepadUIL1Down);
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_L1_Up, OnGamepadUIL1Up);
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_R1_Down, OnGamepadUIR1Down);
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_R1_Up, OnGamepadUIR1Up);
		m_ModuleSettings.RegisterGamepadInput();
		m_ModuleSettings.IsGamepadInputEnabled = m_GamepadInputArea == EGamepadInputArea.GameSettings;
	}

	private void OnDeactivated()
	{
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_L1_Down, OnGamepadUIL1Down);
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_L1_Up, OnGamepadUIL1Up);
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_R1_Down, OnGamepadUIR1Down);
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_R1_Up, OnGamepadUIR1Up);
		m_ModuleSettings.UnregisterGamepadInput();
		m_ModuleSettings.IsGamepadInputEnabled = false;
	}

	private void OnInputAreaChanged()
	{
		if (m_IsActive)
		{
			EGamepadInputArea gampadInputArea = GetGampadInputArea();
			if (gampadInputArea != m_GamepadInputArea)
			{
				m_GamepadInputArea = gampadInputArea;
				UIPageAreaStateMachine.instance.ReplaceArea(name, m_GamepadInputArea.ToString("F"));
				m_ModuleSettings.IsGamepadInputEnabled = m_GamepadInputArea == EGamepadInputArea.GameSettings;
			}
		}
	}

	private EGamepadInputArea GetGampadInputArea()
	{
		if (m_ModuleSettings == null)
		{
			return EGamepadInputArea.Game;
		}
		if (!m_ModuleSettings.IsOpen)
		{
			return EGamepadInputArea.Game;
		}
		if (m_ModuleSettings.LagSetting.IsOpen)
		{
			return EGamepadInputArea.GameLagSettings;
		}
		return EGamepadInputArea.GameSettings;
	}

	private bool ShouldHandleGamepad()
	{
		if (m_IsPausing)
		{
			return false;
		}
		if (m_GameStage != EGameStage.Game)
		{
			return false;
		}
		if (!m_IsPlaying)
		{
			return false;
		}
		return true;
	}

	private void OnGamepadUIL1Down(bool isPress)
	{
		if (ShouldHandleGamepad())
		{
			OnLeftDown();
		}
	}

	private void OnGamepadUIL1Up(bool isPress)
	{
		if (ShouldHandleGamepad())
		{
			OnLeftUp();
		}
	}

	private void OnGamepadUIR1Down(bool isPress)
	{
		if (ShouldHandleGamepad())
		{
			OnRightDown();
		}
	}

	private void OnGamepadUIR1Up(bool isPress)
	{
		if (ShouldHandleGamepad())
		{
			OnRightUp();
		}
	}
}
