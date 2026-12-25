namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiCaptureLeaveNetTask : NetWorkTaskBase<TaiWuXiShuaiCaptureLeaveNetTask>
{
	private readonly int m_entryId;

	private readonly long m_sessionId;

	public TaiWuXiShuaiCaptureLeaveNetTask(int p1, long p2)
	{
		m_entryId = p1;
		m_sessionId = p2;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendTaiWuXiShuaiCaptureLeaveReq(m_entryId, m_sessionId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnTaiWuXiShuaiCaptureLeaveAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		m_playerContext.EventOnTaiWuXiShuaiCaptureLeaveAck -= OnAck;
		base.UnregisterNetworkEvent();
	}

	private void OnAck(int p1, int p2, long p3)
	{
		if (p2 == m_entryId && p3 == m_sessionId)
		{
			Result = p1;
			OnTransactionComplete();
		}
	}
}
