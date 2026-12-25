using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class ClimbTowerQuitTowerGameReqNetTask : NetWorkTaskBase
{
	public int m_towerId { get; private set; }

	public ClimbTowerQuitTowerGameReqNetTask(int p1)
		: base(10f, p2: true, p3: false)
	{
		m_towerId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnClimbTowerQuitTowerGameAck += OnClimbTowerQuitTowerGameAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnClimbTowerQuitTowerGameAck -= OnClimbTowerQuitTowerGameAck;
		}
		base.UnregisterNetworkEvent();
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			flag |= projectUPlayerContext.SendClimbTowerQuitTowerGameReq(m_towerId);
		}
		return flag;
	}

	private void OnClimbTowerQuitTowerGameAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
