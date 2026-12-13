namespace BlackJack.ProjectU.UI;

public class PeakArenaBattleLiveRoomJoinReqNetTask : PeakArenaNetTaskBase<PeakArenaBattleLiveRoomJoinReqNetTask>
{
	public ulong RoomId { get; private set; }

	public int MatchId { get; private set; }

	public PeakArenaBattleLiveRoomJoinReqNetTask(ulong _1)
	{
		RoomId = _1;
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

	private void OnReqJoinLiveRoomAck(int _1, int _1, ulong _1)
	{
		Result = _1;
		MatchId = _1;
		RoomId = _1;
		OnTransactionComplete();
	}
}
