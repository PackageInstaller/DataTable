using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class PlayerBlockNetTask : NetWorkTaskBase
{
	private string m_userID;

	public PlayerBlockNetTask(string p1)
	{
		m_userID = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPlayerBlockAck += OnPlayerBlockAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPlayerBlockAck -= OnPlayerBlockAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendPlayerBlockReq(m_userID);
	}

	protected void OnPlayerBlockAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
