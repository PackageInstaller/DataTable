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

	public OldRegionSweepNetTask(int _1)
	{
		LevelId = _1;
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

	protected void OnAck(int _1, int _1, List<BagItem> _1, List<BagItem> _1)
	{
		Result = _1;
		LevelId = _1;
		PassRewards = _1;
		AchievementRewards = _1;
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
			list.RemoveAll((BagItem bagItem) => bagItem.m_count <= 0);
			return BagItemHelper._0024NKB(list);
		}
		return list;
	}
}
