using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ArenaKnockoutWatchBattleUIController : UIControllerBase
{
	public ProjectUPlayerContext m_playerContext;

	public int m_selectedMatchId;

	public WatchBattlePanelType m_battlePanelType;

	public PeakArenaPlayOffMatchupInfo m_matchupInfo;

	public UserSummary m_leftUserSummary;

	public UserSummary m_rightUserSummary;

	public ArenaKnockoutsReplayItemUIController[] m_replayItemUIControllers;

	public CommonUIStateController[] m_leftRightRounds;

	public long m_createRoomTime;

	public bool m_isPanelActive;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootUIStateController;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_blackBGButton;

	[AutoBind("./Detail/ReplayResult/LeftPlayer/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_leftCharImage;

	[AutoBind("./Detail/ReplayResult/LeftPlayer/BetGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leftBetGroup;

	[AutoBind("./Detail/ReplayResult/LeftPlayer/WinOrLose", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_leftWinOrLose;

	[AutoBind("./Detail/ReplayResult/LeftPlayer/Round1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_leftRound1;

	[AutoBind("./Detail/ReplayResult/LeftPlayer/Round2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_leftRound2;

	[AutoBind("./Detail/ReplayResult/LeftPlayer/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_leftNameText;

	[AutoBind("./Detail/ReplayResult/LeftPlayer/LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_leftLevelValueText;

	[AutoBind("./Detail/ReplayResult/RightPlayer/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rightCharImage;

	[AutoBind("./Detail/ReplayResult/RightPlayer/BetGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightBetGroup;

	[AutoBind("./Detail/ReplayResult/RightPlayer/WinOrLose", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rightWinOrLose;

	[AutoBind("./Detail/ReplayResult/RightPlayer/Round1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rightRound1;

	[AutoBind("./Detail/ReplayResult/RightPlayer/Round2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rightRound2;

	[AutoBind("./Detail/ReplayResult/RightPlayer/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rightNameText;

	[AutoBind("./Detail/ReplayResult/RightPlayer/LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rightLevelValueText;

	[AutoBind("./Detail/ReplayResult/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_EnterButton;

	[AutoBind("./Detail/ReplayResult/BackButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_enterBtnText;

	[AutoBind("./Detail/ReplayResult/TimeInBattlePanel/TimeRemainText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeRemainText;

	[AutoBind("./Detail/ReplayResult/BGImages/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Detail/ReplayResult/TimeInBattlePanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_timeInBattlePanel;

	[AutoBind("./Detail/ReplayPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_replayPanel;

	[AutoBind("./Detail/ReplayPanel/ReplayGroup/Group", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_replayItemGroup;

	[AutoBind("./Detail/ReplayPanel/ReplayGroup/Group/RoundDetail1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_replayItem;

	[AutoBind("./Detail/ReplayPanel/ClickArea", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_replayPanelBGBtn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		Init();
	}

	public void SetInfo(WatchBattlePanelType p1, PeakArenaPlayOffMatchupInfo p2, long p3 = 0L)
	{
		m_battlePanelType = p1;
		m_matchupInfo = p2;
		m_selectedMatchId = p2.MatchupId;
		m_leftUserSummary = m_playerContext.GamePlayer._0024oZd(p2.PlayerOnLeft.UserId);
		m_rightUserSummary = m_playerContext.GamePlayer._0024oZd(p2.PlayerOnRight.UserId);
		SetBetInfo();
		SetRoundWinUI();
		m_leftLevelValueText.text = m_leftUserSummary.Level.ToString();
		m_rightLevelValueText.text = m_rightUserSummary.Level.ToString();
		m_leftNameText.text = m_leftUserSummary.Name;
		m_rightNameText.text = m_rightUserSummary.Name;
		m_leftCharImage.sprite = AssetUtility.GetSprite(UIUtility.GetHeadIconNameByHeadIcon(m_leftUserSummary.HeadIcon, m_leftUserSummary.BattleShowIcon));
		m_rightCharImage.sprite = AssetUtility.GetSprite(UIUtility.GetHeadIconNameByHeadIcon(m_rightUserSummary.HeadIcon, m_rightUserSummary.BattleShowIcon));
		m_createRoomTime = p3;
		if (p1 == WatchBattlePanelType.Live)
		{
			m_leftWinOrLose.SetActiveSafely(p2: false);
			m_rightWinOrLose.SetActiveSafely(p2: false);
			m_timeInBattlePanel.SetActiveSafely(p2: true);
			m_enterBtnText.text = StringTableId.StringTableId_PeakArenaBattleReportWatch.GetString();
			m_titleText.text = StringTableId.StringTableId_PeakArenaBattleReportIsWatching.GetString();
		}
		else
		{
			m_leftWinOrLose.SetActiveSafely(p2: true);
			m_rightWinOrLose.SetActiveSafely(p2: true);
			m_timeInBattlePanel.SetActiveSafely(p2: false);
			bool flag = p2.WinnerId == m_leftUserSummary.UserId;
			m_enterBtnText.text = StringTableId.StringTableId_PeakArenaBattleReportReplay.GetString();
			m_leftWinOrLose.SetToUIStateExtra(flag ? "Win" : "Lose");
			m_rightWinOrLose.SetToUIStateExtra(flag ? "Lose" : "Win");
			m_titleText.text = StringTableId.StringTableId_PeakArenaBattleReportIsOver.GetString();
		}
	}

	private void SetBetInfo()
	{
		m_leftBetGroup.SetActiveSafely(p2: false);
		m_rightBetGroup.SetActiveSafely(p2: false);
	}

	private void SetRoundWinUI()
	{
		for (int i = 0; i < m_leftRightRounds.Length; i++)
		{
			m_leftRightRounds[i].SetToUIStateExtra("Inactive");
		}
		int num = 0;
		int num2 = 0;
		foreach (PeakArenaPlayOffBattleInfo battleInfo in m_matchupInfo.BattleInfos)
		{
			if (string.IsNullOrEmpty(battleInfo.WinnerId))
			{
				break;
			}
			if (battleInfo.WinnerId == m_leftUserSummary.UserId)
			{
				m_leftRightRounds[num].SetToUIStateExtra("Active");
				num++;
			}
			else
			{
				m_leftRightRounds[num2 + 2].SetToUIStateExtra("Active");
				num2++;
			}
			if (num == 2 || num2 == 2)
			{
				break;
			}
		}
	}

	public void EnablePanel(bool p1)
	{
		if ((m_isPanelActive & p1) || (!m_isPanelActive && !p1))
		{
			return;
		}
		m_isPanelActive = p1;
		m_rootUIStateController.SetToUIStateExtra(p1 ? "Show1" : "Close");
		m_replayPanel.SetToUIStateExtra("Close", p2: true);
		if (m_isPanelActive)
		{
			ArenaKnockoutsReplayItemUIController[] replayItemUIControllers = m_replayItemUIControllers;
			for (int i = 0; i < replayItemUIControllers.Length; i++)
			{
				replayItemUIControllers[i].SetActiveSafely(p2: false);
			}
			if (m_battlePanelType == WatchBattlePanelType.Live)
			{
				Singleton<TickManager>.Instance.RegisterGlobalTick(Tick);
			}
		}
		else if (m_battlePanelType == WatchBattlePanelType.Live)
		{
			Singleton<TickManager>.Instance.UnregisterGlobalTick(Tick);
		}
	}

	public void NoFightingBattle()
	{
		TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaNoBattleReplay);
		EnablePanel(p1: false);
	}

	private void Init()
	{
		m_playerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		m_EnterButton.OnClick.RemoveAllListeners();
		m_EnterButton.OnClick.AddListener(() =>
		{
			if (m_battlePanelType == WatchBattlePanelType.Live)
			{
				Debug.Log("m_EnterButton Live");
				Singleton<EventManager>.Instance._0024BOb(EventID.ArenaKnockouts_WatchBattleLive, m_selectedMatchId);
			}
			else
			{
				Debug.Log("m_EnterButton Replay");
				OpenReplayPanel();
			}
		});
		m_blackBGButton.OnClick.AddListener(() =>
		{
			EnablePanel(p1: false);
		});
		m_replayPanelBGBtn.OnClick.AddListener(() =>
		{
			CloseReplayPanel();
		});
		m_replayItemUIControllers = new ArenaKnockoutsReplayItemUIController[3];
		m_replayItemUIControllers[0] = GameObjectUtility.AddControllerToGameObject<ArenaKnockoutsReplayItemUIController>(m_replayItem);
		m_replayItemUIControllers[1] = UnityEngine.Object.Instantiate(m_replayItemUIControllers[0].gameObject, m_replayItemGroup.transform).GetComponent<ArenaKnockoutsReplayItemUIController>();
		m_replayItemUIControllers[2] = UnityEngine.Object.Instantiate(m_replayItemUIControllers[0].gameObject, m_replayItemGroup.transform).GetComponent<ArenaKnockoutsReplayItemUIController>();
		m_leftRightRounds = new CommonUIStateController[4] { m_leftRound1, m_leftRound2, m_rightRound1, m_rightRound2 };
		ArenaKnockoutsReplayItemUIController[] replayItemUIControllers = m_replayItemUIControllers;
		for (int num = 0; num < replayItemUIControllers.Length; num++)
		{
			replayItemUIControllers[num].Init();
		}
	}

	private void OpenReplayPanel()
	{
		int num = 0;
		foreach (PeakArenaPlayOffBattleInfo battleInfo in m_matchupInfo.BattleInfos)
		{
			if (!string.IsNullOrEmpty(battleInfo.WinnerId))
			{
				UserSummary userSummary = m_playerContext.GamePlayer._0024oZd(battleInfo.WinnerId);
				m_replayItemUIControllers[num].SetActiveSafely(p2: true);
				m_replayItemUIControllers[num].SetInfo(num + 1, userSummary.Level, userSummary.Name, battleInfo.BattleReportId, userSummary.HeadIcon);
				Debug.Log("Show replayItem: " + num);
				num++;
				continue;
			}
			break;
		}
		m_replayPanel.SetToUIStateExtra("Show");
	}

	private void CloseReplayPanel()
	{
		Debug.Log("CloseReplayPanel");
		m_replayPanel.SetToUIStateExtra("Close");
	}

	private void Tick(float p1)
	{
		if (m_battlePanelType == WatchBattlePanelType.Live)
		{
			if (!string.IsNullOrEmpty(m_matchupInfo.WinnerId))
			{
				Debug.LogError("m_matchupInfo.WinnerId not null!");
				return;
			}
			TimeSpan ts = new TimeSpan(m_createRoomTime);
			TimeSpan timeSpan = new TimeSpan(m_playerContext.GetCurrServerTime().Ticks);
			TimeSpan timeSpan2 = timeSpan.Subtract(ts).Duration();
			m_timeRemainText.text = string.Format("{0}:{1}:{2}", timeSpan2.Hours.ToString("D2"), timeSpan2.Minutes.ToString("D2"), timeSpan2.Seconds.ToString("D2"));
		}
	}

	private void OnDisable()
	{
		EnablePanel(p1: false);
	}
}
