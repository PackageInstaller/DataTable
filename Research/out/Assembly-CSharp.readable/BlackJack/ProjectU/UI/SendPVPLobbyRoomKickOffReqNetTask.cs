namespace BlackJack.ProjectU.UI;

public class SendPVPLobbyRoomKickOffReqNetTask : NetWorkTaskBase<SendPVPLobbyRoomKickOffReqNetTask>
{
	public int RoomId { get; private set; }

	public string KickUserId { get; private set; }

	public SendPVPLobbyRoomKickOffReqNetTask(int p1, string p2)
	{
		m_autoRetry = false;
		RoomId = p1;
		KickUserId = p2;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendPVPLobbyRoomKickOffReq(RoomId, KickUserId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnPVPLobbyRoomKickOffAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnPVPLobbyRoomKickOffAck -= OnAck;
	}

	private void OnAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
