using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class ClimbTowerBuyTreasureCardReqNetTask : NetWorkTaskBase
{
	public int m_towerId { get; private set; }

	public int m_eventId { get; private set; }

	public int m_storeItemId { get; private set; }

	public ClimbTowerBuyTreasureCardReqNetTask(int _1, int _1, int _1)
		: base(10f, true, false)
	{
		m_towerId = _1;
		m_eventId = _1;
		m_storeItemId = _1;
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

	private void OnClimbTowerBuyTreasureCardAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
