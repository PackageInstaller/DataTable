using System.Collections.Generic;
using Protocal.Cs;
using XLua;

namespace Lens.Gameplay.UI.Manager.Reward;

[LuaCallCSharp(GenFlag.No)]
public class RewardShowBundle
{
	public int src;

	public List<RewardCommonItem> rewards = new List<RewardCommonItem>();

	public bool ignoreQueueCheck;

	public bool showPetEggAsNormalReward;

	public int rewardShowType;

	public bool rewardShowTypeSpecified;

	public bool? forceShow;

	public string title;

	public bool replaceIfSame;

	public void ConstructOne(ulong guid, int itemid, int itemnum, int itemtype)
	{
		rewards = new List<RewardCommonItem>
		{
			new RewardCommonItem
			{
				guid = guid,
				itemid = itemid,
				itemnum = itemnum,
				itemtype = itemtype
			}
		};
	}

	public static RewardShowBundle Create(List<Protocal.Cs.CommonItem> dataList, int src, bool forceShow, string title, bool ignoreQueueCheck, DataConst.rewardShowType rewardShowType)
	{
		RewardShowBundle rewardShowBundle = new RewardShowBundle
		{
			src = src,
			ignoreQueueCheck = ignoreQueueCheck,
			title = title,
			forceShow = forceShow,
			rewardShowType = (int)rewardShowType
		};
		rewardShowBundle.rewardShowTypeSpecified = rewardShowBundle.rewardShowType != 0;
		rewardShowBundle.rewards = RewardCommonItem.FromProtocalCommonItemList(dataList);
		return rewardShowBundle;
	}

	public static RewardShowBundle Create(List<CommonItem> dataList, int src, bool forceShow, string title, bool ignoreQueueCheck, DataConst.rewardShowType rewardShowType)
	{
		RewardShowBundle rewardShowBundle = new RewardShowBundle
		{
			src = src,
			ignoreQueueCheck = ignoreQueueCheck,
			title = title,
			forceShow = forceShow,
			rewardShowType = (int)rewardShowType
		};
		rewardShowBundle.rewardShowTypeSpecified = rewardShowBundle.rewardShowType != 0;
		rewardShowBundle.rewards = RewardCommonItem.FromCommonItemList(dataList);
		return rewardShowBundle;
	}

	public static RewardShowBundle Create(Rewards rewards)
	{
		return new RewardShowBundle
		{
			src = (int)rewards.src,
			rewards = RewardCommonItem.FromProtocalCommonItemList(rewards.rewards)
		};
	}

	public void ConstructList(object dataList)
	{
		rewards = new List<RewardCommonItem>();
		if (dataList != null)
		{
			if (dataList is List<RewardCommonItem> collection)
			{
				rewards.AddRange(collection);
			}
			else if (dataList is LuaTable table)
			{
				rewards = RewardCommonItem.FromLuaTable(table);
			}
			else if (dataList is IEnumerable<RewardCommonItem> collection2)
			{
				rewards.AddRange(collection2);
			}
		}
	}
}
