using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class WangZhiYuanBattleFinishNetTask : BattleFinishedNetTask
{
	public int LevelId { get; private set; }

	public BattleRecord Record { get; private set; }

	public WangZhiYuanBattleFinishNetTask(int _1, BattleRecord _1)
	{
		LevelId = _1;
		Record = _1;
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

	private void OnAck(int _1)
	{
		m_result = _1;
		Result = _1;
		OnTransactionComplete();
	}
}
