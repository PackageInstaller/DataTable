using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class BPLevel : BeanBase
{
	public readonly int Id;

	public readonly int Belong;

	public readonly int LevelUplimit;

	public readonly int NeedExp;

	public readonly List<int> LvPurchase;

	public readonly int ExpMax;

	public const int __ID__ = -343162157;

	public BPLevel(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Belong = _buf.ReadInt();
		LevelUplimit = _buf.ReadInt();
		NeedExp = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		LvPurchase = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			LvPurchase.Add(item);
		}
		ExpMax = _buf.ReadInt();
	}

	public static BPLevel DeserializeBPLevel(ByteBuf _buf)
	{
		return new BPLevel(_buf);
	}

	public override int GetTypeId()
	{
		return -343162157;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",belong:" + Belong + ",LevelUplimit:" + LevelUplimit + ",NeedExp:" + NeedExp + ",LvPurchase:" + StringUtil.CollectionToString(LvPurchase) + ",ExpMax:" + ExpMax + ",}";
	}
}
