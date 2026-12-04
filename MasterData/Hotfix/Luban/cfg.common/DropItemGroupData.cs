using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class DropItemGroupData : BeanBase
{
	public readonly int Id;

	public readonly List<int> DropIDs;

	public readonly List<int> TagList;

	public readonly List<int> Weights;

	public readonly float NormalPer;

	public readonly float KillAddPer;

	public const int __ID__ = 1818620132;

	public DropItemGroupData(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		DropIDs = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			DropIDs.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		TagList = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			TagList.Add(item2);
		}
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		Weights = new List<int>(num3);
		for (int k = 0; k < num3; k++)
		{
			int item3 = _buf.ReadInt();
			Weights.Add(item3);
		}
		NormalPer = _buf.ReadFloat();
		KillAddPer = _buf.ReadFloat();
	}

	public static DropItemGroupData DeserializeDropItemGroupData(ByteBuf _buf)
	{
		return new DropItemGroupData(_buf);
	}

	public override int GetTypeId()
	{
		return 1818620132;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",dropIDs:" + StringUtil.CollectionToString(DropIDs) + ",TagList:" + StringUtil.CollectionToString(TagList) + ",weights:" + StringUtil.CollectionToString(Weights) + ",normalPer:" + NormalPer + ",killAddPer:" + KillAddPer + ",}";
	}
}
