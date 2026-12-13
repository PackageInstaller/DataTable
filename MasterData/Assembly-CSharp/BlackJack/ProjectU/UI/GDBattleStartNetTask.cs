using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class GDBattleStartNetTask : NetWorkTaskBase<GDBattleStartNetTask>
{
	private int m_entryId;

	private int m_levelId;

	private int m_difficulty;

	public List<BagItem> Rewards { get; private set; }

	public GDBattleStartNetTask(int _1, int _1, int _1 = 1)
	{
		m_entryId = _1;
		m_levelId = _1;
		m_difficulty = _1;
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

	private void OnAck(int _1, List<BagItem> _1)
	{
		Result = _1;
		Rewards = _1;
		OnTransactionComplete();
	}
}
