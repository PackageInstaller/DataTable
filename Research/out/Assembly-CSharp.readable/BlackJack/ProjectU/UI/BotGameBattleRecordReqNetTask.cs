using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class BotGameBattleRecordReqNetTask : NetWorkTaskBase<BotGameBattleRecordReqNetTask>
{
	public ulong InstanceId { get; protected set; }

	public BattleRecord Record { get; set; }

	public BotGameBattleRecordReqNetTask(ulong p1)
	{
		InstanceId = p1;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendCommonBattleRecordGetReq(InstanceId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnCommonBattleRecordGetAck += OnBattleRecordAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnCommonBattleRecordGetAck -= OnBattleRecordAck;
	}

	public void OnBattleRecordAck(int p1, ulong p2, BattleRecord p3)
	{
		Result = p1;
		InstanceId = p2;
		Record = p3;
		OnTransactionComplete();
	}
}
