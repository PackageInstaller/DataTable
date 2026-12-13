using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class BotGameBattleRecordReqNetTask : NetWorkTaskBase<BotGameBattleRecordReqNetTask>
{
	public ulong InstanceId { get; protected set; }

	public BattleRecord Record { get; set; }

	public BotGameBattleRecordReqNetTask(ulong _1)
	{
		InstanceId = _1;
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

	public void OnBattleRecordAck(int _1, ulong _1, BattleRecord _1)
	{
		Result = _1;
		InstanceId = _1;
		Record = _1;
		OnTransactionComplete();
	}
}
