using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class FriendReputationReceiveAllNetTask : NetWorkTaskBase
{
	public string[] RecvList { get; private set; }

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnFriendAllRecvReputationAck += OnFriendReputationReceiveAllAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnFriendAllRecvReputationAck -= OnFriendReputationReceiveAllAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendFriendAllRecvReputationReq();
	}

	protected void OnFriendReputationReceiveAllAck(int p1, List<string> p2)
	{
		Result = p1;
		RecvList = p2.ToArray();
		OnTransactionComplete();
	}
}
