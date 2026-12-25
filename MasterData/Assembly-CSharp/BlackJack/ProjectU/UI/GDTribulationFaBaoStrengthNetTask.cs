namespace BlackJack.ProjectU.UI;

public class GDTribulationFaBaoStrengthNetTask : NetWorkTaskBase<GDTribulationFaBaoStrengthNetTask>
{
	private int m_entryId;

	private int m_sType;

	private int m_targetLevel;

	public GDTribulationFaBaoStrengthNetTask(int p1, int p2, int p3 = 0)
	{
		m_entryId = p1;
		m_sType = p2;
		m_targetLevel = p3;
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

	private void OnAck(int p1, int p2)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
