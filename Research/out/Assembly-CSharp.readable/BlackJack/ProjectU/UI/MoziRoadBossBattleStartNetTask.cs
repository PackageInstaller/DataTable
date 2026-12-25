namespace BlackJack.ProjectU.UI;

public class MoziRoadBossBattleStartNetTask : MoziRoadNetTaskBase<MoziRoadBossBattleStartNetTask>
{
	private int m_bossBattleId;

	public MoziRoadBossBattleStartNetTask(int p1)
	{
		m_bossBattleId = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendMotseBossBattleStartReq(m_bossBattleId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnMotseBossBattleStart += OnBossBattleStartAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnMotseBossBattleStart -= OnBossBattleStartAck;
	}

	private void OnBossBattleStartAck(int p1, int p2)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
