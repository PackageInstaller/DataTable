using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class PVPLobbyRoomJoinReqNetTask : NetWorkTaskBase<PVPLobbyRoomJoinReqNetTask>
{
	private readonly int RoomId;

	private readonly PVPLobbyBattleModeType BattleMode;

	private readonly string Pwd;

	public PVPLobbyRoomJoinReqNetTask(int p1, PVPLobbyBattleModeType p2, string p3 = "")
	{
		m_autoRetry = false;
		RoomId = p1;
		BattleMode = p2;
		Pwd = p3;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendPVPLobbyRoomJoinReq(RoomId, Pwd, BattleMode);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnPVPLobbyRoomJoinAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnPVPLobbyRoomJoinAck -= OnAck;
	}

	private void OnAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
