using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiCaptureToolUseNetTask : NetWorkTaskBase<TaiWuXiShuaiCaptureToolUseNetTask>
{
	private readonly int m_entryId;

	private readonly long m_sessionId;

	private readonly int m_toolId;

	public TaiWuXiShuaiCaptureToolUseResult ToolUseResult { get; private set; }

	public TaiWuXiShuaiCaptureToolUseNetTask(int _1, long _1, int _1)
	{
		m_entryId = _1;
		m_sessionId = _1;
		m_toolId = _1;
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

	private void OnAck(int _1, TaiWuXiShuaiCaptureToolUseResult _1)
	{
		if (_1 == null || (_1.EntryId == m_entryId && _1.SessionId == m_sessionId && _1.ToolId == m_toolId))
		{
			Result = _1;
			ToolUseResult = _1;
			OnTransactionComplete();
		}
	}
}
