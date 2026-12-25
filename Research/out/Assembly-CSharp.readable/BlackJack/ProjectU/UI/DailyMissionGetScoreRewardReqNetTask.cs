using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class DailyMissionGetScoreRewardReqNetTask : MissionNetTask
{
	private List<int> m_scores = new List<int>();

	public List<BagItem> Rewards { get; private set; }

	public DailyMissionGetScoreRewardReqNetTask(List<int> p1)
	{
		m_scores.AddRange(p1);
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendDailyMissionGetScoreRewardReq(m_scores);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnDailyMissionGetScoreRewardAck += OnMissionCompletedAllConfirmAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnDailyMissionGetScoreRewardAck -= OnMissionCompletedAllConfirmAck;
	}

	private void OnMissionCompletedAllConfirmAck(int p1, List<int> p2, List<BagItem> p3)
	{
		Rewards = p3;
		OnMessageAck(p1);
	}
}
