using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class BattleHistoryBattleRecordReqNetTask : BattleHistoryNetTaskBase<BattleHistoryBattleRecordReqNetTask>
{
	public BattleType battleType { get; private set; }

	public int battleSceneId { get; private set; }

	public ulong recordInstanceId { get; private set; }

	public BattleRecord battleRecord { get; private set; }

	public BattleHistoryBattleRecordReqNetTask(BattleType _1, int _1, ulong _1)
	{
		battleType = _1;
		battleSceneId = _1;
		recordInstanceId = _1;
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

	protected void OnRecordReqAck(int _1, BattleType _1, int _1, ulong _1, BattleRecord _1)
	{
		Result = _1;
		battleRecord = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendGetPassLevelRecordBattleRecordReq(battleType, battleSceneId, recordInstanceId);
	}
}
