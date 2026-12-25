using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class ClimbTowerBuyTreasureCardReqNetTask : NetWorkTaskBase
{
	public int m_towerId { get; private set; }

	public int m_eventId { get; private set; }

	public int m_storeItemId { get; private set; }

	public ClimbTowerBuyTreasureCardReqNetTask(int p1, int p2, int p3)
		: base(10f, p2: true, p3: false)
	{
		m_towerId = p1;
		m_eventId = p2;
		m_storeItemId = p3;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnClimbTowerBuyTreasureCardAck += OnClimbTowerBuyTreasureCardAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnClimbTowerBuyTreasureCardAck -= OnClimbTowerBuyTreasureCardAck;
		}
		base.UnregisterNetworkEvent();
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			flag |= projectUPlayerContext.SendClimbTowerBuyTreasureCardReq(m_towerId, m_eventId, m_storeItemId);
		}
		return flag;
	}

	private void OnClimbTowerBuyTreasureCardAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
