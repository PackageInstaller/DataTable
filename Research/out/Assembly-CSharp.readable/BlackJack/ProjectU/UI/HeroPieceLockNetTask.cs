namespace BlackJack.ProjectU.UI;

public class HeroPieceLockNetTask : NetWorkTaskBase<HeroPieceLockNetTask>
{
	private int m_heroPieceId;

	private bool m_bLock;

	public HeroPieceLockNetTask(int p1, bool p2)
	{
		m_heroPieceId = p1;
		m_bLock = p2;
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

	private void OnAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
