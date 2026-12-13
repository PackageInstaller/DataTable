using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class WorldChatMessageSendNetTask : NetWorkTaskBase
{
	private readonly ChatInfo m_chatInfo;

	public WorldChatMessageSendNetTask(ChatInfo _1)
	{
		m_chatInfo = _1;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			return projectUPlayerContext.SendChatInWorldChannelReq(m_chatInfo);
		}
		return false;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnChatInWorldChannelAck += OnChatMessageAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnChatInWorldChannelAck -= OnChatMessageAck;
		}
	}

	protected void OnChatMessageAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
