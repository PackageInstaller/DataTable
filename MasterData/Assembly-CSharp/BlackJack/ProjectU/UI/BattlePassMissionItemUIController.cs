using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class BattlePassMissionItemUIController : MissionItemUIController
{
	protected override void FillProgressInfo(float _1, float _1, bool _1, bool _1)
	{
		base.FillProgressInfo(_1, _1, _1, _1);
		if (_1 && m_missionInfo.MissionType != MissionType.MissionType_BattlePass)
		{
			int totalWeeklyExp = BattlePassUtil.GetTotalWeeklyExp();
			int num = ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_BattlePassMaxExpPerWeek);
			if (totalWeeklyExp >= num)
			{
				m_getRewardButtonUIState.SetToUIStateExtra("Grey", true);
			}
		}
	}
}
