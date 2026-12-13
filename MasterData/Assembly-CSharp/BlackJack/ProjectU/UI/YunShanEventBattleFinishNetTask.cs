using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class YunShanEventBattleFinishNetTask : NetWorkTaskBase
{
	private int m_eventId;

	private BattleRecord m_record;

	public List<BagItem> CompletedRewards { get; set; }

	public YunShanEventBattleFinishNetTask(int _1, BattleRecord _1)
	{
		m_eventId = _1;
		m_record = _1;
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

	private void OnBattleFinishAck(int _1, int _1, List<BagItem> _1)
	{
		if (_1 == m_eventId)
		{
			Result = _1;
			CompletedRewards = _1;
			OnTransactionComplete();
		}
	}
}
