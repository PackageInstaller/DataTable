using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class BattleHistoryBattleRecordReqNetTask : BattleHistoryNetTaskBase<BattleHistoryBattleRecordReqNetTask>
{
	public BattleType battleType { get; private set; }

	public int battleSceneId { get; private set; }

	public ulong recordInstanceId { get; private set; }

	public BattleRecord battleRecord { get; private set; }

	public BattleHistoryBattleRecordReqNetTask(BattleType p1, int p2, ulong p3)
	{
		battleType = p1;
		battleSceneId = p2;
		recordInstanceId = p3;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnGetPassLevelRecordBattleRecordAck += OnRecordReqAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnGetPassLevelRecordBattleRecordAck -= OnRecordReqAck;
	}

	protected void OnRecordReqAck(int p1, BattleType p2, int p3, ulong p4, BattleRecord p5)
	{
		Result = p1;
		battleRecord = p5;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendGetPassLevelRecordBattleRecordReq(battleType, battleSceneId, recordInstanceId);
	}
}
