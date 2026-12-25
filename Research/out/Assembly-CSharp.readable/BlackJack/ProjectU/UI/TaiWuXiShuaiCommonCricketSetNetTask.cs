using System.Collections.Generic;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiCommonCricketSetNetTask : NetWorkTaskBase<TaiWuXiShuaiCommonCricketSetNetTask>
{
	private readonly int m_entryId;

	private readonly List<long> m_cricketUids;

	public List<long> CricketUids { get; private set; }

	public TaiWuXiShuaiCommonCricketSetNetTask(int p1, IReadOnlyList<long> p2)
	{
		m_entryId = p1;
		m_cricketUids = ((p2 == null) ? new List<long>() : new List<long>(p2));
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

	private void OnAck(int p1, int p2, List<long> p3)
	{
		if (p2 == m_entryId)
		{
			Result = p1;
			CricketUids = p3;
			OnTransactionComplete();
		}
	}
}
