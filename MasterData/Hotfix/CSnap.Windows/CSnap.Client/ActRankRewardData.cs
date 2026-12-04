using System.Collections.Generic;
using CSnap.Core;
using cfg.common;

namespace CSnap.Client;

public struct ActRankRewardData
{
	private enum ERankRewardType
	{
		TopRankReward = 1,
		RangeRankReward
	}

	public List<ActivityRankReward> topRewardList;

	public List<ActivityRankReward> rankRangeRewardList;

	public void Init()
	{
		topRewardList = CollectionPool<List<ActivityRankReward>, ActivityRankReward>.Get();
		rankRangeRewardList = CollectionPool<List<ActivityRankReward>, ActivityRankReward>.Get();
	}

	public void CreateRankRewardData(int actRankCtrId)
	{
		foreach (ActivityRankReward data in PbConfigManager.GetTables().TbActivityRankReward.DataList)
		{
			if (data.ActivityRankControlId == actRankCtrId)
			{
				if (data.Type == 1)
				{
					topRewardList.Add(data);
				}
				else if (data.Type == 2)
				{
					rankRangeRewardList.Add(data);
				}
			}
		}
		if (topRewardList.Count > 0)
		{
			topRewardList.Sort(SortReward);
		}
		if (rankRangeRewardList.Count > 0)
		{
			rankRangeRewardList.Sort(SortReward);
		}
	}

	private int SortReward(ActivityRankReward a, ActivityRankReward b)
	{
		return a.RankFirst - b.RankFirst;
	}

	public void Dispose()
	{
		if (topRewardList != null)
		{
			CollectionPool<List<ActivityRankReward>, ActivityRankReward>.Release(topRewardList);
			topRewardList = null;
		}
		if (rankRangeRewardList != null)
		{
			CollectionPool<List<ActivityRankReward>, ActivityRankReward>.Release(rankRangeRewardList);
			rankRangeRewardList = null;
		}
	}
}
