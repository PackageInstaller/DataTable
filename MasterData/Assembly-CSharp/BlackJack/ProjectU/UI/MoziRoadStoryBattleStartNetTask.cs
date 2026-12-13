using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class MoziRoadStoryBattleStartNetTask : MoziRoadNetTaskBase<MoziRoadStoryBattleStartNetTask>
{
	private int m_levelId;

	public List<BagItem> Rewards { get; private set; }

	public MoziRoadStoryBattleStartNetTask(int _1)
	{
		m_levelId = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendMotseStoryBattleStartReq(m_levelId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnMotseStoryBattleStart += OnStoryBattleStartAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnMotseStoryBattleStart -= OnStoryBattleStartAck;
	}

	private void OnStoryBattleStartAck(int _1, int _1, List<BagItem> _1)
	{
		Result = _1;
		Rewards = _1;
		OnTransactionComplete();
	}
}
