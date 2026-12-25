namespace BlackJack.ProjectU.UI;

public class PreviewLevelStartBattleNetTask : NetWorkTaskBase
{
	private readonly int m_cardPoolId;

	private readonly int m_levelId;

	public PreviewLevelStartBattleNetTask(int p1, int p2)
	{
		m_cardPoolId = p1;
		m_levelId = p2;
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

	private void OnBattleStartAck(int p1, int p2, int p3)
	{
		if (m_cardPoolId == p2 && m_levelId == p3)
		{
			Result = p1;
			OnTransactionComplete();
		}
	}
}
