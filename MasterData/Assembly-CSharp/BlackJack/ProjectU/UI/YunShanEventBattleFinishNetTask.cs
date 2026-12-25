using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class YunShanEventBattleFinishNetTask : NetWorkTaskBase
{
	private int m_eventId;

	private BattleRecord m_record;

	public List<BagItem> CompletedRewards { get; set; }

	public YunShanEventBattleFinishNetTask(int p1, BattleRecord p2)
	{
		m_eventId = p1;
		m_record = p2;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendYunShanEventFinishReqOnBattle(m_eventId, m_record);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnYunShanEventFinishAck += OnBattleFinishAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnYunShanEventFinishAck -= OnBattleFinishAck;
	}

	private void OnBattleFinishAck(int p1, int p2, List<BagItem> p3)
	{
		if (p2 == m_eventId)
		{
			Result = p1;
			CompletedRewards = p3;
			OnTransactionComplete();
		}
	}
}
