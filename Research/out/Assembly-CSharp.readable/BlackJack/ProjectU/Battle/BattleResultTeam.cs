using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultTeam : BattleResultMultiPlayer
{
	protected override void CollectBattleEndStepParam()
	{
		m_battleEndStepParamMap.Add("isTeam", true);
	}

	protected override void OnHandleReturn()
	{
		if (GameStaticVar.gamePlayer._0024qzD())
		{
			TeamInfoGetNetTask teamInfoGetNetTask = new TeamInfoGetNetTask();
			teamInfoGetNetTask.EventOnStop += (Task p1) =>
			{
				Debug.Log("重新获取队伍" + GameStaticVar.gamePlayer._0024lDD());
				base.OnHandleReturn();
			};
			teamInfoGetNetTask.Start();
		}
		else
		{
			base.OnHandleReturn();
		}
	}
}
