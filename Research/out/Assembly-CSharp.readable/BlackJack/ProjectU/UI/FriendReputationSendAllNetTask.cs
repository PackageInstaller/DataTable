using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class FriendReputationSendAllNetTask : NetWorkTaskBase
{
	public int Added { get; private set; }

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnFriendAllGiveReputationAck += OnFriendReputationSendAllAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnFriendAllGiveReputationAck -= OnFriendReputationSendAllAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendFriendAllGiveReputationReq();
	}

	protected void OnFriendReputationSendAllAck(int p1, int p2)
	{
		Result = p1;
		Added = p2;
		OnTransactionComplete();
	}
}
