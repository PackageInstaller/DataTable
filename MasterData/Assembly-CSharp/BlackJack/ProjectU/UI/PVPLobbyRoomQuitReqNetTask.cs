namespace BlackJack.ProjectU.UI;

public class PVPLobbyRoomQuitReqNetTask : NetWorkTaskBase<PVPLobbyRoomQuitReqNetTask>
{
	private readonly int roomId;

	public PVPLobbyRoomQuitReqNetTask(int _1)
	{
		m_autoRetry = false;
		roomId = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendPVPLobbyRoomQuitReq(roomId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnPVPLobbyRoomQuitAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnPVPLobbyRoomQuitAck -= OnAck;
	}

	private void OnAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
