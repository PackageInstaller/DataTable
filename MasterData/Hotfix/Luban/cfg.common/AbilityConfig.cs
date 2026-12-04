using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class AbilityConfig : BeanBase
{
	public readonly int Id;

	public readonly int IdNet;

	public readonly int Level;

	public readonly int SkillIcon;

	public readonly int AbilityType;

	public readonly int AbilitySlotType;

	public readonly int AbilityInputType;

	public readonly List<int> AbilityTagList;

	public readonly List<int> BlockTagList;

	public readonly int CDTime;

	public readonly int MaxStoreCount;

	public readonly int InitialCount;

	public readonly int MinActiveBetweenTime;

	public readonly List<int> InitPassiveGroup;

	public readonly List<int> RemovePassiveGroupWhenSkillRemove;

	public readonly List<int> InitGamePlayTagList;

	public readonly List<int> SkillPhaseIDList;

	public readonly Dictionary<int, int> ActiveTriggerPublicCDForID;

	public readonly Dictionary<int, int> ActiveTriggerPublicCDForSlot;

	public readonly int PublicCDForSlotType;

	public readonly int TriggerPassiveID;

	public readonly AbilityLayer AbilityLayer;

	public readonly int AbilityPriority;

	public readonly List<int> AbilityRegisterSPCondition;

	public readonly int AbilityListenSPCondition;

	public readonly int AbilitySPConditionSuccessLogic;

	public readonly int AbilitySPConditionFallback;

	public const int __ID__ = -924354007;

	public AbilityConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		IdNet = _buf.ReadInt();
		Level = _buf.ReadInt();
		SkillIcon = _buf.ReadInt();
		AbilityType = _buf.ReadInt();
		AbilitySlotType = _buf.ReadInt();
		AbilityInputType = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		AbilityTagList = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			AbilityTagList.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		BlockTagList = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			BlockTagList.Add(item2);
		}
		CDTime = _buf.ReadInt();
		MaxStoreCount = _buf.ReadInt();
		InitialCount = _buf.ReadInt();
		MinActiveBetweenTime = _buf.ReadInt();
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		InitPassiveGroup = new List<int>(num3);
		for (int k = 0; k < num3; k++)
		{
			int item3 = _buf.ReadInt();
			InitPassiveGroup.Add(item3);
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		RemovePassiveGroupWhenSkillRemove = new List<int>(num4);
		for (int l = 0; l < num4; l++)
		{
			int item4 = _buf.ReadInt();
			RemovePassiveGroupWhenSkillRemove.Add(item4);
		}
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		InitGamePlayTagList = new List<int>(num5);
		for (int m = 0; m < num5; m++)
		{
			int item5 = _buf.ReadInt();
			InitGamePlayTagList.Add(item5);
		}
		int num6 = Math.Min(_buf.ReadSize(), _buf.Size);
		SkillPhaseIDList = new List<int>(num6);
		for (int n = 0; n < num6; n++)
		{
			int item6 = _buf.ReadInt();
			SkillPhaseIDList.Add(item6);
		}
		int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
		ActiveTriggerPublicCDForID = new Dictionary<int, int>(num7 * 3 / 2);
		for (int num8 = 0; num8 < num7; num8++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			ActiveTriggerPublicCDForID.Add(key, value);
		}
		int num9 = Math.Min(_buf.ReadSize(), _buf.Size);
		ActiveTriggerPublicCDForSlot = new Dictionary<int, int>(num9 * 3 / 2);
		for (int num10 = 0; num10 < num9; num10++)
		{
			int key2 = _buf.ReadInt();
			int value2 = _buf.ReadInt();
			ActiveTriggerPublicCDForSlot.Add(key2, value2);
		}
		PublicCDForSlotType = _buf.ReadInt();
		TriggerPassiveID = _buf.ReadInt();
		AbilityLayer = (AbilityLayer)_buf.ReadInt();
		AbilityPriority = _buf.ReadInt();
		int num11 = Math.Min(_buf.ReadSize(), _buf.Size);
		AbilityRegisterSPCondition = new List<int>(num11);
		for (int num12 = 0; num12 < num11; num12++)
		{
			int item7 = _buf.ReadInt();
			AbilityRegisterSPCondition.Add(item7);
		}
		AbilityListenSPCondition = _buf.ReadInt();
		AbilitySPConditionSuccessLogic = _buf.ReadInt();
		AbilitySPConditionFallback = _buf.ReadInt();
	}

	public static AbilityConfig DeserializeAbilityConfig(ByteBuf _buf)
	{
		return new AbilityConfig(_buf);
	}

	public override int GetTypeId()
	{
		return -924354007;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",idNet:" + IdNet + ",level:" + Level + ",SkillIcon:" + SkillIcon + ",AbilityType:" + AbilityType + ",AbilitySlotType:" + AbilitySlotType + ",AbilityInputType:" + AbilityInputType + ",AbilityTagList:" + StringUtil.CollectionToString(AbilityTagList) + ",BlockTagList:" + StringUtil.CollectionToString(BlockTagList) + ",CDTime:" + CDTime + ",MaxStoreCount:" + MaxStoreCount + ",InitialCount:" + InitialCount + ",MinActiveBetweenTime:" + MinActiveBetweenTime + ",InitPassiveGroup:" + StringUtil.CollectionToString(InitPassiveGroup) + ",RemovePassiveGroupWhenSkillRemove:" + StringUtil.CollectionToString(RemovePassiveGroupWhenSkillRemove) + ",InitGamePlayTagList:" + StringUtil.CollectionToString(InitGamePlayTagList) + ",SkillPhaseIDList:" + StringUtil.CollectionToString(SkillPhaseIDList) + ",ActiveTriggerPublicCDForID:" + StringUtil.CollectionToString(ActiveTriggerPublicCDForID) + ",ActiveTriggerPublicCDForSlot:" + StringUtil.CollectionToString(ActiveTriggerPublicCDForSlot) + ",PublicCDForSlotType:" + PublicCDForSlotType + ",TriggerPassiveID:" + TriggerPassiveID + ",AbilityLayer:" + AbilityLayer.ToString() + ",AbilityPriority:" + AbilityPriority + ",AbilityRegisterSPCondition:" + StringUtil.CollectionToString(AbilityRegisterSPCondition) + ",AbilityListenSPCondition:" + AbilityListenSPCondition + ",AbilitySPConditionSuccessLogic:" + AbilitySPConditionSuccessLogic + ",AbilitySPConditionFallback:" + AbilitySPConditionFallback + ",}";
	}
}
