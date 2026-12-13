using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiCricketBatchSellNetTask : NetWorkTaskBase<TaiWuXiShuaiCricketBatchSellNetTask>
{
	private readonly int m_entryId;

	public List<BagItem> Rewards { get; private set; }

	public TaiWuXiShuaiCricketBatchSellNetTask(int _1)
	{
		m_entryId = _1;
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

	private void OnAck(int _1, int _1, List<BagItem> _1)
	{
		if (_1 == m_entryId)
		{
			Result = _1;
			Rewards = _1;
			OnTransactionComplete();
		}
	}
}
