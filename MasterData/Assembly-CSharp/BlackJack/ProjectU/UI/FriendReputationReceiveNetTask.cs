using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class FriendReputationReceiveNetTask : NetWorkTaskBase
{
	private string m_targetUserId;

	public FriendReputationReceiveNetTask(string _1)
	{
		m_targetUserId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnFriendRecvReputationAck += OnFriendReputationReceiveAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnFriendRecvReputationAck -= OnFriendReputationReceiveAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendFriendRecvReputationReq(m_targetUserId);
	}

	protected void OnFriendReputationReceiveAck(int _1, string _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
