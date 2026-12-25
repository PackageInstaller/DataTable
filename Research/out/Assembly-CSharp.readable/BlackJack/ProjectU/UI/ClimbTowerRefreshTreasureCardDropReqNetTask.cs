using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class ClimbTowerRefreshTreasureCardDropReqNetTask : NetWorkTaskBase
{
	public int m_towerId { get; private set; }

	public int m_eventId { get; private set; }

	public ClimbTowerRefreshTreasureCardDropReqNetTask(int p1, int p2)
		: base(10f, p2: true, p3: false)
	{
		m_towerId = p1;
		m_eventId = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnClimbTowerRefreshTreasureCardDropAck += OnClimbTowerReviveCharacterAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnClimbTowerRefreshTreasureCardDropAck -= OnClimbTowerReviveCharacterAck;
		}
		base.UnregisterNetworkEvent();
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			flag |= projectUPlayerContext.SendClimbTowerRefreshTreasureCardDropReq(m_towerId, m_eventId);
		}
		return flag;
	}

	private void OnClimbTowerReviveCharacterAck(int p1, int p2, ClimbTowerEventInfo p3)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
