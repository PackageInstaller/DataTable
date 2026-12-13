using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleMainUIController : UIControllerBase
{
	private GuildBattleEntityGroupInfo.EntitySummary m_myEntity;

	private List<IGuildBattleBalanceUnit> m_entityLst;

	private List<GuildExpeditionTeamInfo> m_tmpTeamList;

	private int m_endGroupClickCount;

	public GuildBattleMainChatScrollUIController m_chatScrollUICtrl;

	public GuildBattleMainDynamicUIController m_dynamicUICtrl;

	public GuildBattleMainTeamGroupUIController m_teamUICtrl;

	public GuildBattleMainBattleGroupsUIController m_battleGroupCtrl;

	public GuildBattleMainStageTimerUIController m_timeUICtrl;

	[AutoBind("./Detail/TopRoot/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	[AutoBind("./Detail/TopRoot/PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainBtn;

	[AutoBind("./Detail/TopRoot/StateGroup/NoRegisteredGroup/ApplyButton1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_applyBtn;

	[AutoBind("./Detail/TopRoot/StateGroup/RegistedGroup/ApplyButton1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_applyBtn1;

	[AutoBind("./Detail/TopRoot/StateGroup/RegistedGroup/RegistedText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_applyTxt;

	[AutoBind("./Detail/TopRoot/StateGroup/FightStage/RightFrame/RankGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rankBtn;

	[AutoBind("./Detail/TopRoot/StateGroup/FightStage/RightFrame/RankGroup/RankText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rankTxt;

	[AutoBind("./Detail/TopRoot/StateGroup/FightStage/LeftFrame/CurrencyGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreTxt;

	[AutoBind("./Detail/TopRoot/StateGroup/FightStage/LeftFrame/CurrencyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_scoreBtn;

	[AutoBind("./Detail/TopRoot/StateGroup/TextGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_battleTitleTxt;

	[AutoBind("./Detail/TopRoot/StateGroup/TextGroup/PreparationText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_prepareTitleTxt;

	[AutoBind("./Detail/DownRoot/ReseearchButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_researchBtn;

	[AutoBind("./Detail/DownRoot/FeedButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_reportBtn;

	[AutoBind("./Detail/DownRoot/ChatPanel/ChatBtn", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_chatBtn;

	[AutoBind("./Detail/FogGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_fogUIState;

	[AutoBind("./Detail/MidRoot/Viewport/Content/TheEndGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_endBtn;

	[AutoBind("./Detail/MidRoot/Viewport/Content/TheEndGroup/IconFrame", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_flagBtn;

	[AutoBind("./Detail/BossTargetNoticButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_targetBtn;

	[AutoBind("./Detail/TopRoot/StateGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/DownRoot/ChatPanel", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_chatPanel;

	[AutoBind("./Detail/DownRoot/FeedButton", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_feedPanel;

	[AutoBind("./Detail/RighttPersonPanel", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_teamPanel;

	[AutoBind("./Detail/MidRoot", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_battleGroup;

	[AutoBind("./Detail/TopRoot/GMText/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_gmText;

	[AutoBind("./Detail/AttackOrderButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_attackInstructionBtn;

	[AutoBind("./Detail/AttackOrderButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_attackInstructionRedMark;

	public event Action<GuildExpeditionTeamInfo, bool, int> EventOnTeamIconClick;

	public event Action<bool, GuildBattleStage, int> EventOnGuildItemClick;

	public event Action<int, string> EventOnNPCItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_timeUICtrl = m_stateCtrl.gameObject.AddComponent<GuildBattleMainStageTimerUIController>();
		m_chatScrollUICtrl = m_chatPanel.gameObject.AddComponent<GuildBattleMainChatScrollUIController>();
		m_dynamicUICtrl = m_feedPanel.gameObject.AddComponent<GuildBattleMainDynamicUIController>();
		m_teamUICtrl = m_teamPanel.gameObject.AddComponent<GuildBattleMainTeamGroupUIController>();
		m_teamUICtrl.Init(new List<Transform>
		{
			m_teamPanel.Find("ButtonGroup/PresetTeamButton1"),
			m_teamPanel.Find("ButtonGroup/PresetTeamButton2"),
			m_teamPanel.Find("ButtonGroup/PresetTeamButton3")
		});
		m_teamUICtrl.EventOnTeamIconClick += OnTeamIconClick;
		m_battleGroupCtrl = m_battleGroup.gameObject.AddComponent<GuildBattleMainBattleGroupsUIController>();
		m_battleGroupCtrl.EventOnGuildItemClick += OnGuildItemClickCb;
		m_battleGroupCtrl.EventOnNPCItemClick += OnNPCItemClickCb;
		SetButtonClickListener("m_endBtn", OnEndGroupClickCb);
		SetButtonClickListener("m_scoreBtn", OnScoreBtnClickCb);
		SetButtonClickListener("m_targetBtn", OnTargetBtnClickCb);
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void PipelineStart()
	{
		UpdateFog();
		UpdateTopStage();
		UpdateBattleGroupStage();
		UpdateView();
	}

	public void UpdateView()
	{
		UpdateTeamStage();
		UpdateApplyInfo();
		m_battleGroupCtrl.UpdateGuildDefendStates();
	}

	public void UpdateGuildPositons(bool _1)
	{
		m_battleGroupCtrl.UpdateGuildPositons(_1);
	}

	public void GuildPositionAnimating(Action _1)
	{
		m_battleGroupCtrl.GuildPositionAnimating(_1);
	}

	public void UpdatePVEItems()
	{
		m_battleGroupCtrl.SetPVEItems();
	}

	private void Update()
	{
		bool flag = GuildBattleMainUIUtil.isInvalidStage() || GuildBattleMainUIUtil.isMatch();
		bool flag2 = m_battleGroup.horizontalNormalizedPosition > 0.85f;
		m_targetBtn.SetActiveSafely(!flag && !flag2);
	}

	private void UpdateFog()
	{
		bool flag = GuildBattleMainUIUtil.isInvalidStage() || GuildBattleMainUIUtil.isMatch();
		m_fogUIState.SetToUIStateExtra(flag ? "In" : "Out", false, false);
	}

	private void UpdateApplyInfo()
	{
		DateTime maxValue = DateTime.MaxValue;
		DateTime minValue = DateTime.MinValue;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		string empty = string.Empty;
		if (projectUPlayerContext == null)
		{
			return;
		}
		if (projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null)
		{
			projectUPlayerContext.GamePlayer._0024HSd();
		}
		ConfigDataGuildBattleInfo guildBattleConfig = GuildBattleMainUIUtil.GetGuildBattleConfig();
		GuildBattleStage stage = GuildBattleMainUIUtil.GetStage();
		if (GuildBattleMainUIUtil.isInvalidStage())
		{
			if (GuildBattleMainUIUtil.IsApply())
			{
				m_stateCtrl.SetToUIStateExtra("Registed");
				maxValue = projectUPlayerContext?.GetCurrServerTime() ?? maxValue;
				minValue = GuildBattleMainUIUtil.GetNextSeasonStartTime();
				empty = ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildBattleNextGuildHint);
				m_timeUICtrl.UpdateTimer(maxValue, minValue, empty);
				m_applyTxt.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildBattleMainStageApply);
			}
			else
			{
				m_stateCtrl.SetToUIStateExtra("NoRegister");
				m_timeUICtrl.CancelTimer();
			}
		}
		if (null != m_gmText && guildBattleConfig != null && GuildBattleMainUIUtil.m_showDebugInfo == 1)
		{
			m_gmText.text = "服务器工会战ID:" + GuildBattleMainUIUtil.GetSeverSeasonId() + "\nstart:" + guildBattleConfig.StartTime.ToString("yyyy.MM.dd.HH.mm.ss") + "\n阶段：" + stage;
		}
		if (null != m_gmText)
		{
			m_gmText.transform.parent.SetActiveSafely(GuildBattleMainUIUtil.m_showDebugInfo == 1);
		}
		bool flag = GuildBattleMainUIUtil.isAfterMatch() && !GuildBattleMainUIUtil.isBattleFinish() && GuildUIUtil.IsMeChairOrVice();
		m_attackInstructionBtn.SetActiveSafely(flag);
		m_attackInstructionRedMark.SetActiveSafely(GuildBattleMainUIUtil.isBattle() && GuildBattleMainUIUtil.GetLastInstructionSeasonId() != GuildBattleMainUIUtil.GetSeasonId());
	}

	public void UpdateTopStage()
	{
		GuildBattleStage stage = GuildBattleMainUIUtil.GetStage();
		DateTime dateTime = DateTime.MaxValue;
		DateTime dateTime2 = DateTime.MinValue;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null)
		{
			projectUPlayerContext.GamePlayer._0024HSd();
		}
		ConfigDataGuildBattleInfo guildBattleConfig = GuildBattleMainUIUtil.GetGuildBattleConfig();
		string text = string.Empty;
		string text2 = string.Empty;
		if (GuildBattleMainUIUtil.isMatch())
		{
			m_stateCtrl.SetToUIStateExtra("Registed");
			dateTime = guildBattleConfig?.StartTime ?? dateTime;
			dateTime2 = guildBattleConfig?.DeployStartTime ?? dateTime2;
			text2 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildBattleNextGuildHint);
			m_applyTxt.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildBattleMainStageMatch);
		}
		else if (GuildBattleMainUIUtil.isDeploy())
		{
			m_stateCtrl.SetToUIStateExtra("Preparation");
			dateTime = guildBattleConfig?.DeployStartTime ?? dateTime;
			dateTime2 = guildBattleConfig?.DeployFinishTime ?? dateTime2;
			text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_DefendSettingStage);
		}
		else if (GuildBattleMainUIUtil.isDeployFinish())
		{
			m_stateCtrl.SetToUIStateExtra("Preparation");
			dateTime = guildBattleConfig?.DeployFinishTime ?? dateTime;
			dateTime2 = guildBattleConfig?.Battle1StartTime ?? dateTime2;
			text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildBattleMiddleBalance);
		}
		else if (GuildBattleMainUIUtil.isBattle())
		{
			m_stateCtrl.SetToUIStateExtra("FightStage");
			switch (stage)
			{
			case GuildBattleStage.Battle_1:
				dateTime = guildBattleConfig?.Battle1StartTime ?? dateTime;
				dateTime2 = guildBattleConfig?.Battle2StartTime ?? dateTime2;
				text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildBattleBattle), UIUtility.GetSingleChineseNumber(1));
				break;
			case GuildBattleStage.Battle_2:
				dateTime = guildBattleConfig?.Battle2StartTime ?? dateTime;
				dateTime2 = guildBattleConfig?.Battle3StartTime ?? dateTime2;
				text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildBattleBattle), UIUtility.GetSingleChineseNumber(2));
				break;
			case GuildBattleStage.Battle_3:
				dateTime = guildBattleConfig?.Battle3StartTime ?? dateTime;
				dateTime2 = guildBattleConfig?.Battle4StartTime ?? dateTime2;
				text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildBattleBattle), UIUtility.GetSingleChineseNumber(3));
				break;
			case GuildBattleStage.Battle_4:
				dateTime = guildBattleConfig?.Battle4StartTime ?? dateTime;
				dateTime2 = guildBattleConfig?.BalanceStartTime ?? dateTime2;
				text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildBattleBattle), UIUtility.GetSingleChineseNumber(4));
				break;
			}
		}
		else if (GuildBattleMainUIUtil.isBattleFinish())
		{
			m_stateCtrl.SetToUIStateExtra("FightStage");
			dateTime = guildBattleConfig?.BalanceStartTime ?? dateTime;
			dateTime2 = guildBattleConfig?.FinishTime ?? dateTime2;
			text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildBattleBalance);
		}
		if (dateTime2 != DateTime.MinValue)
		{
			m_timeUICtrl.StartTimer(dateTime, dateTime2, text2);
		}
		if (!string.IsNullOrEmpty(text))
		{
			if (null != m_prepareTitleTxt)
			{
				m_prepareTitleTxt.text = text;
			}
			if (null != m_battleTitleTxt)
			{
				m_battleTitleTxt.text = text;
			}
		}
		bool flag = GuildBattleMainUIUtil.isInvalidStage() || GuildBattleMainUIUtil.isMatch();
		int num = (flag ? null : projectUPlayerContext.GamePlayer._0024HSd().GetGuildBattleEntityDynamicInfo())?.ScoreInfo.Score ?? 0;
		m_rankTxt.text = ((flag || num <= 0) ? ConfigDataUtils._0024KGb(StringTableId.StringTableId_None) : MyRank().ToString());
		m_scoreTxt.text = num.ToString();
	}

	private void UpdateTeamStage()
	{
		if (m_tmpTeamList == null)
		{
			m_tmpTeamList = new List<GuildExpeditionTeamInfo>();
		}
		GuildBattleMainUIUtil.UpdateTeamInfoList(m_tmpTeamList);
		m_teamUICtrl.UpdateView(m_tmpTeamList, GuildBattleMainUIUtil.GetTeamMaxNum());
	}

	private void UpdateBattleGroupStage()
	{
		GuildBattleStage stage = GuildBattleMainUIUtil.GetStage();
		m_battleGroupCtrl.UpdateView(stage);
	}

	private void OnTeamIconClick(GuildExpeditionTeamInfo _1, bool _1, int _1)
	{
		if (EventOnTeamIconClick != null)
		{
			EventOnTeamIconClick(_1, _1, _1);
		}
	}

	private void OnGuildItemClickCb(bool _1, GuildBattleStage _1, int _1)
	{
		if (EventOnGuildItemClick != null)
		{
			EventOnGuildItemClick(_1, _1, _1);
		}
	}

	private void OnNPCItemClickCb(int _1, string _1)
	{
		if (EventOnNPCItemClick != null)
		{
			EventOnNPCItemClick(_1, _1);
		}
	}

	private void OnEndGroupClickCb(UIControllerBase _1)
	{
		m_endGroupClickCount++;
		CommonUIStateController commonUIStateController = ((null != m_endBtn) ? m_endBtn.GetComponent<CommonUIStateController>() : null);
		if (null != commonUIStateController)
		{
			if (m_endGroupClickCount < 7)
			{
				commonUIStateController.SetToUIStateExtra("OnClick");
				return;
			}
			m_endGroupClickCount = 0;
			commonUIStateController.SetToUIStateExtra("OnClick7");
		}
	}

	private void OnScoreBtnClickCb(UIControllerBase _1)
	{
		GuildBattleUtil.ShowScoreItemDesc(m_scoreTxt.gameObject);
	}

	private void OnTargetBtnClickCb(UIControllerBase _1)
	{
		if (m_battleGroup.horizontalNormalizedPosition < 0.95f)
		{
			m_battleGroup.horizontalNormalizedPosition = 1f;
		}
	}

	private int MyRank()
	{
		if (!GuildBattleMainUIUtil.IsInGuild(_1: false))
		{
			return 0;
		}
		if (m_myEntity == null)
		{
			m_myEntity = new GuildBattleEntityGroupInfo.EntitySummary();
		}
		if (m_entityLst == null)
		{
			m_entityLst = new List<IGuildBattleBalanceUnit>();
		}
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		GuildBattleEntityStaticInfo guildBattleEntityStaticInfo = projectUPlayerContext.GamePlayer._0024HSd().GetGuildBattleEntityStaticInfo();
		GuildBattleEntityDynamicInfo guildBattleEntityDynamicInfo = projectUPlayerContext.GamePlayer._0024HSd().GetGuildBattleEntityDynamicInfo();
		m_myEntity.GuildInfo = guildBattleEntityStaticInfo.BasicInfo.GuildInfo;
		m_myEntity.GradeScore = guildBattleEntityStaticInfo.BasicInfo.GradeScore;
		m_myEntity.Score = guildBattleEntityDynamicInfo.ScoreInfo.Score;
		m_myEntity.Distance = guildBattleEntityDynamicInfo.ScoreInfo.Distance;
		m_myEntity.LastScoreUpdateTime = guildBattleEntityDynamicInfo.ScoreInfo.LastScoreUpdateTime;
		m_myEntity.ReachDestinationTime = guildBattleEntityDynamicInfo.ScoreInfo.ReachDestinationTime;
		m_myEntity.SeasonTotalScore = guildBattleEntityDynamicInfo.ScoreInfo.SeasonTotalScore;
		m_entityLst.Clear();
		m_entityLst.Add(m_myEntity);
		for (int i = 0; i < projectUPlayerContext.GamePlayer._0024HSd().GetGuildBattleEntityDynamicInfo().GroupInfo.ClientEntityList.Count; i++)
		{
			m_entityLst.Add(projectUPlayerContext.GamePlayer._0024HSd().GetGuildBattleEntityDynamicInfo().GroupInfo.ClientEntityList.get_Item(i));
		}
		GuildBattleHelper._0024UIb(m_entityLst);
		return m_entityLst.IndexOf(m_myEntity) + 1;
	}
}
