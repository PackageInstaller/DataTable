using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class OldRegionSweepNetTask : NetWorkTaskBase
{
	public int LevelId { get; private set; }

	public List<BagItem> PassRewards { get; private set; }

	public List<BagItem> AchievementRewards { get; private set; }

	public OldRegionSweepNetTask(int p1)
	{
		LevelId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnOldRegionSweepAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnOldRegionSweepAck -= OnAck;
		}
	}

	protected void OnAck(int p1, int p2, List<BagItem> p3, List<BagItem> p4)
	{
		Result = p1;
		LevelId = p2;
		PassRewards = p3;
		AchievementRewards = p4;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendOldRegionSweepReq(LevelId);
	}

	public List<BagItem> GetMergedRewards()
	{
		List<BagItem> list = new List<BagItem>();
		if (!PassRewards.IsNullOrEmpty())
		{
			list.AddRange(PassRewards);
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
