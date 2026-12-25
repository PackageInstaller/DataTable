namespace BlackJack.ProjectU.UI;

public class DestinyOneGradeNetTask : NetWorkTaskBase
{
	public int m_charId;

	public int m_stepId;

	public int m_targetLevel;

	public DestinyOneGradeNetTask(int p1, int p2, int p3)
	{
		m_charId = p1;
		m_stepId = p2;
		m_targetLevel = p3;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnGazingLevelUpOneClickAck += OnGazingLevelUpOneClickAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnGazingLevelUpOneClickAck -= OnGazingLevelUpOneClickAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendGazingLevelUpOneClickReq(m_charId, m_stepId, m_targetLevel);
	}

	private void OnGazingLevelUpOneClickAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
