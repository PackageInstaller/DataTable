using System.Collections.Generic;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiCommonCricketSetNetTask : NetWorkTaskBase<TaiWuXiShuaiCommonCricketSetNetTask>
{
	private readonly int m_entryId;

	private readonly List<long> m_cricketUids;

	public List<long> CricketUids { get; private set; }

	public TaiWuXiShuaiCommonCricketSetNetTask(int _1, IReadOnlyList<long> _1)
	{
		m_entryId = _1;
		m_cricketUids = ((_1 == null) ? new List<long>() : new List<long>(_1));
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendTaiWuXiShuaiCommonCricketSetReq(m_entryId, m_cricketUids);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnTaiWuXiShuaiCommonCricketSetAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		m_playerContext.EventOnTaiWuXiShuaiCommonCricketSetAck -= OnAck;
		base.UnregisterNetworkEvent();
	}

	private void OnAck(int _1, int _1, List<long> _1)
	{
		if (_1 == m_entryId)
		{
			Result = _1;
			CricketUids = _1;
			OnTransactionComplete();
		}
	}
}
