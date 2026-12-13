using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class DailyMissionGetScoreRewardReqNetTask : MissionNetTask
{
	private List<int> m_scores = new List<int>();

	public List<BagItem> Rewards { get; private set; }

	public DailyMissionGetScoreRewardReqNetTask(List<int> _1)
	{
		m_scores.AddRange(_1);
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

	private void OnMissionCompletedAllConfirmAck(int _1, List<int> _1, List<BagItem> _1)
	{
		Rewards = _1;
		OnMessageAck(_1);
	}
}
