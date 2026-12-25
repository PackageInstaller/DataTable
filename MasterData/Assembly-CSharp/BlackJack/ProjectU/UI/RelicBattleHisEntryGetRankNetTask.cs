using System.Collections.Generic;

namespace BlackJack.ProjectU.UI;

public class RelicBattleHisEntryGetRankNetTask : NetWorkTaskBase<RelicBattleHisEntryGetRankNetTask>
{
	private List<int> m_entryIdList;

	public RelicBattleHisEntryGetRankNetTask(List<int> p1)
	{
		m_entryIdList = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendRelicBattleHisEntryGetRankReq(m_entryIdList);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnRelicBattleHisEntryGetRankAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnRelicBattleHisEntryGetRankAck -= OnAck;
	}

	private void OnAck(int p1)
	{
		Result = p1;
		if (p1 != 0)
		{
			TipWindowUITask.ShowTipWindow(p1, TipWindowUITask.TipType.Normal);
		}
		OnTransactionComplete();
	}
}
