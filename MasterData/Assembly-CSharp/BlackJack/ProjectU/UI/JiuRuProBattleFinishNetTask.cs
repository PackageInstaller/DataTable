using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class JiuRuProBattleFinishNetTask : NetWorkTaskBase<JiuRuProBattleFinishNetTask>
{
	private readonly int m_activityId;

	private readonly int m_level;

	private readonly BattleRecord m_battleRecord;

	public JiuRuProBattleFinishNetTask(int _1, int _1, BattleRecord _1)
	{
		m_activityId = _1;
		m_level = _1;
		m_battleRecord = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendJiuRuProBattleFinishReq(m_activityId, m_level, m_battleRecord);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnJiuRuProBattleFinishAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnJiuRuProBattleFinishAck -= OnAck;
	}

	private void OnAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
