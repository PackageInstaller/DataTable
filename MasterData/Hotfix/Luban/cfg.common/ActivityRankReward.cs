using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class ActivityRankReward : BeanBase
{
	public readonly int Id;

	public readonly int ActivityRankControlId;

	public readonly int Type;

	public readonly int RankFirst;

	public readonly int RankSecond;

	public readonly Dictionary<int, int> Reward;

	public readonly int MailId;

	public readonly List<int> RewardShow;

	public const int __ID__ = -362116115;

	public ActivityRankReward(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		ActivityRankControlId = _buf.ReadInt();
		Type = _buf.ReadInt();
		RankFirst = _buf.ReadInt();
		RankSecond = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		Reward = new Dictionary<int, int>(num * 3 / 2);
		for (int i = 0; i < num; i++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			Reward.Add(key, value);
		}
		MailId = _buf.ReadInt();
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		RewardShow = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item = _buf.ReadInt();
			RewardShow.Add(item);
		}
	}

	public static ActivityRankReward DeserializeActivityRankReward(ByteBuf _buf)
	{
		return new ActivityRankReward(_buf);
	}

	public override int GetTypeId()
	{
		return -362116115;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",activityRankControlId:" + ActivityRankControlId + ",type:" + Type + ",rankFirst:" + RankFirst + ",rankSecond:" + RankSecond + ",reward:" + StringUtil.CollectionToString(Reward) + ",mailId:" + MailId + ",rewardShow:" + StringUtil.CollectionToString(RewardShow) + ",}";
	}
}
