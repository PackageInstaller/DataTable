using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class AbilityPhaseConfig : BeanBase
{
	public readonly int Id;

	public readonly int SkillIcon;

	public readonly int ConsumeUsageCount;

	public readonly int OverrideCdTime;

	public readonly List<int> CdFreezeMode;

	public readonly string ActiveExecuteTimeline;

	public readonly int EventCancelType;

	public readonly int SkillLogicTime;

	public readonly int AcceptPreInputTime;

	public readonly List<int> ActivePassiveGroup;

	public readonly List<int> RemovePassiveGroupWhenDeActive;

	public readonly List<int> ActiveGamePlayTagList;

	public readonly List<int> ActiveSkillActionList;

	public readonly int InputType;

	public readonly List<int> InputTypeParamA;

	public readonly List<int> InputTypeParamB;

	public const int __ID__ = -1165725162;

	public AbilityPhaseConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		SkillIcon = _buf.ReadInt();
		ConsumeUsageCount = _buf.ReadInt();
		OverrideCdTime = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		CdFreezeMode = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			CdFreezeMode.Add(item);
		}
		ActiveExecuteTimeline = _buf.ReadString();
		EventCancelType = _buf.ReadInt();
		SkillLogicTime = _buf.ReadInt();
		AcceptPreInputTime = _buf.ReadInt();
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		ActivePassiveGroup = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			ActivePassiveGroup.Add(item2);
		}
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		RemovePassiveGroupWhenDeActive = new List<int>(num3);
		for (int k = 0; k < num3; k++)
		{
			int item3 = _buf.ReadInt();
			RemovePassiveGroupWhenDeActive.Add(item3);
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		ActiveGamePlayTagList = new List<int>(num4);
		for (int l = 0; l < num4; l++)
		{
			int item4 = _buf.ReadInt();
			ActiveGamePlayTagList.Add(item4);
		}
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		ActiveSkillActionList = new List<int>(num5);
		for (int m = 0; m < num5; m++)
		{
			int item5 = _buf.ReadInt();
			ActiveSkillActionList.Add(item5);
		}
		InputType = _buf.ReadInt();
		int num6 = Math.Min(_buf.ReadSize(), _buf.Size);
		InputTypeParamA = new List<int>(num6);
		for (int n = 0; n < num6; n++)
		{
			int item6 = _buf.ReadInt();
			InputTypeParamA.Add(item6);
		}
		int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
		InputTypeParamB = new List<int>(num7);
		for (int num8 = 0; num8 < num7; num8++)
		{
			int item7 = _buf.ReadInt();
			InputTypeParamB.Add(item7);
		}
	}

	public static AbilityPhaseConfig DeserializeAbilityPhaseConfig(ByteBuf _buf)
	{
		return new AbilityPhaseConfig(_buf);
	}

	public override int GetTypeId()
	{
		return -1165725162;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",SkillIcon:" + SkillIcon + ",ConsumeUsageCount:" + ConsumeUsageCount + ",OverrideCdTime:" + OverrideCdTime + ",CdFreezeMode:" + StringUtil.CollectionToString(CdFreezeMode) + ",ActiveExecuteTimeline:" + ActiveExecuteTimeline + ",EventCancelType:" + EventCancelType + ",SkillLogicTime:" + SkillLogicTime + ",AcceptPreInputTime:" + AcceptPreInputTime + ",ActivePassiveGroup:" + StringUtil.CollectionToString(ActivePassiveGroup) + ",RemovePassiveGroupWhenDeActive:" + StringUtil.CollectionToString(RemovePassiveGroupWhenDeActive) + ",ActiveGamePlayTagList:" + StringUtil.CollectionToString(ActiveGamePlayTagList) + ",ActiveSkillActionList:" + StringUtil.CollectionToString(ActiveSkillActionList) + ",InputType:" + InputType + ",InputTypeParamA:" + StringUtil.CollectionToString(InputTypeParamA) + ",InputTypeParamB:" + StringUtil.CollectionToString(InputTypeParamB) + ",}";
	}
}
