using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class MoziRoadStoryBattleStartNetTask : MoziRoadNetTaskBase<MoziRoadStoryBattleStartNetTask>
{
	private int m_levelId;

	public List<BagItem> Rewards { get; private set; }

	public MoziRoadStoryBattleStartNetTask(int p1)
	{
		m_levelId = p1;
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

	private void OnStoryBattleStartAck(int p1, int p2, List<BagItem> p3)
	{
		Result = p1;
		Rewards = p3;
		OnTransactionComplete();
	}
}
