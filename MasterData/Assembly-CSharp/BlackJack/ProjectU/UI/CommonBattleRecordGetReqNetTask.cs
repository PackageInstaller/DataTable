using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class CommonBattleRecordGetReqNetTask : NetWorkTaskBase
{
	private ulong m_instanceId;

	public BattleRecord BattleReport { get; protected set; }

	public CommonBattleRecordGetReqNetTask(ulong _1)
	{
		m_instanceId = _1;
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

	private void OnGetBattleRecordAck(int _1, ulong _1, BattleRecord _1)
	{
		Result = _1;
		BattleReport = _1;
		OnTransactionComplete();
	}
}
