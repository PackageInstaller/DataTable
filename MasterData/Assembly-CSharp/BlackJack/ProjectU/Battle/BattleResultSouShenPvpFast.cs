using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultSouShenPvpFast : BattleResultMultiPlayer
{
	protected override void OnStartHandleResult()
	{
		if (m_record.m_isGiveUp && TeamUtility.IsFriendTeamType(m_record.m_winTeam.GetValueOrDefault()))
		{
			MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_ArenaReportTip_AttackerEscape), base.OnStartHandleResult);
		}
		else
		{
			base.OnStartHandleResult();
		}
	}
}
