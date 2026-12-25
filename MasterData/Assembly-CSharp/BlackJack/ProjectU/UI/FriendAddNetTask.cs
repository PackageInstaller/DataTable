using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class FriendAddNetTask : NetWorkTaskBase
{
	private List<string> m_userIDList;

	public FriendAddNetTask(List<string> p1)
	{
		m_userIDList = new List<string>(p1);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnFriendInviteAck += OnFriendAddAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnFriendInviteAck -= OnFriendAddAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendFriendInivteReq(m_userIDList);
	}

	protected void OnFriendAddAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}

	public List<string> GetUserIdLIst()
	{
		return m_userIDList;
	}
}
