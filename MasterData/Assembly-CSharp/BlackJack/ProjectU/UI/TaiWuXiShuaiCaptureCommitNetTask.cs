using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiCaptureCommitNetTask : NetWorkTaskBase<TaiWuXiShuaiCaptureCommitNetTask>
{
	private readonly int m_entryId;

	private readonly long m_sessionId;

	private readonly int m_gridIndex;

	public TaiWuXiShuaiCaptureCommitResult CommitResult { get; private set; }

	public TaiWuXiShuaiCaptureCommitNetTask(int p1, long p2, int p3)
	{
		m_entryId = p1;
		m_sessionId = p2;
		m_gridIndex = p3;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendTaiWuXiShuaiCaptureCommitReq(m_entryId, m_sessionId, m_gridIndex);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnTaiWuXiShuaiCaptureCommitAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		m_playerContext.EventOnTaiWuXiShuaiCaptureCommitAck -= OnAck;
		base.UnregisterNetworkEvent();
	}

	private void OnAck(int p1, TaiWuXiShuaiCaptureCommitResult p2)
	{
		if (p2 == null || (p2.EntryId == m_entryId && p2.SessionId == m_sessionId && p2.GridIndex == m_gridIndex))
		{
			Result = p1;
			CommitResult = p2;
			OnTransactionComplete();
		}
	}
}
