using System;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class ActivityRankControl : BeanBase
{
	public readonly int Id;

	public readonly int ActivityId;

	public readonly int[] ModeIdList;

	public readonly int RefreshType;

	public readonly int RankId;

	public readonly int RewardMiniCount;

	public const int __ID__ = 1510195295;

	public ActivityRankControl(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		ActivityId = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		ModeIdList = new int[num];
		for (int i = 0; i < num; i++)
		{
			int num2 = _buf.ReadInt();
			ModeIdList[i] = num2;
		}
		RefreshType = _buf.ReadInt();
		RankId = _buf.ReadInt();
		RewardMiniCount = _buf.ReadInt();
	}

	public static ActivityRankControl DeserializeActivityRankControl(ByteBuf _buf)
	{
		return new ActivityRankControl(_buf);
	}

	public override int GetTypeId()
	{
		return 1510195295;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",activityId:" + ActivityId + ",modeIdList:" + StringUtil.CollectionToString(ModeIdList) + ",refreshType:" + RefreshType + ",rankId:" + RankId + ",rewardMiniCount:" + RewardMiniCount + ",}";
	}
}
