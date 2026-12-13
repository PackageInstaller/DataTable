namespace BlackJack.ProjectU.UI;

public class PeakArenaBattleLiveRoomQuitReqNetTask : PeakArenaNetTaskBase<PeakArenaBattleLiveRoomQuitReqNetTask>
{
	public ulong RoomId { get; private set; }

	public PeakArenaBattleLiveRoomQuitReqNetTask(ulong _1)
	{
		RoomId = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendPeakArenaBattleLiveRoomQuitReq(RoomId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnPeakArenaBattleLiveRoomQuitAck += OnReqQuitLiveRoomAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnPeakArenaBattleLiveRoomQuitAck -= OnReqQuitLiveRoomAck;
	}

	private void OnReqQuitLiveRoomAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
