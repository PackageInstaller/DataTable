using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class InfinityModeExporeLevel : BeanBase
{
	public readonly int Id;

	public readonly int Exp;

	public readonly Dictionary<int, int> Reward;

	public const int __ID__ = 459753169;

	public InfinityModeExporeLevel(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Exp = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		Reward = new Dictionary<int, int>(num * 3 / 2);
		for (int i = 0; i < num; i++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			Reward.Add(key, value);
		}
	}

	public static InfinityModeExporeLevel DeserializeInfinityModeExporeLevel(ByteBuf _buf)
	{
		return new InfinityModeExporeLevel(_buf);
	}

	public override int GetTypeId()
	{
		return 459753169;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",exp:" + Exp + ",reward:" + StringUtil.CollectionToString(Reward) + ",}";
	}
}
