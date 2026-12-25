using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class PlayerUnblockNetTask : NetWorkTaskBase
{
	private string m_userID;

	public PlayerUnblockNetTask(string p1)
	{
		m_userID = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPlayerUnblockAck += OnPlayerUnblockAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPlayerUnblockAck -= OnPlayerUnblockAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendPlayerUnblockReq(m_userID);
	}

	protected void OnPlayerUnblockAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
