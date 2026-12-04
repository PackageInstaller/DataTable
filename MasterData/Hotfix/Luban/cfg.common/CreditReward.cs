using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class CreditReward : BeanBase
{
	public readonly int Id;

	public readonly List<int> ScoreRange;

	public readonly Dictionary<int, int> Reward;

	public readonly List<int> Limit;

	public const int __ID__ = -923004213;

	public CreditReward(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		ScoreRange = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			ScoreRange.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		Reward = new Dictionary<int, int>(num2 * 3 / 2);
		for (int j = 0; j < num2; j++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			Reward.Add(key, value);
		}
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		Limit = new List<int>(num3);
		for (int k = 0; k < num3; k++)
		{
			int item2 = _buf.ReadInt();
			Limit.Add(item2);
		}
	}

	public static CreditReward DeserializeCreditReward(ByteBuf _buf)
	{
		return new CreditReward(_buf);
	}

	public override int GetTypeId()
	{
		return -923004213;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ Id:" + Id + ",ScoreRange:" + StringUtil.CollectionToString(ScoreRange) + ",Reward:" + StringUtil.CollectionToString(Reward) + ",Limit:" + StringUtil.CollectionToString(Limit) + ",}";
	}
}
