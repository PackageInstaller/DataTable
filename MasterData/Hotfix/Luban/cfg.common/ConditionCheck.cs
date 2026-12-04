using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class ConditionCheck : BeanBase
{
	public readonly int Id;

	public readonly int Source;

	public readonly int Type;

	public readonly int CheckLogic;

	public readonly List<int> ParamA;

	public readonly List<int> ParamB;

	public const int __ID__ = 1227540272;

	public ConditionCheck(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Source = _buf.ReadInt();
		Type = _buf.ReadInt();
		CheckLogic = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		ParamA = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			ParamA.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		ParamB = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			ParamB.Add(item2);
		}
	}

	public static ConditionCheck DeserializeConditionCheck(ByteBuf _buf)
	{
		return new ConditionCheck(_buf);
	}

	public override int GetTypeId()
	{
		return 1227540272;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",source:" + Source + ",type:" + Type + ",checkLogic:" + CheckLogic + ",paramA:" + StringUtil.CollectionToString(ParamA) + ",paramB:" + StringUtil.CollectionToString(ParamB) + ",}";
	}
}
