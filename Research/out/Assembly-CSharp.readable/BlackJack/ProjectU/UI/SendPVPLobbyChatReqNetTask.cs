using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SendPVPLobbyChatReqNetTask : NetWorkTaskBase<SendPVPLobbyChatReqNetTask>
{
	public ChatInfo ChatInfo { get; private set; }

	public SendPVPLobbyChatReqNetTask(ChatInfo p1)
	{
		ChatInfo = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendPVPLobbyChatReq(ChatInfo);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnPVPLobbyChatAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnPVPLobbyChatAck -= OnAck;
	}

	private void OnAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
