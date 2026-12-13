using System.Collections.Generic;

namespace BlackJack.ProjectU.UI;

public class JiuRuProBattleStartNetTask : NetWorkTaskBase<JiuRuProBattleStartNetTask>
{
	private readonly int m_activityId;

	private readonly int m_level;

	private readonly List<int> m_affixIds;

	public int BattleSceneId { get; private set; }

	public JiuRuProBattleStartNetTask(int _1, int _1, List<int> _1)
	{
		m_activityId = _1;
		m_level = _1;
		m_affixIds = _1;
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

	private void OnAck(int _1, int _1)
	{
		Result = _1;
		BattleSceneId = _1;
		OnTransactionComplete();
	}
}
