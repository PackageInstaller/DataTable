namespace BlackJack.ProjectU.UI;

public class SendPVPLobbyRoomKickOffReqNetTask : NetWorkTaskBase<SendPVPLobbyRoomKickOffReqNetTask>
{
	public int RoomId { get; private set; }

	public string KickUserId { get; private set; }

	public SendPVPLobbyRoomKickOffReqNetTask(int _1, string _1)
	{
		m_autoRetry = false;
		RoomId = _1;
		KickUserId = _1;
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

	private void OnAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
