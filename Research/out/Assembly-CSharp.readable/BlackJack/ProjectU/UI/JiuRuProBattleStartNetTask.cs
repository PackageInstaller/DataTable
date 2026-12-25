using System.Collections.Generic;

namespace BlackJack.ProjectU.UI;

public class JiuRuProBattleStartNetTask : NetWorkTaskBase<JiuRuProBattleStartNetTask>
{
	private readonly int m_activityId;

	private readonly int m_level;

	private readonly List<int> m_affixIds;

	public int BattleSceneId { get; private set; }

	public JiuRuProBattleStartNetTask(int p1, int p2, List<int> p3)
	{
		m_activityId = p1;
		m_level = p2;
		m_affixIds = p3;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendJiuRuProBattleStartReq(m_activityId, m_level, m_affixIds);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnJiuRuProBattleStartAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnJiuRuProBattleStartAck -= OnAck;
	}

	private void OnAck(int p1, int p2)
	{
		Result = p1;
		BattleSceneId = p2;
		OnTransactionComplete();
	}
}
