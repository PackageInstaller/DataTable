namespace BlackJack.ProjectU.UI;

public class WuDaoCupResetNetTask : NetWorkTaskBase<WuDaoCupResetNetTask>
{
	private readonly int m_entryId;

	public WuDaoCupResetNetTask(int p1)
	{
		m_entryId = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendWuDaoCupResetReq(m_entryId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnWuDaoCupResetAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnWuDaoCupResetAck -= OnAck;
	}

	private void OnAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
