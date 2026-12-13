namespace BlackJack.ProjectU.UI;

public class PeakArenaBattleLiveRoomMatchInfoReqNetTask : PeakArenaNetTaskBase<PeakArenaBattleLiveRoomMatchInfoReqNetTask>
{
	public int MatchId { get; private set; }

	public ulong RoomId { get; private set; }

	public long RoomCreateTime { get; private set; }

	public PeakArenaBattleLiveRoomMatchInfoReqNetTask(int _1)
	{
		MatchId = _1;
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

	private void OnReqBattleLiveRoomMatchInfoAck(int _1, int _1, ulong _1, long _1)
	{
		Result = _1;
		MatchId = _1;
		RoomId = _1;
		RoomCreateTime = _1;
		OnTransactionComplete();
	}
}
