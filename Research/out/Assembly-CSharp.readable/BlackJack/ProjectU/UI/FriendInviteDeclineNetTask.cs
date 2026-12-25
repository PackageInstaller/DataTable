using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class FriendInviteDeclineNetTask : NetWorkTaskBase
{
	private List<string> m_userIDList;

	public FriendInviteDeclineNetTask(List<string> p1)
	{
		m_userIDList = new List<string>(p1);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnFriendInviteDeclineAck += OnFriendInviteDeclineAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnFriendInviteDeclineAck -= OnFriendInviteDeclineAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendFriendDeclineReq(m_userIDList);
	}

	protected void OnFriendInviteDeclineAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
