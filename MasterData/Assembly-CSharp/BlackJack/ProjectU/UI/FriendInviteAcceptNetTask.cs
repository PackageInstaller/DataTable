using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class FriendInviteAcceptNetTask : NetWorkTaskBase
{
	private List<string> m_userIDList;

	public UserSummary FailedUser { get; private set; }

	public FriendInviteAcceptNetTask(List<string> _1)
	{
		m_userIDList = new List<string>(_1);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnFriendInviteAcceptAck += OnFriendInviteAcceptAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnFriendInviteAcceptAck -= OnFriendInviteAcceptAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendFriendAcceptReq(m_userIDList);
	}

	protected void OnFriendInviteAcceptAck(int _1, UserSummary _1)
	{
		Result = _1;
		FailedUser = _1;
		OnTransactionComplete();
	}
}
