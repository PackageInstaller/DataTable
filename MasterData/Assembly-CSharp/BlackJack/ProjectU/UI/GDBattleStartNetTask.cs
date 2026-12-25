using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class GDBattleStartNetTask : NetWorkTaskBase<GDBattleStartNetTask>
{
	private int m_entryId;

	private int m_levelId;

	private int m_difficulty;

	public List<BagItem> Rewards { get; private set; }

	public GDBattleStartNetTask(int p1, int p2, int p3 = 1)
	{
		m_entryId = p1;
		m_levelId = p2;
		m_difficulty = p3;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendGDTribulationBattleStartReq(m_entryId, m_levelId, m_difficulty);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnGDTribulationBattleStartAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnGDTribulationBattleStartAck -= OnAck;
	}

	private void OnAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		Rewards = p2;
		OnTransactionComplete();
	}
}
