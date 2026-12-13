using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class PVPLobbyGetBattleRecordReqNetTask : NetWorkTaskBase<PVPLobbyGetBattleRecordReqNetTask>
{
	private ulong m_instanceId;

	public PVPLobbyBattleReport BattleReport { get; private set; }

	public PVPLobbyGetBattleRecordReqNetTask(ulong _1)
	{
		m_autoRetry = false;
		m_instanceId = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendGetPVPLobbyBattleRecordReq(m_instanceId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnPVPLobbyGetBattleRecordAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnPVPLobbyGetBattleRecordAck -= OnAck;
	}

	private void OnAck(int _1, ulong _1, PVPLobbyBattleReport _1)
	{
		Result = _1;
		BattleReport = _1;
		OnTransactionComplete();
	}
}
