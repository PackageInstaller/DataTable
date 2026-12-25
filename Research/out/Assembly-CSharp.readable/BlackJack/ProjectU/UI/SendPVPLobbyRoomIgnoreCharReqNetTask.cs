using System.Collections.Generic;

namespace BlackJack.ProjectU.UI;

public class SendPVPLobbyRoomIgnoreCharReqNetTask : NetWorkTaskBase<SendPVPLobbyRoomIgnoreCharReqNetTask>
{
	public int RoomId { get; private set; }

	public List<int> HeroIds { get; private set; }

	public SendPVPLobbyRoomIgnoreCharReqNetTask(int p1, List<int> p2)
	{
		m_autoRetry = false;
		RoomId = p1;
		HeroIds = p2;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendPVPLobbyRoomIgnoreCharReq(RoomId, HeroIds);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnPVPLobbyRoomIgnoreCharAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnPVPLobbyRoomIgnoreCharAck -= OnAck;
	}

	private void OnAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
