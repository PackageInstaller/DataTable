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

	protected void OnFriendReputationSendAllAck(int _1, int _1)
	{
		Result = _1;
		Added = _1;
		OnTransactionComplete();
	}
}
