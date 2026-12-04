using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class InstantFireBehavior : BeanBase
{
	public readonly int Id;

	public readonly int BehaviourType;

	public readonly int BehaviorIndex;

	public readonly List<int> ParamA;

	public readonly List<int> ParamB;

	public const int __ID__ = -704152954;

	public InstantFireBehavior(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		BehaviourType = _buf.ReadInt();
		BehaviorIndex = _buf.ReadInt();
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

	public static InstantFireBehavior DeserializeInstantFireBehavior(ByteBuf _buf)
	{
		return new InstantFireBehavior(_buf);
	}

	public override int GetTypeId()
	{
		return -704152954;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",behaviourType:" + BehaviourType + ",behaviorIndex:" + BehaviorIndex + ",paramA:" + StringUtil.CollectionToString(ParamA) + ",paramB:" + StringUtil.CollectionToString(ParamB) + ",}";
	}
}
