using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class ClimbTowerEnterWayPointReqNetTask : NetWorkTaskBase
{
	public int m_towerId { get; private set; }

	public int m_waypointId { get; private set; }

	public ClimbTowerEnterWayPointReqNetTask(int p1, int p2)
		: base(10f, p2: true, p3: false)
	{
		m_towerId = p1;
		m_waypointId = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnClimbTowerEnterWayPointAck += OnClimbTowerEnterWayPointAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnClimbTowerEnterWayPointAck -= OnClimbTowerEnterWayPointAck;
		}
		base.UnregisterNetworkEvent();
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			flag |= projectUPlayerContext.SendClimbTowerEnterWayPointReq(m_towerId, m_waypointId);
		}
		return flag;
	}

	private void OnClimbTowerEnterWayPointAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
