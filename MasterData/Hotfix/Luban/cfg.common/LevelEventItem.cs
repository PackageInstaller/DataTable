using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class LevelEventItem : BeanBase
{
	public readonly int Id;

	public readonly int EXP;

	public readonly List<int> LogicParamA;

	public readonly List<int> LogicParamB;

	public readonly List<int> LogicParamC;

	public const int __ID__ = -1750334420;

	public LevelEventItem(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		EXP = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		LogicParamA = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			LogicParamA.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		LogicParamB = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			LogicParamB.Add(item2);
		}
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		LogicParamC = new List<int>(num3);
		for (int k = 0; k < num3; k++)
		{
			int item3 = _buf.ReadInt();
			LogicParamC.Add(item3);
		}
	}

	public static LevelEventItem DeserializeLevelEventItem(ByteBuf _buf)
	{
		return new LevelEventItem(_buf);
	}

	public override int GetTypeId()
	{
		return -1750334420;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",EXP:" + EXP + ",LogicParamA:" + StringUtil.CollectionToString(LogicParamA) + ",LogicParamB:" + StringUtil.CollectionToString(LogicParamB) + ",LogicParamC:" + StringUtil.CollectionToString(LogicParamC) + ",}";
	}
}
