using System.Collections.Generic;
using System.Linq;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiCricketSellNetTask : NetWorkTaskBase<TaiWuXiShuaiCricketSellNetTask>
{
	private readonly int m_entryId;

	private readonly List<long> m_cricketUids;

	public List<BagItem> Rewards { get; private set; }

	public TaiWuXiShuaiCricketSellNetTask(int _1, IEnumerable<long> _1)
	{
		m_entryId = _1;
		m_cricketUids = ((_1 == null) ? new List<long>() : new List<long>(_1));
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

	private void OnAck(int _1, int _1, List<long> _1, List<BagItem> _1)
	{
		if (_1 == m_entryId && _1 != null && m_cricketUids.SequenceEqual(_1))
		{
			Result = _1;
			Rewards = _1;
			OnTransactionComplete();
		}
	}
}
