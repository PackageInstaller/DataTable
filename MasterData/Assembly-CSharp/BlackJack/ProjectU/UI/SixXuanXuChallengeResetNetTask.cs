namespace BlackJack.ProjectU.UI;

public class SixXuanXuChallengeResetNetTask : NetWorkTaskBase<SixXuanXuChallengeResetNetTask>
{
	private readonly int m_entryId;

	private readonly int m_levelId;

	public SixXuanXuChallengeResetNetTask(int p1, int p2)
	{
		m_entryId = p1;
		m_levelId = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSixXuanXuChallengeResetAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSixXuanXuChallengeResetAck -= OnAck;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSixXuanXuChallengeResetReq(m_entryId, m_levelId);
	}

	private void OnAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
