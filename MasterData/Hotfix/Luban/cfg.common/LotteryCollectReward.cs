using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class LotteryCollectReward : BeanBase
{
	public readonly int Id;

	public readonly List<int> TargetIdList;

	public readonly Dictionary<int, int> Rewards;

	public readonly List<int> FirstGift;

	public readonly int MainTabImg;

	public const int __ID__ = -197401485;

	public LotteryCollectReward(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		TargetIdList = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			TargetIdList.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		Rewards = new Dictionary<int, int>(num2 * 3 / 2);
		for (int j = 0; j < num2; j++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			Rewards.Add(key, value);
		}
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		FirstGift = new List<int>(num3);
		for (int k = 0; k < num3; k++)
		{
			int item2 = _buf.ReadInt();
			FirstGift.Add(item2);
		}
		MainTabImg = _buf.ReadInt();
	}

	public static LotteryCollectReward DeserializeLotteryCollectReward(ByteBuf _buf)
	{
		return new LotteryCollectReward(_buf);
	}

	public override int GetTypeId()
	{
		return -197401485;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",TargetIdList:" + StringUtil.CollectionToString(TargetIdList) + ",rewards:" + StringUtil.CollectionToString(Rewards) + ",FirstGift:" + StringUtil.CollectionToString(FirstGift) + ",MainTabImg:" + MainTabImg + ",}";
	}
}
