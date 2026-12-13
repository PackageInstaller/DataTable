namespace BlackJack.ProjectU.UI;

public class CTriditionalStyleStartBattleNetTask : NetWorkTaskBase<CTriditionalStyleStartBattleNetTask>
{
	private readonly int m_entryId;

	private readonly int m_levelId;

	private readonly int m_initSecretId;

	public CTriditionalStyleStartBattleNetTask(int _1, int _1, int _1 = 0)
	{
		m_entryId = _1;
		m_levelId = _1;
		m_initSecretId = _1;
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

	private void OnAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
