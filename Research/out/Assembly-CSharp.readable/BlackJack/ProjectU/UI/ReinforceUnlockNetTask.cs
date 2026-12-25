namespace BlackJack.ProjectU.UI;

public class ReinforceUnlockNetTask : NetWorkTaskBase<ReinforceUnlockNetTask>
{
	private int m_charId;

	private int m_reinforceId;

	public ReinforceUnlockNetTask(int p1, int p2)
	{
		m_charId = p1;
		m_reinforceId = p2;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendCharacterReInforceUnlockReq(m_charId, m_reinforceId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnCharacterReInforceUnlockAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnCharacterReInforceUnlockAck -= OnAck;
	}

	private void OnAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
