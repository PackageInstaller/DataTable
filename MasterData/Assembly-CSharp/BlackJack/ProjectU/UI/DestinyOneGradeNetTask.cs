namespace BlackJack.ProjectU.UI;

public class DestinyOneGradeNetTask : NetWorkTaskBase
{
	public int m_charId;

	public int m_stepId;

	public int m_targetLevel;

	public DestinyOneGradeNetTask(int _1, int _1, int _1)
	{
		m_charId = _1;
		m_stepId = _1;
		m_targetLevel = _1;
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

	private void OnGazingLevelUpOneClickAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
