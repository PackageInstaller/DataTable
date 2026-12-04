using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class OnlineReward : BeanBase
{
	public readonly int Id;

	public readonly int ActivityId;

	public readonly int Time;

	public readonly Dictionary<int, int> RewardId;

	public const int __ID__ = 1392358053;

	public OnlineReward(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		ActivityId = _buf.ReadInt();
		Time = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		RewardId = new Dictionary<int, int>(num * 3 / 2);
		for (int i = 0; i < num; i++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			RewardId.Add(key, value);
		}
	}

	public static OnlineReward DeserializeOnlineReward(ByteBuf _buf)
	{
		return new OnlineReward(_buf);
	}

	public override int GetTypeId()
	{
		return 1392358053;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",activityId:" + ActivityId + ",time:" + Time + ",RewardId:" + StringUtil.CollectionToString(RewardId) + ",}";
	}
}
