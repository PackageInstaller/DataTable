using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiCricketIdentifyNetTask : NetWorkTaskBase<TaiWuXiShuaiCricketIdentifyNetTask>
{
	private readonly int m_entryId;

	private readonly long m_cricketUid;

	public TaiWuXiShuaiIdentifyResult IdentifyResult { get; private set; }

	public TaiWuXiShuaiCricketIdentifyNetTask(int _1, long _1)
	{
		m_entryId = _1;
		m_cricketUid = _1;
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

	private void OnAck(int _1, TaiWuXiShuaiIdentifyResult _1)
	{
		if (_1 == null || (_1.EntryId == m_entryId && _1.SourceCricketUid == m_cricketUid))
		{
			Result = _1;
			IdentifyResult = _1;
			OnTransactionComplete();
		}
	}
}
