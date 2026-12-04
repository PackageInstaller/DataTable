using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class AoeBehaviorConfig : BeanBase
{
	public readonly int Id;

	public readonly int BehaviorType;

	public readonly List<int> LogicParamA;

	public readonly List<int> LogicParamB;

	public readonly List<int> LogicParamC;

	public readonly List<int> LogicParamD;

	public readonly int BehaviorIndex;

	public readonly List<int> ParamA;

	public readonly List<int> ParamB;

	public readonly List<int> ParamC;

	public readonly List<int> ParamD;

	public const int __ID__ = 2099391656;

	public AoeBehaviorConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		BehaviorType = _buf.ReadInt();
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
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		LogicParamD = new List<int>(num4);
		for (int l = 0; l < num4; l++)
		{
			int item4 = _buf.ReadInt();
			LogicParamD.Add(item4);
		}
		BehaviorIndex = _buf.ReadInt();
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		ParamA = new List<int>(num5);
		for (int m = 0; m < num5; m++)
		{
			int item5 = _buf.ReadInt();
			ParamA.Add(item5);
		}
		int num6 = Math.Min(_buf.ReadSize(), _buf.Size);
		ParamB = new List<int>(num6);
		for (int n = 0; n < num6; n++)
		{
			int item6 = _buf.ReadInt();
			ParamB.Add(item6);
		}
		int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
		ParamC = new List<int>(num7);
		for (int num8 = 0; num8 < num7; num8++)
		{
			int item7 = _buf.ReadInt();
			ParamC.Add(item7);
		}
		int num9 = Math.Min(_buf.ReadSize(), _buf.Size);
		ParamD = new List<int>(num9);
		for (int num10 = 0; num10 < num9; num10++)
		{
			int item8 = _buf.ReadInt();
			ParamD.Add(item8);
		}
	}

	public static AoeBehaviorConfig DeserializeAoeBehaviorConfig(ByteBuf _buf)
	{
		return new AoeBehaviorConfig(_buf);
	}

	public override int GetTypeId()
	{
		return 2099391656;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",behaviorType:" + BehaviorType + ",LogicParamA:" + StringUtil.CollectionToString(LogicParamA) + ",LogicParamB:" + StringUtil.CollectionToString(LogicParamB) + ",LogicParamC:" + StringUtil.CollectionToString(LogicParamC) + ",LogicParamD:" + StringUtil.CollectionToString(LogicParamD) + ",behaviorIndex:" + BehaviorIndex + ",paramA:" + StringUtil.CollectionToString(ParamA) + ",paramB:" + StringUtil.CollectionToString(ParamB) + ",paramC:" + StringUtil.CollectionToString(ParamC) + ",paramD:" + StringUtil.CollectionToString(ParamD) + ",}";
	}
}
