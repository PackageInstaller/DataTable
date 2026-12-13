using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class FriendLeaveChatGroupNetTask : NetWorkTaskBase
{
	private string m_chatGroupID;

	public FriendLeaveChatGroupNetTask(string _1)
	{
		m_chatGroupID = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		_ = GameManager.Instance.PlayerContext;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		_ = GameManager.Instance.PlayerContext is ProjectUPlayerContext;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		_ = GameManager.Instance.PlayerContext;
		return true;
	}

	protected void OnLeaveChatGroupAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
