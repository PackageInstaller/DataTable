namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiToolBuyNetTask : NetWorkTaskBase<TaiWuXiShuaiToolBuyNetTask>
{
	private readonly int m_entryId;

	private readonly int m_toolId;

	private readonly int m_count;

	public TaiWuXiShuaiToolBuyNetTask(int p1, int p2, int p3)
	{
		m_entryId = p1;
		m_toolId = p2;
		m_count = p3;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendTaiWuXiShuaiToolBuyReq(m_entryId, m_toolId, m_count);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnTaiWuXiShuaiToolBuyAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		m_playerContext.EventOnTaiWuXiShuaiToolBuyAck -= OnAck;
		base.UnregisterNetworkEvent();
	}

	private void OnAck(int p1, int p2, int p3, int p4)
	{
		if (p2 == m_entryId && p3 == m_toolId && p4 == m_count)
		{
			Result = p1;
			OnTransactionComplete();
		}
	}
}
