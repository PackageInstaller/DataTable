namespace BlackJack.ProjectU.UI;

public class SendPVPLobbyRoomReadyReqNetTask : NetWorkTaskBase<SendPVPLobbyRoomReadyReqNetTask>
{
	public int RoomId { get; private set; }

	public bool IsReady { get; private set; }

	public SendPVPLobbyRoomReadyReqNetTask(int _1, bool _1)
	{
		m_autoRetry = false;
		RoomId = _1;
		IsReady = _1;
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

	private void OnAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
