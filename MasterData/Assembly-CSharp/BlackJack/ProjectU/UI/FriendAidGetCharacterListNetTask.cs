using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class FriendAidGetCharacterListNetTask : NetWorkTaskBase
{
	private bool m_isRefresh;

	public FriendAidGetCharacterListNetTask(bool _1)
	{
		m_isRefresh = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnFriendAidGetCharacterListAck += OnFriendAidGetCharacterListAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnFriendAidGetCharacterListAck -= OnFriendAidGetCharacterListAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendFriendAidGetCharacterListReq(m_isRefresh);
	}

	private void OnFriendAidGetCharacterListAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
