using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class UnRealSeaBattleNetTask : BattleFinishedNetTask
{
	private readonly BattleRecord m_record;

	private int m_activityId;

	private readonly int m_levelID;

	public List<BagItem> Rewards { get; private set; }

	public List<int> Achievements { get; private set; }

	public List<BagItem> AchievementRewards { get; private set; }

	public UnRealSeaBattleNetTask(int p1, int p2, BattleRecord p3)
	{
		m_activityId = p1;
		m_record = p3;
		m_levelID = p2;
		m_autoRetry = true;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnUnrealSeaBattleFinish += OnBattleFinishAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnUnrealSeaBattleFinish -= OnBattleFinishAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			return projectUPlayerContext.SendUnrealSeaBattleFinish(m_activityId, m_levelID, m_record);
		}
		return false;
	}

	private void OnBattleFinishAck(int p1, int p2, List<int> p3, List<BagItem> p4, List<BagItem> p5)
	{
		m_result = p1;
		Rewards = p4;
		Achievements = p3;
		AchievementRewards = p5;
		Stop();
	}
}
