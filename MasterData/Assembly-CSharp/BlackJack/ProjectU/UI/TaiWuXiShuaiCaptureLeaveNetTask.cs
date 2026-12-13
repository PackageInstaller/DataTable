namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiCaptureLeaveNetTask : NetWorkTaskBase<TaiWuXiShuaiCaptureLeaveNetTask>
{
	private readonly int m_entryId;

	private readonly long m_sessionId;

	public TaiWuXiShuaiCaptureLeaveNetTask(int _1, long _1)
	{
		m_entryId = _1;
		m_sessionId = _1;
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

	private void OnAck(int _1, int _1, long _1)
	{
		if (_1 == m_entryId && _1 == m_sessionId)
		{
			Result = _1;
			OnTransactionComplete();
		}
	}
}
