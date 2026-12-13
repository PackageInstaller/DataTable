namespace BlackJack.ProjectU.UI;

public class HeroPieceLockNetTask : NetWorkTaskBase<HeroPieceLockNetTask>
{
	private int m_heroPieceId;

	private bool m_bLock;

	public HeroPieceLockNetTask(int _1, bool _1)
	{
		m_heroPieceId = _1;
		m_bLock = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendCharacterFragmentLockReq(m_heroPieceId, m_bLock);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnCharacterFragmentLockAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		m_playerContext.EventOnCharacterFragmentLockAck -= OnAck;
		base.UnregisterNetworkEvent();
	}

	private void OnAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
