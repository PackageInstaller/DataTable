using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class BattleHistoryReqNetTask : BattleHistoryNetTaskBase<BattleHistoryReqNetTask>
{
	public BattleType battleType { get; private set; }

	public int battleSceneId { get; private set; }

	public List<PassLevelRecordSummaryInfo> recordSummaryInfos { get; private set; }

	public BattleHistoryReqNetTask(BattleType p1, int p2)
	{
		m_autoRetry = false;
		battleType = p1;
		battleSceneId = p2;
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

	protected void OnRecordReqAck(int p1, BattleType p2, int p3, List<PassLevelRecordSummaryInfo> p4)
	{
		Result = p1;
		recordSummaryInfos = p4;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendGetPassLevelRecordSummaryInfoReq(battleType, battleSceneId);
	}
}
