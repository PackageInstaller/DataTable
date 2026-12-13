using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class GetFriendSocialRelationNetTask : NetWorkTaskBase
{
	private FriendSocialRelationFlag m_friendSocialRelationFlag;

	public GetFriendSocialRelationNetTask(FriendSocialRelationFlag _1 = FriendSocialRelationFlag.All)
	{
		m_friendSocialRelationFlag = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnFriendGetSocialRelationAck += OnFriendGetSocialRelationAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnFriendGetSocialRelationAck -= OnFriendGetSocialRelationAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendGetSocialRelationReq(m_friendSocialRelationFlag);
	}

	private void OnFriendGetSocialRelationAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
