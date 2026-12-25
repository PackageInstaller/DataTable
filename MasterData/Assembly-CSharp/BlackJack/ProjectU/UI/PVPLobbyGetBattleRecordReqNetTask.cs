using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class PVPLobbyGetBattleRecordReqNetTask : NetWorkTaskBase<PVPLobbyGetBattleRecordReqNetTask>
{
	private ulong m_instanceId;

	public PVPLobbyBattleReport BattleReport { get; private set; }

	public PVPLobbyGetBattleRecordReqNetTask(ulong p1)
	{
		m_autoRetry = false;
		m_instanceId = p1;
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

	private void OnAck(int p1, ulong p2, PVPLobbyBattleReport p3)
	{
		Result = p1;
		BattleReport = p3;
		OnTransactionComplete();
	}
}
