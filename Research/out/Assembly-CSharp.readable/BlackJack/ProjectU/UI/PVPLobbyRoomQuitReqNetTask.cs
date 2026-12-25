namespace BlackJack.ProjectU.UI;

public class PVPLobbyRoomQuitReqNetTask : NetWorkTaskBase<PVPLobbyRoomQuitReqNetTask>
{
	private readonly int roomId;

	public PVPLobbyRoomQuitReqNetTask(int p1)
	{
		m_autoRetry = false;
		roomId = p1;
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

	private void OnAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
