using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class TeamChatMessageSendNetTask : NetWorkTaskBase
{
	private readonly ChatInfo m_chatInfo;

	public TeamChatMessageSendNetTask(ChatInfo _1)
	{
		m_chatInfo = _1;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			return projectUPlayerContext.SendChatInTeamChannelReq(m_chatInfo);
		}
		return false;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnChatInTeamChannelAck += OnChatMessageAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnChatInTeamChannelAck -= OnChatMessageAck;
		}
	}

	protected void OnChatMessageAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
