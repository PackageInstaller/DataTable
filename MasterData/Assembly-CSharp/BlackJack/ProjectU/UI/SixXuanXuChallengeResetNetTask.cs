namespace BlackJack.ProjectU.UI;

public class SixXuanXuChallengeResetNetTask : NetWorkTaskBase<SixXuanXuChallengeResetNetTask>
{
	private readonly int m_entryId;

	private readonly int m_levelId;

	public SixXuanXuChallengeResetNetTask(int _1, int _1)
	{
		m_entryId = _1;
		m_levelId = _1;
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

	private void OnAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
