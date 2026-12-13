using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultHalloween : BattleResultLocal
{
	protected int m_levelId;

	protected override int sectionId => m_levelId;

	protected override void OnInit()
	{
		m_levelId = GameStaticVar.gamePlayer._0024IJd(0);
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		return new DreamSealBattleNetTask(m_levelId, m_record);
	}

	protected override bool SendStartBattleNetTask()
	{
		HalloweenBattleStartNetTask halloweenBattleStartNetTask = new HalloweenBattleStartNetTask(m_levelId);
		halloweenBattleStartNetTask.EventOnStop += OnNetTaskEnd;
		halloweenBattleStartNetTask.Start();
		return true;
	}

	protected virtual void OnNetTaskEnd(Task _1)
	{
		HalloweenBattleStartNetTask halloweenBattleStartNetTask = _1 as HalloweenBattleStartNetTask;
		HandleRestartBattleNetTask(halloweenBattleStartNetTask.IsNetworkError, halloweenBattleStartNetTask.Result);
	}
}
