using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class BuddhaOldRegionSweepNetTask : NetWorkTaskBase
{
	public int LevelId { get; private set; }

	public int OldHighestScore { get; private set; }

	public int NewHighestScore { get; private set; }

	public List<BagItem> DifficultyRewards { get; private set; }

	public List<BagItem> AchievementRewards { get; private set; }

	public BuddhaOldRegionSweepNetTask(int _1)
	{
		LevelId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnBuddhaQuickChallengeAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnBuddhaQuickChallengeAck -= OnAck;
		}
	}

	protected void OnAck(int _1, int _1, int _1, int _1, List<BagItem> _1, List<BagItem> _1)
	{
		Result = _1;
		LevelId = _1;
		OldHighestScore = _1;
		NewHighestScore = _1;
		DifficultyRewards = _1;
		AchievementRewards = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendBuddhaQuickChallengeReq(LevelId);
	}

	public List<BagItem> GetMergedRewards()
	{
		List<BagItem> list = new List<BagItem>();
		if (!DifficultyRewards.IsNullOrEmpty())
		{
			list.AddRange(DifficultyRewards);
		}
		if (!AchievementRewards.IsNullOrEmpty())
		{
			list.AddRange(AchievementRewards);
		}
		if (list.Count > 0)
		{
			list.RemoveAll((BagItem bagItem) => bagItem.m_count <= 0);
			return BagItemHelper._0024MLB(list);
		}
		return list;
	}
}
