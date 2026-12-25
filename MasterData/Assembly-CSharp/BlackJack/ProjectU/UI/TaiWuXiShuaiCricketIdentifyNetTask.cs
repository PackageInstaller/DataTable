using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiCricketIdentifyNetTask : NetWorkTaskBase<TaiWuXiShuaiCricketIdentifyNetTask>
{
	private readonly int m_entryId;

	private readonly long m_cricketUid;

	public TaiWuXiShuaiIdentifyResult IdentifyResult { get; private set; }

	public TaiWuXiShuaiCricketIdentifyNetTask(int p1, long p2)
	{
		m_entryId = p1;
		m_cricketUid = p2;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendTaiWuXiShuaiCricketIdentifyReq(m_entryId, m_cricketUid);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnTaiWuXiShuaiCricketIdentifyAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		m_playerContext.EventOnTaiWuXiShuaiCricketIdentifyAck -= OnAck;
		base.UnregisterNetworkEvent();
	}

	private void OnAck(int p1, TaiWuXiShuaiIdentifyResult p2)
	{
		if (p2 == null || (p2.EntryId == m_entryId && p2.SourceCricketUid == m_cricketUid))
		{
			Result = p1;
			IdentifyResult = p2;
			OnTransactionComplete();
		}
	}
}
