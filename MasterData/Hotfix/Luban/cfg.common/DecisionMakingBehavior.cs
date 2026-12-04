using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class DecisionMakingBehavior : BeanBase
{
	public readonly int Id;

	public readonly List<float> KillScore;

	public readonly List<float> AdvantageScore;

	public readonly int RangeCondition;

	public readonly int ExecutionBehavior;

	public const int __ID__ = -1986709220;

	public DecisionMakingBehavior(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		KillScore = new List<float>(num);
		for (int i = 0; i < num; i++)
		{
			float item = _buf.ReadFloat();
			KillScore.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		AdvantageScore = new List<float>(num2);
		for (int j = 0; j < num2; j++)
		{
			float item2 = _buf.ReadFloat();
			AdvantageScore.Add(item2);
		}
		RangeCondition = _buf.ReadInt();
		ExecutionBehavior = _buf.ReadInt();
	}

	public static DecisionMakingBehavior DeserializeDecisionMakingBehavior(ByteBuf _buf)
	{
		return new DecisionMakingBehavior(_buf);
	}

	public override int GetTypeId()
	{
		return -1986709220;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",killScore:" + StringUtil.CollectionToString(KillScore) + ",advantageScore:" + StringUtil.CollectionToString(AdvantageScore) + ",rangeCondition:" + RangeCondition + ",executionBehavior:" + ExecutionBehavior + ",}";
	}
}
