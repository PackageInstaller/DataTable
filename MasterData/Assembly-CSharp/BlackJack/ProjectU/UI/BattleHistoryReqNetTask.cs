using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class BattleHistoryReqNetTask : BattleHistoryNetTaskBase<BattleHistoryReqNetTask>
{
	public BattleType battleType { get; private set; }

	public int battleSceneId { get; private set; }

	public List<PassLevelRecordSummaryInfo> recordSummaryInfos { get; private set; }

	public BattleHistoryReqNetTask(BattleType _1, int _1)
	{
		m_autoRetry = false;
		battleType = _1;
		battleSceneId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnGetPassLevelRecordSummaryInfoAck += OnRecordReqAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnGetPassLevelRecordSummaryInfoAck -= OnRecordReqAck;
	}

	protected void OnRecordReqAck(int _1, BattleType _1, int _1, List<PassLevelRecordSummaryInfo> _1)
	{
		Result = _1;
		recordSummaryInfos = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendGetPassLevelRecordSummaryInfoReq(battleType, battleSceneId);
	}
}
