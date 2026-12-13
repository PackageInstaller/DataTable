using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class ClimbTowerRefreshTreasureCardDropReqNetTask : NetWorkTaskBase
{
	public int m_towerId { get; private set; }

	public int m_eventId { get; private set; }

	public ClimbTowerRefreshTreasureCardDropReqNetTask(int _1, int _1)
		: base(10f, true, false)
	{
		m_towerId = _1;
		m_eventId = _1;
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

	private void OnClimbTowerReviveCharacterAck(int _1, int _1, ClimbTowerEventInfo _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
