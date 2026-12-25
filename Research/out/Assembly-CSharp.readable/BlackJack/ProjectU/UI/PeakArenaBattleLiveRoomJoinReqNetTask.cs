namespace BlackJack.ProjectU.UI;

public class PeakArenaBattleLiveRoomJoinReqNetTask : PeakArenaNetTaskBase<PeakArenaBattleLiveRoomJoinReqNetTask>
{
	public ulong RoomId { get; private set; }

	public int MatchId { get; private set; }

	public PeakArenaBattleLiveRoomJoinReqNetTask(ulong p1)
	{
		RoomId = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendPeakArenaBattleLiveRoomJoinReq(RoomId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnPeakArenaBattleLiveRoomJoinAck += OnReqJoinLiveRoomAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnPeakArenaBattleLiveRoomJoinAck -= OnReqJoinLiveRoomAck;
	}

	private void OnReqJoinLiveRoomAck(int p1, int p2, ulong p3)
	{
		Result = p1;
		MatchId = p2;
		RoomId = p3;
		OnTransactionComplete();
	}
}
