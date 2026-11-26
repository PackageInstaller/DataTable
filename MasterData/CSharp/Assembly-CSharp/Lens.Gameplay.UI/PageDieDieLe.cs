using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Modules.Integrate;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageDieDieLe")]
public class PageDieDieLe : Page, IEscSystem, IUISystem, ITopBarRefreshable
{
	private const string TXT_HINT_TIP = "txt_hintTip";

	private const string TAB_ANIM_NODE = "tab_animNode";

	private const string ACTIVE_ANIM_NODE = "active_animNode";

	private const string ACTIVE_BTN_CLICK = "active_btnClick";

	private const string BTN_CLICK = "btn_click";

	private const string ACTIVE_TIPKEY = "active_tipKey";

	private const string ANIM_ROOT = "animRoot";

	private const string NUMBER_L = "number_l";

	private const string NUMBER_R = "number_r";

	private const string PRE_MINIGAME_SCOREBOARD = "pre_minigame_Scoreboard";

	private const string SCOREBOARD_ACTIVE = "scoreboard_active";

	private const string ANIM_SCOREBOARD_IN = "anim_minigame_scoreboard_in";

	private const string ACTIVE_ADD_SCORE = "active_addScore";

	private const string BTN_PLACE = "btn_Place";

	private const string ACTIVE_BTN_PLACE = "active_btnPlace";

	private const string HIGHEST_SCORE_FILL = "highest_score_fill";

	private const string HIGH_SCORE = "high_score";

	private const string ACTIVE_PROGRESSBAR = "active_progressbar";

	private const string GAIN_GOLD = "gain_gold";

	private const string GAIN_SILVER = "gain_silver";

	private const string GAIN_COPPER = "gain_copper";

	private const string TEXT_RECORD = "text_record";

	private const string ADD_SCORE_CONTROLLER = "pre_minigame_addpointslarge";

	private const string CURRENT_SCORE_CONTROLLER = "moduleCombo";

	private const string ONE_TXT = "one_txt";

	private const string TWO_TXT = "two_txt";

	private const string THREE_TXT = "three_txt";

	private const string CHEST_COPPER = "chest_copper";

	private const string CHEST_SILVER = "chest_silver";

	private const string CHEST_GOLD = "chest_gold";

	private const string PROGRESSBAR = "progressbar";

	private const string PROGRESSBAR_SAMPLE = "progressbar_sample";

	private const string ANIM_PROGRESSBAR_SAMPLE = "anim_diediele_processbar_sample";

	private const string ANIM_REWARD_COPPER = "anim_pagediedieleScoreBoard_copper";

	private const string ANIM_REWARD_SILVER = "anim_pagediedieleScoreBoard_silver";

	private const string ANIM_REWARD_GOLD = "anim_pagediedieleScoreBoard_gold";

	private const string ANIM_PROGRESSBAR = "anim_diedieleprogressbar_show";

	private const string TIPS = "tips";

	private RectTransform m_rewardGoldRoot;

	private RectTransform m_rewardSilverRoot;

	private RectTransform m_rewardCopperRoot;

	private LTextMeshProUGUIBinderWrap<string> m_txtHintTip;

	private LTabGroupBinderWrapInt m_tabAnimNode;

	private GameObjectBinderWrapBool m_activeAnimNode;

	private GameObjectBinderWrapBool m_activeBtnClick;

	private LButtonBinderWrap<UnityAction> m_btnClick;

	private GameObjectBinderWrapBool m_activeTipKey;

	private Animation m_animRoot;

	private ComboTextController m_numberL;

	private ComboTextController m_numberR;

	private Animation m_preMinigameScoreboard;

	private GameObjectBinderWrapBool m_scoreboardActive;

	private LButtonBinderWrap<UnityAction> m_btnPlace;

	private GameObjectBinderWrapBool m_activeBtnPlace;

	private LImageBinderWrapFloat m_highestScoreFill;

	private LTextMeshProUGUIBinderWrap<string> m_highScore;

	private GameObjectBinderWrapBool m_activeProgressbar;

	private GameObjectBinderWrapBool m_gainGold;

	private GameObjectBinderWrapBool m_gainSilver;

	private GameObjectBinderWrapBool m_gainCopper;

	private GameObjectBinderWrapBool m_activeAddScore;

	private DieDieLeAddScoreController m_addScoreController;

	private ComboTextController m_currentScoreController;

	private LTextMeshProUGUIBinderWrap<string> m_oneTxt;

	private LTextMeshProUGUIBinderWrap<string> m_twoTxt;

	private LTextMeshProUGUIBinderWrap<string> m_threeTxt;

	private GameObjectBinderWrapBool m_text_record;

	private GameObjectBinderWrapBool m_tips;

	private Animation m_chestCopperAnim;

	private Animation m_chestSilverAnim;

	private Animation m_chestGoldAnim;

	private Animation m_progressbarAnim;

	private Animation m_progressbarSampleAnim;

	private GameObjectBinderWrapBool m_chestCopper;

	private GameObjectBinderWrapBool m_chestSilver;

	private GameObjectBinderWrapBool m_chestGold;

	private int m_lastCurrentScore;

	private int m_PreviousHighestScore;

	private int m_CopperScore;

	private int m_SilverScore;

	private int m_GoldScore;

	private bool m_ShowRewardBox = true;

	private bool m_hasPlayedCopperRewardAnim;

	private bool m_hasPlayedSilverRewardAnim;

	private bool m_hasPlayedGoldRewardAnim;

	private bool m_IsActive;

	private int m_ActivatedFrame;

	private bool onExitState;

	private bool isCanExit = true;

	private bool m_IsActiveJenga;

	public override void BindComponent()
	{
		base.BindComponent();
		m_activeAddScore = new GameObjectBinderWrapBool("active_addScore", bind);
		m_activeProgressbar = new GameObjectBinderWrapBool("active_progressbar", bind);
		m_animRoot = bind.GetComponent<Animation>("animRoot");
		m_txtHintTip = new LTextMeshProUGUIBinderWrap<string>("txt_hintTip", bind);
		m_tabAnimNode = new LTabGroupBinderWrapInt("tab_animNode", bind);
		m_activeAnimNode = new GameObjectBinderWrapBool("active_animNode", bind);
		m_activeBtnClick = new GameObjectBinderWrapBool("active_btnClick", bind);
		m_btnClick = new LButtonBinderWrap<UnityAction>("btn_click", bind);
		m_activeTipKey = new GameObjectBinderWrapBool("active_tipKey", bind);
		m_numberL = bind.GetComponent<ComboTextController>("number_l");
		m_numberR = bind.GetComponent<ComboTextController>("number_r");
		m_preMinigameScoreboard = bind.GetComponent<Animation>("pre_minigame_Scoreboard");
		m_scoreboardActive = new GameObjectBinderWrapBool("scoreboard_active", bind);
		m_btnPlace = new LButtonBinderWrap<UnityAction>("btn_Place", bind);
		m_activeBtnPlace = new GameObjectBinderWrapBool("active_btnPlace", bind);
		m_addScoreController = bind.GetComponent<DieDieLeAddScoreController>("pre_minigame_addpointslarge");
		m_currentScoreController = bind.GetComponent<ComboTextController>("moduleCombo");
		m_chestCopperAnim = bind.GetComponent<Animation>("chest_copper");
		m_chestSilverAnim = bind.GetComponent<Animation>("chest_silver");
		m_chestGoldAnim = bind.GetComponent<Animation>("chest_gold");
		m_chestCopper = new GameObjectBinderWrapBool("chest_copper", bind);
		m_chestSilver = new GameObjectBinderWrapBool("chest_silver", bind);
		m_chestGold = new GameObjectBinderWrapBool("chest_gold", bind);
		m_progressbarAnim = bind.GetComponent<Animation>("progressbar");
		m_highestScoreFill = new LImageBinderWrapFloat("highest_score_fill", bind);
		m_highScore = new LTextMeshProUGUIBinderWrap<string>("high_score", bind);
		m_gainGold = new GameObjectBinderWrapBool("gain_gold", bind);
		m_gainSilver = new GameObjectBinderWrapBool("gain_silver", bind);
		m_gainCopper = new GameObjectBinderWrapBool("gain_copper", bind);
		m_oneTxt = new LTextMeshProUGUIBinderWrap<string>("one_txt", bind);
		m_twoTxt = new LTextMeshProUGUIBinderWrap<string>("two_txt", bind);
		m_threeTxt = new LTextMeshProUGUIBinderWrap<string>("three_txt", bind);
		m_rewardGoldRoot = bind.Get<GameObject>("chest_gold")?.GetComponent<RectTransform>();
		m_rewardSilverRoot = bind.Get<GameObject>("chest_silver")?.GetComponent<RectTransform>();
		m_rewardCopperRoot = bind.Get<GameObject>("chest_copper")?.GetComponent<RectTransform>();
		m_progressbarSampleAnim = bind.GetComponent<Animation>("progressbar_sample");
		m_text_record = new GameObjectBinderWrapBool("text_record", bind);
		m_tips = new GameObjectBinderWrapBool("tips", bind);
	}

	public void RefreshHighestScore(int highestScore)
	{
		m_PreviousHighestScore = highestScore;
		InitRewardAnimationState();
		ApplyRewardBoxVisibility();
		UpdateScoreProgress(0);
	}

	public override void Destroy()
	{
		base.Destroy();
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnPuzzleJengaFinish, OnPuzzleJengaFinish);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnPuzzleJengaUpdateData, OnPuzzleJengaUpdateData);
		UnregisterGameplayInput();
	}

	public override void OnPreOpen()
	{
		UIManager.GetPage(name).overrideInputMap = EInputMapType.MainPlayableInputMap;
		if (options is PageDieDieLeOptions pageDieDieLeOptions)
		{
			m_IsActiveJenga = pageDieDieLeOptions.isActiveJenga;
			m_PreviousHighestScore = pageDieDieLeOptions.previousHighestScore;
			m_CopperScore = pageDieDieLeOptions.copperScore;
			m_SilverScore = pageDieDieLeOptions.silverScore;
			m_GoldScore = pageDieDieLeOptions.goldScore;
			m_ShowRewardBox = pageDieDieLeOptions.showRewardBox;
		}
	}

	public override void Created()
	{
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnPuzzleJengaFinish, OnPuzzleJengaFinish);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnPuzzleJengaUpdateData, OnPuzzleJengaUpdateData);
		m_numberL.Init();
		m_numberR.Init();
		m_addScoreController.Init();
		InitCurrentScoreDisplay(0);
		if (!AppConfigManager.IsPcPlatformForUI)
		{
			m_btnPlace.Add = OnLeftButtonShortCut;
		}
	}

	public override void OnOpen()
	{
		base.OnOpen();
		isCanExit = true;
		onExitState = false;
		m_activeAddScore.Value = false;
		m_activeAnimNode.Value = false;
		m_scoreboardActive.Value = true;
		m_activeProgressbar.Value = true;
		m_oneTxt.Value = m_GoldScore.ToString();
		m_twoTxt.Value = m_SilverScore.ToString();
		m_threeTxt.Value = m_CopperScore.ToString();
		ApplyRewardBoxVisibility();
		UpdateRewardPositions();
		InitCurrentScoreDisplay(0);
		m_addScoreController.Init();
		InitRewardAnimationState();
		UpdateScoreProgress(0);
		SampleCurrentScoreProgress(0f);
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseFunc(OnExitShortCut);
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarMainBtnFunc(OnExitShortCut);
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarVisible(isShow: true);
		if (m_animRoot != null && m_progressbarAnim != null)
		{
			m_animRoot.Play("anim_pagediediele_in");
			m_progressbarAnim.Play("anim_diedieleprogressbar_show");
		}
		PlayScoreboardAnimation("anim_minigame_scoreboard_in");
	}

	public override void OnClose()
	{
		if (m_animRoot != null)
		{
			m_animRoot.Play("anim_pagediediele_out");
		}
		base.OnClose();
	}

	public override void OnShow()
	{
		base.OnShow();
		onExitState = false;
		string text = string.Format("puzzle_jenga_{0}_releasetotem", m_IsActiveJenga ? "active" : "common");
		string text2 = string.Format("puzzle_jenga_{0}_releasetotem_mobile", m_IsActiveJenga ? "active" : "common");
		string key = (AppConfigManager.IsPcPlatformForUI ? text : text2);
		bool isPcPlatformForUI = AppConfigManager.IsPcPlatformForUI;
		m_tips.Value = isPcPlatformForUI;
		m_activeTipKey.Value = isPcPlatformForUI;
		m_activeBtnClick.Value = false;
		m_activeBtnPlace.Value = !isPcPlatformForUI;
		m_txtHintTip.Value = TDWordsTable.GetValue(key);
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

	private void ApplyRewardBoxVisibility()
	{
		m_chestGold.Value = m_ShowRewardBox;
		m_chestSilver.Value = m_ShowRewardBox;
		m_chestCopper.Value = m_ShowRewardBox;
	}

	private void InitRewardAnimationState()
	{
		m_hasPlayedCopperRewardAnim = m_CopperScore > 0 && m_PreviousHighestScore >= m_CopperScore;
		m_hasPlayedSilverRewardAnim = m_SilverScore > 0 && m_PreviousHighestScore >= m_SilverScore;
		m_hasPlayedGoldRewardAnim = m_GoldScore > 0 && m_PreviousHighestScore >= m_GoldScore;
	}

	private void OnActivated()
	{
		m_ActivatedFrame = Time.frameCount;
		RegisterGameplayInput();
		BottomGamepadCutsEventArgs arg = new BottomGamepadCutsEventArgs
		{
			moduleOrPageName = name,
			changeGroupName = "Group1"
		};
		ExternalManager.DispatchEvent(EExternalEventType.BottomGamepadCutsGroupChange, arg);
	}

	private void OnDeactivated()
	{
		UnregisterGameplayInput();
	}

	private void RegisterGameplayInput()
	{
		if (AppConfigManager.IsPcPlatformForUI)
		{
			InputManager.AddKeyListener(EInputKeyType.ETriggerPlayableInteraction, OnTriggerPlayableInteraction);
			InputManager.AddKeyListener(EInputKeyType.TriggerPlayableReset, OnResetShortCut);
			InputManager.AddKeyListener(EInputKeyType.EGamepadUI_Square, OnGamepadThrow);
		}
	}

	private void UnregisterGameplayInput()
	{
		InputManager.RemoveKeyListener(EInputKeyType.ETriggerPlayableInteraction, OnTriggerPlayableInteraction);
		InputManager.RemoveKeyListener(EInputKeyType.TriggerPlayableReset, OnResetShortCut);
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_Square, OnGamepadThrow);
	}

	private void OnGamepadThrow(bool isPressed)
	{
		if (m_IsActive && Time.frameCount > m_ActivatedFrame)
		{
			OnLeftButtonShortCut(isPress: true);
		}
	}

	private void UpdateDisplay(int current, int max)
	{
		m_numberL.SetNumber(current);
		m_numberR.SetNumber(max);
	}

	private void OnPuzzleJengaFinish(EWorldEvent id, VarList args)
	{
		m_activeAddScore.Value = false;
		m_activeBtnPlace.Value = false;
		m_scoreboardActive.Value = false;
		m_activeProgressbar.Value = false;
		isCanExit = false;
		if (m_animRoot != null)
		{
			m_animRoot.Play("anim_pagediediele_out");
		}
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarVisible(isShow: false);
	}

	private void OnPuzzleJengaUpdateData(EWorldEvent id, VarList args)
	{
		int num = args.GetInt(0);
		int num2 = args.GetInt(1);
		int num3 = args.GetInt(2);
		m_highestScoreFill.Value = 0f;
		m_text_record.Value = false;
		int dropScore = args.GetInt(3);
		args.GetInt(4);
		int num4 = args.GetInt(5);
		if (num2 < 0)
		{
			OnUnlimitedModeUpdate(num, num2, num3, dropScore);
			return;
		}
		int num5;
		if (num == 0)
		{
			num5 = ((num3 < 0) ? 1 : 0);
			if (num5 != 0)
			{
				bool flag = !isCanExit;
				isCanExit = true;
				onExitState = false;
				InitCurrentScoreDisplay(num4);
				m_numberL.Init(num);
				m_numberR.Init(num2);
				if (flag)
				{
					RestoreGameplayUI();
				}
			}
		}
		else
		{
			num5 = 0;
		}
		if (num5 == 0)
		{
			UpdateCurrentScoreDisplay(num4);
		}
		UpdateScoreProgress(num4);
		UpdateDisplay(num, num2);
		if (num == num2)
		{
			AzurWorld.IntegrateMgr.TopBarModule.SetTopBarVisible(isShow: false);
		}
		m_activeAnimNode.Value = false;
		if (num3 >= 0)
		{
			m_activeAnimNode.Value = true;
			m_tabAnimNode.Value = num3;
			ShowAddScore(dropScore);
		}
		if (num >= num2)
		{
			isCanExit = false;
		}
	}

	private void OnLeftButtonShortCut()
	{
		OnLeftButtonShortCut(isPress: true);
	}

	private void PlayScoreboardAnimation(string animationName)
	{
		if (!(m_preMinigameScoreboard == null))
		{
			m_preMinigameScoreboard.Stop();
			m_preMinigameScoreboard.Play(animationName);
		}
	}

	private void OnTriggerPlayableInteraction(bool isPress)
	{
		if (!InputManager.IsEnableGamePad)
		{
			OnLeftButtonShortCut(isPress);
		}
	}

	private void OnLeftButtonShortCut(bool isPress)
	{
		if (!onExitState)
		{
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnPuzzleJengaTriggerButton, VarList.Get() < 0);
		}
	}

	private void OnResetShortCut(bool isPress)
	{
		if (!onExitState)
		{
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnPuzzleJengaTriggerButton, VarList.Get() < 2);
		}
	}

	private void OnExitShortCut()
	{
		if (isCanExit)
		{
			onExitState = true;
			OnDeactivated();
			PageDieDieLePauseTipParams pageDieDieLePauseTipParams = ClassManager.Get<PageDieDieLePauseTipParams>();
			pageDieDieLePauseTipParams.txtTitle = TDWordsTable.GetValue("notice_title_hint");
			pageDieDieLePauseTipParams.txtContent = TDWordsTable.GetValue("ui_world_puzzle_stacking_title");
			pageDieDieLePauseTipParams.txtQuit = TDWordsTable.GetValue("ui_world_puzzle_stacking_end");
			pageDieDieLePauseTipParams.txtRestart = TDWordsTable.GetValue("ui_world_puzzle_stacking_retry");
			pageDieDieLePauseTipParams.txtContinue = TDWordsTable.GetValue("ui_world_puzzle_stacking_resume");
			pageDieDieLePauseTipParams.confirmCallback = OnExitTipsEnd;
			pageDieDieLePauseTipParams.continueCallback = OnExitTipsEnd;
			pageDieDieLePauseTipParams.quitCallback = OnFirmExitPlay;
			pageDieDieLePauseTipParams.restartCallback = OnRestart;
			pageDieDieLePauseTipParams.closeCallback = OnExitTipsEnd;
			pageDieDieLePauseTipParams.hideCancel = true;
			pageDieDieLePauseTipParams.hideConfirm = true;
			UIManager.Open("pageDieDieLePauseTip", pageDieDieLePauseTipParams);
		}
	}

	private void OnFirmExitPlay()
	{
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnPuzzleJengaTriggerButton, VarList.Get() < 1);
	}

	private void OnExitTipsEnd()
	{
		onExitState = false;
		OnActivated();
	}

	private void OnRestart()
	{
		onExitState = false;
		OnActivated();
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnPuzzleJengaTriggerButton, VarList.Get() < 2);
	}

	public void OnEsc()
	{
		OnExitShortCut();
	}

	public void OnRefreshTopBar()
	{
		string value = TDWordsTable.GetValue(string.Format("puzzle_jenga_{0}_back", m_IsActiveJenga ? "active" : "common"));
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarBackName(value);
	}

	private void OnUnlimitedModeUpdate(int currentCount, int maxCount, int result, int dropScore)
	{
	}

	private void RestoreGameplayUI()
	{
		m_scoreboardActive.Value = true;
		m_activeAnimNode.Value = false;
		m_activeAddScore.Value = false;
		m_activeProgressbar.Value = true;
		m_activeBtnPlace.Value = !AppConfigManager.IsPcPlatformForUI;
		if (m_animRoot != null && m_progressbarAnim != null)
		{
			m_animRoot.Play("anim_pagediediele_in");
			m_progressbarAnim.Play("anim_diedieleprogressbar_show");
		}
		m_addScoreController.Init();
		PlayScoreboardAnimation("anim_minigame_scoreboard_in");
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarVisible(isShow: true);
	}

	private void ShowAddScore(int dropScore)
	{
		if (dropScore <= 0)
		{
			m_addScoreController.Hide();
		}
		else
		{
			m_addScoreController.ShowNumber(dropScore);
		}
	}

	private void InitCurrentScoreDisplay(int score)
	{
		score = Mathf.Clamp(score, 0, 99999);
		m_currentScoreController.Init(score);
		m_lastCurrentScore = score;
	}

	private void UpdateCurrentScoreDisplay(int score)
	{
		score = Mathf.Clamp(score, 0, 99999);
		m_currentScoreController.SetNumber(score);
		m_lastCurrentScore = score;
	}

	private void UpdateScoreProgress(int currentScore)
	{
		int num = Mathf.Max(1, m_GoldScore);
		int num2 = Mathf.Max(m_PreviousHighestScore, currentScore);
		float progress = Mathf.Clamp01((float)currentScore / (float)num);
		SampleCurrentScoreProgress(progress);
		m_highScore.Value = num2.ToString();
		bool value = m_CopperScore > 0 && num2 >= m_CopperScore;
		bool value2 = m_SilverScore > 0 && num2 >= m_SilverScore;
		bool value3 = m_GoldScore > 0 && num2 >= m_GoldScore;
		m_gainCopper.Value = value;
		m_gainSilver.Value = value2;
		m_gainGold.Value = value3;
		TryPlayRewardAnimation(currentScore, m_CopperScore, m_chestCopperAnim, "anim_pagediedieleScoreBoard_copper", ref m_hasPlayedCopperRewardAnim);
		TryPlayRewardAnimation(currentScore, m_SilverScore, m_chestSilverAnim, "anim_pagediedieleScoreBoard_silver", ref m_hasPlayedSilverRewardAnim);
		TryPlayRewardAnimation(currentScore, m_GoldScore, m_chestGoldAnim, "anim_pagediedieleScoreBoard_gold", ref m_hasPlayedGoldRewardAnim);
	}

	private void TryPlayRewardAnimation(int currentScore, int rewardScore, Animation rewardAnimation, string animationName, ref bool hasPlayed)
	{
		if (!hasPlayed && rewardScore > 0 && currentScore >= rewardScore)
		{
			hasPlayed = true;
			if (!(rewardAnimation == null))
			{
				rewardAnimation.Stop();
				rewardAnimation.Play(animationName);
			}
		}
	}

	private void UpdateRewardPositions()
	{
		if (m_GoldScore > 0)
		{
			float num = m_GoldScore;
			SetRewardPosition(m_rewardGoldRoot, (float)m_GoldScore / num);
			SetRewardPosition(m_rewardSilverRoot, (float)m_SilverScore / num);
			SetRewardPosition(m_rewardCopperRoot, (float)m_CopperScore / num);
		}
	}

	private void SetRewardPosition(RectTransform rewardRect, float normalizedScore)
	{
		if (!(rewardRect == null))
		{
			RectTransform rectTransform = rewardRect.parent as RectTransform;
			if (!(rectTransform == null) && !(rectTransform.rect.height <= 0f))
			{
				normalizedScore = Mathf.Clamp01(normalizedScore);
				float y = normalizedScore;
				Vector2 anchorMin = rewardRect.anchorMin;
				anchorMin.y = y;
				rewardRect.anchorMin = anchorMin;
				Vector2 anchorMax = rewardRect.anchorMax;
				anchorMax.y = y;
				rewardRect.anchorMax = anchorMax;
				Vector2 anchoredPosition = rewardRect.anchoredPosition;
				anchoredPosition.y = 0f;
				rewardRect.anchoredPosition = anchoredPosition;
			}
		}
	}

	private void SampleCurrentScoreProgress(float progress)
	{
		if (!(m_progressbarSampleAnim == null))
		{
			AnimationState animationState = m_progressbarSampleAnim.get_Item("anim_diediele_processbar_sample");
			if (!(animationState == null))
			{
				progress = Mathf.Clamp01(progress);
				m_progressbarSampleAnim.Stop();
				animationState.wrapMode = WrapMode.ClampForever;
				animationState.enabled = true;
				animationState.weight = 1f;
				animationState.normalizedTime = progress;
				m_progressbarSampleAnim.Sample();
				animationState.enabled = false;
			}
		}
	}
}
