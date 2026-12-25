using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class WisperChatMessageSendNetTask : NetWorkTaskBase
{
	private readonly string m_userId;

	private readonly ChatInfo m_chatInfo;

	public WisperChatMessageSendNetTask(string p1, ChatInfo p2)
	{
		m_userId = p1;
		m_chatInfo = p2;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			return projectUPlayerContext.SendWisperChatMsgReq(m_userId, m_chatInfo);
		}
		return false;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnChatInWisperChannelAck += OnChatMessageAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnChatInWisperChannelAck -= OnChatMessageAck;
		}
	}

	protected void OnChatMessageAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
