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

	public UnRealSeaBattleNetTask(int _1, int _1, BattleRecord _1)
	{
		m_activityId = _1;
		m_record = _1;
		m_levelID = _1;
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

	private void OnBattleFinishAck(int _1, int _1, List<int> _1, List<BagItem> _1, List<BagItem> _1)
	{
		m_result = _1;
		Rewards = _1;
		Achievements = _1;
		AchievementRewards = _1;
		Stop();
	}
}
