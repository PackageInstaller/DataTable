using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiCaptureStartNetTask : NetWorkTaskBase<TaiWuXiShuaiCaptureStartNetTask>
{
	private readonly int m_entryId;

	private readonly int m_mapId;

	private readonly int m_catchNodeId;

	public TaiWuXiShuaiCaptureStartResult StartResult { get; private set; }

	public TaiWuXiShuaiCaptureStartNetTask(int p1, int p2, int p3)
	{
		m_entryId = p1;
		m_mapId = p2;
		m_catchNodeId = p3;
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

	private void OnAck(int p1, TaiWuXiShuaiCaptureStartResult p2)
	{
		if (p2 == null || p2.EntryId == m_entryId)
		{
			Result = p1;
			StartResult = p2;
			OnTransactionComplete();
		}
	}
}
