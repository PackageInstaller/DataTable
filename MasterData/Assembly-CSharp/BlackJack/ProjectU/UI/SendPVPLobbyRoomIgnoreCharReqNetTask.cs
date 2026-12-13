using System.Collections.Generic;

namespace BlackJack.ProjectU.UI;

public class SendPVPLobbyRoomIgnoreCharReqNetTask : NetWorkTaskBase<SendPVPLobbyRoomIgnoreCharReqNetTask>
{
	public int RoomId { get; private set; }

	public List<int> HeroIds { get; private set; }

	public SendPVPLobbyRoomIgnoreCharReqNetTask(int _1, List<int> _1)
	{
		m_autoRetry = false;
		RoomId = _1;
		HeroIds = _1;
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

	private void OnAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
