using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildChatMessageSendNetTask : NetWorkTaskBase
{
	private readonly ChatInfo m_chatInfo;

	public GuildChatMessageSendNetTask(ChatInfo p1)
	{
		m_chatInfo = p1;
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

	protected void OnChatMessageAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
