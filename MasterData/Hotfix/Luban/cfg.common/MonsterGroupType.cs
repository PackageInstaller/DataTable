using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class MonsterGroupType : BeanBase
{
	public readonly int Id;

	public readonly string GroupTypeNote;

	public readonly List<int> GroupID;

	public readonly List<int> Weights;

	public const int __ID__ = 1206870370;

	public MonsterGroupType(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		GroupTypeNote = _buf.ReadString();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		GroupID = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			GroupID.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		Weights = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			Weights.Add(item2);
		}
	}

	public static MonsterGroupType DeserializeMonsterGroupType(ByteBuf _buf)
	{
		return new MonsterGroupType(_buf);
	}

	public override int GetTypeId()
	{
		return 1206870370;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",groupTypeNote:" + GroupTypeNote + ",groupID:" + StringUtil.CollectionToString(GroupID) + ",weights:" + StringUtil.CollectionToString(Weights) + ",}";
	}
}
