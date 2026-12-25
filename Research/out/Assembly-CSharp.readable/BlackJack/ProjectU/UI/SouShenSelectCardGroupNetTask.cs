namespace BlackJack.ProjectU.UI;

public class SouShenSelectCardGroupNetTask : NetWorkTaskBase<SouShenSelectCardGroupNetTask>
{
	private readonly int m_cardGroupId;

	public SouShenSelectCardGroupNetTask(int p1)
	{
		m_cardGroupId = p1;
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

	private void OnSouShenBattleSelectCardGroupAck(int p1, int p2)
	{
		if (m_cardGroupId == p2)
		{
			Result = p1;
			OnTransactionComplete();
		}
	}
}
