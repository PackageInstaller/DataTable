using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class CommonBattleRecordGetReqNetTask : NetWorkTaskBase
{
	private ulong m_instanceId;

	public BattleRecord BattleReport { get; protected set; }

	public CommonBattleRecordGetReqNetTask(ulong p1)
	{
		m_instanceId = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendCommonBattleRecordGetReq(m_instanceId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnCommonBattleRecordGetAck += OnGetBattleRecordAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnCommonBattleRecordGetAck -= OnGetBattleRecordAck;
	}

	private void OnGetBattleRecordAck(int p1, ulong p2, BattleRecord p3)
	{
		Result = p1;
		BattleReport = p3;
		OnTransactionComplete();
	}
}
