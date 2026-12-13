using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultWayPoint : BattleResultLocal
{
	protected int m_wayPointId;

	protected int m_eventId;

	protected override int sectionId => m_eventId;

	protected override bool IsLevelCompleted()
	{
		return GameStaticVar.gamePlayer._0024LrD(m_eventId);
	}

	protected override void OnInit()
	{
		m_wayPointId = GameStaticVar.gamePlayer._0024Gfd(0);
		m_eventId = GameStaticVar.gamePlayer._0024Gfd(1);
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		bool flag = Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.UseWorldRiftTicket;
		return new WayPointEventBattleFinishedNetTask(m_wayPointId, m_eventId, m_record, flag);
	}

	protected override void CollectBattleEndStepParam()
	{
		m_battleEndStepParamMap.Add("WayPointId", m_wayPointId);
		m_battleEndStepParamMap.Add("WayPointEventId", m_eventId);
		m_battleEndStepParamMap.Add("WayPointEventWinBefore", m_collection.isWinBefore);
	}

	protected override bool SendStartBattleNetTask()
	{
		WayPointEventStartNetTask wayPointEventStartNetTask = new WayPointEventStartNetTask(m_wayPointId, m_eventId);
		wayPointEventStartNetTask.EventOnStop += OnNetTaskEnd;
		wayPointEventStartNetTask.Start();
		return true;
	}

	protected virtual void OnNetTaskEnd(Task _1)
	{
		WayPointEventStartNetTask wayPointEventStartNetTask = _1 as WayPointEventStartNetTask;
		HandleRestartBattleNetTask(wayPointEventStartNetTask.IsNetworkError, wayPointEventStartNetTask.Result);
	}
}
