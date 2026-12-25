using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class ClimbTowerReviveCharacterReqNetTask : NetWorkTaskBase
{
	public int m_towerId { get; private set; }

	public int m_charId { get; private set; }

	public ClimbTowerReviveCharacterReqNetTask(int p1)
		: base(10f, p2: true, p3: false)
	{
		m_towerId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnClimbTowerReviveCharacterAck += OnClimbTowerReviveCharacterAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnClimbTowerReviveCharacterAck -= OnClimbTowerReviveCharacterAck;
		}
		base.UnregisterNetworkEvent();
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			flag |= projectUPlayerContext.SendClimbTowerReviveCharacterReq(m_towerId);
		}
		return flag;
	}

	private void OnClimbTowerReviveCharacterAck(int p1, int p2)
	{
		Result = p1;
		m_charId = p2;
		OnTransactionComplete();
	}
}
