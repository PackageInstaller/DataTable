using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class PVPLobbyRoomModifyReqNetTask : NetWorkTaskBase<PVPLobbyRoomModifyReqNetTask>
{
	private readonly int RoomId;

	private readonly PVPLobbyRoomInitInfo RoomInitInfo;

	public PVPLobbyRoomModifyReqNetTask(int p1, PVPLobbyRoomInitInfo p2)
	{
		m_autoRetry = false;
		RoomId = p1;
		RoomInitInfo = p2;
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

	private void OnAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
