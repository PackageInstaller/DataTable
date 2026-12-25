using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiCricketBatchSellNetTask : NetWorkTaskBase<TaiWuXiShuaiCricketBatchSellNetTask>
{
	private readonly int m_entryId;

	public List<BagItem> Rewards { get; private set; }

	public TaiWuXiShuaiCricketBatchSellNetTask(int p1)
	{
		m_entryId = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendTaiWuXiShuaiCricketBatchSellReq(m_entryId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnTaiWuXiShuaiCricketBatchSellAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		m_playerContext.EventOnTaiWuXiShuaiCricketBatchSellAck -= OnAck;
		base.UnregisterNetworkEvent();
	}

	private void OnAck(int p1, int p2, List<BagItem> p3)
	{
		if (p2 == m_entryId)
		{
			Result = p1;
			Rewards = p3;
			OnTransactionComplete();
		}
	}
}
