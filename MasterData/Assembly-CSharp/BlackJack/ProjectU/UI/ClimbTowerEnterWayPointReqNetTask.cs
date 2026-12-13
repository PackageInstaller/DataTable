using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class ClimbTowerEnterWayPointReqNetTask : NetWorkTaskBase
{
	public int m_towerId { get; private set; }

	public int m_waypointId { get; private set; }

	public ClimbTowerEnterWayPointReqNetTask(int _1, int _1)
		: base(10f, true, false)
	{
		m_towerId = _1;
		m_waypointId = _1;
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

	private void OnClimbTowerEnterWayPointAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
