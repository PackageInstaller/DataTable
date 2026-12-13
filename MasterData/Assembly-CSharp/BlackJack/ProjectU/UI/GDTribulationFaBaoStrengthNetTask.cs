namespace BlackJack.ProjectU.UI;

public class GDTribulationFaBaoStrengthNetTask : NetWorkTaskBase<GDTribulationFaBaoStrengthNetTask>
{
	private int m_entryId;

	private int m_sType;

	private int m_targetLevel;

	public GDTribulationFaBaoStrengthNetTask(int _1, int _1, int _1 = 0)
	{
		m_entryId = _1;
		m_sType = _1;
		m_targetLevel = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendGDTribulationStrengthLevelUpReq(m_entryId, m_sType, m_targetLevel);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnGDTribulationStrengthLevelUpAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnGDTribulationStrengthLevelUpAck -= OnAck;
	}

	private void OnAck(int _1, int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
