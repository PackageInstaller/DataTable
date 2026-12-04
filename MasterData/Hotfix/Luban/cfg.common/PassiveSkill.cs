using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class PassiveSkill : BeanBase
{
	public readonly int Id;

	public readonly string SkillDescribe;

	public readonly int UseEffectTeamColor;

	public readonly int SkillEffect;

	public readonly int MonsterSkillEffect;

	public readonly List<int> SkillEffectBias;

	public readonly string EffectSocketName;

	public readonly int TriggerSkillEffect;

	public readonly int MonsterTriggerSkillEffect;

	public readonly List<int> TriggerSkillEffectBias;

	public readonly string TriggerEffectSocketName;

	public readonly int SkillShaderEffect;

	public readonly string SkillIcon;

	public readonly int Priority;

	public readonly int MaxLevel;

	public readonly List<int> OppositionIDList;

	public readonly List<int> OppositionTagList;

	public readonly int OppositionDeal;

	public readonly List<int> BlockIDList;

	public readonly List<int> BlockTagList;

	public readonly int BlockWhenOwnerDead;

	public readonly int CdReduceType;

	public readonly int CdTime;

	public readonly int TickTime;

	public readonly int LifeTime;

	public readonly int AddStackRefreshType;

	public readonly int StackRefrshActiveType;

	public readonly int RemoveStackType;

	public readonly int IsNeedRemoveWhenActive;

	public readonly int IsRemoveBindingBuff;

	public readonly int IsRemoveBindingSkill;

	public readonly int SkillType;

	public readonly List<int> PassiveTag;

	public readonly List<int> EntityGamPlayTag;

	public readonly int EventType;

	public readonly int EventRate;

	public readonly List<int> EventParamA;

	public readonly List<int> EventParamB;

	public readonly List<int> EventParamC;

	public readonly List<int> EventParamD;

	public readonly List<int> EventParamE;

	public readonly int RemoveEventType;

	public readonly List<int> EventRemoveParamA;

	public readonly List<int> EventRemoveParamB;

	public readonly List<int> EventRemoveParamC;

	public readonly List<int> EventRemoveParamD;

	public readonly List<int> EventRemoveParamE;

	public readonly int ConditionGroupId;

	public readonly int ConditionalItem;

	public readonly int ConditionalASource;

	public readonly int ConditionalAType;

	public readonly int ConditionalACheckLogic;

	public readonly List<int> ConditionalAParamA;

	public readonly List<int> ConditionalAParamB;

	public readonly int ConditionalBSource;

	public readonly int ConditionalBType;

	public readonly int ConditionalBCheckLogic;

	public readonly List<int> ConditionalBParamA;

	public readonly List<int> ConditionalBParamB;

	public readonly int SoundEffectTarget;

	public readonly string SoundEffectFadein;

	public readonly string SoundEffectFadeout;

	public readonly List<int> SkillActionList;

	public readonly List<int> RemoveSkillActionList;

	public readonly bool ApplyScopeAavtar;

	public readonly List<int> DynamicIcon;

	public readonly int RemoveWhenRoundSwitch;

	public readonly int ClientTickIndependent;

	public const int __ID__ = -552741203;

	public PassiveSkill(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		SkillDescribe = _buf.ReadString();
		UseEffectTeamColor = _buf.ReadInt();
		SkillEffect = _buf.ReadInt();
		MonsterSkillEffect = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		SkillEffectBias = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			SkillEffectBias.Add(item);
		}
		EffectSocketName = _buf.ReadString();
		TriggerSkillEffect = _buf.ReadInt();
		MonsterTriggerSkillEffect = _buf.ReadInt();
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		TriggerSkillEffectBias = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			TriggerSkillEffectBias.Add(item2);
		}
		TriggerEffectSocketName = _buf.ReadString();
		SkillShaderEffect = _buf.ReadInt();
		SkillIcon = _buf.ReadString();
		Priority = _buf.ReadInt();
		MaxLevel = _buf.ReadInt();
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		OppositionIDList = new List<int>(num3);
		for (int k = 0; k < num3; k++)
		{
			int item3 = _buf.ReadInt();
			OppositionIDList.Add(item3);
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		OppositionTagList = new List<int>(num4);
		for (int l = 0; l < num4; l++)
		{
			int item4 = _buf.ReadInt();
			OppositionTagList.Add(item4);
		}
		OppositionDeal = _buf.ReadInt();
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		BlockIDList = new List<int>(num5);
		for (int m = 0; m < num5; m++)
		{
			int item5 = _buf.ReadInt();
			BlockIDList.Add(item5);
		}
		int num6 = Math.Min(_buf.ReadSize(), _buf.Size);
		BlockTagList = new List<int>(num6);
		for (int n = 0; n < num6; n++)
		{
			int item6 = _buf.ReadInt();
			BlockTagList.Add(item6);
		}
		BlockWhenOwnerDead = _buf.ReadInt();
		CdReduceType = _buf.ReadInt();
		CdTime = _buf.ReadInt();
		TickTime = _buf.ReadInt();
		LifeTime = _buf.ReadInt();
		AddStackRefreshType = _buf.ReadInt();
		StackRefrshActiveType = _buf.ReadInt();
		RemoveStackType = _buf.ReadInt();
		IsNeedRemoveWhenActive = _buf.ReadInt();
		IsRemoveBindingBuff = _buf.ReadInt();
		IsRemoveBindingSkill = _buf.ReadInt();
		SkillType = _buf.ReadInt();
		int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
		PassiveTag = new List<int>(num7);
		for (int num8 = 0; num8 < num7; num8++)
		{
			int item7 = _buf.ReadInt();
			PassiveTag.Add(item7);
		}
		int num9 = Math.Min(_buf.ReadSize(), _buf.Size);
		EntityGamPlayTag = new List<int>(num9);
		for (int num10 = 0; num10 < num9; num10++)
		{
			int item8 = _buf.ReadInt();
			EntityGamPlayTag.Add(item8);
		}
		EventType = _buf.ReadInt();
		EventRate = _buf.ReadInt();
		int num11 = Math.Min(_buf.ReadSize(), _buf.Size);
		EventParamA = new List<int>(num11);
		for (int num12 = 0; num12 < num11; num12++)
		{
			int item9 = _buf.ReadInt();
			EventParamA.Add(item9);
		}
		int num13 = Math.Min(_buf.ReadSize(), _buf.Size);
		EventParamB = new List<int>(num13);
		for (int num14 = 0; num14 < num13; num14++)
		{
			int item10 = _buf.ReadInt();
			EventParamB.Add(item10);
		}
		int num15 = Math.Min(_buf.ReadSize(), _buf.Size);
		EventParamC = new List<int>(num15);
		for (int num16 = 0; num16 < num15; num16++)
		{
			int item11 = _buf.ReadInt();
			EventParamC.Add(item11);
		}
		int num17 = Math.Min(_buf.ReadSize(), _buf.Size);
		EventParamD = new List<int>(num17);
		for (int num18 = 0; num18 < num17; num18++)
		{
			int item12 = _buf.ReadInt();
			EventParamD.Add(item12);
		}
		int num19 = Math.Min(_buf.ReadSize(), _buf.Size);
		EventParamE = new List<int>(num19);
		for (int num20 = 0; num20 < num19; num20++)
		{
			int item13 = _buf.ReadInt();
			EventParamE.Add(item13);
		}
		RemoveEventType = _buf.ReadInt();
		int num21 = Math.Min(_buf.ReadSize(), _buf.Size);
		EventRemoveParamA = new List<int>(num21);
		for (int num22 = 0; num22 < num21; num22++)
		{
			int item14 = _buf.ReadInt();
			EventRemoveParamA.Add(item14);
		}
		int num23 = Math.Min(_buf.ReadSize(), _buf.Size);
		EventRemoveParamB = new List<int>(num23);
		for (int num24 = 0; num24 < num23; num24++)
		{
			int item15 = _buf.ReadInt();
			EventRemoveParamB.Add(item15);
		}
		int num25 = Math.Min(_buf.ReadSize(), _buf.Size);
		EventRemoveParamC = new List<int>(num25);
		for (int num26 = 0; num26 < num25; num26++)
		{
			int item16 = _buf.ReadInt();
			EventRemoveParamC.Add(item16);
		}
		int num27 = Math.Min(_buf.ReadSize(), _buf.Size);
		EventRemoveParamD = new List<int>(num27);
		for (int num28 = 0; num28 < num27; num28++)
		{
			int item17 = _buf.ReadInt();
			EventRemoveParamD.Add(item17);
		}
		int num29 = Math.Min(_buf.ReadSize(), _buf.Size);
		EventRemoveParamE = new List<int>(num29);
		for (int num30 = 0; num30 < num29; num30++)
		{
			int item18 = _buf.ReadInt();
			EventRemoveParamE.Add(item18);
		}
		ConditionGroupId = _buf.ReadInt();
		ConditionalItem = _buf.ReadInt();
		ConditionalASource = _buf.ReadInt();
		ConditionalAType = _buf.ReadInt();
		ConditionalACheckLogic = _buf.ReadInt();
		int num31 = Math.Min(_buf.ReadSize(), _buf.Size);
		ConditionalAParamA = new List<int>(num31);
		for (int num32 = 0; num32 < num31; num32++)
		{
			int item19 = _buf.ReadInt();
			ConditionalAParamA.Add(item19);
		}
		int num33 = Math.Min(_buf.ReadSize(), _buf.Size);
		ConditionalAParamB = new List<int>(num33);
		for (int num34 = 0; num34 < num33; num34++)
		{
			int item20 = _buf.ReadInt();
			ConditionalAParamB.Add(item20);
		}
		ConditionalBSource = _buf.ReadInt();
		ConditionalBType = _buf.ReadInt();
		ConditionalBCheckLogic = _buf.ReadInt();
		int num35 = Math.Min(_buf.ReadSize(), _buf.Size);
		ConditionalBParamA = new List<int>(num35);
		for (int num36 = 0; num36 < num35; num36++)
		{
			int item21 = _buf.ReadInt();
			ConditionalBParamA.Add(item21);
		}
		int num37 = Math.Min(_buf.ReadSize(), _buf.Size);
		ConditionalBParamB = new List<int>(num37);
		for (int num38 = 0; num38 < num37; num38++)
		{
			int item22 = _buf.ReadInt();
			ConditionalBParamB.Add(item22);
		}
		SoundEffectTarget = _buf.ReadInt();
		SoundEffectFadein = _buf.ReadString();
		SoundEffectFadeout = _buf.ReadString();
		int num39 = Math.Min(_buf.ReadSize(), _buf.Size);
		SkillActionList = new List<int>(num39);
		for (int num40 = 0; num40 < num39; num40++)
		{
			int item23 = _buf.ReadInt();
			SkillActionList.Add(item23);
		}
		int num41 = Math.Min(_buf.ReadSize(), _buf.Size);
		RemoveSkillActionList = new List<int>(num41);
		for (int num42 = 0; num42 < num41; num42++)
		{
			int item24 = _buf.ReadInt();
			RemoveSkillActionList.Add(item24);
		}
		ApplyScopeAavtar = _buf.ReadBool();
		int num43 = Math.Min(_buf.ReadSize(), _buf.Size);
		DynamicIcon = new List<int>(num43);
		for (int num44 = 0; num44 < num43; num44++)
		{
			int item25 = _buf.ReadInt();
			DynamicIcon.Add(item25);
		}
		RemoveWhenRoundSwitch = _buf.ReadInt();
		ClientTickIndependent = _buf.ReadInt();
	}

	public static PassiveSkill DeserializePassiveSkill(ByteBuf _buf)
	{
		return new PassiveSkill(_buf);
	}

	public override int GetTypeId()
	{
		return -552741203;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",SkillDescribe:" + SkillDescribe + ",UseEffectTeamColor:" + UseEffectTeamColor + ",skillEffect:" + SkillEffect + ",monsterSkillEffect:" + MonsterSkillEffect + ",skillEffectBias:" + StringUtil.CollectionToString(SkillEffectBias) + ",effectSocketName:" + EffectSocketName + ",TriggerSkillEffect:" + TriggerSkillEffect + ",monsterTriggerSkillEffect:" + MonsterTriggerSkillEffect + ",TriggerSkillEffectBias:" + StringUtil.CollectionToString(TriggerSkillEffectBias) + ",TriggerEffectSocketName:" + TriggerEffectSocketName + ",SkillShaderEffect:" + SkillShaderEffect + ",SkillIcon:" + SkillIcon + ",Priority:" + Priority + ",MaxLevel:" + MaxLevel + ",OppositionIDList:" + StringUtil.CollectionToString(OppositionIDList) + ",OppositionTagList:" + StringUtil.CollectionToString(OppositionTagList) + ",OppositionDeal:" + OppositionDeal + ",BlockIDList:" + StringUtil.CollectionToString(BlockIDList) + ",BlockTagList:" + StringUtil.CollectionToString(BlockTagList) + ",BlockWhenOwnerDead:" + BlockWhenOwnerDead + ",CdReduceType:" + CdReduceType + ",CdTime:" + CdTime + ",TickTime:" + TickTime + ",LifeTime:" + LifeTime + ",AddStackRefreshType:" + AddStackRefreshType + ",StackRefrshActiveType:" + StackRefrshActiveType + ",RemoveStackType:" + RemoveStackType + ",IsNeedRemoveWhenActive:" + IsNeedRemoveWhenActive + ",IsRemoveBindingBuff:" + IsRemoveBindingBuff + ",IsRemoveBindingSkill:" + IsRemoveBindingSkill + ",SkillType:" + SkillType + ",PassiveTag:" + StringUtil.CollectionToString(PassiveTag) + ",EntityGamPlayTag:" + StringUtil.CollectionToString(EntityGamPlayTag) + ",EventType:" + EventType + ",EventRate:" + EventRate + ",eventParamA:" + StringUtil.CollectionToString(EventParamA) + ",eventParamB:" + StringUtil.CollectionToString(EventParamB) + ",eventParamC:" + StringUtil.CollectionToString(EventParamC) + ",eventParamD:" + StringUtil.CollectionToString(EventParamD) + ",eventParamE:" + StringUtil.CollectionToString(EventParamE) + ",RemoveEventType:" + RemoveEventType + ",eventRemoveParamA:" + StringUtil.CollectionToString(EventRemoveParamA) + ",eventRemoveParamB:" + StringUtil.CollectionToString(EventRemoveParamB) + ",eventRemoveParamC:" + StringUtil.CollectionToString(EventRemoveParamC) + ",eventRemoveParamD:" + StringUtil.CollectionToString(EventRemoveParamD) + ",eventRemoveParamE:" + StringUtil.CollectionToString(EventRemoveParamE) + ",conditionGroupId:" + ConditionGroupId + ",conditionalItem:" + ConditionalItem + ",conditionalASource:" + ConditionalASource + ",conditionalAType:" + ConditionalAType + ",conditionalACheckLogic:" + ConditionalACheckLogic + ",conditionalAParamA:" + StringUtil.CollectionToString(ConditionalAParamA) + ",conditionalAParamB:" + StringUtil.CollectionToString(ConditionalAParamB) + ",conditionalBSource:" + ConditionalBSource + ",conditionalBType:" + ConditionalBType + ",conditionalBCheckLogic:" + ConditionalBCheckLogic + ",conditionalBParamA:" + StringUtil.CollectionToString(ConditionalBParamA) + ",conditionalBParamB:" + StringUtil.CollectionToString(ConditionalBParamB) + ",SoundEffectTarget:" + SoundEffectTarget + ",SoundEffectFadein:" + SoundEffectFadein + ",SoundEffectFadeout:" + SoundEffectFadeout + ",SkillActionList:" + StringUtil.CollectionToString(SkillActionList) + ",RemoveSkillActionList:" + StringUtil.CollectionToString(RemoveSkillActionList) + ",ApplyScopeAavtar:" + ApplyScopeAavtar + ",DynamicIcon:" + StringUtil.CollectionToString(DynamicIcon) + ",RemoveWhenRoundSwitch:" + RemoveWhenRoundSwitch + ",ClientTickIndependent:" + ClientTickIndependent + ",}";
	}
}
