namespace BlackJack.ProjectU.UI;

public class PeakArenaBattleLiveRoomMatchInfoReqNetTask : PeakArenaNetTaskBase<PeakArenaBattleLiveRoomMatchInfoReqNetTask>
{
	public int MatchId { get; private set; }

	public ulong RoomId { get; private set; }

	public long RoomCreateTime { get; private set; }

	public PeakArenaBattleLiveRoomMatchInfoReqNetTask(int p1)
	{
		MatchId = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendPeakArenaBattleLiveRoomMatchInfoReq(MatchId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnPeakArenaBattleLiveRoomMatchInfoGetAck += OnReqBattleLiveRoomMatchInfoAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnPeakArenaBattleLiveRoomMatchInfoGetAck -= OnReqBattleLiveRoomMatchInfoAck;
	}

	private void OnReqBattleLiveRoomMatchInfoAck(int p1, int p2, ulong p3, long p4)
	{
		Result = p1;
		MatchId = p2;
		RoomId = p3;
		RoomCreateTime = p4;
		OnTransactionComplete();
	}
}
