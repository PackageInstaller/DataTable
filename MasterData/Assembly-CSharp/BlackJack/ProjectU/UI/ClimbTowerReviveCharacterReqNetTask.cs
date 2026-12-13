using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class ClimbTowerReviveCharacterReqNetTask : NetWorkTaskBase
{
	public int m_towerId { get; private set; }

	public int m_charId { get; private set; }

	public ClimbTowerReviveCharacterReqNetTask(int _1)
		: base(10f, true, false)
	{
		m_towerId = _1;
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

	private void OnClimbTowerReviveCharacterAck(int _1, int _1)
	{
		Result = _1;
		m_charId = _1;
		OnTransactionComplete();
	}
}
