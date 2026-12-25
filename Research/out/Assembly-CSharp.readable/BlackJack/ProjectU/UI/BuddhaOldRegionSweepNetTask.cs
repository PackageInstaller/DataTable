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

	public BuddhaOldRegionSweepNetTask(int p1)
	{
		LevelId = p1;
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

	protected void OnAck(int p1, int p2, int p3, int p4, List<BagItem> p5, List<BagItem> p6)
	{
		Result = p1;
		LevelId = p2;
		OldHighestScore = p3;
		NewHighestScore = p4;
		DifficultyRewards = p5;
		AchievementRewards = p6;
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
			list.RemoveAll((BagItem p1) => p1.m_count <= 0);
			return BagItemHelper._0024vmB(list);
		}
		return list;
	}
}
