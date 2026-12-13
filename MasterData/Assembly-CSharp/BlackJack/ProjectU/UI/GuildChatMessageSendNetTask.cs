using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildChatMessageSendNetTask : NetWorkTaskBase
{
	private readonly ChatInfo m_chatInfo;

	public GuildChatMessageSendNetTask(ChatInfo _1)
	{
		m_chatInfo = _1;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			return projectUPlayerContext.SendChatInGuildChannelReq(m_chatInfo);
		}
		return false;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnChatInGuildChannelAck += OnChatMessageAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnChatInGuildChannelAck -= OnChatMessageAck;
		}
	}

	protected void OnChatMessageAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
