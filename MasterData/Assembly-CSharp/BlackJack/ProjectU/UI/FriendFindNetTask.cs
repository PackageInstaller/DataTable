using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class FriendFindNetTask : NetWorkTaskBase
{
	private int m_bornChannelID;

	private string m_partialName;

	public FriendFindNetTask(int _1, string _1)
	{
		m_bornChannelID = _1;
		m_partialName = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnFriendFindAck += OnFriendFindAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnFriendFindAck -= OnFriendFindAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendPlayerFindReq(m_bornChannelID, m_partialName);
	}

	protected void OnFriendFindAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
