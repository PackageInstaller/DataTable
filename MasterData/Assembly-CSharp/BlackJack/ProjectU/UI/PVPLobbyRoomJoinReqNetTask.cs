using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class PVPLobbyRoomJoinReqNetTask : NetWorkTaskBase<PVPLobbyRoomJoinReqNetTask>
{
	private readonly int RoomId;

	private readonly PVPLobbyBattleModeType BattleMode;

	private readonly string Pwd;

	public PVPLobbyRoomJoinReqNetTask(int _1, PVPLobbyBattleModeType _1, string _1 = "")
	{
		m_autoRetry = false;
		RoomId = _1;
		BattleMode = _1;
		Pwd = _1;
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

	private void OnAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
