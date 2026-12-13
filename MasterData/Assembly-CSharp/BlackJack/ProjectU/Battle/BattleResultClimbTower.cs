using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultClimbTower : BattleResultLocal
{
	protected int m_towerId;

	protected int m_eventId;

	protected int m_sectionId;

	protected override int sectionId => m_eventId;

	protected override void OnInit()
	{
		m_sectionId = GameStaticVar.gamePlayer._0024Gfd(0);
		GameStaticVar.gamePlayer._0024Gfd(1);
		m_towerId = GameStaticVar.gamePlayer._0024Gfd(2);
		m_eventId = GameStaticVar.gamePlayer._0024Gfd(3);
	}

	protected override bool IsLevelCompleted()
	{
		return true;
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		return new ClimbCompletedEventReqOnBattleEventNetTask(m_towerId, m_eventId, m_record);
	}

	protected override bool SendStartBattleNetTask()
	{
		ClimbTowerBattleStartReqNetTask climbTowerBattleStartReqNetTask = new ClimbTowerBattleStartReqNetTask(m_towerId, m_eventId);
		climbTowerBattleStartReqNetTask.EventOnStop += OnNetTaskEnd;
		climbTowerBattleStartReqNetTask.Start();
		return true;
	}

	protected void OnNetTaskEnd(Task _1)
	{
		ClimbTowerBattleStartReqNetTask climbTowerBattleStartReqNetTask = _1 as ClimbTowerBattleStartReqNetTask;
		HandleRestartBattleNetTask(climbTowerBattleStartReqNetTask.IsNetworkError, climbTowerBattleStartReqNetTask.Result);
	}

	protected override void CollectBattleEndStepParam()
	{
		m_battleEndStepParamMap.Add("towerId", m_towerId);
	}
}
