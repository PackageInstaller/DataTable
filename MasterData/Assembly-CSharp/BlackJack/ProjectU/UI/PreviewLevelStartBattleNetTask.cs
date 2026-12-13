namespace BlackJack.ProjectU.UI;

public class PreviewLevelStartBattleNetTask : NetWorkTaskBase
{
	private readonly int m_cardPoolId;

	private readonly int m_levelId;

	public PreviewLevelStartBattleNetTask(int _1, int _1)
	{
		m_cardPoolId = _1;
		m_levelId = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendPreviewLevelBattleStartReq(m_cardPoolId, m_levelId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnPreviewLevelBattleStartAck += OnBattleStartAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnPreviewLevelBattleStartAck -= OnBattleStartAck;
	}

	private void OnBattleStartAck(int _1, int _1, int _1)
	{
		if (m_cardPoolId == _1 && m_levelId == _1)
		{
			Result = _1;
			OnTransactionComplete();
		}
	}
}
