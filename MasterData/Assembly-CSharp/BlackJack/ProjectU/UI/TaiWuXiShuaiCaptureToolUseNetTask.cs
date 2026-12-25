using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiCaptureToolUseNetTask : NetWorkTaskBase<TaiWuXiShuaiCaptureToolUseNetTask>
{
	private readonly int m_entryId;

	private readonly long m_sessionId;

	private readonly int m_toolId;

	public TaiWuXiShuaiCaptureToolUseResult ToolUseResult { get; private set; }

	public TaiWuXiShuaiCaptureToolUseNetTask(int p1, long p2, int p3)
	{
		m_entryId = p1;
		m_sessionId = p2;
		m_toolId = p3;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendTaiWuXiShuaiCaptureToolUseReq(m_entryId, m_sessionId, m_toolId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnTaiWuXiShuaiCaptureToolUseAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		m_playerContext.EventOnTaiWuXiShuaiCaptureToolUseAck -= OnAck;
		base.UnregisterNetworkEvent();
	}

	private void OnAck(int p1, TaiWuXiShuaiCaptureToolUseResult p2)
	{
		if (p2 == null || (p2.EntryId == m_entryId && p2.SessionId == m_sessionId && p2.ToolId == m_toolId))
		{
			Result = p1;
			ToolUseResult = p2;
			OnTransactionComplete();
		}
	}
}
