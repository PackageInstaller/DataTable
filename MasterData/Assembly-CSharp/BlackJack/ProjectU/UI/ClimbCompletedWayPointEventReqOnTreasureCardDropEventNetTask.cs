using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class ClimbCompletedWayPointEventReqOnTreasureCardDropEventNetTask : NetWorkTaskBase
{
	public int m_towerId { get; private set; }

	public int m_eventId { get; private set; }

	public ClimbTowerCompletedWayPointEventResult m_eventResult { get; private set; }

	public ClimbTowerTreasureCardDropEventParam m_eventParam { get; private set; }

	public ClimbCompletedWayPointEventReqOnTreasureCardDropEventNetTask(int _1, int _1, ClimbTowerTreasureCardDropEventParam _1)
	{
		m_towerId = _1;
		m_eventId = _1;
		m_eventParam = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnClimbTowerCompletedWayPointEventAck += OnClimbTowerCompletedWayPointEventAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnClimbTowerCompletedWayPointEventAck -= OnClimbTowerCompletedWayPointEventAck;
		}
		base.UnregisterNetworkEvent();
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			flag |= projectUPlayerContext.SendClimbTowerCompletedWayPointEventReqOnTreasureCardDropEvent(m_towerId, m_eventId, m_eventParam);
		}
		return flag;
	}

	private void OnClimbTowerCompletedWayPointEventAck(int _1, ClimbTowerCompletedWayPointEventResult _1)
	{
		Result = _1;
		m_eventResult = _1;
		OnTransactionComplete();
	}
}
