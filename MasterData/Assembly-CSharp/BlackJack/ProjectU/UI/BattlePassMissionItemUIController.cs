using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class BattlePassMissionItemUIController : MissionItemUIController
{
	protected override void FillProgressInfo(float p1, float p2, bool p3, bool p4)
	{
		base.FillProgressInfo(p1, p2, p3, p4);
		if (p3 && m_missionInfo.MissionType != MissionType.MissionType_BattlePass)
		{
			int totalWeeklyExp = BattlePassUtil.GetTotalWeeklyExp();
			int num = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_BattlePassMaxExpPerWeek);
			if (totalWeeklyExp >= num)
			{
				m_getRewardButtonUIState.SetToUIStateExtra("Grey", p2: true);
			}
		}
	}
}
