using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class SummonedInstance : BeanBase
{
	public readonly int Id;

	public readonly string Desc;

	public readonly int GroupType;

	public readonly int SurviveCntType;

	public readonly int SurviveCount;

	public readonly int OverSurviveRangeOper;

	public readonly int SurviveTime;

	public readonly int ClearType;

	public readonly int BasePropInitType;

	public readonly int BasePropParam;

	public readonly int SeniorPropInitType;

	public readonly int SeniorPropParam;

	public readonly List<int> HurtBelong;

	public readonly List<int> BeHurtBelong;

	public readonly int MonsterTypeId;

	public readonly string BehaviorTreePath;

	public readonly List<int> PassiveSkillGroupIds;

	public readonly Dictionary<int, int> SkillGroupItem;

	public readonly int Exp;

	public readonly int SliderValue;

	public const int __ID__ = -771423304;

	public SummonedInstance(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Desc = _buf.ReadString();
		GroupType = _buf.ReadInt();
		SurviveCntType = _buf.ReadInt();
		SurviveCount = _buf.ReadInt();
		OverSurviveRangeOper = _buf.ReadInt();
		SurviveTime = _buf.ReadInt();
		ClearType = _buf.ReadInt();
		BasePropInitType = _buf.ReadInt();
		BasePropParam = _buf.ReadInt();
		SeniorPropInitType = _buf.ReadInt();
		SeniorPropParam = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		HurtBelong = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			HurtBelong.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		BeHurtBelong = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			BeHurtBelong.Add(item2);
		}
		MonsterTypeId = _buf.ReadInt();
		BehaviorTreePath = _buf.ReadString();
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		PassiveSkillGroupIds = new List<int>(num3);
		for (int k = 0; k < num3; k++)
		{
			int item3 = _buf.ReadInt();
			PassiveSkillGroupIds.Add(item3);
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		SkillGroupItem = new Dictionary<int, int>(num4 * 3 / 2);
		for (int l = 0; l < num4; l++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			SkillGroupItem.Add(key, value);
		}
		Exp = _buf.ReadInt();
		SliderValue = _buf.ReadInt();
	}

	public static SummonedInstance DeserializeSummonedInstance(ByteBuf _buf)
	{
		return new SummonedInstance(_buf);
	}

	public override int GetTypeId()
	{
		return -771423304;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",desc:" + Desc + ",groupType:" + GroupType + ",surviveCntType:" + SurviveCntType + ",surviveCount:" + SurviveCount + ",overSurviveRangeOper:" + OverSurviveRangeOper + ",surviveTime:" + SurviveTime + ",clearType:" + ClearType + ",basePropInitType:" + BasePropInitType + ",basePropParam:" + BasePropParam + ",seniorPropInitType:" + SeniorPropInitType + ",seniorPropParam:" + SeniorPropParam + ",hurtBelong:" + StringUtil.CollectionToString(HurtBelong) + ",beHurtBelong:" + StringUtil.CollectionToString(BeHurtBelong) + ",monsterTypeId:" + MonsterTypeId + ",behaviorTreePath:" + BehaviorTreePath + ",passiveSkillGroupIds:" + StringUtil.CollectionToString(PassiveSkillGroupIds) + ",skillGroupItem:" + StringUtil.CollectionToString(SkillGroupItem) + ",exp:" + Exp + ",sliderValue:" + SliderValue + ",}";
	}
}
