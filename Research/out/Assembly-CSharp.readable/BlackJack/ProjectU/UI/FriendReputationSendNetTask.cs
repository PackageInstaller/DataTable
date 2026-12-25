using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class FriendReputationSendNetTask : NetWorkTaskBase
{
	private string m_targetUserId;

	public int Added { get; private set; }

	public FriendReputationSendNetTask(string p1)
	{
		m_targetUserId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnFriendGiveReputationAck += OnFriendReputationSendAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnFriendGiveReputationAck -= OnFriendReputationSendAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendFriendGiveReputationReq(m_targetUserId);
	}

	protected void OnFriendReputationSendAck(int p1, int p2)
	{
		Result = p1;
		Added = p2;
		OnTransactionComplete();
	}
}
