namespace BlackJack.ProjectU.UI;

public class ReinforceUnlockNetTask : NetWorkTaskBase<ReinforceUnlockNetTask>
{
	private int m_charId;

	private int m_reinforceId;

	public ReinforceUnlockNetTask(int _1, int _1)
	{
		m_charId = _1;
		m_reinforceId = _1;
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

	private void OnAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
