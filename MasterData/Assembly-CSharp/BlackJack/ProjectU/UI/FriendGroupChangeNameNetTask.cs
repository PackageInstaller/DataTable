using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class FriendGroupChangeNameNetTask : NetWorkTaskBase
{
	private string m_chatGroupID;

	private string m_newName;

	public FriendGroupChangeNameNetTask(string p1, string p2)
	{
		m_chatGroupID = p1;
		m_newName = p2;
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

	protected void OnChatGroupChangeNameAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
