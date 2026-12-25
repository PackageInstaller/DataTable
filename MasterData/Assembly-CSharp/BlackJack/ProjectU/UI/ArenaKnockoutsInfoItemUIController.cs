using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ArenaKnockoutsInfoItemUIController : UIControllerBase
{
	public int m_seasonId;

	public ArenaKnockoutRoundType m_roundType;

	public ConfigDataPeakArenaSeasonInfo m_arenaSeasonInfo;

	public ProjectUPlayerContext m_playerContext;

	public string startDateTemplate;

	[AutoBind("./DateText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_dateText;

	[AutoBind("./TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeText;

	[AutoBind("./CompetitionText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_competitionText;

	[AutoBind("./KnockoutText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_knockoutText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiStateController;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void Init(ArenaKnockoutRoundType p1, int p2)
	{
		m_roundType = p1;
		m_seasonId = p2;
		startDateTemplate = m_dateText.text;
		m_arenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(p2);
		m_playerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
	}

	public void UpdateInfo()
	{
		int p = 0;
		int p2 = 0;
		string p3 = null;
		string p4 = null;
		string p5 = null;
		string p6 = null;
		switch (m_roundType)
		{
		case ArenaKnockoutRoundType.Round256To128:
			p = m_arenaSeasonInfo.PlayOff256StartDateTime.Month;
			p2 = m_arenaSeasonInfo.PlayOff256StartDateTime.Day;
			p3 = m_arenaSeasonInfo.PlayOff256StartDateTime.ToString("HH:mm");
			p4 = $"S{ArenaKnockoutsHelper.GetSeasonShowId(m_seasonId).ToString()}-{string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaKORace), 256.ToString(), 128.ToString())}";
			p5 = ArenaKnockoutsHelper.GetCompetitionTypeDes(m_arenaSeasonInfo.PlayOff256BattlesNumber);
			p6 = GetUIState(m_arenaSeasonInfo.PlayOff256StartDateTime);
			break;
		case ArenaKnockoutRoundType.Round128To64:
			p = m_arenaSeasonInfo.PlayOff128StartDateTime.Month;
			p2 = m_arenaSeasonInfo.PlayOff128StartDateTime.Day;
			p3 = m_arenaSeasonInfo.PlayOff128StartDateTime.ToString("HH:mm");
			p4 = $"S{ArenaKnockoutsHelper.GetSeasonShowId(m_seasonId).ToString()}-{string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaKORace), 128.ToString(), 64.ToString())}";
			p5 = ArenaKnockoutsHelper.GetCompetitionTypeDes(m_arenaSeasonInfo.PlayOff128BattlesNumber);
			p6 = GetUIState(m_arenaSeasonInfo.PlayOff128StartDateTime);
			break;
		case ArenaKnockoutRoundType.Round64To32:
			p = m_arenaSeasonInfo.PlayOff64StartDateTime.Month;
			p2 = m_arenaSeasonInfo.PlayOff64StartDateTime.Day;
			p3 = m_arenaSeasonInfo.PlayOff64StartDateTime.ToString("HH:mm");
			p4 = $"S{ArenaKnockoutsHelper.GetSeasonShowId(m_seasonId).ToString()}-{string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaKORace), 64.ToString(), 32.ToString())}";
			p5 = ArenaKnockoutsHelper.GetCompetitionTypeDes(m_arenaSeasonInfo.PlayOff64BattlesNumber);
			p6 = GetUIState(m_arenaSeasonInfo.PlayOff64StartDateTime);
			break;
		case ArenaKnockoutRoundType.Round32To16:
			p = m_arenaSeasonInfo.PlayOff32StartDateTime.Month;
			p2 = m_arenaSeasonInfo.PlayOff32StartDateTime.Day;
			p3 = m_arenaSeasonInfo.PlayOff32StartDateTime.ToString("HH:mm");
			p4 = $"S{ArenaKnockoutsHelper.GetSeasonShowId(m_seasonId).ToString()}-{string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaKORace), 32.ToString(), 16.ToString())}";
			p5 = ArenaKnockoutsHelper.GetCompetitionTypeDes(m_arenaSeasonInfo.PlayOff32BattlesNumber);
			p6 = GetUIState(m_arenaSeasonInfo.PlayOff32StartDateTime);
			break;
		case ArenaKnockoutRoundType.Round16To8:
			p = m_arenaSeasonInfo.PlayOff16StartDateTime.Month;
			p2 = m_arenaSeasonInfo.PlayOff16StartDateTime.Day;
			p3 = m_arenaSeasonInfo.PlayOff16StartDateTime.ToString("HH:mm");
			p4 = $"S{ArenaKnockoutsHelper.GetSeasonShowId(m_seasonId).ToString()}-{string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaKORace), 16.ToString(), 8.ToString())}";
			p5 = ArenaKnockoutsHelper.GetCompetitionTypeDes(m_arenaSeasonInfo.PlayOff16BattlesNumber);
			p6 = GetUIState(m_arenaSeasonInfo.PlayOff16StartDateTime);
			break;
		case ArenaKnockoutRoundType.Round8To4:
			p = m_arenaSeasonInfo.PlayOff8StartDateTime.Month;
			p2 = m_arenaSeasonInfo.PlayOff8StartDateTime.Day;
			p3 = m_arenaSeasonInfo.PlayOff8StartDateTime.ToString("HH:mm");
			p4 = $"S{ArenaKnockoutsHelper.GetSeasonShowId(m_seasonId).ToString()}-{string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaKORace), 8.ToString(), 4.ToString())}";
			p5 = ArenaKnockoutsHelper.GetCompetitionTypeDes(m_arenaSeasonInfo.PlayOff8BattlesNumber);
			p6 = GetUIState(m_arenaSeasonInfo.PlayOff8StartDateTime);
			break;
		case ArenaKnockoutRoundType.Round4To2:
			p = m_arenaSeasonInfo.PlayOff4StartDateTime.Month;
			p2 = m_arenaSeasonInfo.PlayOff4StartDateTime.Day;
			p3 = m_arenaSeasonInfo.PlayOff4StartDateTime.ToString("HH:mm");
			p4 = $"S{ArenaKnockoutsHelper.GetSeasonShowId(m_seasonId).ToString()}-{ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaPlayOff4)}";
			p5 = ArenaKnockoutsHelper.GetCompetitionTypeDes(m_arenaSeasonInfo.PlayOff4BattlesNumber);
			p6 = GetUIState(m_arenaSeasonInfo.PlayOff4StartDateTime);
			break;
		case ArenaKnockoutRoundType.Round2To1:
			p = m_arenaSeasonInfo.PlayOff2StartDateTime.Month;
			p2 = m_arenaSeasonInfo.PlayOff2StartDateTime.Day;
			p3 = m_arenaSeasonInfo.PlayOff2StartDateTime.ToString("HH:mm");
			p4 = $"S{ArenaKnockoutsHelper.GetSeasonShowId(m_seasonId).ToString()}-{ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaPlayOff2)}";
			p5 = ArenaKnockoutsHelper.GetCompetitionTypeDes(m_arenaSeasonInfo.PlayOff2BattlesNumber);
			p6 = GetUIState(m_arenaSeasonInfo.PlayOff2StartDateTime);
			break;
		}
		SetItemInfo(p, p2, p3, p4, p5, p6);
	}

	private void SetItemInfo(int p1, int p2, string p3, string p4, string p5, string p6)
	{
		m_dateText.text = string.Format(startDateTemplate, p1.ToString(), p2.ToString());
		m_timeText.text = p3;
		m_competitionText.text = p4;
		m_knockoutText.text = p5;
		m_uiStateController.SetToUIStateExtra(p6);
	}

	private string GetUIState(DateTime p1)
	{
		if (m_playerContext.GetCurrServerTime() < p1)
		{
			if (m_playerContext.GetCurrServerTime().DayOfYear != p1.DayOfYear)
			{
				return "Normal";
			}
			return "AboutStart";
		}
		if (!ArenaKnockoutsHelper.CheckArenaRoundFinish((int)(m_roundType + 1)))
		{
			return "GoingOn";
		}
		return "Pass";
	}
}
