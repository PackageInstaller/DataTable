using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiCaptureStartNetTask : NetWorkTaskBase<TaiWuXiShuaiCaptureStartNetTask>
{
	private readonly int m_entryId;

	private readonly int m_mapId;

	private readonly int m_catchNodeId;

	public TaiWuXiShuaiCaptureStartResult StartResult { get; private set; }

	public TaiWuXiShuaiCaptureStartNetTask(int _1, int _1, int _1)
	{
		m_entryId = _1;
		m_mapId = _1;
		m_catchNodeId = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendTaiWuXiShuaiCaptureStartReq(m_entryId, m_mapId, m_catchNodeId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnTaiWuXiShuaiCaptureStartAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		m_playerContext.EventOnTaiWuXiShuaiCaptureStartAck -= OnAck;
		base.UnregisterNetworkEvent();
	}

	private void OnAck(int _1, TaiWuXiShuaiCaptureStartResult _1)
	{
		if (_1 == null || _1.EntryId == m_entryId)
		{
			Result = _1;
			StartResult = _1;
			OnTransactionComplete();
		}
	}
}
