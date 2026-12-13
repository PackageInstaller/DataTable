using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiCaptureCommitNetTask : NetWorkTaskBase<TaiWuXiShuaiCaptureCommitNetTask>
{
	private readonly int m_entryId;

	private readonly long m_sessionId;

	private readonly int m_gridIndex;

	public TaiWuXiShuaiCaptureCommitResult CommitResult { get; private set; }

	public TaiWuXiShuaiCaptureCommitNetTask(int _1, long _1, int _1)
	{
		m_entryId = _1;
		m_sessionId = _1;
		m_gridIndex = _1;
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

	private void OnAck(int _1, TaiWuXiShuaiCaptureCommitResult _1)
	{
		if (_1 == null || (_1.EntryId == m_entryId && _1.SessionId == m_sessionId && _1.GridIndex == m_gridIndex))
		{
			Result = _1;
			CommitResult = _1;
			OnTransactionComplete();
		}
	}
}
