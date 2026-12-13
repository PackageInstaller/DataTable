using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleScoreRankingItemUIController : UIControllerBase
{
	private GuildBattleEntityGroupInfo.EntitySummary m_guildInfo;

	private List<GameObject> m_starList = new List<GameObject>();

	[AutoBind("./RankIconGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rankNumStateCtrl;

	[AutoBind("./SwitchState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_bgStateCtrl;

	[AutoBind("./ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_distanceStateCtrl;

	[AutoBind("./RankIconGroup/OtherRankText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rankNumText;

	[AutoBind("./NameGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./ItemGroup/IconGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreText;

	[AutoBind("./ItemGroup/ValueText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_distanceText;

	[AutoBind("./ItemGroup/Icon1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_distanceButton;

	public event Action<UserSummary> EventOnShowPlayerSummaryButtonClick;

	public void Init()
	{
		m_distanceButton.onClick.AddListener(OnDistanceIconClick);
	}

	public void UpdateItem(int _1, List<GuildBattleEntityGroupInfo.EntitySummary> _1)
	{
		m_guildInfo = _1.get_Item(_1);
		bool flag = m_guildInfo.Score == 0 && m_guildInfo.ReachDestinationTime == DateTime.MaxValue;
		m_bgStateCtrl.SetToUIStateExtra((_1 % 2 == 0) ? "White" : "Normal");
		string text = (flag ? "Other" : (_1 switch
		{
			2 => "Third", 
			1 => "Second", 
			0 => "First", 
			_ => "Other", 
		}));
		m_rankNumStateCtrl.SetToUIStateExtra(text);
		m_rankNumText.text = ((!flag) ? (_1 + 1).ToString() : ConfigDataUtils._0024KGb(StringTableId.StringTableId_None));
		m_nameText.text = m_guildInfo.GuildInfo.GuildName;
		m_scoreText.text = m_guildInfo.Score.ToString();
		m_distanceStateCtrl.SetToUIStateExtra((m_guildInfo.ReachDestinationTime == DateTime.MaxValue) ? "Value" : "Reached");
		m_distanceText.text = $"+{GetBalanceAddDistance(_1, m_guildInfo.Score)}";
	}

	private void OnShowPlayerSummaryButtonClick()
	{
		if (m_guildInfo == null || (m_guildInfo != null && m_guildInfo.IsRobot))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_GuildBattleRobotGuildTip);
		}
		else if (EventOnShowPlayerSummaryButtonClick != null)
		{
			EventOnShowPlayerSummaryButtonClick(m_guildInfo.GuildInfo.Chairman);
		}
	}

	private int GetBalanceAddDistance(List<GuildBattleEntityGroupInfo.EntitySummary> _1, int _1)
	{
		int num = 0;
		foreach (GuildBattleEntityGroupInfo.EntitySummary item in _1)
		{
			if (item.GuildId == m_guildInfo.GuildId)
			{
				break;
			}
			if (item.ReachDestinationTime == DateTime.MaxValue)
			{
				num++;
			}
		}
		ConfigDataGuildBattleBalanceInfo configDataGuildBattleBalanceInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattleBalanceInfo(num + 1);
		if (configDataGuildBattleBalanceInfo == null || _1 <= 0)
		{
			return 0;
		}
		return configDataGuildBattleBalanceInfo.BattleBalanceAddDistance;
	}

	private void OnDistanceIconClick()
	{
		GuildBattleUtil.ShowDistanceDesc(m_distanceButton.gameObject);
	}
}
