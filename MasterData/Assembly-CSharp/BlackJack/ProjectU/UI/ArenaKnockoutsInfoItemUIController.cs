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

	public void Init(ArenaKnockoutRoundType _1, int _1)
	{
		m_roundType = _1;
		m_seasonId = _1;
		startDateTemplate = m_dateText.text;
		m_arenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(_1);
		m_playerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
	}

	public void UpdateInfo()
	{
		int num = 0;
		int num2 = 0;
		string text = null;
		string text2 = null;
		string text3 = null;
		string text4 = null;
		switch (m_roundType)
		{
		case ArenaKnockoutRoundType.Round256To128:
			num = m_arenaSeasonInfo.PlayOff256StartDateTime.Month;
			num2 = m_arenaSeasonInfo.PlayOff256StartDateTime.Day;
			text = m_arenaSeasonInfo.PlayOff256StartDateTime.ToString("HH:mm");
			text2 = $"S{ArenaKnockoutsHelper.GetSeasonShowId(m_seasonId).ToString()}-{string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_PeakArenaKORace), 256.ToString(), 128.ToString())}";
			text3 = ArenaKnockoutsHelper.GetCompetitionTypeDes(m_arenaSeasonInfo.PlayOff256BattlesNumber);
			text4 = GetUIState(m_arenaSeasonInfo.PlayOff256StartDateTime);
			break;
		case ArenaKnockoutRoundType.Round128To64:
			num = m_arenaSeasonInfo.PlayOff128StartDateTime.Month;
			num2 = m_arenaSeasonInfo.PlayOff128StartDateTime.Day;
			text = m_arenaSeasonInfo.PlayOff128StartDateTime.ToString("HH:mm");
			text2 = $"S{ArenaKnockoutsHelper.GetSeasonShowId(m_seasonId).ToString()}-{string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_PeakArenaKORace), 128.ToString(), 64.ToString())}";
			text3 = ArenaKnockoutsHelper.GetCompetitionTypeDes(m_arenaSeasonInfo.PlayOff128BattlesNumber);
			text4 = GetUIState(m_arenaSeasonInfo.PlayOff128StartDateTime);
			break;
		case ArenaKnockoutRoundType.Round64To32:
			num = m_arenaSeasonInfo.PlayOff64StartDateTime.Month;
			num2 = m_arenaSeasonInfo.PlayOff64StartDateTime.Day;
			text = m_arenaSeasonInfo.PlayOff64StartDateTime.ToString("HH:mm");
			text2 = $"S{ArenaKnockoutsHelper.GetSeasonShowId(m_seasonId).ToString()}-{string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_PeakArenaKORace), 64.ToString(), 32.ToString())}";
			text3 = ArenaKnockoutsHelper.GetCompetitionTypeDes(m_arenaSeasonInfo.PlayOff64BattlesNumber);
			text4 = GetUIState(m_arenaSeasonInfo.PlayOff64StartDateTime);
			break;
		case ArenaKnockoutRoundType.Round32To16:
			num = m_arenaSeasonInfo.PlayOff32StartDateTime.Month;
			num2 = m_arenaSeasonInfo.PlayOff32StartDateTime.Day;
			text = m_arenaSeasonInfo.PlayOff32StartDateTime.ToString("HH:mm");
			text2 = $"S{ArenaKnockoutsHelper.GetSeasonShowId(m_seasonId).ToString()}-{string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_PeakArenaKORace), 32.ToString(), 16.ToString())}";
			text3 = ArenaKnockoutsHelper.GetCompetitionTypeDes(m_arenaSeasonInfo.PlayOff32BattlesNumber);
			text4 = GetUIState(m_arenaSeasonInfo.PlayOff32StartDateTime);
			break;
		case ArenaKnockoutRoundType.Round16To8:
			num = m_arenaSeasonInfo.PlayOff16StartDateTime.Month;
			num2 = m_arenaSeasonInfo.PlayOff16StartDateTime.Day;
			text = m_arenaSeasonInfo.PlayOff16StartDateTime.ToString("HH:mm");
			text2 = $"S{ArenaKnockoutsHelper.GetSeasonShowId(m_seasonId).ToString()}-{string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_PeakArenaKORace), 16.ToString(), 8.ToString())}";
			text3 = ArenaKnockoutsHelper.GetCompetitionTypeDes(m_arenaSeasonInfo.PlayOff16BattlesNumber);
			text4 = GetUIState(m_arenaSeasonInfo.PlayOff16StartDateTime);
			break;
		case ArenaKnockoutRoundType.Round8To4:
			num = m_arenaSeasonInfo.PlayOff8StartDateTime.Month;
			num2 = m_arenaSeasonInfo.PlayOff8StartDateTime.Day;
			text = m_arenaSeasonInfo.PlayOff8StartDateTime.ToString("HH:mm");
			text2 = $"S{ArenaKnockoutsHelper.GetSeasonShowId(m_seasonId).ToString()}-{string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_PeakArenaKORace), 8.ToString(), 4.ToString())}";
			text3 = ArenaKnockoutsHelper.GetCompetitionTypeDes(m_arenaSeasonInfo.PlayOff8BattlesNumber);
			text4 = GetUIState(m_arenaSeasonInfo.PlayOff8StartDateTime);
			break;
		case ArenaKnockoutRoundType.Round4To2:
			num = m_arenaSeasonInfo.PlayOff4StartDateTime.Month;
			num2 = m_arenaSeasonInfo.PlayOff4StartDateTime.Day;
			text = m_arenaSeasonInfo.PlayOff4StartDateTime.ToString("HH:mm");
			text2 = $"S{ArenaKnockoutsHelper.GetSeasonShowId(m_seasonId).ToString()}-{ConfigDataUtils._0024nGb(StringTableId.StringTableId_PeakArenaPlayOff4)}";
			text3 = ArenaKnockoutsHelper.GetCompetitionTypeDes(m_arenaSeasonInfo.PlayOff4BattlesNumber);
			text4 = GetUIState(m_arenaSeasonInfo.PlayOff4StartDateTime);
			break;
		case ArenaKnockoutRoundType.Round2To1:
			num = m_arenaSeasonInfo.PlayOff2StartDateTime.Month;
			num2 = m_arenaSeasonInfo.PlayOff2StartDateTime.Day;
			text = m_arenaSeasonInfo.PlayOff2StartDateTime.ToString("HH:mm");
			text2 = $"S{ArenaKnockoutsHelper.GetSeasonShowId(m_seasonId).ToString()}-{ConfigDataUtils._0024nGb(StringTableId.StringTableId_PeakArenaPlayOff2)}";
			text3 = ArenaKnockoutsHelper.GetCompetitionTypeDes(m_arenaSeasonInfo.PlayOff2BattlesNumber);
			text4 = GetUIState(m_arenaSeasonInfo.PlayOff2StartDateTime);
			break;
		}
		SetItemInfo(num, num2, text, text2, text3, text4);
	}

	private void SetItemInfo(int _1, int _1, string _1, string _1, string _1, string _1)
	{
		m_dateText.text = string.Format(startDateTemplate, _1.ToString(), _1.ToString());
		m_timeText.text = _1;
		m_competitionText.text = _1;
		m_knockoutText.text = _1;
		m_uiStateController.SetToUIStateExtra(_1);
	}

	private string GetUIState(DateTime _1)
	{
		if (m_playerContext.GetCurrServerTime() < _1)
		{
			if (m_playerContext.GetCurrServerTime().DayOfYear != _1.DayOfYear)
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
