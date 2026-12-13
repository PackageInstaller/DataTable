using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class PVPLobbyRoomModifyReqNetTask : NetWorkTaskBase<PVPLobbyRoomModifyReqNetTask>
{
	private readonly int RoomId;

	private readonly PVPLobbyRoomInitInfo RoomInitInfo;

	public PVPLobbyRoomModifyReqNetTask(int _1, PVPLobbyRoomInitInfo _1)
	{
		m_autoRetry = false;
		RoomId = _1;
		RoomInitInfo = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendPVPLobbyRoomModifyReq(RoomId, RoomInitInfo);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnPVPLobbyRoomModifyAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnPVPLobbyRoomModifyAck -= OnAck;
	}

	private void OnAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
