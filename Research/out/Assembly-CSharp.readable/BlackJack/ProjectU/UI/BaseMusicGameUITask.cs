using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.RhythmTool;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public abstract class BaseMusicGameUITask(string p1) : UITask(p1)
{
	public MusicGameUIController m_uiCtrl;

	public MusicGameFireworksUIController m_fireworksCtrl;

	public MusicGameSpineActorUIController m_spineActorCtrl;

	public MusicGamePaperActorUIController m_paperActorCtrl;

	public MusicGameDebugUIController m_debugCtrl;

	protected eMusicGamePanelType m_curPanel;

	protected int m_selectionSongIndex;

	protected MusicalDifficultyType m_curDifficulty;

	protected eMusicGameState m_gameState;

	protected float m_musicTimer;

	protected float m_blankDuration;

	protected bool m_isBlankDone;

	protected ConfigDataMusicalSongInfo m_curGameSong;

	protected float m_songDuration;

	protected EncryptFloat m_speed = new EncryptFloat
	{
		Value = 0f
	};

	protected List<MusicGameMarkerData> m_allNotes = new List<MusicGameMarkerData>();

	protected List<MusicalNoteMediator> m_musicalNoteMediators = new List<MusicalNoteMediator>();

	protected bool m_isLeftAreaPointerDown;

	protected bool m_isRightAreaPointerDown;

	protected MusicalNoteMediator m_pointerDownTargetLeft;

	protected MusicalNoteMediator m_pointerDownTargetRight;

	protected CommonUIStateControllerPoolObj m_leftLongPressEffect;

	protected CommonUIStateControllerPoolObj m_rightLongPressEffect;

	protected MusicGameCheatChecker m_cheatChecker = new MusicGameCheatChecker();

	public MusicGameScoreManager m_scoreMgr = new MusicGameScoreManager();

	public static void Log(string p1, bool p2 = false)
	{
		Debug.Log(p2 ? $"<color=#FF3535>{p1}</color>" : p1);
	}

	public static void LogJson(object p1, bool p2 = false)
	{
	}

	public abstract GameFunctionType GetGameFunctionType();

	public abstract MissionType GetAchievementType();

	public abstract string GetTitleText();

	public abstract bool IsSongUnlock(int p1);

	public abstract int GetEasySongHighestScore(MusicalSongType p1, out ConfigDataMusicalSongInfo p2);

	public abstract int GetHardSongHighestScore(MusicalSongType p1, out ConfigDataMusicalSongInfo p2);

	protected abstract bool CheckOnCardClick(SpringMusicCardController p1);

	public abstract List<ConfigDataMusicalSongInfo> GetAllSongInfosForShow();

	public abstract void RefreshRedPoint();

	public abstract void MarkRedPointsAsRead(List<int> p1);

	public abstract void HandleCompleteNetTask(MusicalEvaluateType p1);

	public abstract void HandleGuideScript(GuideObjectBinder p1);

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitData(p1);
		MusicGameHelper.TheoreticalMaxScoreCache.Clear();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.LockTeamInvite(ETeamInviteLockType.MusicGame);
			Log("OnStart LockTeamInvite by MusicGame");
		}
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		AudioPlayUtility.StopMusicGameMusic();
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.UnLockTeamInvite(ETeamInviteLockType.MusicGame);
			Log("OnStop UnLockTeamInvite by MusicGame");
		}
		base.OnStop();
	}

	protected override void OnPause()
	{
		AudioPlayUtility.StopMusicGameMusic();
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.UnLockTeamInvite(ETeamInviteLockType.MusicGame);
			Log("OnPause UnLockTeamInvite by MusicGame");
		}
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitData(p1);
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.LockTeamInvite(ETeamInviteLockType.MusicGame);
			Log("OnResume LockTeamInvite by MusicGame");
		}
		return base.OnResume(p1, p2);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		m_assets.Add(ConstDefine.m_wushiNanSpine);
		m_assets.Add(ConstDefine.m_wushiNvSpine);
		return m_assets;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_uiCtrl = m_uiCtrlArray[0] as MusicGameUIController;
		if ((bool)m_uiCtrl)
		{
			m_uiCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_uiCtrl.SetButtonClickListener("m_explainButton", OnExplainButtonClick);
			m_uiCtrl.SetButtonClickListener("m_easyButton", OnEasyButtonClick);
			m_uiCtrl.SetButtonClickListener("m_hardButton", OnHardButtonClick);
			m_uiCtrl.SetButtonClickListener("m_achievementButton", OnAchievementButtonClick);
			m_scoreMgr.OnComboChanged += m_uiCtrl.TryShowComboTips;
			m_scoreMgr.OnScoreChanged += m_uiCtrl.SetScoreText;
			m_scoreMgr.OnEvaluateChanged += OnEventEvaluateChanged;
			EventTriggerListener eventTriggerListener = EventTriggerListener.Get(m_uiCtrl.m_btnLeftArea.gameObject);
			eventTriggerListener.onDown = (GameObject p1) =>
			{
				OnLeftAreaPointerDown();
			};
			eventTriggerListener.onUp = (GameObject p1) =>
			{
				OnLeftAreaPointerUp();
			};
			EventTriggerListener eventTriggerListener2 = EventTriggerListener.Get(m_uiCtrl.m_btnRightArea.gameObject);
			eventTriggerListener2.onDown = (GameObject p1) =>
			{
				OnRightAreaPointerDown();
			};
			eventTriggerListener2.onUp = (GameObject p1) =>
			{
				OnRightAreaPointerUp();
			};
			m_uiCtrl.gameObject.GetOrAddComponent<SpringMusicGameKeyboardHandler>().Init(OnLeftAreaPointerDown, OnLeftAreaPointerUp, OnRightAreaPointerDown, OnRightAreaPointerUp, OnDevKeyUp);
			GuideObjectBinder component = m_uiCtrl.gameObject.GetComponent<GuideObjectBinder>();
			HandleGuideScript(component);
			m_uiCtrl.SetTitleText(GetTitleText());
		}
		m_fireworksCtrl = m_uiCtrlArray[1] as MusicGameFireworksUIController;
		if ((bool)m_fireworksCtrl)
		{
			m_scoreMgr.OnComboChanged += m_fireworksCtrl.TryShowComboTips;
		}
		m_spineActorCtrl = m_uiCtrlArray[2] as MusicGameSpineActorUIController;
		m_paperActorCtrl = m_uiCtrlArray[3] as MusicGamePaperActorUIController;
		m_debugCtrl = m_uiCtrlArray[4] as MusicGameDebugUIController;
		MusicGameDebugUIController.OnEnableDebugInfoChanged += OnDebug;
		MusicGameDebugUIController.OnEnableAutoGameChanged += OnAutoGame;
		m_playerContext.EventOnGameServerDisconnected += OnGameSetverDisconnected;
		m_playerContext.EventOnApplicationNotFocusNtf += OnApplicationNotFocus;
		m_playerContext.EventOnApplicationFocusNtf += OnApplicationFocus;
		Singleton<EventManager>.Instance._0024wob(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnect);
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		m_playerContext.EventOnGameServerDisconnected -= OnGameSetverDisconnected;
		m_playerContext.EventOnApplicationNotFocusNtf -= OnApplicationNotFocus;
		m_playerContext.EventOnApplicationFocusNtf -= OnApplicationFocus;
		Singleton<EventManager>.Instance._0024Yob(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnect);
		if ((bool)m_uiCtrl)
		{
			m_scoreMgr.OnComboChanged -= m_uiCtrl.TryShowComboTips;
			m_scoreMgr.OnScoreChanged -= m_uiCtrl.SetScoreText;
			m_scoreMgr.OnEvaluateChanged -= OnEventEvaluateChanged;
		}
		if ((bool)m_fireworksCtrl)
		{
			m_scoreMgr.OnComboChanged -= m_fireworksCtrl.TryShowComboTips;
		}
		MusicGameDebugUIController.OnEnableDebugInfoChanged -= OnDebug;
		MusicGameDebugUIController.OnEnableAutoGameChanged -= OnAutoGame;
		m_allNotes.Clear();
		m_musicalNoteMediators.Clear();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			SwitchPanel(m_curPanel, p2: true);
		}
	}

	protected override void PostUpdateView()
	{
	}

	protected override void OnTick()
	{
		base.OnTick();
		try
		{
			TickGame();
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.ToString());
		}
	}

	public virtual void OnApplicationNotFocus()
	{
		if (m_curPanel == eMusicGamePanelType.GamePanel && m_gameState == eMusicGameState.Running)
		{
			PauseGame();
		}
	}

	public virtual void OnApplicationFocus()
	{
	}

	public virtual void OnGameSetverDisconnected()
	{
		if (m_curPanel == eMusicGamePanelType.SelectionPanel)
		{
			Log("BaseMusicGameUITask OnGameSetverDisconnected: in selection panel, do noting");
		}
		else if (m_curPanel == eMusicGamePanelType.GamePanel)
		{
			switch (m_gameState)
			{
			case eMusicGameState.None:
			case eMusicGameState.Ready:
				Log($"BaseMusicGameUITask OnGameSetverDisconnected: gameState {m_gameState.ToString()}, back to selection panel");
				SwitchPanel(eMusicGamePanelType.SelectionPanel);
				break;
			case eMusicGameState.Running:
				Log($"BaseMusicGameUITask OnGameSetverDisconnected: gameState {m_gameState.ToString()}, pause game");
				PauseGame();
				break;
			case eMusicGameState.Pause:
			case eMusicGameState.Finish:
				Log($"BaseMusicGameUITask OnGameSetverDisconnected: gameState {m_gameState.ToString()}, do nothing");
				break;
			}
		}
	}

	public virtual void OnReconnect()
	{
	}

	protected virtual void OnDevKeyUp()
	{
	}

	public void OnAutoGame(bool p1)
	{
		if (!p1)
		{
			OnLeftAreaPointerUp();
			OnRightAreaPointerUp();
		}
	}

	public void OnExplainButtonClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GetGameFunctionType());
	}

	public void OnBackButtonClick(UIControllerBase p1)
	{
		if (m_curPanel == eMusicGamePanelType.SelectionPanel)
		{
			Quit();
		}
		else if (m_curPanel == eMusicGamePanelType.GamePanel)
		{
			switch (m_gameState)
			{
			case eMusicGameState.None:
				SwitchPanel(eMusicGamePanelType.SelectionPanel);
				break;
			case eMusicGameState.Running:
				PauseGame();
				break;
			}
		}
	}

	public void OnEasyButtonClick(UIControllerBase p1)
	{
		m_curDifficulty = MusicalDifficultyType.MusicalDifficultyType_Easy;
		RefreshPanel(m_curPanel);
	}

	public void OnHardButtonClick(UIControllerBase p1)
	{
		m_curDifficulty = MusicalDifficultyType.MusicalDifficultyType_Hard;
		RefreshPanel(m_curPanel);
	}

	public void OnAchievementButtonClick(UIControllerBase p1)
	{
		CommonActivityAchievementUITask.StartUITask(m_currIntent, GetAchievementType(), RefreshRedPoint, RefreshRedPoint);
	}

	public void OnLeftAreaPointerDown()
	{
		if (!m_isLeftAreaPointerDown)
		{
			m_isLeftAreaPointerDown = true;
			if (m_gameState == eMusicGameState.Running)
			{
				OnAreaPointerDown(p1: true);
			}
		}
	}

	public void OnRightAreaPointerDown()
	{
		if (!m_isRightAreaPointerDown)
		{
			m_isRightAreaPointerDown = true;
			if (m_gameState == eMusicGameState.Running)
			{
				OnAreaPointerDown(p1: false);
			}
		}
	}

	public void OnAreaPointerDown(bool p1)
	{
		MusicalNoteMediator musicalNoteMediator = FindNearestMusicalNote(p1);
		if (p1)
		{
			m_pointerDownTargetLeft = musicalNoteMediator;
		}
		else
		{
			m_pointerDownTargetRight = musicalNoteMediator;
		}
		if (musicalNoteMediator == null)
		{
			return;
		}
		MusicalNoteType musicalNoteType = musicalNoteMediator.noteInfo.GetMusicalNoteType();
		bool flag = MusicGameHelper.IsHitMusicalNote(musicalNoteType);
		if ((!CheckLocation(musicalNoteType, p1) && musicalNoteType != MusicalNoteType.MusicalNoteType_Pair && !flag) || !CheckIsInCheckRange(musicalNoteMediator))
		{
			return;
		}
		bool flag2 = MusicGameHelper.IsLongPressMusicalNote(musicalNoteType);
		if (flag2)
		{
			if (musicalNoteMediator.isArrived || musicalNoteMediator.clickCounter >= 1)
			{
				return;
			}
		}
		else if (musicalNoteType == MusicalNoteType.MusicalNoteType_Pair && (!m_isLeftAreaPointerDown || !m_isRightAreaPointerDown))
		{
			musicalNoteMediator.m_pairEvaluate = CheckEvaluate(musicalNoteMediator);
			return;
		}
		musicalNoteMediator.clickCounter++;
		MusicalEvaluateType musicalEvaluateType = CheckEvaluate(musicalNoteMediator);
		if (musicalNoteType == MusicalNoteType.MusicalNoteType_Pair && m_isLeftAreaPointerDown && m_isRightAreaPointerDown && musicalNoteMediator.m_pairEvaluate < musicalEvaluateType)
		{
			musicalEvaluateType = musicalNoteMediator.m_pairEvaluate;
		}
		m_scoreMgr.AddEvaluate(musicalNoteType, MusicGamePointerEvt.Down, musicalNoteMediator.clickCounter, musicalEvaluateType);
		m_scoreMgr.AddScoreGeneral(musicalNoteType, musicalEvaluateType, musicalNoteMediator.clickCounter);
		CheckClickCombo(musicalNoteType, musicalNoteMediator.clickCounter, musicalEvaluateType);
		if (flag)
		{
			m_uiCtrl.ShowHitClickCountTips(musicalNoteMediator.clickCounter);
			m_uiCtrl.IncreaseHitMusicalNoteScale(musicalNoteMediator.view, musicalNoteMediator.clickCounter);
			m_uiCtrl.ShowSerialEffect(musicalNoteType);
		}
		if (!flag2)
		{
			CheckClickCounterForEndLife(musicalNoteMediator);
			SetTargetToNull(p1);
			return;
		}
		CommonUIStateControllerPoolObj commonUIStateControllerPoolObj = m_uiCtrl.ShowSerialEffect(musicalNoteType);
		if (p1)
		{
			m_leftLongPressEffect = commonUIStateControllerPoolObj;
		}
		else
		{
			m_rightLongPressEffect = commonUIStateControllerPoolObj;
		}
	}

	public void OnLeftAreaPointerUp()
	{
		if (m_isLeftAreaPointerDown)
		{
			m_isLeftAreaPointerDown = false;
			if (m_gameState == eMusicGameState.Running)
			{
				OnAreaPointerUp(p1: true);
				AudioPlayUtility.PlayUISound("UI_SpringMusic_Detail2_StateGroup_Lt");
			}
		}
	}

	public void OnRightAreaPointerUp()
	{
		if (m_isRightAreaPointerDown)
		{
			m_isRightAreaPointerDown = false;
			if (m_gameState == eMusicGameState.Running)
			{
				OnAreaPointerUp(p1: false);
				AudioPlayUtility.PlayUISound("UI_SpringMusic_Detail2_StateGroup_Rt");
			}
		}
	}

	public void OnAreaPointerUp(bool p1)
	{
		MusicalNoteMediator musicalNoteMediator = (p1 ? m_pointerDownTargetLeft : m_pointerDownTargetRight);
		if (musicalNoteMediator != null)
		{
			MusicalNoteType musicalNoteType = musicalNoteMediator.noteInfo.GetMusicalNoteType();
			if (MusicGameHelper.IsLongPressMusicalNote(musicalNoteType) && !musicalNoteMediator.isEnd && CheckLocation(musicalNoteType, p1) && CheckIsInCheckRange(musicalNoteMediator) && musicalNoteMediator.clickCounter < 2)
			{
				Vector2 longMusicalNoteFootPos = GetLongMusicalNoteFootPos(musicalNoteMediator, p1);
				musicalNoteMediator.clickCounter++;
				MusicalEvaluateType musicalEvaluateType = CheckEvaluate(longMusicalNoteFootPos);
				m_scoreMgr.AddEvaluate(musicalNoteType, MusicGamePointerEvt.Up, musicalNoteMediator.clickCounter, musicalEvaluateType);
				m_scoreMgr.AddScoreGeneral(musicalNoteType, musicalEvaluateType, musicalNoteMediator.clickCounter);
				CheckClickCombo(musicalNoteType, musicalNoteMediator.clickCounter, musicalEvaluateType);
				CheckClickCounterForEndLife(musicalNoteMediator);
				SetTargetToNull(p1);
				ReleaseLongEffect(p1);
			}
		}
	}

	public void OnCardClick(SpringMusicCardController p1)
	{
		LogJson(p1.m_songInfo);
		if (m_selectionSongIndex == p1.m_dataIndex && CheckOnCardClick(p1))
		{
			m_curGameSong = p1.m_songInfo;
			m_songDuration = m_curGameSong.GetSongDuration();
			m_speed.Value = m_curGameSong.Speed;
			SwitchPanel(eMusicGamePanelType.GamePanel);
		}
	}

	public virtual void OnCardSelect(SpringMusicCardController p1, bool p2)
	{
		ConfigDataMusicalSongInfo songInfo = p1.m_songInfo;
		bool flag = IsSongUnlock(songInfo.ID);
		MusicalEvaluateType musicalEvaluateType = MusicalEvaluateType.MusicalEvaluateType_Miss;
		MusicalEvaluateType musicalEvaluateType2 = MusicalEvaluateType.MusicalEvaluateType_Miss;
		int easySongHighestScore = GetEasySongHighestScore(songInfo.SongType, out var p3);
		if (easySongHighestScore > 0)
		{
			List<MusicGameMarkerData> musicGameMarkerInfos = MusicGameHelper.GetMusicGameMarkerInfos(p3.ID);
			musicalEvaluateType = MusicGameHelper.CalculateSongEvaluate(p3.ID, p3.BPM, musicGameMarkerInfos, easySongHighestScore, out var _);
		}
		int hardSongHighestScore = GetHardSongHighestScore(songInfo.SongType, out var p5);
		if (hardSongHighestScore > 0)
		{
			List<MusicGameMarkerData> musicGameMarkerInfos2 = MusicGameHelper.GetMusicGameMarkerInfos(p5.ID);
			musicalEvaluateType2 = MusicGameHelper.CalculateSongEvaluate(p5.ID, p5.BPM, musicGameMarkerInfos2, hardSongHighestScore, out var _);
		}
		if (p2)
		{
			m_selectionSongIndex = p1.m_dataIndex;
			m_uiCtrl.SwitchTopStyle(flag);
			m_uiCtrl.SetEasyBestScore(easySongHighestScore, musicalEvaluateType);
			m_uiCtrl.SetHardBestScore(hardSongHighestScore, musicalEvaluateType2);
			if (flag)
			{
				m_uiCtrl.LoopPlayMusicGameMusic(songInfo);
			}
		}
		if (m_uiCtrl.m_enhanceScrollView.listEnhanceItems != null)
		{
			foreach (EnhanceItem listEnhanceItem in m_uiCtrl.m_enhanceScrollView.listEnhanceItems)
			{
				SpringMusicCardController springMusicCardController = listEnhanceItem as SpringMusicCardController;
				if (springMusicCardController != null && springMusicCardController.m_songInfo != null && springMusicCardController.m_songInfo.ID != songInfo.ID && !springMusicCardController.IsCenter)
				{
					springMusicCardController.RefreshCardStyle(springMusicCardController.m_songInfo.Difficulty, IsSongUnlock(springMusicCardController.m_songInfo.ID));
				}
			}
		}
		p1.RefreshCardStyle(songInfo.Difficulty, flag, (songInfo.Difficulty == MusicalDifficultyType.MusicalDifficultyType_Easy) ? easySongHighestScore : hardSongHighestScore, (songInfo.Difficulty == MusicalDifficultyType.MusicalDifficultyType_Easy) ? musicalEvaluateType : musicalEvaluateType2);
		m_uiCtrl.m_hardDifficultyFog.SetActiveSafely(m_curDifficulty == MusicalDifficultyType.MusicalDifficultyType_Hard);
	}

	public void OnEventEvaluateChanged(MusicalEvaluateType p1, MusicalNoteType p2, int p3, int p4, MusicGamePointerEvt p5)
	{
		m_uiCtrl.SetEvaluateText(p1, p2, p3, p4);
		m_uiCtrl.ShowEvaluateTips(p1);
		PlayNoteSound(p2, p5);
	}

	public virtual void Quit()
	{
		Stop();
		ReturnPrevUITask();
	}

	public void PlayNoteSound(MusicalNoteType p1, MusicGamePointerEvt p2)
	{
		MusicGameUIUtils.PlayNoteSound(m_curGameSong, p1, p2);
	}

	public void SwitchPanel(eMusicGamePanelType p1, bool p2 = false, bool p3 = true)
	{
		if (m_curPanel != p1 || p2)
		{
			eMusicGamePanelType curPanel = m_curPanel;
			m_curPanel = p1;
			InitGameData();
			if (p3)
			{
				PlayUIProcess(m_uiCtrl.CreateSwitchPanelProcess(p1, curPanel));
			}
			m_uiCtrl.StopLoopPlayMusicGameMusic();
			AudioPlayUtility.StopMusicGameMusic();
			RefreshPanel(p1);
		}
	}

	protected void OnDebug(bool p1)
	{
		try
		{
			if (p1)
			{
				Log($"innerCircle width: {m_uiCtrl.m_innerCircle.rect.width}, half: {m_uiCtrl.m_innerCircle.rect.width * 0.5f}");
				Log($"outerCircle width: {m_uiCtrl.m_outerCircle.rect.width}, half: {m_uiCtrl.m_outerCircle.rect.width * 0.5f}");
				float errorRange = GetErrorRange(MusicalEvaluateType.MusicalEvaluateType_Excellent);
				float errorRange2 = GetErrorRange(MusicalEvaluateType.MusicalEvaluateType_Perfect);
				float errorRange3 = GetErrorRange(MusicalEvaluateType.MusicalEvaluateType_Good);
				float errorRange4 = GetErrorRange(MusicalEvaluateType.MusicalEvaluateType_Miss);
				Log($"errorRange for Excellent: {errorRange}");
				Log($"errorRange for Perfect: {errorRange2}");
				Log($"errorRange for Good: {errorRange3}");
				Log($"errorRange for Miss: {errorRange4}");
				m_debugCtrl.DrawDebugLine("lineExcellentL", Color.red, m_uiCtrl.m_pathway.parent, new Vector2(0f - errorRange, 0f)).DrawDebugLine("lineExcellentR", Color.red, m_uiCtrl.m_pathway.parent, new Vector2(errorRange, 0f)).DrawDebugLine("linePerfectL", Color.yellow, m_uiCtrl.m_pathway.parent, new Vector2(0f - errorRange2, 0f))
					.DrawDebugLine("linePerfectR", Color.yellow, m_uiCtrl.m_pathway.parent, new Vector2(errorRange2, 0f))
					.DrawDebugLine("lineGoodL", Color.blue, m_uiCtrl.m_pathway.parent, new Vector2(0f - errorRange3, 0f))
					.DrawDebugLine("lineGoodR", Color.blue, m_uiCtrl.m_pathway.parent, new Vector2(errorRange3, 0f))
					.DrawDebugLine("lineO", new Color(0f, 0f, 0f, 0.4f), m_uiCtrl.m_pathway.parent, Vector2.zero);
				m_debugCtrl.CreateDebugSliderValue(m_uiCtrl.m_sliderProgress.transform);
			}
			else
			{
				m_debugCtrl.SetDebugSliderText(string.Empty);
				m_debugCtrl.CleanPathwayDebugLines();
			}
		}
		catch (Exception ex)
		{
			Log(ex.ToString(), p2: true);
		}
	}

	public void InitData(UIIntent p1)
	{
		InitSongData();
		InitGameData();
	}

	public void InitSongData()
	{
		m_curPanel = eMusicGamePanelType.SelectionPanel;
		m_curDifficulty = MusicalDifficultyType.MusicalDifficultyType_Easy;
		m_selectionSongIndex = 0;
		m_curGameSong = null;
	}

	public void InitGameData()
	{
		m_gameState = eMusicGameState.None;
		m_musicTimer = 0f;
		m_blankDuration = 0f;
		m_isBlankDone = true;
		m_scoreMgr.Init();
		m_musicalNoteMediators.Clear();
		m_allNotes.Clear();
	}

	public void RefreshPanel(eMusicGamePanelType p1)
	{
		switch (p1)
		{
		case eMusicGamePanelType.SelectionPanel:
			ShowSelectionPanel();
			break;
		case eMusicGamePanelType.GamePanel:
			ShowGamePanel();
			break;
		}
		RefreshRedPoint();
	}

	protected void ShowSelectionPanel()
	{
		UIManager.Instance.StopUITask(typeof(FunctionDescUITask).Name);
		UIManager.Instance.StopUITask(typeof(SpringMusicTipUITask).Name);
		m_uiCtrl.SwitchDifficultyButtonStyle(m_curDifficulty);
		m_uiCtrl.StopReadyProcess();
		m_uiCtrl.HideComboTips();
		m_uiCtrl.ResetAllSerialEffects();
		ReleaseAllLongEffects();
		m_spineActorCtrl.Hide();
		m_paperActorCtrl.Hide(p1: false);
		m_fireworksCtrl.ShowFireworksI(eMusicGamePanelType.SelectionPanel);
		m_fireworksCtrl.HideFireworksII(p1: false);
		List<ConfigDataMusicalSongInfo> allSongInfosForShow = GetAllSongInfosForShow();
		List<ConfigDataMusicalSongInfo> p = allSongInfosForShow.FindAll((ConfigDataMusicalSongInfo configDataMusicalSongInfo) => configDataMusicalSongInfo.Difficulty == m_curDifficulty);
		ShowCards(p);
		m_uiCtrl.m_hardDifficultyFog.SetActiveSafely(m_curDifficulty == MusicalDifficultyType.MusicalDifficultyType_Hard);
		List<int> p2 = (from configDataMusicalSongInfo in allSongInfosForShow.FindAll((ConfigDataMusicalSongInfo configDataMusicalSongInfo) => IsSongUnlock(configDataMusicalSongInfo.ID))
			select configDataMusicalSongInfo.ID).ToList();
		MarkRedPointsAsRead(p2);
	}

	public void ShowCards(List<ConfigDataMusicalSongInfo> p1)
	{
		if (!p1.IsIndexValid(m_selectionSongIndex))
		{
			m_selectionSongIndex = 0;
		}
		m_uiCtrl.CardPool.Deactive();
		m_uiCtrl.m_enhanceScrollView.listEnhanceItems.Clear();
		int num = p1?.Count ?? 0;
		for (int i = 0; i < num; i++)
		{
			ConfigDataMusicalSongInfo configDataMusicalSongInfo = p1.get_Item(i);
			int highestScore = GetHighestScore(configDataMusicalSongInfo.SongType, configDataMusicalSongInfo.Difficulty);
			List<MusicGameMarkerData> musicGameMarkerInfos = MusicGameHelper.GetMusicGameMarkerInfos(configDataMusicalSongInfo.ID);
			MusicalEvaluateType p2 = MusicGameHelper.CalculateSongEvaluate(configDataMusicalSongInfo.ID, configDataMusicalSongInfo.BPM, musicGameMarkerInfos, highestScore, out var _);
			bool p4 = IsSongUnlock(configDataMusicalSongInfo.ID);
			SpringMusicCardController card = m_uiCtrl.CardPool.Allocate();
			card.Inflate(i, configDataMusicalSongInfo, highestScore, p2, p4);
			card.SetCardClickListener((UIControllerBase uIControllerBase) =>
			{
				if (!card.IsInDrag())
				{
					m_uiCtrl.m_enhanceScrollView.SetHorizontalTargetItemIndex(card);
					OnCardClick(card);
				}
			});
			card.OnSetSelectState = OnCardSelect;
			m_uiCtrl.m_enhanceScrollView.listEnhanceItems.Add(card);
		}
		if (num > 0)
		{
			m_uiCtrl.m_enhanceScrollView.Initlize(m_selectionSongIndex);
		}
		else
		{
			Log("暂无曲目", p2: true);
		}
	}

	protected void ShowGamePanel()
	{
		if (m_gameState == eMusicGameState.None)
		{
			ReadyGame();
		}
		m_uiCtrl.SetScoreText(m_scoreMgr.Score);
		m_uiCtrl.SetEvaluateText(MusicalEvaluateType.MusicalEvaluateType_Excellent, m_scoreMgr.GetEvaluateCount(MusicalEvaluateType.MusicalEvaluateType_Excellent));
		m_uiCtrl.SetEvaluateText(MusicalEvaluateType.MusicalEvaluateType_Perfect, m_scoreMgr.GetEvaluateCount(MusicalEvaluateType.MusicalEvaluateType_Perfect));
		m_uiCtrl.SetEvaluateText(MusicalEvaluateType.MusicalEvaluateType_Good, m_scoreMgr.GetEvaluateCount(MusicalEvaluateType.MusicalEvaluateType_Good));
		m_uiCtrl.SetEvaluateText(MusicalEvaluateType.MusicalEvaluateType_Miss, m_scoreMgr.GetEvaluateCount(MusicalEvaluateType.MusicalEvaluateType_Miss));
		TickShowGamePanel();
	}

	public void TickShowGamePanel()
	{
		float value = ((m_songDuration > 0f) ? (m_musicTimer / m_songDuration) : 1f);
		value = Mathf.Clamp01(value);
		m_uiCtrl.m_sliderProgress.value = value;
		if (MusicGameDebugUIController.IsEnableDebugInfo)
		{
			m_debugCtrl.SetDebugSliderText($"{m_musicTimer:F2}s / {m_songDuration:F2}s");
		}
	}

	public void CancelAllTinyCorutine()
	{
		if (m_corutineHelper.GetCount() > 0)
		{
			m_corutineHelper.CancelAll();
		}
	}

	public void ReadyGame()
	{
		m_gameState = eMusicGameState.Ready;
		AudioPlayUtility.StopMusicGameMusic();
		m_uiCtrl.FitSpawnPoint();
		m_uiCtrl.m_txtSongName.SetTextSafely(ConfigDataUtils._0024Shb(m_curGameSong.NameLocKey));
		m_uiCtrl.m_difficultyStateGroup.SetToUIStateExtra((m_curGameSong.Difficulty == MusicalDifficultyType.MusicalDifficultyType_Easy) ? "Easy" : "Hard");
		m_uiCtrl.HideComboTips();
		m_uiCtrl.ResetAllSerialEffects();
		ReleaseAllLongEffects();
		m_spineActorCtrl.Show(m_curGameSong.BPM);
		m_paperActorCtrl.Hide(p1: false);
		m_fireworksCtrl.ShowFireworksI(eMusicGamePanelType.GamePanel);
		m_fireworksCtrl.HideFireworksII(p1: false);
		m_fireworksCtrl.ShowFloorFireworksI();
		m_fireworksCtrl.HideFloorFireworksII(p1: false);
		CancelAllTinyCorutine();
		PrepareMusicalNoteMediators();
		Log($"曲目时长：{m_songDuration}s", m_songDuration <= 0f);
		Log($"音符总数：{((m_allNotes != null) ? m_allNotes.Count : 0)}个", m_allNotes.IsNullOrEmpty());
		m_uiCtrl.PlayReadyProcess(() =>
		{
			StartGame();
		});
	}

	public void StartGame()
	{
		Log($"<color=#00BB00>StartGame!</color> blank duration is {m_blankDuration}s");
		m_cheatChecker.Reset();
		if (m_blankDuration > 0f)
		{
			m_corutineHelper.StartCorutine(DelayStartGameInternal);
		}
		else
		{
			StartGameInternal();
		}
		m_gameState = eMusicGameState.Running;
	}

	protected IEnumerator DelayStartGameInternal()
	{
		yield return new WaitUntil(() => m_isBlankDone && m_gameState == eMusicGameState.Running);
		StartGameInternal();
	}

	protected void StartGameInternal()
	{
		Log("<color=#00BB00>StartGameInternal</color>");
		string musicRes = m_curGameSong.MusicRes;
		if (string.IsNullOrEmpty(musicRes) || m_songDuration <= 0f)
		{
			Log($"无法播放游戏曲目：{musicRes}，时长：{m_songDuration}s", p2: true);
		}
		else
		{
			uint num = AudioPlayUtility.PlayMusicGameMusic(musicRes, null);
			Log($"播放游戏曲目：{musicRes}，时长：{m_songDuration}s，playId：{num}", num == 0);
		}
		m_cheatChecker.Start();
	}

	[Obsolete]
	public void OnPlayingSongCallback(object p1, AkCallbackType p2, AkCallbackInfo p3)
	{
	}

	public void PrepareMusicalNoteMediators()
	{
		Log($"half screen duration: {GetHalfWayDuration(m_speed.Value)}s");
		foreach (GameObjectPool<MusicalNoteView> value in m_uiCtrl.MusicalNotePools.Values)
		{
			value.Deactive();
		}
		m_musicalNoteMediators.Clear();
		m_allNotes.Clear();
		m_allNotes = MusicGameHelper.GetMusicGameMarkerInfos(m_curGameSong.ID);
		foreach (MusicGameMarkerData allNote in m_allNotes)
		{
			MusicalNoteType musicalNoteType = allNote.GetMusicalNoteType();
			float startTs = allNote.GetStartTs();
			float num = CalculateSpawnTs(startTs, m_speed.Value);
			if (num < 0f)
			{
				m_blankDuration = Mathf.Max(m_blankDuration, Mathf.Abs(num));
			}
			Vector2 spawnPos = GetSpawnPos(musicalNoteType, num, m_speed.Value);
			MusicalNoteMediator musicalNoteMediator = new MusicalNoteMediator
			{
				noteInfo = allNote,
				pos = spawnPos,
				arrivedTs = startTs,
				spawnTs = num
			};
			bool flag = MusicGameHelper.IsHitMusicalNote(musicalNoteType);
			bool flag2 = MusicGameHelper.IsLongPressMusicalNote(musicalNoteType);
			if (flag)
			{
				musicalNoteMediator.endLifeTs = musicalNoteMediator.noteInfo.GetEndTs();
				musicalNoteMediator.endLifeFakeTs = musicalNoteMediator.noteInfo.GetEndTs();
			}
			else if (flag2)
			{
				musicalNoteMediator.endLifeTs = musicalNoteMediator.noteInfo.GetEndTs();
				musicalNoteMediator.endLifeFakeTs = musicalNoteMediator.noteInfo.GetEndTs() + GetReactionDuration();
			}
			else
			{
				musicalNoteMediator.endLifeTs = musicalNoteMediator.arrivedTs;
				musicalNoteMediator.endLifeFakeTs = musicalNoteMediator.arrivedTs + GetReactionDuration();
			}
			m_musicalNoteMediators.Add(musicalNoteMediator);
		}
		if (m_blankDuration > 0f)
		{
			m_musicTimer = 0f - m_blankDuration;
			m_isBlankDone = false;
		}
	}

	public void PauseGame()
	{
		Log($"<color=#00BB00>PauseGame!</color> {m_gameState.ToString()} -> Pause");
		m_gameState = eMusicGameState.Pause;
		m_cheatChecker.Pause();
		AudioPlayUtility.PauseMusicGameMusic();
		SpringMusicTipUITask.StartTask(new SpringMusicTipUIParam
		{
			OnContinue = ContinueGame,
			OnRetry = () =>
			{
				SwitchPanel(eMusicGamePanelType.GamePanel, p2: true, p3: false);
			},
			OnQuit = () =>
			{
				SwitchPanel(eMusicGamePanelType.SelectionPanel);
			}
		});
	}

	public void ContinueGame()
	{
		m_uiCtrl.PlayReadyProcess(() =>
		{
			m_gameState = eMusicGameState.Running;
			m_cheatChecker.Continue();
			AudioPlayUtility.ResumeMusicGameMusic();
		});
	}

	public void FinishGame()
	{
		if (m_scoreMgr.Combo > 0)
		{
			m_scoreMgr.ResetCombo();
		}
		m_gameState = eMusicGameState.Finish;
		m_cheatChecker.Stop();
		AudioPlayUtility.StopMusicGameMusic();
		MusicalEvaluateType songEvaluate = MusicGameHelper.CalculateSongEvaluate(m_curGameSong.ID, m_curGameSong.BPM, m_allNotes, m_scoreMgr.Score, out var p);
		Log($"<color=#00BB00>FinishGame!</color> 曲目{m_curGameSong.ID} {MusicGameHelper.DifficultyTypeToString(m_curGameSong.Difficulty)} 最终评价：{MusicGameHelper.EvaluateTypeToString(songEvaluate)}，最终得分：{m_scoreMgr.Score}，理论最高分：{p}");
		if (m_cheatChecker.CheckCheating(m_songDuration))
		{
			m_corutineHelper.StartCorutine(HandleCheating);
			return;
		}
		Singleton<TimerManager>.Instance.Start(0.1f, () =>
		{
			HandleCompleteNetTask(songEvaluate);
		});
	}

	public void OpenResultUI(int p1, MusicalEvaluateType p2, List<BagItem> p3 = null)
	{
		UIManager.Instance.StopUITask(typeof(FunctionDescUITask).Name);
		SpringMusicResultUITask.StartTask(new SpringMusicResultUIParam
		{
			OnContinue = () =>
			{
				SwitchPanel(eMusicGamePanelType.SelectionPanel);
			},
			OnRetry = () =>
			{
				SwitchPanel(eMusicGamePanelType.GamePanel, p2: true, p3: false);
			},
			OnQuit = () =>
			{
				SwitchPanel(eMusicGamePanelType.SelectionPanel);
			},
			SongInfo = m_curGameSong,
			ExcellentCount = m_scoreMgr.GetEvaluateCount(MusicalEvaluateType.MusicalEvaluateType_Excellent),
			PerfectCount = m_scoreMgr.GetEvaluateCount(MusicalEvaluateType.MusicalEvaluateType_Perfect),
			GoodCount = m_scoreMgr.GetEvaluateCount(MusicalEvaluateType.MusicalEvaluateType_Good),
			MissCount = m_scoreMgr.GetEvaluateCount(MusicalEvaluateType.MusicalEvaluateType_Miss),
			ComboMaxCount = m_scoreMgr.ComboMax,
			Score = Mathf.Max(p1, 0),
			BestScore = GetHighestScore(m_curGameSong.SongType, m_curGameSong.Difficulty),
			SongEvaluate = p2
		});
	}

	public void TickGame()
	{
		if (m_curPanel == eMusicGamePanelType.GamePanel && m_gameState == eMusicGameState.Running)
		{
			TickMusicTimer();
			TickMusicNotes();
			TickShowGamePanel();
		}
	}

	public void TickMusicTimer()
	{
		m_musicTimer += Time.deltaTime;
		if (m_musicTimer >= 0f && !m_isBlankDone)
		{
			m_isBlankDone = true;
		}
		if (m_musicTimer >= m_songDuration)
		{
			FinishGame();
		}
	}

	public void TickMusicNotes()
	{
		foreach (MusicalNoteMediator musicalNoteMediator in m_musicalNoteMediators)
		{
			if (musicalNoteMediator.isEnd)
			{
				continue;
			}
			MusicalNoteType musicalNoteType = musicalNoteMediator.noteInfo.GetMusicalNoteType();
			bool flag = MusicGameHelper.IsLongPressMusicalNote(musicalNoteType);
			bool flag2 = MusicGameHelper.IsHitMusicalNote(musicalNoteType);
			bool musicalNoteLocation = MusicGameHelper.GetMusicalNoteLocation(musicalNoteType);
			if (m_musicTimer >= musicalNoteMediator.spawnTs && !musicalNoteMediator.isSpawned)
			{
				GenerateMediatorView(musicalNoteMediator);
			}
			if (!musicalNoteMediator.isSpawned)
			{
				continue;
			}
			DoMoving(musicalNoteMediator);
			if (m_musicTimer >= musicalNoteMediator.endLifeFakeTs)
			{
				if (flag)
				{
					Auto(musicalNoteMediator, 2);
					if (musicalNoteMediator.clickCounter <= 1)
					{
						SetTargetToNull(musicalNoteLocation);
						m_scoreMgr.AddEvaluate(musicalNoteType, MusicGamePointerEvt.None, musicalNoteMediator.clickCounter, MusicalEvaluateType.MusicalEvaluateType_Miss);
						CheckClickCombo(musicalNoteType, musicalNoteMediator.clickCounter, MusicalEvaluateType.MusicalEvaluateType_Miss);
						musicalNoteMediator.clickCounter = 2;
					}
					SetLongMusicalNoteBodyWidth(musicalNoteMediator.view, CalculateLongBodyCurrentWidth(musicalNoteMediator, m_musicTimer, m_speed.Value));
					ReleaseLongEffect(musicalNoteLocation);
				}
				else if (musicalNoteMediator.clickCounter <= 0)
				{
					SetTargetToNull(musicalNoteLocation);
					m_scoreMgr.AddEvaluate(musicalNoteType, MusicGamePointerEvt.None, musicalNoteMediator.clickCounter, MusicalEvaluateType.MusicalEvaluateType_Miss);
					CheckClickCombo(musicalNoteType, musicalNoteMediator.clickCounter, MusicalEvaluateType.MusicalEvaluateType_Miss);
				}
				EndLife(musicalNoteMediator);
			}
			else
			{
				if (!(m_musicTimer >= musicalNoteMediator.arrivedTs))
				{
					continue;
				}
				if (flag)
				{
					Auto(musicalNoteMediator, 1);
					if (m_musicTimer >= musicalNoteMediator.arrivedTs + GetReactionDuration())
					{
						if (musicalNoteMediator.clickCounter <= 0 && !musicalNoteMediator.isArrived)
						{
							SetTargetToNull(musicalNoteLocation);
							m_scoreMgr.AddEvaluate(musicalNoteType, MusicGamePointerEvt.None, musicalNoteMediator.clickCounter, MusicalEvaluateType.MusicalEvaluateType_Miss);
							CheckClickCombo(musicalNoteType, musicalNoteMediator.clickCounter, MusicalEvaluateType.MusicalEvaluateType_Miss);
							musicalNoteMediator.clickCounter = 1;
						}
						if (!musicalNoteMediator.isArrived)
						{
							musicalNoteMediator.isArrived = true;
						}
					}
					SetLongMusicalNoteBodyWidth(musicalNoteMediator.view, CalculateLongBodyCurrentWidth(musicalNoteMediator, m_musicTimer, m_speed.Value));
				}
				else
				{
					Auto(musicalNoteMediator, 1);
					if (!musicalNoteMediator.isArrived & flag2)
					{
						m_paperActorCtrl.Show();
					}
					if (!musicalNoteMediator.isArrived)
					{
						musicalNoteMediator.isArrived = true;
					}
				}
			}
		}
	}

	protected void Auto(MusicalNoteMediator p1, byte p2)
	{
		if (!MusicGameDebugUIController.IsEnableAutoGame)
		{
			return;
		}
		MusicalNoteType musicalNoteType = p1.noteInfo.GetMusicalNoteType();
		bool flag = MusicGameHelper.IsLongPressMusicalNote(musicalNoteType);
		bool flag2 = MusicGameHelper.IsHitMusicalNote(musicalNoteType);
		bool musicalNoteLocation = MusicGameHelper.GetMusicalNoteLocation(musicalNoteType);
		switch (p2)
		{
		case 1:
			if (p1.isArrived && !flag2)
			{
				break;
			}
			if (musicalNoteLocation)
			{
				OnLeftAreaPointerDown();
				if (musicalNoteType == MusicalNoteType.MusicalNoteType_Pair)
				{
					OnRightAreaPointerDown();
				}
				if (!flag)
				{
					OnLeftAreaPointerUp();
				}
				if (musicalNoteType == MusicalNoteType.MusicalNoteType_Pair)
				{
					OnRightAreaPointerUp();
				}
			}
			else
			{
				OnRightAreaPointerDown();
				if (musicalNoteType == MusicalNoteType.MusicalNoteType_Pair)
				{
					OnLeftAreaPointerDown();
				}
				if (!flag)
				{
					OnRightAreaPointerUp();
				}
				if (musicalNoteType == MusicalNoteType.MusicalNoteType_Pair)
				{
					OnLeftAreaPointerUp();
				}
			}
			break;
		case 2:
			if (musicalNoteLocation)
			{
				OnLeftAreaPointerUp();
			}
			else
			{
				OnRightAreaPointerUp();
			}
			break;
		}
	}

	public void DoMoving(MusicalNoteMediator p1)
	{
		p1.pos = Vector2.MoveTowards(p1.pos, Vector2.zero, m_speed.Value * Time.deltaTime);
		if (p1.isSpawned)
		{
			if (p1.view != null)
			{
				p1.view.anchoredPosition = p1.pos;
			}
			if (p1.noteInfo.GetMusicalNoteType() == MusicalNoteType.MusicalNoteType_Pair && p1.pair != null)
			{
				p1.pair.anchoredPosition = new Vector2(0f - p1.pos.x, p1.pos.y);
			}
		}
	}

	public void EndLife(MusicalNoteMediator p1)
	{
		p1.isEnd = true;
		if (MusicGameHelper.IsHitMusicalNote(p1.noteInfo.GetMusicalNoteType()))
		{
			if (p1.clickCounter > 0)
			{
				m_scoreMgr.AddScoreForHit(p1.clickCounter, m_curGameSong.BPM);
			}
			m_uiCtrl.PlayHitMusicalNoteBurstAnim(p1.view);
			m_paperActorCtrl.Hide(p1: true);
			return;
		}
		if (p1.view != null)
		{
			p1.view.gameObject.SetActiveSafely(p2: false);
		}
		if (p1.pair != null)
		{
			p1.pair.gameObject.SetActiveSafely(p2: false);
		}
	}

	public float CalculateSpawnTs(float p1, float p2)
	{
		return p1 - GetHalfWayDuration(p2);
	}

	public float GetHalfWayDuration(float p1)
	{
		return Mathf.Abs(m_uiCtrl.m_leftSpawnPoint.anchoredPosition.x) / p1;
	}

	public Vector2 GetSpawnPos(MusicalNoteType p1, float p2, float p3)
	{
		Vector2 zero = Vector2.zero;
		switch (p1)
		{
		case MusicalNoteType.MusicalNoteType_Left:
		case MusicalNoteType.MusicalNoteType_LeftLong:
		case MusicalNoteType.MusicalNoteType_Pair:
		case MusicalNoteType.MusicalNoteType_ComboLeft:
			return m_uiCtrl.m_leftSpawnPoint.anchoredPosition + zero;
		case MusicalNoteType.MusicalNoteType_Right:
		case MusicalNoteType.MusicalNoteType_RightLong:
		case MusicalNoteType.MusicalNoteType_ComboRight:
			return m_uiCtrl.m_rightSpawnPoint.anchoredPosition - zero;
		default:
			return Vector2.zero;
		}
	}

	public void GenerateMediatorView(MusicalNoteMediator p1)
	{
		p1.isSpawned = true;
		if (p1.view == null)
		{
			p1.view = Generate(p1.pos, p1.noteInfo, p1);
		}
		p1.view.gameObject.SetActiveSafely(p2: true);
		if (p1.noteInfo.GetMusicalNoteType() == MusicalNoteType.MusicalNoteType_Pair)
		{
			if (p1.pair == null)
			{
				p1.pair = Generate(new Vector2(0f - p1.pos.x, p1.pos.y), p1.noteInfo, p1);
			}
			p1.pair.gameObject.SetActiveSafely(p2: true);
		}
	}

	public RectTransform Generate(Vector2 p1, MusicGameMarkerData p2, MusicalNoteMediator p3)
	{
		MusicalNoteType musicalNoteType = p2.GetMusicalNoteType();
		MusicalNoteView musicalNoteView = m_uiCtrl.MusicalNotePools.get_Item(musicalNoteType).Allocate();
		musicalNoteView.SetData(p3);
		musicalNoteView.gameObject.name = $"{MusicGameHelper.NoteTypeToString(musicalNoteType)}: spawn {p3.spawnTs}s, arrive {p3.arrivedTs}s, duration {p3.noteInfo.length}s";
		musicalNoteView.gameObject.SetActiveSafely(p2: true);
		musicalNoteView.transform.SetAsFirstSibling();
		RectTransform rectTransform = musicalNoteView.transform as RectTransform;
		rectTransform.anchoredPosition = p1;
		if (MusicGameHelper.IsLongPressMusicalNote(musicalNoteType))
		{
			SetLongMusicalNoteBodyWidth(rectTransform, CalculateLongBodyMaxWidth(p2, m_speed.Value));
		}
		if (MusicGameHelper.IsHitMusicalNote(musicalNoteType))
		{
			m_uiCtrl.InitHitMusicalNoteView(rectTransform);
		}
		return rectTransform;
	}

	public void SetLongMusicalNoteBodyWidth(RectTransform p1, float p2)
	{
		if (!p1)
		{
			return;
		}
		Transform transform = p1.Find("body");
		if ((bool)transform)
		{
			RectTransform rectTransform = transform as RectTransform;
			if (rectTransform.localScale != Vector3.one)
			{
				rectTransform.localScale = Vector3.one;
			}
			rectTransform.SetWidth((p1.localScale.x == 0f) ? 0f : (p2 / p1.localScale.x));
		}
	}

	public float GetLongMusicalNoteBodyWidth(RectTransform p1)
	{
		if ((bool)p1)
		{
			Transform transform = p1.Find("body");
			if ((bool)transform)
			{
				RectTransform rectTransform = transform as RectTransform;
				if (rectTransform.localScale != Vector3.one)
				{
					rectTransform.localScale = Vector3.one;
				}
				return rectTransform.sizeDelta.x * p1.localScale.x;
			}
		}
		return 0f;
	}

	public float CalculateLongBodyMaxWidth(MusicGameMarkerData p1, float p2)
	{
		if (!MusicGameHelper.IsLongPressMusicalNote(p1.GetMusicalNoteType()))
		{
			return 0f;
		}
		return p2 * p1.GetDuration();
	}

	public float CalculateLongBodyCurrentWidth(MusicalNoteMediator p1, float p2, float p3)
	{
		float p4 = CalculateLongBodyMaxWidth(p1.noteInfo, p3);
		return MathUtility.Mapping(p2, p1.arrivedTs, p1.endLifeTs, p4, 0f);
	}

	public Vector2 GetLongMusicalNoteFootPos(MusicalNoteMediator p1, bool p2)
	{
		float longMusicalNoteBodyWidth = GetLongMusicalNoteBodyWidth(p1.view);
		Vector2 pos = p1.pos;
		if (p2)
		{
			pos.x -= longMusicalNoteBodyWidth;
		}
		else
		{
			pos.x += longMusicalNoteBodyWidth;
		}
		return pos;
	}

	public MusicalNoteMediator FindNearestMusicalNote(bool p1)
	{
		MusicalNoteMediator result = null;
		float num = float.MaxValue;
		foreach (MusicalNoteMediator musicalNoteMediator in m_musicalNoteMediators)
		{
			if (!musicalNoteMediator.isSpawned || musicalNoteMediator.isEnd)
			{
				continue;
			}
			MusicalNoteType musicalNoteType = musicalNoteMediator.noteInfo.GetMusicalNoteType();
			if (CheckLocation(musicalNoteType, p1) || musicalNoteType == MusicalNoteType.MusicalNoteType_Pair || MusicGameHelper.IsHitMusicalNote(musicalNoteType))
			{
				float num2 = Mathf.Abs(musicalNoteMediator.pos.x);
				if (num2 < num)
				{
					num = num2;
					result = musicalNoteMediator;
				}
			}
		}
		return result;
	}

	public bool CheckIsInCheckRange(MusicalNoteMediator p1)
	{
		float width = m_uiCtrl.m_outerCircle.rect.width;
		if (!p1.pos.IsNearlySamePosition(Vector2.zero, width * 0.5f, out var _))
		{
			return false;
		}
		return true;
	}

	public MusicalEvaluateType CheckEvaluate(MusicalNoteMediator p1)
	{
		return CheckEvaluate(p1.pos);
	}

	public MusicalEvaluateType CheckEvaluate(Vector2 p1)
	{
		return CheckEvaluate(p1, Vector2.zero);
	}

	public MusicalEvaluateType CheckEvaluate(Vector2 p1, Vector2 p2)
	{
		MusicalEvaluateType musicalEvaluateType = MusicalEvaluateType.MusicalEvaluateType_Miss;
		if (p1.IsNearlySamePosition(p2, GetErrorRange(MusicalEvaluateType.MusicalEvaluateType_Excellent), out var p3))
		{
			return MusicalEvaluateType.MusicalEvaluateType_Excellent;
		}
		if (p1.IsNearlySamePosition(p2, GetErrorRange(MusicalEvaluateType.MusicalEvaluateType_Perfect), out p3))
		{
			return MusicalEvaluateType.MusicalEvaluateType_Perfect;
		}
		if (p1.IsNearlySamePosition(p2, GetErrorRange(MusicalEvaluateType.MusicalEvaluateType_Good), out p3))
		{
			return MusicalEvaluateType.MusicalEvaluateType_Good;
		}
		return MusicalEvaluateType.MusicalEvaluateType_Miss;
	}

	public float GetErrorRange(MusicalEvaluateType p1)
	{
		float p2 = m_uiCtrl.m_outerCircle.rect.width * 0.5f;
		return MusicGameHelper.GetEvaluateJudgeDistance(p1, p2);
	}

	public float GetReactionDuration()
	{
		return m_uiCtrl.m_reaction;
	}

	public bool CheckLocation(MusicalNoteType p1, bool p2)
	{
		return MusicGameHelper.GetMusicalNoteLocation(p1) == p2;
	}

	public void CheckClickCombo(MusicalNoteType p1, int p2, MusicalEvaluateType p3)
	{
		if (MusicGameHelper.IsComboEvaluate(p3))
		{
			if (MusicGameHelper.IsHitMusicalNote(p1))
			{
				if (p2 == 1)
				{
					m_scoreMgr.AddCombo();
				}
				else if (p2 > 1)
				{
					m_scoreMgr.AddHit();
				}
			}
			else
			{
				m_scoreMgr.AddCombo();
			}
		}
		else
		{
			m_scoreMgr.ResetCombo();
		}
	}

	public void CheckClickCounterForEndLife(MusicalNoteMediator p1)
	{
		MusicalNoteType musicalNoteType = p1.noteInfo.GetMusicalNoteType();
		if (MusicGameHelper.IsHitMusicalNote(musicalNoteType))
		{
			int num = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_MusicalHitMaxClickCount);
			if (num <= 0)
			{
				Debug.LogError("请策划检查 '常量.xlsx - 常量枚举' 的字段 'MusicalHitMaxClickCount' 值！");
			}
			if (p1.clickCounter >= num)
			{
				EndLife(p1);
			}
		}
		else if (MusicGameHelper.IsLongPressMusicalNote(musicalNoteType))
		{
			if (p1.clickCounter >= 2 && m_musicTimer >= p1.endLifeTs)
			{
				EndLife(p1);
			}
		}
		else if (p1.clickCounter >= 1)
		{
			EndLife(p1);
		}
	}

	public void SetTargetToNull(bool p1)
	{
		if (p1)
		{
			m_pointerDownTargetLeft = null;
		}
		else
		{
			m_pointerDownTargetRight = null;
		}
	}

	public void ReleaseLongEffect(bool p1)
	{
		if (p1 && m_leftLongPressEffect != null)
		{
			m_leftLongPressEffect.Reset();
			m_leftLongPressEffect = null;
		}
		else if (!p1 && m_rightLongPressEffect != null)
		{
			m_rightLongPressEffect.Reset();
			m_rightLongPressEffect = null;
		}
	}

	public void ReleaseAllLongEffects()
	{
		if (m_leftLongPressEffect != null)
		{
			if (!m_leftLongPressEffect.IsFree)
			{
				m_leftLongPressEffect.Reset();
			}
			m_leftLongPressEffect = null;
		}
		if (m_rightLongPressEffect != null)
		{
			if (!m_rightLongPressEffect.IsFree)
			{
				m_rightLongPressEffect.Reset();
			}
			m_rightLongPressEffect = null;
		}
	}

	public int GetHighestScore(MusicalSongType p1, MusicalDifficultyType p2)
	{
		ConfigDataMusicalSongInfo p3 = null;
		return p2 switch
		{
			MusicalDifficultyType.MusicalDifficultyType_Easy => GetEasySongHighestScore(p1, out p3), 
			MusicalDifficultyType.MusicalDifficultyType_Hard => GetHardSongHighestScore(p1, out p3), 
			_ => 0, 
		};
	}

	public IEnumerator HandleCheating()
	{
		TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_FalseData);
		yield return null;
		SwitchPanel(eMusicGamePanelType.SelectionPanel);
	}
}
