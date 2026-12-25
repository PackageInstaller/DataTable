using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PeakArenaUIController : UIControllerBase
{
	public class KOState
	{
		public int CurrentRound;

		public DateTime StartTime;

		public DateTime NextStartTime;

		public PeakArenaPlayOffMatchupInfo MatchInfo;

		public bool SelfReady;

		public PeakArenaPlayOffMatchupInfo NextMatchInfo;

		public bool IsParticpant()
		{
			if (MatchInfo != null)
			{
				return MatchInfo.Round == CurrentRound;
			}
			return false;
		}

		public bool IsRoundStart(DateTime p1)
		{
			return p1 >= StartTime;
		}

		public bool IsKOEnd()
		{
			if (CurrentRound > 0)
			{
				return CurrentRound > 8;
			}
			return true;
		}
	}

	private static List<DateTime> kodt = new List<DateTime>(10);

	public PlayerCurrencyUIController playerresourceUIController;

	public static KOState mKOState = new KOState();

	public static ConfigDataPeakArenaSeasonInfo mSeasonCfg = null;

	public float m_refreshTimer;

	private static bool? m_currentXiuXianMode;

	private bool m_rightModeCanSwitch;

	private bool m_canClashLadderMatch;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiStateController;

	[AutoBind("./TopRoot/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_returnButton;

	[AutoBind("./TopRoot/PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_goCurrencyObj;

	[AutoBind("./LeftRoot/LeftGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_playerinfostate;

	[AutoBind("./LeftRoot/LeftGroup/LevelBar/StarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goStarRoot;

	[AutoBind("./LeftRoot/LeftGroup/LevelBar/IconButton/PeakText", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goGradeTxt1;

	[AutoBind("./LeftRoot/LeftGroup/LevelBar/IconButton/PeakText1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goGradeTxt2;

	[AutoBind("./LeftRoot/LeftGroup/LevelBar/StarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_starstate;

	[AutoBind("./LeftRoot/LeftGroup/NormalPointsGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goNPGrp;

	[AutoBind("./LeftRoot/LeftGroup/NormalPointsGroup/LevelProcess/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnExplainHot;

	[AutoBind("./LeftRoot/LeftGroup/LevelBar/IconButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnIcon;

	[AutoBind("./LeftRoot/LeftGroup/LevelBar/IconButton/IconDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goDanIcon;

	[AutoBind("./LeftRoot/LeftGroup/KnockOutGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goKOLeft;

	[AutoBind("./LeftRoot/LeftGroup/LevelBar/IconButton/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtScoreKo;

	[AutoBind("./LeftRoot/LeftGroup/KnockOutGroup/RankInfo/SeasonValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtSeasonNum;

	[AutoBind("./LeftRoot/LeftGroup/KnockOutGroup/RankInfo/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtSeasonGrade;

	[AutoBind("./LeftRoot/LeftGroup/LevelBar/IconButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goRedMark;

	[AutoBind("./LeftRoot/LeftGroup/ButtonGroup/ArenaReportButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnReport;

	[AutoBind("./LeftRoot/LeftGroup/ButtonGroup/AchievementButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnRwd;

	[AutoBind("./LeftRoot/LeftGroup/RankButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnRank;

	[AutoBind("./LeftRoot/LeftGroup/NormalPointsGroup/LevelProcess", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goLevelProc;

	[AutoBind("./LeftRoot/LeftGroup/NormalPointsGroup/LevelProcess/Slider", AutoBindAttribute.InitState.NotInit, false)]
	public Slider m_progressValorscore;

	[AutoBind("./LeftRoot/LeftGroup/NormalPointsGroup/LevelProcess/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtProgressValorScore;

	[AutoBind("./LeftRoot/LeftGroup/NormalPointsGroup/PeakPointsGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goPRG;

	[AutoBind("./LeftRoot/LeftGroup/NormalPointsGroup/PeakPointsGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtScore;

	[AutoBind("./LeftRoot/LeftGroup/WinRateGroup/WinTimes/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtWinCount;

	[AutoBind("./LeftRoot/LeftGroup/WinRateGroup/LoseTimes/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtLoseCount;

	[AutoBind("./LeftRoot/LeftGroup/WinRateGroup/WinRateValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtWinRate;

	[AutoBind("./MidRoot", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_midUIState;

	[AutoBind("./MidRoot/LocationStatus", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_peakPlusShowState;

	[AutoBind("./MidRoot/LeftSide/FightButton1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_peakPlusChallengeButton;

	[AutoBind("./MidRoot/LeftSide/FightButton1/FightText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_peakPlusFightText;

	[AutoBind("./MidRoot/LeftSide/BoxButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_plusAchieveBtn;

	[AutoBind("./MidRoot/LeftSide/BoxButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_plusAchieveBoxState;

	[AutoBind("./MidRoot/LeftSide/BoxButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_plusAchieveBoxRedMark;

	[AutoBind("./MidRoot/LeftSide/TimeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_plusEndTimeTipGroup;

	[AutoBind("./MidRoot/LeftSide/TimeGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_plusEndTimeTip;

	[AutoBind("./MidRoot/LeftSide/CasualMode", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_peakPlusChallengeState;

	[AutoBind("./MidRoot/LeftSide/CasualMode/TipsGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_peakPlusChallengeBlockState;

	[AutoBind("./MidRoot/LeftSide/CasualMode/TipsGroup/TextGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_gradeConditionText;

	[AutoBind("./MidRoot/LeftSide/CasualMode/TipsGroup/TimeGroup/NotOpenText3", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_peakPlusChallengeOpenTime;

	[AutoBind("./MidRoot/Middle/FightButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_peakClashLadderChallengeButton;

	[AutoBind("./MidRoot/RightSide/FightButton1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_peakClashCasualChallengeButton;

	[AutoBind("./MidRoot/Middle/GradeMode/TipsGroup/NotOpenText3", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtOpenTime;

	[AutoBind("./ButtonRoot", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goBottomRoot;

	[AutoBind("./ButtonRoot", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateBottomRoot;

	[AutoBind("./ButtonRoot/ZhanGongButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_seasonDataBtn;

	[AutoBind("./ButtonRoot/FristWinButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_peakGetFirstWinRwd;

	[AutoBind("./ButtonRoot/FristWinButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_peakGetFirstWinState;

	[AutoBind("./ButtonRoot/RaceStatusButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_peakKOBtn;

	[AutoBind("./ButtonRoot/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goPeakGetFirstRedMark;

	[AutoBind("./ButtonRoot/TipsGroup/TipsText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtSeasonInfo;

	[AutoBind("./ButtonRoot/TipsGroup/KnockOutTipsText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtKOSeasonInfo;

	[AutoBind("./ButtonRoot/TipsGroup/SeasonValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtKOSeasonNum;

	[AutoBind("./ButtonRoot/TeamingButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_buildTeamBtn;

	[AutoBind("./ButtonRoot/TeamingButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buildTeamRedMark;

	[AutoBind("./TopRoot/PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_helpButton;

	[AutoBind("./MainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_mainButton;

	[AutoBind("./ButtonRoot/IndicatorToRightDown", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buildTeamGuideHandObj;

	[AutoBind("./ButtonRoot/MapImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_mapBtn;

	[AutoBind("./Component/SearchingPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_matchingNowUIStateController;

	[AutoBind("./Component/SearchingPanel/Detail/TextGroup/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_matchingNowTimeText;

	[AutoBind("./Component/SearchingPanel/Detail/TextGroup/RemindText", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_matchingNowPredictTimeGameObject;

	[AutoBind("./Component/SearchingPanel/Detail/TextGroup/RemindText/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_matchingNowPredictTimeText;

	[AutoBind("./Component/SearchingPanel/Detail/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_matchingNowCancelButton;

	[AutoBind("./MidRoot/Middle/GradeMode/EnemyImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgKoOpponent;

	[AutoBind("./MidRoot/Middle/GradeMode/EmptyTips", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goEmptyKoTip;

	[AutoBind("./MidRoot/Middle/KnockOutFightButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnKo;

	[AutoBind("./MidRoot/Middle/KnockOutFightButton/CancelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtKoCancelReady;

	[AutoBind("./MidRoot/Middle/KnockOutFightButton/WaitEnemyText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtKoWaitOpReady;

	[AutoBind("./MidRoot/Middle/KnockOutFightButton/PlayerNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtKoOpName;

	[AutoBind("./MidRoot/Middle/KnockOutFightButton/ThisRoundText", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_txtKoOpNameTitle;

	[AutoBind("./MidRoot/Middle/KnockOutFightButton/NextRoundText", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_txtKoOpNameTitleNext;

	[AutoBind("./MidRoot/Middle/KnockOutFightButton/PlayerNameImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_txtKoOpNameBK;

	[AutoBind("./MidRoot/Middle/KnockOutFightButton/NextTimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtKoNextRound;

	[AutoBind("./MidRoot/Middle/KnockOutFightButton/BG", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_FightBtnBG;

	[AutoBind("./MidRoot/Middle/KnockOutFightButton/FightFreeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtKoNextOp;

	[AutoBind("./MidRoot/Middle/KnockOutFightButton/KnockOutTimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtKoNextTime;

	[AutoBind("./MidRoot/Middle/KnockOutFightButton/FightImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goKoReady;

	[AutoBind("./MidRoot/RightSide/Change", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_switchModeBtnRoot;

	[AutoBind("./MidRoot/RightSide/Change/ChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_switchModeBtn;

	[AutoBind("./MidRoot/RightSide/FightButton1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_challengeModeState;

	[AutoBind("./MidRoot/RightSide/CasualMode", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rightModeState;

	[AutoBind("./MidRoot/RightSide/CasualMode/TipsGroup/NotOpenText3", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_activityNotOpenTip;

	[AutoBind("./LeftRoot/LeftGroup/RankProtection/Toggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_rankProtectionToggle;

	[AutoBind("./LeftRoot/LeftGroup/RankProtection/SurplusGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rankProtectionTicketValueText;

	[AutoBind("./ButtonRoot/JiFenGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_extraScoreBtn;

	[AutoBind("./ButtonRoot/BaoXingGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_protectStarBtn;

	[AutoBind("./LeftRoot/LeftGroup/RankProtection", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rankProtectionState;

	[AutoBind("./LeftRoot/LeftGroup/NormalPointsGroup/LevelProcess/Image", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_upArrow;

	[AutoBind("./LeftRoot/LeftGroup/RankProtection/SurplusGroup/IconGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_protectTicketIcon;

	[AutoBind("./ButtonRoot/PiPeiGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_matchModeBtn;

	[AutoBind("./Component/SearchingPanel/Detail/PiPeiGroup/QunXiongGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_matchingQunXiongState;

	[AutoBind("./Component/SearchingPanel/Detail/PiPeiGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_matchingNowUpiPeiGroup;

	public bool m_isMatchingNow;

	public static string s_strPathImgOppDef = "Assets/GameProject/RuntimeAssets/UI/UIImage/Card_ABS/Monster999998_HeadIcon_Basic.png@Monster999998_HeadIcon_Basic";

	public ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action EventOnReturn;

	public event Action EventOnMatchingCancel;

	public event Action EventOnPeakClashCasualChallengeButtonClick;

	public event Action EventOnPeakClashLadderChallengeButtonClick;

	public event Action EventOnPeakPlusChallengeButtonClick;

	private PeakArenaUIController()
	{
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		gameObject.GetOrAddComponent<EmptyImage>();
		m_buildTeamGuideHandObj.SetActiveSafely(p2: false);
		playerresourceUIController = GameObjectUtility.AddControllerToGameObject<PlayerCurrencyUIController>(m_goCurrencyObj);
		playerresourceUIController.InitCurrencyInfo(ShowCurrencyType.Crystal, ShowCurrencyType.OldWorldCoin2, ShowCurrencyType.RankProtect);
		SetUIListeners();
		m_mapBtn.SetActiveSafely(p2: true);
		SetButtonClickListener("m_mapBtn", OnMapClick);
		m_extraScoreBtn.AddClickListener(OnExtraScoreClick);
		m_protectStarBtn.AddClickListener(OnProtectStarClick);
	}

	private void SetUIListeners()
	{
		m_returnButton.onClick.AddListener(OnReturnButtonClick);
		m_helpButton.onClick.AddListener(OnHelpButtonClick);
		m_btnExplainHot.onClick.AddListener(OnHotButtonClick);
		m_peakClashLadderChallengeButton.onClick.AddListener(OnPeakClashLadderChallengeButtonClick);
		m_peakClashCasualChallengeButton.onClick.AddListener(OnPeakClashCasualChallengeButtonClick);
		m_peakPlusChallengeButton.onClick.AddListener(OnPeakPlusChallengeButtonClick);
		m_switchModeBtn.AddClickListener(OnSwitchModeBtnClick);
		m_matchingNowCancelButton.onClick.AddListener(OnMatchingNowCancelButtonClick);
	}

	public void UpdatePeakArena(bool p1 = false)
	{
		RefreshKOState();
		RefreshBottomActivityState();
		if (mKOState.CurrentRound > 0)
		{
			UpdatePeakPlusChallengeState(p1: true);
			UpdatePeakOldWorldChallengeState(p1: true);
			SetKnockOutState();
			if (p1)
			{
				ResetRightChallengeState(p1: true);
			}
		}
		else
		{
			UpdatePeakPlusChallengeState(p1: false);
			UpdatePeakOldWorldChallengeState(p1: false);
			SetPeakClashLadderMatchMode();
			if (p1)
			{
				ResetRightChallengeState(p1: false);
			}
		}
		UpdateRightClashLadderMatchModeState();
		SetLeftPlayerInfo();
		playerresourceUIController.UpdatePlayerResource();
		m_matchModeBtn.SetActiveSafely(PeakArenaUtils.CanMultiMatch());
		string p2 = (PeakArenaUtils.IsOldWorldFuncOpen(p1: false) ? StringTableId.StringTableId_PeakArenaOldWorldTitle.GetString() : StringTableId.StringTableId_PeakArenaPlusTitle.GetString());
		m_peakPlusFightText.SetTextSafely(p2);
	}

	private void RefreshBottomActivityState()
	{
		bool p = PeakArenaUtils.IsExtraScoreActivityValid(out var p2, out var p3);
		m_extraScoreBtn.SetActiveSafely(p3);
		m_upArrow.gameObject.SetActiveSafely(p);
		PeakArenaUtils.IsProtectStarActivityValid(out p2, out var _, out var p5);
		m_protectStarBtn.SetActiveSafely(p5);
	}

	private void ResetRightChallengeState(bool p1)
	{
		m_switchModeBtnRoot.SetActiveSafely(p1);
		if (!p1)
		{
			m_rightModeCanSwitch = false;
			m_currentXiuXianMode = true;
		}
		else
		{
			if (!m_rightModeCanSwitch || !m_currentXiuXianMode.HasValue)
			{
				m_currentXiuXianMode = false;
			}
			m_rightModeCanSwitch = true;
		}
		m_challengeModeState.SetToUIStateExtra(m_currentXiuXianMode.Value ? "Leisure" : "Rank");
	}

	private void OnSwitchModeBtnClick()
	{
		if (!m_currentXiuXianMode.HasValue)
		{
			m_currentXiuXianMode = true;
		}
		else
		{
			m_currentXiuXianMode = !m_currentXiuXianMode;
		}
		m_challengeModeState.SetToUIStateExtra(m_currentXiuXianMode.Value ? "Leisure" : "Rank");
		UpdateRightClashLadderMatchModeState();
	}

	private void SetLeftPlayerInfo()
	{
		PeakArenaPlayerInfo peakArenaPlayerInfo = PlayerContext.GamePlayer._0024CGD();
		if (peakArenaPlayerInfo == null)
		{
			Debug.LogError("Missing PeakArenaPlayerInfo");
			return;
		}
		ConfigDataPeakArenaDanInfo configDataPeakArenaDanInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(peakArenaPlayerInfo.Grade);
		if (configDataPeakArenaDanInfo == null)
		{
			Debug.LogError("Missing PeakArenaDanInfo " + peakArenaPlayerInfo.Grade);
			return;
		}
		PeakArenaUtils.AttachGradeIcon(configDataPeakArenaDanInfo.ID, m_goDanIcon.transform, p3: true);
		Text txtScoreKo = m_txtScoreKo;
		string text = (m_txtScore.text = "");
		txtScoreKo.text = text;
		bool flag = false;
		if (configDataPeakArenaDanInfo.DanGroup >= PeakArenaUITask.TopDanRank)
		{
			m_playerinfostate.SetToUIStateExtra("Peak", p2: true);
			Text txtScoreKo2 = m_txtScoreKo;
			text = (m_txtScore.text = peakArenaPlayerInfo.Score.ToString());
			txtScoreKo2.text = text;
			flag = true;
		}
		else
		{
			m_playerinfostate.SetToUIStateExtra("Normal", p2: true);
			int hot = peakArenaPlayerInfo.Hot;
			int hotScoreRange = configDataPeakArenaDanInfo.HotScoreRange;
			m_progressValorscore.value = (float)hot / (float)hotScoreRange;
			m_txtProgressValorScore.text = $"{hot}/{hotScoreRange}";
			ShowStar(peakArenaPlayerInfo.Star, configDataPeakArenaDanInfo.BaselineStar);
		}
		PeakArenaSeasonInfo peakArenaSeasonInfo = PeakArenaDataUtils.GetPeakArenaSeasonInfo();
		bool p = false;
		if (peakArenaSeasonInfo != null)
		{
			foreach (KeyValuePair<int, ConfigDataPeakArenaDanInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPeakArenaDanInfo())
			{
				if (item.Value.FirstDanRewardDropId > 0 && peakArenaSeasonInfo.ReachGradeRewardAcquired.Contains(item.Key))
				{
					p = true;
					break;
				}
			}
		}
		m_goRedMark.SetActiveSafely(p);
		int num = 10;
		int num2 = 5;
		if (peakArenaSeasonInfo != null && peakArenaSeasonInfo.RankingMatch != null)
		{
			num = peakArenaSeasonInfo.RankingMatch.Wins;
			num2 = peakArenaSeasonInfo.RankingMatch.Matches - peakArenaSeasonInfo.RankingMatch.Wins;
		}
		m_txtWinCount.text = num.ToString();
		m_txtLoseCount.text = num2.ToString();
		if (num + num2 > 0)
		{
			m_txtWinRate.text = $"{num * 100 / (num + num2)}%";
		}
		else
		{
			m_txtWinRate.text = "0%";
		}
		if (mKOState.MatchInfo != null)
		{
			m_txtScoreKo.SetActiveSafely(p2: true);
			m_goKOLeft.SetActiveSafely(p2: true);
			m_goNPGrp.SetActiveSafely(p2: false);
			if (flag)
			{
				m_goGradeTxt1.SetActiveSafely(p2: false);
				m_goGradeTxt2.SetActiveSafely(p2: false);
			}
			m_txtSeasonNum.SetTextSafely(mSeasonCfg.PlayOffSeasonNum.ToString());
			int num3 = 1;
			bool flag2 = true;
			if (mKOState.MatchInfo.IsWinner())
			{
				num3 = mKOState.MatchInfo.Round + 1;
				flag2 = PeakArenaDataUtils.GetMatchupInfoState(mKOState.MatchInfo.NextMatchupId) == ArenaKnockoutsMatchState.HasResult;
			}
			else
			{
				num3 = mKOState.MatchInfo.Round;
				flag2 = PeakArenaDataUtils.GetMatchupInfoState(mKOState.MatchInfo.MatchupId) == ArenaKnockoutsMatchState.HasResult;
			}
			m_txtSeasonGrade.SetTextSafely(PeakArenaUtils.GetKORankString(num3, flag2));
		}
		else
		{
			m_goKOLeft.SetActiveSafely(p2: false);
			m_goNPGrp.SetActiveSafely(p2: true);
			m_txtScoreKo.SetActiveSafely(p2: false);
		}
	}

	private void SetPeakClashLadderMatchMode()
	{
		m_canClashLadderMatch = false;
		m_stateBottomRoot.SetToUIStateExtra("Normal");
		PeakArenaSeasonInfo peakArenaSeasonInfo = PeakArenaDataUtils.GetPeakArenaSeasonInfo();
		if (peakArenaSeasonInfo == null)
		{
			return;
		}
		m_txtSeasonInfo.SetActiveSafely(p2: true);
		m_txtKOSeasonInfo.SetActiveSafely(p2: false);
		int peakArenaCurrentSeasonId = PeakArenaDataUtils.GetPeakArenaCurrentSeasonId();
		mSeasonCfg = ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(peakArenaCurrentSeasonId);
		if (mSeasonCfg != null)
		{
			m_goBottomRoot.SetActiveSafely(p2: true);
			if (mSeasonCfg.StartDate > PeakArenaDataUtils.GetCurrServerTime())
			{
				_ = PeakArenaDataUtils.GetCurrServerTime() - mSeasonCfg.StartDate;
				m_midUIState.SetToUIStateExtra("NotOpen");
				TimeSpan p = mSeasonCfg.StartDate - PeakArenaDataUtils.GetCurrServerTime();
				m_txtSeasonInfo.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaSeasonComingSoon), ConfigDataUtils._0024Shb(mSeasonCfg.DescStrKey), UIUtility.TimeSpanToStringJustDay(p));
			}
			else if (mSeasonCfg.FinishDate < PeakArenaDataUtils.GetCurrServerTime())
			{
				m_midUIState.SetToUIStateExtra("NotOpen");
				m_txtSeasonInfo.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaSeasonEnd);
				m_goBottomRoot.SetActiveSafely(p2: false);
			}
			else
			{
				DateTime currServerTime = PeakArenaDataUtils.GetCurrServerTime();
				DateTime dateTime = currServerTime.Date + mSeasonCfg.MatchStartHour;
				DateTime dateTime2 = currServerTime.Date + mSeasonCfg.MatchFinishHour;
				if (dateTime2 == dateTime || (dateTime2 > dateTime && currServerTime.TimeOfDay > dateTime.TimeOfDay && currServerTime.TimeOfDay < dateTime2.TimeOfDay))
				{
					m_midUIState.SetToUIStateExtra("Open");
					m_canClashLadderMatch = true;
				}
				else
				{
					m_midUIState.SetToUIStateExtra("NotOpenActivity1");
					m_txtOpenTime.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaMatchTime), dateTime.ToString("HH:mm"), dateTime2.ToString("HH:mm"));
				}
				TimeSpan p2 = mSeasonCfg.LadderFinishDate - PeakArenaDataUtils.GetCurrServerTime();
				m_txtSeasonInfo.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaSeasonRemain), ConfigDataUtils._0024Shb(mSeasonCfg.DescStrKey), UIUtility.TimeSpanToStringJustDay(p2));
				if (mSeasonCfg.LadderFinishDate < PeakArenaDataUtils.GetCurrServerTime())
				{
					if (string.IsNullOrEmpty(mSeasonCfg.PlayOff256StartTime))
					{
						m_txtSeasonInfo.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaSeasonEnd);
					}
					else
					{
						m_stateBottomRoot.SetToUIStateExtra("KnckOut");
						m_txtKOSeasonNum.SetTextSafely(mSeasonCfg.PlayOffSeasonNum.ToString());
						if (mSeasonCfg.PlayOff256StartDateTime > PeakArenaDataUtils.GetCurrServerTime())
						{
							m_txtKOSeasonInfo.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaSeasonComingSoon), ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaCommonTips_10), UIUtility.TimeSpanToStringJustDay(mSeasonCfg.PlayOff256StartDateTime - PeakArenaDataUtils.GetCurrServerTime()));
						}
						else
						{
							m_txtKOSeasonInfo.SetTextSafely(ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaKOEnd));
						}
					}
				}
			}
		}
		else
		{
			m_midUIState.SetToUIStateExtra("NotOpenActivity");
			m_txtSeasonInfo.text = "";
			m_goBottomRoot.SetActiveSafely(p2: false);
		}
		m_goPeakGetFirstRedMark.SetActiveSafely(p2: false);
		if (m_peakGetFirstWinRwd.isActiveAndEnabled)
		{
			if (peakArenaSeasonInfo.WeekFirstWinRewardStatus < 0)
			{
				m_peakGetFirstWinState.SetToUIStateExtra("Open");
			}
			else if (peakArenaSeasonInfo.WeekFirstWinRewardStatus > 0)
			{
				m_goPeakGetFirstRedMark.SetActiveSafely(p2: true);
				m_peakGetFirstWinState.SetToUIStateExtra("CanGet");
			}
			else
			{
				m_peakGetFirstWinState.SetToUIStateExtra("Normal");
			}
		}
		m_imgKoOpponent.SetActiveSafely(p2: false);
		m_btnKo.SetActiveSafely(p2: false);
		m_peakKOBtn.SetActiveSafely(p2: false);
	}

	private void UpdateRightClashLadderMatchModeState()
	{
		if (!m_currentXiuXianMode.HasValue || m_currentXiuXianMode.Value)
		{
			m_rightModeState.SetToUIStateExtra("Open");
			return;
		}
		m_canClashLadderMatch = false;
		int peakArenaCurrentSeasonId = PeakArenaDataUtils.GetPeakArenaCurrentSeasonId();
		mSeasonCfg = ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(peakArenaCurrentSeasonId);
		if (mSeasonCfg == null || mSeasonCfg.StartDate > PeakArenaDataUtils.GetCurrServerTime() || mSeasonCfg.FinishDate < PeakArenaDataUtils.GetCurrServerTime())
		{
			m_rightModeState.SetToUIStateExtra("SeasonNotStart");
			return;
		}
		DateTime currServerTime = PeakArenaDataUtils.GetCurrServerTime();
		DateTime dateTime = currServerTime.Date + mSeasonCfg.MatchStartHour;
		DateTime dateTime2 = currServerTime.Date + mSeasonCfg.MatchFinishHour;
		if (dateTime2 == dateTime || (dateTime2 > dateTime && currServerTime.TimeOfDay > dateTime.TimeOfDay && currServerTime.TimeOfDay < dateTime2.TimeOfDay))
		{
			m_rightModeState.SetToUIStateExtra("Open");
			m_canClashLadderMatch = true;
		}
		else
		{
			m_rightModeState.SetToUIStateExtra("ActivityNotOpen");
			m_activityNotOpenTip.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaMatchTime), dateTime.ToString("HH:mm"), dateTime2.ToString("HH:mm"));
		}
	}

	private void UpdatePeakPlusChallengeState(bool p1)
	{
		bool flag = PeakArenaUtils.IsOldWorldFuncOpen(p1: false);
		p1 &= PeakArenaUtils.IsPlusFuncOpen(p1: false) | flag;
		m_peakPlusShowState.SetToUIStateExtra(p1 ? "New" : "Normal", p2: true);
		if ((mSeasonCfg != null) & p1)
		{
			PeakArenaPlayerInfo peakArenaPlayerInfo = GameStaticVar.gamePlayer._0024CGD();
			int num = (flag ? mSeasonCfg.OldWorldNeedGrade : mSeasonCfg.PlusNeedGrade);
			if (peakArenaPlayerInfo.Grade < num)
			{
				ConfigDataPeakArenaDanInfo configDataPeakArenaDanInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(num);
				m_gradeConditionText.SetTextSafely(string.Format(StringTableId.StringTableId_peakPlusChallengeBlockTip.GetString(), configDataPeakArenaDanInfo?.Name ?? ""));
				m_peakPlusChallengeBlockState.SetToUIStateExtra("NoTime", p2: true);
				m_peakPlusChallengeState.SetToUIStateExtra("ActivityNotOpen");
			}
			else
			{
				DateTime currServerTime = PeakArenaDataUtils.GetCurrServerTime();
				DateTime dateTime = currServerTime.Date + mSeasonCfg.MatchStartHour;
				DateTime dateTime2 = currServerTime.Date + mSeasonCfg.MatchFinishHour;
				if (dateTime2 == dateTime || (dateTime2 > dateTime && currServerTime.TimeOfDay > dateTime.TimeOfDay && currServerTime.TimeOfDay < dateTime2.TimeOfDay))
				{
					m_peakPlusChallengeBlockState.SetActiveSafely(p2: false);
					m_peakPlusChallengeState.SetToUIStateExtra("Open");
				}
				else
				{
					m_peakPlusChallengeOpenTime.SetTextSafely(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaMatchTime), dateTime.ToString("HH:mm"), dateTime2.ToString("HH:mm")));
					m_peakPlusChallengeBlockState.SetToUIStateExtra("Time", p2: true);
					m_peakPlusChallengeState.SetToUIStateExtra("ActivityNotOpen");
				}
			}
		}
		UpdatePeakPlusAchieveBoxState();
	}

	public void UpdatePeakPlusAchieveBoxState()
	{
		m_plusAchieveBoxRedMark.SetActiveSafely(p2: false);
		MissionType p = (PeakArenaUtils.IsOldWorldFuncOpen(p1: false) ? MissionType.MissionType_PeakArenaOldWorld : MissionType.MissionType_PeakArenaPlus);
		List<ILBGamePlayerProcessingMissionBase> list = GameStaticVar.gamePlayer._0024nyD(p).ToList();
		if (list.Count == 0)
		{
			m_plusAchieveBoxState.SetToUIStateExtra("Got");
		}
		else if (list.Any((ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase) => iLBGamePlayerProcessingMissionBase._0024ije()))
		{
			m_plusAchieveBoxState.SetToUIStateExtra("CanGet");
			m_plusAchieveBoxRedMark.SetActiveSafely(p2: true);
		}
		else
		{
			m_plusAchieveBoxState.SetToUIStateExtra("Normal");
		}
	}

	private void UpdatePeakOldWorldChallengeState(bool p1)
	{
		p1 &= PeakArenaUtils.IsOldWorldFuncOpen(p1: false);
		if ((mSeasonCfg != null) & p1)
		{
			PeakArenaPlayerInfo peakArenaPlayerInfo = GameStaticVar.gamePlayer._0024CGD();
			int oldWorldNeedGrade = mSeasonCfg.OldWorldNeedGrade;
			if (peakArenaPlayerInfo.Grade < oldWorldNeedGrade)
			{
				ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(oldWorldNeedGrade);
			}
		}
		UpdatePeakOldWorldAchieveBoxState();
	}

	public void UpdatePeakOldWorldAchieveBoxState()
	{
		GameStaticVar.gamePlayer._0024nyD(MissionType.MissionType_PeakArenaOldWorld).ToList().Any((ILBGamePlayerProcessingMissionBase p1) => p1._0024ije());
	}

	public void OnReturnButtonClick()
	{
		if (EventOnReturn != null)
		{
			EventOnReturn();
		}
	}

	public void OnHelpButtonClick()
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_PeakArena);
	}

	public void OnHotButtonClick()
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_PeakArenaHot);
	}

	private void OnPeakClashCasualChallengeButtonClick()
	{
		_ = GameManager.Instance.PlayerContext;
		if (!m_currentXiuXianMode.HasValue || m_currentXiuXianMode.Value)
		{
			if (EventOnPeakClashCasualChallengeButtonClick != null)
			{
				EventOnPeakClashCasualChallengeButtonClick();
			}
		}
		else if (EventOnPeakClashLadderChallengeButtonClick != null)
		{
			EventOnPeakClashLadderChallengeButtonClick();
		}
	}

	private void OnPeakClashLadderChallengeButtonClick()
	{
		_ = GameManager.Instance.PlayerContext;
		if (m_canClashLadderMatch && EventOnPeakClashLadderChallengeButtonClick != null)
		{
			EventOnPeakClashLadderChallengeButtonClick();
		}
	}

	private void OnPeakPlusChallengeButtonClick()
	{
		if (EventOnPeakPlusChallengeButtonClick != null)
		{
			EventOnPeakPlusChallengeButtonClick();
		}
	}

	public void ShowDanChange(int p1)
	{
		_ = GameManager.Instance.ConfigDataLoader;
	}

	public void ShowMatchingFailed(int p1)
	{
		TipWindowUITask.ShowTipWindow(p1, TipWindowUITask.TipType.Normal);
	}

	public void ShowMatchingNow(bool p1, bool p2)
	{
		if (!m_isMatchingNow)
		{
			m_matchingNowUIStateController.SetToUIStateExtra("Show");
			m_isMatchingNow = true;
			m_matchingNowUpiPeiGroup.SetActiveSafely(p1);
			m_matchingQunXiongState.SetToUIStateExtra(p2 ? "Yes" : "No");
			CommonUITask.Instance.LockTeamInvite(ETeamInviteLockType.ArenaMatch);
		}
	}

	public void HideMatchingNow()
	{
		if (m_isMatchingNow)
		{
			m_matchingNowUIStateController.gameObject.SetActiveSafely(p2: false);
			m_isMatchingNow = false;
			CommonUITask.Instance.UnLockTeamInvite(ETeamInviteLockType.ArenaMatch);
		}
	}

	public void SetMatchingNowTime(TimeSpan p1)
	{
		m_matchingNowTimeText.text = $"{p1.Minutes:d2}:{p1.Seconds:d2}";
	}

	public void SetMatchingPredictTime(TimeSpan p1)
	{
		if (p1 == TimeSpan.MinValue)
		{
			m_matchingNowPredictTimeGameObject.SetActive(value: false);
			return;
		}
		m_matchingNowPredictTimeGameObject.SetActive(value: true);
		m_matchingNowPredictTimeText.text = $"{p1.Minutes:d2}:{p1.Seconds:d2}";
	}

	public bool IsMatchingNowPredictTimeActive()
	{
		return m_matchingNowPredictTimeGameObject.activeSelf;
	}

	public void OnMatchingNowCancelButtonClick()
	{
		if (m_isMatchingNow && EventOnMatchingCancel != null)
		{
			EventOnMatchingCancel();
		}
	}

	public void SetLadderWeekWinRewardStatus()
	{
	}

	public void ShowStar(int p1, int p2)
	{
		if (m_goStarRoot == null)
		{
			return;
		}
		m_starstate.SetToUIStateExtra(p2.ToString(), p2: true);
		int num = 0;
		for (int i = 0; i < m_goStarRoot.transform.childCount; i++)
		{
			Transform child = m_goStarRoot.transform.GetChild(i);
			for (int j = 0; j < child.transform.childCount; j++)
			{
				Transform child2 = child.transform.GetChild(j);
				if (child2.gameObject.activeSelf)
				{
					Transform child3 = child2.GetChild(1);
					if (!(child3 == null))
					{
						child3.SetActiveSafely(p1 > num);
						num++;
					}
				}
			}
		}
	}

	public void ShowGuideBuildTeam()
	{
		if (m_buildTeamGuideHandObj != null && !m_buildTeamGuideHandObj.activeSelf)
		{
			(m_buildTeamGuideHandObj.GetComponent<PeakArenaUITimer>() ?? m_buildTeamGuideHandObj.AddComponent<PeakArenaUITimer>()).StartHideTimer(3f);
			m_buildTeamGuideHandObj.SetActiveSafely(p2: true);
		}
	}

	public void CheckShowGuideBuildSpareTeam()
	{
		if ((bool)m_buildTeamGuideHandObj)
		{
			if (PeakArenaUtils.IsShowGuideToSpareTeam())
			{
				(m_buildTeamGuideHandObj.GetComponent<PeakArenaUITimer>() ?? m_buildTeamGuideHandObj.AddComponent<PeakArenaUITimer>()).DisableTimer();
				m_buildTeamGuideHandObj.SetActiveSafely(p2: true);
			}
			else
			{
				m_buildTeamGuideHandObj.SetActiveSafely(p2: false);
			}
		}
	}

	public static void RefreshKOState(bool p1 = false)
	{
		mKOState.CurrentRound = -1;
		mKOState.MatchInfo = null;
		mKOState.NextMatchInfo = null;
		mSeasonCfg = ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(PeakArenaDataUtils.GetPeakArenaCurrentSeasonId());
		if (mSeasonCfg == null || mSeasonCfg.LadderFinishDate >= PeakArenaDataUtils.GetCurrServerTime())
		{
			return;
		}
		List<PeakArenaPlayOffMatchupInfo> playOffMatchupInfosByRound = PeakArenaDataUtils.GetPlayOffMatchupInfosByRound(1);
		if (playOffMatchupInfosByRound == null || playOffMatchupInfosByRound.Count <= 0)
		{
			return;
		}
		kodt.Clear();
		kodt.Add(mSeasonCfg.PlayOff256StartDateTime);
		kodt.Add(mSeasonCfg.PlayOff128StartDateTime);
		kodt.Add(mSeasonCfg.PlayOff64StartDateTime);
		kodt.Add(mSeasonCfg.PlayOff32StartDateTime);
		kodt.Add(mSeasonCfg.PlayOff16StartDateTime);
		kodt.Add(mSeasonCfg.PlayOff8StartDateTime);
		kodt.Add(mSeasonCfg.PlayOff4StartDateTime);
		kodt.Add(mSeasonCfg.PlayOff2StartDateTime);
		kodt.Add(mSeasonCfg.FinishDate);
		DateTime currServerTime = PeakArenaDataUtils.GetCurrServerTime();
		int num = -1;
		for (int i = 0; i < kodt.Count; i++)
		{
			if (!(currServerTime < kodt.get_Item(i)))
			{
				continue;
			}
			num = i + 1;
			bool flag = true;
			if (num > 1)
			{
				foreach (PeakArenaPlayOffMatchupInfo item in PeakArenaDataUtils.GetPlayOffMatchupInfosByRound(num - 1))
				{
					if (PeakArenaDataUtils.GetMatchupInfoState(item.MatchupId) != ArenaKnockoutsMatchState.HasResult)
					{
						flag = false;
						break;
					}
				}
			}
			if (flag)
			{
				mKOState.CurrentRound = num;
				mKOState.StartTime = (mKOState.NextStartTime = kodt.get_Item(num - 1));
			}
			else
			{
				mKOState.CurrentRound = num - 1;
				mKOState.StartTime = kodt.get_Item(mKOState.CurrentRound - 1);
				mKOState.NextStartTime = kodt.get_Item(mKOState.CurrentRound);
			}
			break;
		}
		int num2 = mKOState.CurrentRound;
		if (num2 < 0)
		{
			if (p1)
			{
				return;
			}
			num2 = kodt.Count - 1;
		}
		for (int num3 = num2; num3 > 0; num3--)
		{
			foreach (PeakArenaPlayOffMatchupInfo item2 in PeakArenaDataUtils.GetPlayOffMatchupInfosByRound(num3))
			{
				if (item2.PlayerOnLeft != null && item2.PlayerOnLeft.UserId == GameStaticVar.playerContext.GamePlayer._0024qkD())
				{
					mKOState.MatchInfo = item2;
					mKOState.SelfReady = item2.BattleInfos.Count >= 0 && item2.BattleInfos.get_Item(0).PlayerOnLeftReady;
				}
				else if (item2.PlayerOnRight != null && item2.PlayerOnRight.UserId == GameStaticVar.playerContext.GamePlayer._0024qkD())
				{
					mKOState.MatchInfo = item2;
					mKOState.SelfReady = item2.BattleInfos.Count >= 0 && item2.BattleInfos.get_Item(0).PlayerOnRightReady;
				}
				if (mKOState.MatchInfo != null)
				{
					break;
				}
			}
			if (mKOState.MatchInfo != null)
			{
				break;
			}
		}
		mKOState.NextMatchInfo = null;
		if (p1 || mKOState.MatchInfo == null)
		{
			return;
		}
		foreach (PeakArenaPlayOffMatchupInfo item3 in PeakArenaDataUtils.GetPlayOffMatchupInfosByRound(mKOState.CurrentRound + 1))
		{
			if (item3.MatchupId == mKOState.MatchInfo.NextMatchupId)
			{
				mKOState.NextMatchInfo = item3;
				break;
			}
		}
	}

	public void LateUpdate()
	{
		if (m_refreshTimer <= 0f)
		{
			UpdateTimer();
			m_refreshTimer = PeakArenaUITask.KORefreshTime();
		}
		else
		{
			m_refreshTimer -= Time.deltaTime;
		}
	}

	public void UpdateReadyText()
	{
		string arg = UIUtility.TimeSpanToString(mKOState.StartTime + new TimeSpan(0, 0, ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaPlayOffReadyTime)) - PeakArenaDataUtils.GetCurrServerTime());
		if (m_txtKoNextTime.isActiveAndEnabled)
		{
			m_txtKoNextTime.SetTextSafely(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaKOWaitStart), arg));
		}
		if (m_txtKoWaitOpReady.isActiveAndEnabled)
		{
			m_txtKoWaitOpReady.SetTextSafely(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaKOWaitOp), arg));
		}
	}

	public void UpdateNextRoundText(DateTime p1)
	{
		if (m_txtKoNextRound.isActiveAndEnabled)
		{
			string arg = UIUtility.TimeSpanToString(p1 - PeakArenaDataUtils.GetCurrServerTime());
			m_txtKoNextRound.SetTextSafely(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaKONextRound), arg));
		}
	}

	public void UpdateTimer()
	{
		if (mKOState.CurrentRound > 0 && !mKOState.IsKOEnd())
		{
			PlayerContext.SendPeakArenaPlayOffInfoGetReq();
			if (!mKOState.IsRoundStart(PeakArenaDataUtils.GetCurrServerTime()))
			{
				string arg = UIUtility.TimeSpanToString(mKOState.StartTime - PeakArenaDataUtils.GetCurrServerTime());
				m_txtKOSeasonInfo.SetTextSafely(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaKORound), PeakArenaUtils.MakeKORoundRaceString(mKOState.CurrentRound), arg));
				UpdateNextRoundText(mKOState.StartTime);
			}
			else if (mKOState.IsParticpant())
			{
				switch (PeakArenaDataUtils.GetMatchupInfoState(mKOState.MatchInfo.MatchupId))
				{
				case ArenaKnockoutsMatchState.NotStarted:
				case ArenaKnockoutsMatchState.Fighting:
					if (m_txtKoNextRound.isActiveAndEnabled)
					{
						SetKnockOutState();
					}
					UpdateReadyText();
					break;
				case ArenaKnockoutsMatchState.HasResult:
					UpdateNextRoundText(mKOState.NextStartTime);
					break;
				}
			}
			else if (m_txtKoNextRound.isActiveAndEnabled)
			{
				SetKnockOutState();
			}
		}
		if (mKOState.CurrentRound > 0 && mSeasonCfg != null && DateTime.TryParse(mSeasonCfg.SeasonFinishTime, out var result) && result > GameStaticVar.playerContext.GetCurrServerTime())
		{
			string arg2 = UIUtility.TimeSpanToString(result - GameStaticVar.playerContext.GetCurrServerTime());
			m_plusEndTimeTip.SetTextSafely(string.Format(StringTableId.StringTableId_PeakArenaPVPPlusEndTimeTip.GetString(), arg2));
			m_plusEndTimeTipGroup.SetActiveSafely(p2: true);
		}
		else
		{
			m_plusEndTimeTipGroup.SetActiveSafely(p2: false);
		}
	}

	public void SetKnockOutState()
	{
		m_stateBottomRoot.SetToUIStateExtra("KnckOut");
		m_goPeakGetFirstRedMark.SetActiveSafely(p2: false);
		if (mSeasonCfg == null)
		{
			return;
		}
		m_FightBtnBG.SetActiveSafely(p2: true);
		m_goEmptyKoTip.SetActiveSafely(p2: false);
		if (mKOState.IsParticpant() && !mKOState.IsKOEnd())
		{
			switch (PeakArenaDataUtils.GetMatchupInfoState(mKOState.MatchInfo.MatchupId))
			{
			case ArenaKnockoutsMatchState.NotStarted:
			case ArenaKnockoutsMatchState.Fighting:
				SetReadyState();
				break;
			case ArenaKnockoutsMatchState.HasResult:
				if (mKOState.MatchInfo.IsWinner())
				{
					SetPromotionState();
				}
				else
				{
					SetAudienceState();
				}
				break;
			}
		}
		else
		{
			SetAudienceState();
		}
		m_txtKOSeasonNum.SetTextSafely(mSeasonCfg.PlayOffSeasonNum.ToString());
		if (mKOState.IsKOEnd())
		{
			m_txtKOSeasonInfo.SetTextSafely(ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaKOEnd));
		}
		else if (!mKOState.IsRoundStart(PeakArenaDataUtils.GetCurrServerTime()))
		{
			string arg = UIUtility.TimeSpanToString(mKOState.StartTime - PeakArenaDataUtils.GetCurrServerTime());
			m_txtKOSeasonInfo.SetTextSafely(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaKORound), PeakArenaUtils.MakeKORoundRaceString(mKOState.CurrentRound), arg));
		}
		else
		{
			m_txtKOSeasonInfo.SetTextSafely(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaKOProcessing), PeakArenaUtils.MakeKORoundRaceString(mKOState.CurrentRound)));
		}
	}

	public void SetReadyState()
	{
		bool selfReady = mKOState.SelfReady;
		if (mKOState.IsRoundStart(PeakArenaDataUtils.GetCurrServerTime()))
		{
			if (selfReady)
			{
				m_midUIState.SetToUIStateExtra("KnockOutWaitEnemy");
			}
			else
			{
				m_midUIState.SetToUIStateExtra("KnockOutNotReady");
				m_txtKoNextTime.SetActiveSafely(p2: true);
			}
			m_txtKoNextRound.SetActiveSafely(p2: false);
			UpdateReadyText();
		}
		else
		{
			m_midUIState.SetToUIStateExtra("KnockOutEmpty");
			m_txtKoNextTime.SetActiveSafely(p2: false);
			m_goEmptyKoTip.SetActiveSafely(p2: false);
			UpdateNextRoundText(mKOState.StartTime);
		}
		SetOppPropByMatch(mKOState.MatchInfo, p2: false);
	}

	public void SetOppPropByMatch(PeakArenaPlayOffMatchupInfo p1, bool p2)
	{
		Debug.Log("SetOppPropByMatch:" + p2);
		string opponent = p1.GetOpponent(PlayerContext.GamePlayer._0024qkD());
		SetOppProp(opponent, p2);
	}

	public void SetPromotionState()
	{
		m_midUIState.SetToUIStateExtra("KnockOutEmpty");
		Debug.Log("SetPromotionState");
		m_goEmptyKoTip.SetActiveSafely(p2: false);
		if (mKOState.NextMatchInfo != null)
		{
			SetOppPropByMatch(mKOState.NextMatchInfo, p2: true);
		}
		else
		{
			SetOppProp(null, p2: true);
		}
		UpdateNextRoundText(mKOState.NextStartTime);
	}

	public void SetAudienceState()
	{
		m_midUIState.SetToUIStateExtra("KnockOutEmpty");
		Debug.Log("SetAudienceState");
		SetOppProp(null);
		if (mKOState.IsKOEnd() || mKOState.IsRoundStart(PeakArenaDataUtils.GetCurrServerTime()))
		{
			m_txtKoNextRound.SetActiveSafely(p2: false);
			m_FightBtnBG.SetActiveSafely(p2: false);
		}
		else
		{
			UpdateNextRoundText(mKOState.StartTime);
		}
	}

	public void SetOppProp(string p1, bool p2 = false)
	{
		if (p1 == null)
		{
			m_txtKoNextOp.SetActiveSafely(p2: false);
			m_txtKoOpName.SetActiveSafely(p2: false);
			m_imgKoOpponent.SetActiveSafely(p2: false);
			m_txtKoOpNameTitle.SetActiveSafely(p2: false);
			m_txtKoOpNameTitleNext.SetActiveSafely(p2: false);
			m_txtKoOpNameBK.SetActiveSafely(p2: false);
			return;
		}
		string text = "OppName";
		long num = 0L;
		UserSummary userSummary = PlayerContext.GamePlayer._0024oZd(p1);
		if (userSummary != null)
		{
			text = userSummary.Name;
			num = userSummary.HeadIcon;
			m_txtKoNextOp.SetActiveSafely(p2: false);
			m_txtKoOpName.SetActiveSafely(p2: true);
			m_txtKoOpName.SetTextSafely(text);
			m_imgKoOpponent.SetActiveSafely(p2: true);
			m_imgKoOpponent.SetSpriteSafely(AssetUtility.GetSprite(UIUtility.GetHeadIconNameByHeadIcon(num, userSummary.BattleShowIcon)));
			m_txtKoOpNameTitle.SetActiveSafely(!p2);
			m_txtKoOpNameTitleNext.SetActiveSafely(p2);
			m_txtKoOpNameBK.SetActiveSafely(p2: true);
		}
		else
		{
			m_txtKoNextOp.SetActiveSafely(p2: true);
			m_txtKoOpName.SetActiveSafely(p2: false);
			m_imgKoOpponent.SetActiveSafely(p2: true);
			m_imgKoOpponent.SetSpriteSafely(AssetUtility.GetSprite(s_strPathImgOppDef));
			m_txtKoOpNameTitle.SetActiveSafely(p2: false);
			m_txtKoOpNameTitleNext.SetActiveSafely(p2: false);
			m_txtKoOpNameBK.SetActiveSafely(p2: false);
		}
	}

	public void RefreshRankProtectionUIOnEnter(bool p1)
	{
		if (PeakArenaUtils.IsProtectStarActivityValid(out var p2, out var p3, out var _))
		{
			m_rankProtectionState.SetToUIStateExtra("EveryDay", p2: true);
			m_rankProtectionToggle.isOn = true;
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = p2._0024Fke();
			ConfigDataPeakArenaProtectStarActivityInfo configDataPeakArenaProtectStarActivityInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaProtectStarActivityInfo(configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1);
			m_rankProtectionTicketValueText.SetTextSafely($"{p3}/{configDataPeakArenaProtectStarActivityInfo.ProtectCountDaily}");
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataPeakArenaProtectStarActivityInfo.ProtectItemID);
			m_protectTicketIcon.SetSpriteSafely(AssetUtility.GetSprite(configDataItemInfo.ItemIcon));
			return;
		}
		m_rankProtectionState.SetToUIStateExtra("JiFen", p2: true);
		ConfigDataItemInfo configDataItemInfo2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(ConfigDataLoader.Instance.GetConfigDataConfigableConst(595).Value);
		m_protectTicketIcon.SetSpriteSafely(AssetUtility.GetSprite(configDataItemInfo2.ItemIcon));
		m_rankProtectionToggle.enabled = true;
		RefreshRankProtectionTicketNum();
		if (p1)
		{
			ReSetRankProtectionToggle();
		}
	}

	public void RefreshRedPointOnEnter()
	{
		GameStaticVar.gamePlayer._0024yAe(out var p, out List<int> p2, out p2, out p2);
		bool flag = HasBrokenEquipSeparatorCharacter(PeakArenaUtils.GetPeakArenaEquipSeparatorType(p1: false), p);
		if (!flag && PeakArenaUtils.IsOldWorldFuncOpen(p1: false, p2: true))
		{
			EquipSeparatorType peakArenaEquipSeparatorType = PeakArenaUtils.GetPeakArenaEquipSeparatorType(p1: true);
			if (GameStaticVar.gamePlayer._0024HWd(peakArenaEquipSeparatorType))
			{
				GameStaticVar.gamePlayer._0024zAe(out var p3);
				flag = HasBrokenEquipSeparatorCharacter(peakArenaEquipSeparatorType, p3);
			}
		}
		m_buildTeamRedMark.SetActiveSafely(flag);
	}

	private static bool HasBrokenEquipSeparatorCharacter(EquipSeparatorType p1, IEnumerable<int> p2)
	{
		if (p2 == null)
		{
			return false;
		}
		foreach (int item in p2)
		{
			if (GameStaticVar.gamePlayer._0024sWd(p1, item, out var _, out var _, out var _))
			{
				return true;
			}
		}
		return false;
	}

	public void RefreshRankProtectionTicketNum()
	{
		m_rankProtectionTicketValueText.text = Mathf.Max(0, GameStaticVar.gamePlayer._0024FYD()).ToString();
	}

	public void ReSetRankProtectionToggle()
	{
		m_rankProtectionToggle.isOn = false;
	}

	private void OnMapClick(UIControllerBase p1)
	{
		PeakArenaMapsUITask.StartTask();
	}

	private void OnExtraScoreClick()
	{
		PeakArenaUtils.IsExtraScoreActivityValid(out var p, out var p2);
		if (p2)
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = p._0024Fke();
			ConfigDataPeakArenaExtraScoreActivityInfo configDataPeakArenaExtraScoreActivityInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaExtraScoreActivityInfo(p._0024Fke().OperationalActivityParms.get_Item(0).P1);
			ConfigDataPeakArenaDanInfo configDataPeakArenaDanInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(configDataPeakArenaExtraScoreActivityInfo.MaxGrade);
			MessageTipBoxUITask.StartUITask(p2: string.Format(StringTableId.StringTableId_TopArenaExtraScoreMessageBoxContent.GetString(), configDataPeakArenaDanInfo.Name, configDataPeakArenaDanInfo.ActivityHotScore), p1: configDataOperationalActivityInfo.Title, p3: p._0024hke());
		}
	}

	private void OnProtectStarClick()
	{
		PeakArenaUtils.IsProtectStarActivityValid(out var p, out var _, out var p3);
		if (p3)
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = p._0024Fke();
			ConfigDataPeakArenaProtectStarActivityInfo configDataPeakArenaProtectStarActivityInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaProtectStarActivityInfo(p._0024Fke().OperationalActivityParms.get_Item(0).P1);
			MessageTipBoxUITask.StartUITask(p2: string.Format(arg0: ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(configDataPeakArenaProtectStarActivityInfo.MaxGrade).Name, format: StringTableId.StringTableId_TopArenaProtectLevelMessageBoxContent.GetString()), p1: configDataOperationalActivityInfo.Title, p3: p._0024hke());
		}
	}

	public static void ClearConfigDataCacheForGM()
	{
		mKOState = new KOState();
		mSeasonCfg = null;
		m_currentXiuXianMode = null;
	}
}
