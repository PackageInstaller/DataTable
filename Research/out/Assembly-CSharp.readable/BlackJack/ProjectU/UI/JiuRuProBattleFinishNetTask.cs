using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class JiuRuProBattleFinishNetTask : NetWorkTaskBase<JiuRuProBattleFinishNetTask>
{
	private readonly int m_activityId;

	private readonly int m_level;

	private readonly BattleRecord m_battleRecord;

	public JiuRuProBattleFinishNetTask(int p1, int p2, BattleRecord p3)
	{
		m_activityId = p1;
		m_level = p2;
		m_battleRecord = p3;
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

	private void OnAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
