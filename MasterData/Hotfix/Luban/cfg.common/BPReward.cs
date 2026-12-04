using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class BPReward : BeanBase
{
	public readonly int Id;

	public readonly int BPId;

	public readonly int Level;

	public readonly Dictionary<int, int> Reward;

	public readonly int Type;

	public const int __ID__ = -1876291136;

	public BPReward(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		BPId = _buf.ReadInt();
		Level = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		Reward = new Dictionary<int, int>(num * 3 / 2);
		for (int i = 0; i < num; i++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			Reward.Add(key, value);
		}
		Type = _buf.ReadInt();
	}

	public static BPReward DeserializeBPReward(ByteBuf _buf)
	{
		return new BPReward(_buf);
	}

	public override int GetTypeId()
	{
		return -1876291136;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",BPId:" + BPId + ",Level:" + Level + ",Reward:" + StringUtil.CollectionToString(Reward) + ",type:" + Type + ",}";
	}
}
