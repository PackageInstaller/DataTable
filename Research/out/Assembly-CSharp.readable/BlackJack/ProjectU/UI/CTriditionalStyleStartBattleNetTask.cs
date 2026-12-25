namespace BlackJack.ProjectU.UI;

public class CTriditionalStyleStartBattleNetTask : NetWorkTaskBase<CTriditionalStyleStartBattleNetTask>
{
	private readonly int m_entryId;

	private readonly int m_levelId;

	private readonly int m_initSecretId;

	public CTriditionalStyleStartBattleNetTask(int p1, int p2, int p3 = 0)
	{
		m_entryId = p1;
		m_levelId = p2;
		m_initSecretId = p3;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendCTriditionalStyleBattleStartReq(m_entryId, m_levelId, m_initSecretId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnCTriditionalStyleStartBattleAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnCTriditionalStyleStartBattleAck -= OnAck;
	}

	private void OnAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
