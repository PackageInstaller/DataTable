using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class FriendDeleteNetTask : NetWorkTaskBase
{
	private string m_userID;

	public FriendDeleteNetTask(string _1)
	{
		m_userID = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnFriendDeleteAck += OnFriendDeleteAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnFriendDeleteAck -= OnFriendDeleteAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendFriendDeleteReq(m_userID);
	}

	protected void OnFriendDeleteAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
