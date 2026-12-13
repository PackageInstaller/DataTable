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
		if (GameStaticVar.gamePlayer._0024oyD())
		{
			TeamInfoGetNetTask teamInfoGetNetTask = new TeamInfoGetNetTask();
			teamInfoGetNetTask.EventOnStop += delegate
			{
				Debug.Log("重新获取队伍" + GameStaticVar.gamePlayer._0024jCD());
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
