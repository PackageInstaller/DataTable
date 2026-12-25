using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class WangZhiYuanBattleFinishNetTask : BattleFinishedNetTask
{
	public int LevelId { get; private set; }

	public BattleRecord Record { get; private set; }

	public WangZhiYuanBattleFinishNetTask(int p1, BattleRecord p2)
	{
		LevelId = p1;
		Record = p2;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendAbyssReappearBattleFinishReq(LevelId, Record);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnAbyssReappearBattleFinishAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnAbyssReappearBattleFinishAck -= OnAck;
	}

	private void OnAck(int p1)
	{
		m_result = p1;
		Result = p1;
		OnTransactionComplete();
	}
}
