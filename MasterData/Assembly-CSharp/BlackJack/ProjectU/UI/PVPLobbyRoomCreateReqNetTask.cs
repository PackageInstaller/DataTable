using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class PVPLobbyRoomCreateReqNetTask : NetWorkTaskBase<PVPLobbyRoomCreateReqNetTask>
{
	private readonly PVPLobbyRoomInitInfo RoomInitInfo;

	public PVPLobbyRoomCreateReqNetTask(PVPLobbyRoomInitInfo _1)
	{
		m_autoRetry = false;
		RoomInitInfo = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendPVPLobbyRoomCreateReq(RoomInitInfo);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnPVPLobbyRoomCreateAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnPVPLobbyRoomCreateAck -= OnAck;
	}

	private void OnAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
