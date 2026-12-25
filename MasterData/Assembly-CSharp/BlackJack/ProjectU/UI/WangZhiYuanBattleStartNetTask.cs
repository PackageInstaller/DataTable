namespace BlackJack.ProjectU.UI;

public class WangZhiYuanBattleStartNetTask : NetWorkTaskBase<WangZhiYuanBattleStartNetTask>
{
	public int LevelId { get; private set; }

	public WangZhiYuanBattleStartNetTask(int p1)
	{
		LevelId = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendAbyssReappearBattleStartReq(LevelId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnAbyssReappearBattleStartAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnAbyssReappearBattleStartAck -= OnAck;
	}

	private void OnAck(int p1, int p2)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
