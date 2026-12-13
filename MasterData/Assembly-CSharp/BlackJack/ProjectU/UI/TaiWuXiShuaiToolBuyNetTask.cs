namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiToolBuyNetTask : NetWorkTaskBase<TaiWuXiShuaiToolBuyNetTask>
{
	private readonly int m_entryId;

	private readonly int m_toolId;

	private readonly int m_count;

	public TaiWuXiShuaiToolBuyNetTask(int _1, int _1, int _1)
	{
		m_entryId = _1;
		m_toolId = _1;
		m_count = _1;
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

	private void OnAck(int _1, int _1, int _1, int _1)
	{
		if (_1 == m_entryId && _1 == m_toolId && _1 == m_count)
		{
			Result = _1;
			OnTransactionComplete();
		}
	}
}
