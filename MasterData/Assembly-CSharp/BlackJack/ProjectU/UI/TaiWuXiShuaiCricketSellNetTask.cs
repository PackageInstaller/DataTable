using System.Collections.Generic;
using System.Linq;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiCricketSellNetTask : NetWorkTaskBase<TaiWuXiShuaiCricketSellNetTask>
{
	private readonly int m_entryId;

	private readonly List<long> m_cricketUids;

	public List<BagItem> Rewards { get; private set; }

	public TaiWuXiShuaiCricketSellNetTask(int p1, IEnumerable<long> p2)
	{
		m_entryId = p1;
		m_cricketUids = ((p2 == null) ? new List<long>() : new List<long>(p2));
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendTaiWuXiShuaiCricketSellReq(m_entryId, m_cricketUids);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnTaiWuXiShuaiCricketSellAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		m_playerContext.EventOnTaiWuXiShuaiCricketSellAck -= OnAck;
		base.UnregisterNetworkEvent();
	}

	private void OnAck(int p1, int p2, List<long> p3, List<BagItem> p4)
	{
		if (p2 == m_entryId && p3 != null && m_cricketUids.SequenceEqual(p3))
		{
			Result = p1;
			Rewards = p4;
			OnTransactionComplete();
		}
	}
}
