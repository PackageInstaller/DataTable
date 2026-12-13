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

public abstract class BaseMusicGameUITask(string _1) : UITask(_1)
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

	public static void Log(string _1, bool _1 = false)
	{
		Debug.Log(_1 ? $"<color=#FF3535>{_1}</color>" : _1);
	}

	public static void LogJson(object _1, bool _1 = false)
	{
	}

	public abstract GameFunctionType GetGameFunctionType();

	public abstract MissionType GetAchievementType();

	public abstract string GetTitleText();

	public abstract bool IsSongUnlock(int _1);

	public abstract int GetEasySongHighestScore(MusicalSongType _1, out ConfigDataMusicalSongInfo _1);

	public abstract int GetHardSongHighestScore(MusicalSongType _1, out ConfigDataMusicalSongInfo _1);

	protected abstract bool CheckOnCardClick(SpringMusicCardController _1);

	public abstract List<ConfigDataMusicalSongInfo> GetAllSongInfosForShow();

	public abstract void RefreshRedPoint();

	public abstract void MarkRedPointsAsRead(List<int> _1);

	public abstract void HandleCompleteNetTask(MusicalEvaluateType _1);

	public abstract void HandleGuideScript(GuideObjectBinder _1);

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitData(_1);
		MusicGameHelper.TheoreticalMaxScoreCache.Clear();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.LockTeamInvite(ETeamInviteLockType.MusicGame);
			Log("OnStart LockTeamInvite by MusicGame");
		}
		return base.OnStart(_1, _1);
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

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitData(_1);
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.LockTeamInvite(ETeamInviteLockType.MusicGame);
			Log("OnResume LockTeamInvite by MusicGame");
		}
		return base.OnResume(_1, _1);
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
			eventTriggerListener.onDown = delegate
			{
				OnLeftAreaPointerDown();
			};
			eventTriggerListener.onUp = delegate
			{
				OnLeftAreaPointerUp();
			};
			EventTriggerListener eventTriggerListener2 = EventTriggerListener.Get(m_uiCtrl.m_btnRightArea.gameObject);
			eventTriggerListener2.onDown = delegate
			{
				OnRightAreaPointerDown();
			};
			eventTriggerListener2.onUp = delegate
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
		Singleton<EventManager>.Instance._0024qNb(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnect);
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		m_playerContext.EventOnGameServerDisconnected -= OnGameSetverDisconnected;
		m_playerContext.EventOnApplicationNotFocusNtf -= OnApplicationNotFocus;
		m_playerContext.EventOnApplicationFocusNtf -= OnApplicationFocus;
		Singleton<EventManager>.Instance._0024SNb(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnect);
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
			SwitchPanel(m_curPanel, _1: true);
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

	public void OnAutoGame(bool _1)
	{
		if (!_1)
		{
			OnLeftAreaPointerUp();
			OnRightAreaPointerUp();
		}
	}

	public void OnExplainButtonClick(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GetGameFunctionType());
	}

	public void OnBackButtonClick(UIControllerBase _1)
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

	public void OnEasyButtonClick(UIControllerBase _1)
	{
		m_curDifficulty = MusicalDifficultyType.MusicalDifficultyType_Easy;
		RefreshPanel(m_curPanel);
	}

	public void OnHardButtonClick(UIControllerBase _1)
	{
		m_curDifficulty = MusicalDifficultyType.MusicalDifficultyType_Hard;
		RefreshPanel(m_curPanel);
	}

	public void OnAchievementButtonClick(UIControllerBase _1)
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
				OnAreaPointerDown(_1: true);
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
				OnAreaPointerDown(_1: false);
			}
		}
	}

	public void OnAreaPointerDown(bool _1)
	{
		MusicalNoteMediator musicalNoteMediator = FindNearestMusicalNote(_1);
		if (_1)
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
		if ((!CheckLocation(musicalNoteType, _1) && musicalNoteType != MusicalNoteType.MusicalNoteType_Pair && !flag) || !CheckIsInCheckRange(musicalNoteMediator))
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
			SetTargetToNull(_1);
			return;
		}
		CommonUIStateControllerPoolObj commonUIStateControllerPoolObj = m_uiCtrl.ShowSerialEffect(musicalNoteType);
		if (_1)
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
				OnAreaPointerUp(_1: true);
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
				OnAreaPointerUp(_1: false);
				AudioPlayUtility.PlayUISound("UI_SpringMusic_Detail2_StateGroup_Rt");
			}
		}
	}

	public void OnAreaPointerUp(bool _1)
	{
		MusicalNoteMediator musicalNoteMediator = (_1 ? m_pointerDownTargetLeft : m_pointerDownTargetRight);
		if (musicalNoteMediator != null)
		{
			MusicalNoteType musicalNoteType = musicalNoteMediator.noteInfo.GetMusicalNoteType();
			if (MusicGameHelper.IsLongPressMusicalNote(musicalNoteType) && !musicalNoteMediator.isEnd && CheckLocation(musicalNoteType, _1) && CheckIsInCheckRange(musicalNoteMediator) && musicalNoteMediator.clickCounter < 2)
			{
				Vector2 longMusicalNoteFootPos = GetLongMusicalNoteFootPos(musicalNoteMediator, _1);
				musicalNoteMediator.clickCounter++;
				MusicalEvaluateType musicalEvaluateType = CheckEvaluate(longMusicalNoteFootPos);
				m_scoreMgr.AddEvaluate(musicalNoteType, MusicGamePointerEvt.Up, musicalNoteMediator.clickCounter, musicalEvaluateType);
				m_scoreMgr.AddScoreGeneral(musicalNoteType, musicalEvaluateType, musicalNoteMediator.clickCounter);
				CheckClickCombo(musicalNoteType, musicalNoteMediator.clickCounter, musicalEvaluateType);
				CheckClickCounterForEndLife(musicalNoteMediator);
				SetTargetToNull(_1);
				ReleaseLongEffect(_1);
			}
		}
	}

	public void OnCardClick(SpringMusicCardController _1)
	{
		LogJson(_1.m_songInfo);
		if (m_selectionSongIndex == _1.m_dataIndex && CheckOnCardClick(_1))
		{
			m_curGameSong = _1.m_songInfo;
			m_songDuration = m_curGameSong.GetSongDuration();
			m_speed.Value = m_curGameSong.Speed;
			SwitchPanel(eMusicGamePanelType.GamePanel);
		}
	}

	public virtual void OnCardSelect(SpringMusicCardController _1, bool _1)
	{
		ConfigDataMusicalSongInfo songInfo = _1.m_songInfo;
		bool flag = IsSongUnlock(songInfo.ID);
		MusicalEvaluateType musicalEvaluateType = MusicalEvaluateType.MusicalEvaluateType_Miss;
		MusicalEvaluateType musicalEvaluateType2 = MusicalEvaluateType.MusicalEvaluateType_Miss;
		int easySongHighestScore = GetEasySongHighestScore(songInfo.SongType, out var _2);
		if (easySongHighestScore > 0)
		{
			List<MusicGameMarkerData> musicGameMarkerInfos = MusicGameHelper.GetMusicGameMarkerInfos(_2.ID);
			musicalEvaluateType = MusicGameHelper.CalculateSongEvaluate(_2.ID, _2.BPM, musicGameMarkerInfos, easySongHighestScore, out var _);
		}
		int hardSongHighestScore = GetHardSongHighestScore(songInfo.SongType, out var _4);
		if (hardSongHighestScore > 0)
		{
			List<MusicGameMarkerData> musicGameMarkerInfos2 = MusicGameHelper.GetMusicGameMarkerInfos(_4.ID);
			musicalEvaluateType2 = MusicGameHelper.CalculateSongEvaluate(_4.ID, _4.BPM, musicGameMarkerInfos2, hardSongHighestScore, out var _);
		}
		if (_1)
		{
			m_selectionSongIndex = _1.m_dataIndex;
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
		_1.RefreshCardStyle(songInfo.Difficulty, flag, (songInfo.Difficulty == MusicalDifficultyType.MusicalDifficultyType_Easy) ? easySongHighestScore : hardSongHighestScore, (songInfo.Difficulty == MusicalDifficultyType.MusicalDifficultyType_Easy) ? musicalEvaluateType : musicalEvaluateType2);
		m_uiCtrl.m_hardDifficultyFog.SetActiveSafely(m_curDifficulty == MusicalDifficultyType.MusicalDifficultyType_Hard);
	}

	public void OnEventEvaluateChanged(MusicalEvaluateType _1, MusicalNoteType _1, int _1, int _1, MusicGamePointerEvt _1)
	{
		m_uiCtrl.SetEvaluateText(_1, _1, _1, _1);
		m_uiCtrl.ShowEvaluateTips(_1);
		PlayNoteSound(_1, _1);
	}

	public virtual void Quit()
	{
		Stop();
		ReturnPrevUITask();
	}

	public void PlayNoteSound(MusicalNoteType _1, MusicGamePointerEvt _1)
	{
		MusicGameUIUtils.PlayNoteSound(m_curGameSong, _1, _1);
	}

	public void SwitchPanel(eMusicGamePanelType _1, bool _1 = false, bool _1 = true)
	{
		if (m_curPanel != _1 || _1)
		{
			eMusicGamePanelType curPanel = m_curPanel;
			m_curPanel = _1;
			InitGameData();
			if (_1)
			{
				PlayUIProcess(m_uiCtrl.CreateSwitchPanelProcess(_1, curPanel));
			}
			m_uiCtrl.StopLoopPlayMusicGameMusic();
			AudioPlayUtility.StopMusicGameMusic();
			RefreshPanel(_1);
		}
	}

	protected void OnDebug(bool _1)
	{
		try
		{
			if (_1)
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
			Log(ex.ToString(), _1: true);
		}
	}

	public void InitData(UIIntent _1)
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

	public void RefreshPanel(eMusicGamePanelType _1)
	{
		switch (_1)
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
		m_paperActorCtrl.Hide(_1: false);
		m_fireworksCtrl.ShowFireworksI(eMusicGamePanelType.SelectionPanel);
		m_fireworksCtrl.HideFireworksII(_1: false);
		List<ConfigDataMusicalSongInfo> allSongInfosForShow = GetAllSongInfosForShow();
		List<ConfigDataMusicalSongInfo> list = allSongInfosForShow.FindAll((ConfigDataMusicalSongInfo configDataMusicalSongInfo) => configDataMusicalSongInfo.Difficulty == m_curDifficulty);
		ShowCards(list);
		m_uiCtrl.m_hardDifficultyFog.SetActiveSafely(m_curDifficulty == MusicalDifficultyType.MusicalDifficultyType_Hard);
		List<int> list2 = (from configDataMusicalSongInfo in allSongInfosForShow.FindAll((ConfigDataMusicalSongInfo configDataMusicalSongInfo) => IsSongUnlock(configDataMusicalSongInfo.ID))
			select configDataMusicalSongInfo.ID).ToList();
		MarkRedPointsAsRead(list2);
	}

	public void ShowCards(List<ConfigDataMusicalSongInfo> _1)
	{
		if (!_1.IsIndexValid(m_selectionSongIndex))
		{
			m_selectionSongIndex = 0;
		}
		m_uiCtrl.CardPool.Deactive();
		m_uiCtrl.m_enhanceScrollView.listEnhanceItems.Clear();
		int num = _1?.Count ?? 0;
		for (int i = 0; i < num; i++)
		{
			ConfigDataMusicalSongInfo configDataMusicalSongInfo = _1.get_Item(i);
			int highestScore = GetHighestScore(configDataMusicalSongInfo.SongType, configDataMusicalSongInfo.Difficulty);
			List<MusicGameMarkerData> musicGameMarkerInfos = MusicGameHelper.GetMusicGameMarkerInfos(configDataMusicalSongInfo.ID);
			MusicalEvaluateType musicalEvaluateType = MusicGameHelper.CalculateSongEvaluate(configDataMusicalSongInfo.ID, configDataMusicalSongInfo.BPM, musicGameMarkerInfos, highestScore, out var _);
			bool flag = IsSongUnlock(configDataMusicalSongInfo.ID);
			SpringMusicCardController card = m_uiCtrl.CardPool.Allocate();
			card.Inflate(i, configDataMusicalSongInfo, highestScore, musicalEvaluateType, flag);
			card.SetCardClickListener(delegate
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
			Log("暂无曲目", _1: true);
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
		m_uiCtrl.m_txtSongName.SetTextSafely(ConfigDataUtils._0024MGb(m_curGameSong.NameLocKey));
		m_uiCtrl.m_difficultyStateGroup.SetToUIStateExtra((m_curGameSong.Difficulty == MusicalDifficultyType.MusicalDifficultyType_Easy) ? "Easy" : "Hard");
		m_uiCtrl.HideComboTips();
		m_uiCtrl.ResetAllSerialEffects();
		ReleaseAllLongEffects();
		m_spineActorCtrl.Show(m_curGameSong.BPM);
		m_paperActorCtrl.Hide(_1: false);
		m_fireworksCtrl.ShowFireworksI(eMusicGamePanelType.GamePanel);
		m_fireworksCtrl.HideFireworksII(_1: false);
		m_fireworksCtrl.ShowFloorFireworksI();
		m_fireworksCtrl.HideFloorFireworksII(_1: false);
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
			Log($"无法播放游戏曲目：{musicRes}，时长：{m_songDuration}s", _1: true);
		}
		else
		{
			uint num = AudioPlayUtility.PlayMusicGameMusic(musicRes, null);
			Log($"播放游戏曲目：{musicRes}，时长：{m_songDuration}s，playId：{num}", num == 0);
		}
		m_cheatChecker.Start();
	}

	[Obsolete]
	public void OnPlayingSongCallback(object _1, AkCallbackType _1, AkCallbackInfo _1)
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
				SwitchPanel(eMusicGamePanelType.GamePanel, true, false);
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
		MusicalEvaluateType songEvaluate = MusicGameHelper.CalculateSongEvaluate(m_curGameSong.ID, m_curGameSong.BPM, m_allNotes, m_scoreMgr.Score, out var );
		Log($"<color=#00BB00>FinishGame!</color> 曲目{m_curGameSong.ID} {MusicGameHelper.DifficultyTypeToString(m_curGameSong.Difficulty)} 最终评价：{MusicGameHelper.EvaluateTypeToString(songEvaluate)}，最终得分：{m_scoreMgr.Score}，理论最高分：{}");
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

	public void OpenResultUI(int _1, MusicalEvaluateType _1, List<BagItem> _1 = null)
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
				SwitchPanel(eMusicGamePanelType.GamePanel, true, false);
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
			Score = Mathf.Max(_1, 0),
			BestScore = GetHighestScore(m_curGameSong.SongType, m_curGameSong.Difficulty),
			SongEvaluate = _1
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

	protected void Auto(MusicalNoteMediator _1, byte _1)
	{
		if (!MusicGameDebugUIController.IsEnableAutoGame)
		{
			return;
		}
		MusicalNoteType musicalNoteType = _1.noteInfo.GetMusicalNoteType();
		bool flag = MusicGameHelper.IsLongPressMusicalNote(musicalNoteType);
		bool flag2 = MusicGameHelper.IsHitMusicalNote(musicalNoteType);
		bool musicalNoteLocation = MusicGameHelper.GetMusicalNoteLocation(musicalNoteType);
		switch (_1)
		{
		case 1:
			if (_1.isArrived && !flag2)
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

	public void DoMoving(MusicalNoteMediator _1)
	{
		_1.pos = Vector2.MoveTowards(_1.pos, Vector2.zero, m_speed.Value * Time.deltaTime);
		if (_1.isSpawned)
		{
			if (_1.view != null)
			{
				_1.view.anchoredPosition = _1.pos;
			}
			if (_1.noteInfo.GetMusicalNoteType() == MusicalNoteType.MusicalNoteType_Pair && _1.pair != null)
			{
				_1.pair.anchoredPosition = new Vector2(0f - _1.pos.x, _1.pos.y);
			}
		}
	}

	public void EndLife(MusicalNoteMediator _1)
	{
		_1.isEnd = true;
		if (MusicGameHelper.IsHitMusicalNote(_1.noteInfo.GetMusicalNoteType()))
		{
			if (_1.clickCounter > 0)
			{
				m_scoreMgr.AddScoreForHit(_1.clickCounter, m_curGameSong.BPM);
			}
			m_uiCtrl.PlayHitMusicalNoteBurstAnim(_1.view);
			m_paperActorCtrl.Hide(_1: true);
			return;
		}
		if (_1.view != null)
		{
			_1.view.gameObject.SetActiveSafely(_1: false);
		}
		if (_1.pair != null)
		{
			_1.pair.gameObject.SetActiveSafely(_1: false);
		}
	}

	public float CalculateSpawnTs(float _1, float _1)
	{
		return _1 - GetHalfWayDuration(_1);
	}

	public float GetHalfWayDuration(float _1)
	{
		return Mathf.Abs(m_uiCtrl.m_leftSpawnPoint.anchoredPosition.x) / _1;
	}

	public Vector2 GetSpawnPos(MusicalNoteType _1, float _1, float _1)
	{
		Vector2 zero = Vector2.zero;
		switch (_1)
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

	public void GenerateMediatorView(MusicalNoteMediator _1)
	{
		_1.isSpawned = true;
		if (_1.view == null)
		{
			_1.view = Generate(_1.pos, _1.noteInfo, _1);
		}
		_1.view.gameObject.SetActiveSafely(_1: true);
		if (_1.noteInfo.GetMusicalNoteType() == MusicalNoteType.MusicalNoteType_Pair)
		{
			if (_1.pair == null)
			{
				_1.pair = Generate(new Vector2(0f - _1.pos.x, _1.pos.y), _1.noteInfo, _1);
			}
			_1.pair.gameObject.SetActiveSafely(_1: true);
		}
	}

	public RectTransform Generate(Vector2 _1, MusicGameMarkerData _1, MusicalNoteMediator _1)
	{
		MusicalNoteType musicalNoteType = _1.GetMusicalNoteType();
		MusicalNoteView musicalNoteView = m_uiCtrl.MusicalNotePools.get_Item(musicalNoteType).Allocate();
		musicalNoteView.SetData(_1);
		musicalNoteView.gameObject.name = $"{MusicGameHelper.NoteTypeToString(musicalNoteType)}: spawn {_1.spawnTs}s, arrive {_1.arrivedTs}s, duration {_1.noteInfo.length}s";
		musicalNoteView.gameObject.SetActiveSafely(_1: true);
		musicalNoteView.transform.SetAsFirstSibling();
		RectTransform rectTransform = musicalNoteView.transform as RectTransform;
		rectTransform.anchoredPosition = _1;
		if (MusicGameHelper.IsLongPressMusicalNote(musicalNoteType))
		{
			SetLongMusicalNoteBodyWidth(rectTransform, CalculateLongBodyMaxWidth(_1, m_speed.Value));
		}
		if (MusicGameHelper.IsHitMusicalNote(musicalNoteType))
		{
			m_uiCtrl.InitHitMusicalNoteView(rectTransform);
		}
		return rectTransform;
	}

	public void SetLongMusicalNoteBodyWidth(RectTransform _1, float _1)
	{
		if (!_1)
		{
			return;
		}
		Transform transform = _1.Find("body");
		if ((bool)transform)
		{
			RectTransform rectTransform = transform as RectTransform;
			if (rectTransform.localScale != Vector3.one)
			{
				rectTransform.localScale = Vector3.one;
			}
			rectTransform.SetWidth((_1.localScale.x == 0f) ? 0f : (_1 / _1.localScale.x));
		}
	}

	public float GetLongMusicalNoteBodyWidth(RectTransform _1)
	{
		if ((bool)_1)
		{
			Transform transform = _1.Find("body");
			if ((bool)transform)
			{
				RectTransform rectTransform = transform as RectTransform;
				if (rectTransform.localScale != Vector3.one)
				{
					rectTransform.localScale = Vector3.one;
				}
				return rectTransform.sizeDelta.x * _1.localScale.x;
			}
		}
		return 0f;
	}

	public float CalculateLongBodyMaxWidth(MusicGameMarkerData _1, float _1)
	{
		if (!MusicGameHelper.IsLongPressMusicalNote(_1.GetMusicalNoteType()))
		{
			return 0f;
		}
		return _1 * _1.GetDuration();
	}

	public float CalculateLongBodyCurrentWidth(MusicalNoteMediator _1, float _1, float _1)
	{
		float num = CalculateLongBodyMaxWidth(_1.noteInfo, _1);
		return MathUtility.Mapping(_1, _1.arrivedTs, _1.endLifeTs, num, 0f);
	}

	public Vector2 GetLongMusicalNoteFootPos(MusicalNoteMediator _1, bool _1)
	{
		float longMusicalNoteBodyWidth = GetLongMusicalNoteBodyWidth(_1.view);
		Vector2 pos = _1.pos;
		if (_1)
		{
			pos.x -= longMusicalNoteBodyWidth;
		}
		else
		{
			pos.x += longMusicalNoteBodyWidth;
		}
		return pos;
	}

	public MusicalNoteMediator FindNearestMusicalNote(bool _1)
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
			if (CheckLocation(musicalNoteType, _1) || musicalNoteType == MusicalNoteType.MusicalNoteType_Pair || MusicGameHelper.IsHitMusicalNote(musicalNoteType))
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

	public bool CheckIsInCheckRange(MusicalNoteMediator _1)
	{
		float width = m_uiCtrl.m_outerCircle.rect.width;
		if (!_1.pos.IsNearlySamePosition(Vector2.zero, width * 0.5f, out var _))
		{
			return false;
		}
		return true;
	}

	public MusicalEvaluateType CheckEvaluate(MusicalNoteMediator _1)
	{
		return CheckEvaluate(_1.pos);
	}

	public MusicalEvaluateType CheckEvaluate(Vector2 _1)
	{
		return CheckEvaluate(_1, Vector2.zero);
	}

	public MusicalEvaluateType CheckEvaluate(Vector2 _1, Vector2 _1)
	{
		MusicalEvaluateType musicalEvaluateType = MusicalEvaluateType.MusicalEvaluateType_Miss;
		if (_1.IsNearlySamePosition(_1, GetErrorRange(MusicalEvaluateType.MusicalEvaluateType_Excellent), out var _2))
		{
			return MusicalEvaluateType.MusicalEvaluateType_Excellent;
		}
		if (_1.IsNearlySamePosition(_1, GetErrorRange(MusicalEvaluateType.MusicalEvaluateType_Perfect), out _2))
		{
			return MusicalEvaluateType.MusicalEvaluateType_Perfect;
		}
		if (_1.IsNearlySamePosition(_1, GetErrorRange(MusicalEvaluateType.MusicalEvaluateType_Good), out _2))
		{
			return MusicalEvaluateType.MusicalEvaluateType_Good;
		}
		return MusicalEvaluateType.MusicalEvaluateType_Miss;
	}

	public float GetErrorRange(MusicalEvaluateType _1)
	{
		float num = m_uiCtrl.m_outerCircle.rect.width * 0.5f;
		return MusicGameHelper.GetEvaluateJudgeDistance(_1, num);
	}

	public float GetReactionDuration()
	{
		return m_uiCtrl.m_reaction;
	}

	public bool CheckLocation(MusicalNoteType _1, bool _1)
	{
		return MusicGameHelper.GetMusicalNoteLocation(_1) == _1;
	}

	public void CheckClickCombo(MusicalNoteType _1, int _1, MusicalEvaluateType _1)
	{
		if (MusicGameHelper.IsComboEvaluate(_1))
		{
			if (MusicGameHelper.IsHitMusicalNote(_1))
			{
				if (_1 == 1)
				{
					m_scoreMgr.AddCombo();
				}
				else if (_1 > 1)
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

	public void CheckClickCounterForEndLife(MusicalNoteMediator _1)
	{
		MusicalNoteType musicalNoteType = _1.noteInfo.GetMusicalNoteType();
		if (MusicGameHelper.IsHitMusicalNote(musicalNoteType))
		{
			int num = ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_MusicalHitMaxClickCount);
			if (num <= 0)
			{
				Debug.LogError("请策划检查 '常量.xlsx - 常量枚举' 的字段 'MusicalHitMaxClickCount' 值！");
			}
			if (_1.clickCounter >= num)
			{
				EndLife(_1);
			}
		}
		else if (MusicGameHelper.IsLongPressMusicalNote(musicalNoteType))
		{
			if (_1.clickCounter >= 2 && m_musicTimer >= _1.endLifeTs)
			{
				EndLife(_1);
			}
		}
		else if (_1.clickCounter >= 1)
		{
			EndLife(_1);
		}
	}

	public void SetTargetToNull(bool _1)
	{
		if (_1)
		{
			m_pointerDownTargetLeft = null;
		}
		else
		{
			m_pointerDownTargetRight = null;
		}
	}

	public void ReleaseLongEffect(bool _1)
	{
		if (_1 && m_leftLongPressEffect != null)
		{
			m_leftLongPressEffect.Reset();
			m_leftLongPressEffect = null;
		}
		else if (!_1 && m_rightLongPressEffect != null)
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

	public int GetHighestScore(MusicalSongType _1, MusicalDifficultyType _1)
	{
		ConfigDataMusicalSongInfo _2 = null;
		return _1 switch
		{
			MusicalDifficultyType.MusicalDifficultyType_Easy => GetEasySongHighestScore(_1, out _2), 
			MusicalDifficultyType.MusicalDifficultyType_Hard => GetHardSongHighestScore(_1, out _2), 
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
