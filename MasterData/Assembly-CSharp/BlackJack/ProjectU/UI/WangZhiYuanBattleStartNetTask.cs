namespace BlackJack.ProjectU.UI;

public class WangZhiYuanBattleStartNetTask : NetWorkTaskBase<WangZhiYuanBattleStartNetTask>
{
	public int LevelId { get; private set; }

	public WangZhiYuanBattleStartNetTask(int _1)
	{
		LevelId = _1;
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

	private void OnAck(int _1, int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
