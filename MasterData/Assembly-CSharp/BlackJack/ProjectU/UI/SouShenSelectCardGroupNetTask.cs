namespace BlackJack.ProjectU.UI;

public class SouShenSelectCardGroupNetTask : NetWorkTaskBase<SouShenSelectCardGroupNetTask>
{
	private readonly int m_cardGroupId;

	public SouShenSelectCardGroupNetTask(int _1)
	{
		m_cardGroupId = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSouShenSelectCardGroupReq(m_cardGroupId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSouShenBattleSelectCardGroupAck += OnSouShenBattleSelectCardGroupAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSouShenBattleSelectCardGroupAck -= OnSouShenBattleSelectCardGroupAck;
	}

	private void OnSouShenBattleSelectCardGroupAck(int _1, int _1)
	{
		if (m_cardGroupId == _1)
		{
			Result = _1;
			OnTransactionComplete();
		}
	}
}
