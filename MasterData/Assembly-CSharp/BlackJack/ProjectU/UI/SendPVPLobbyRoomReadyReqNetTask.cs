namespace BlackJack.ProjectU.UI;

public class SendPVPLobbyRoomReadyReqNetTask : NetWorkTaskBase<SendPVPLobbyRoomReadyReqNetTask>
{
	public int RoomId { get; private set; }

	public bool IsReady { get; private set; }

	public SendPVPLobbyRoomReadyReqNetTask(int p1, bool p2)
	{
		m_autoRetry = false;
		RoomId = p1;
		IsReady = p2;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendPVPLobbyRoomReadyReq(RoomId, IsReady);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnPVPLobbyRoomReadyAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnPVPLobbyRoomReadyAck -= OnAck;
	}

	private void OnAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
