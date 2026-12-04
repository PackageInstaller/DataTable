using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class SkillDamageCfg : BeanBase
{
	public readonly int Id;

	public readonly List<int> DamageTagList;

	public readonly int SkillDamageGroup;

	public readonly int EffectIndex;

	public readonly List<int> EffectBindMode;

	public readonly int HitEffect;

	public readonly int SocketNameIndex;

	public readonly string CreateCameraShake;

	public readonly int ShakeScale;

	public readonly int DamageRadius;

	public readonly int IsOverrideFilterRadius;

	public readonly int FilterType;

	public readonly List<int> OnHitAction;

	public readonly List<int> OnDamageParamA;

	public readonly List<int> OnDamageParamB;

	public readonly List<int> OnDamageParamC;

	public readonly List<int> OnDamageParamD;

	public readonly List<int> OnAddPassiveGroupParamA;

	public readonly List<int> OnAddPassiveGroupParamB;

	public readonly List<int> OnAddPassiveParamA;

	public readonly List<int> OnAddPassiveParamB;

	public readonly List<int> OnUpdateParamA;

	public readonly List<int> OnUpdateParamB;

	public readonly List<string> OnUpdateParamC;

	public readonly int OnCheckRange;

	public readonly List<int> OnCheckRangeParamA;

	public readonly List<int> OnCheckRangeParamB;

	public readonly List<string> OnCheckRangeParamC;

	public readonly List<int> OnMoveParamA;

	public readonly List<int> OnMoveParamB;

	public readonly string SoundEffectFadein;

	public const int __ID__ = -2136688217;

	public SkillDamageCfg(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		DamageTagList = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			DamageTagList.Add(item);
		}
		SkillDamageGroup = _buf.ReadInt();
		EffectIndex = _buf.ReadInt();
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		EffectBindMode = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			EffectBindMode.Add(item2);
		}
		HitEffect = _buf.ReadInt();
		SocketNameIndex = _buf.ReadInt();
		CreateCameraShake = _buf.ReadString();
		ShakeScale = _buf.ReadInt();
		DamageRadius = _buf.ReadInt();
		IsOverrideFilterRadius = _buf.ReadInt();
		FilterType = _buf.ReadInt();
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		OnHitAction = new List<int>(num3);
		for (int k = 0; k < num3; k++)
		{
			int item3 = _buf.ReadInt();
			OnHitAction.Add(item3);
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		OnDamageParamA = new List<int>(num4);
		for (int l = 0; l < num4; l++)
		{
			int item4 = _buf.ReadInt();
			OnDamageParamA.Add(item4);
		}
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		OnDamageParamB = new List<int>(num5);
		for (int m = 0; m < num5; m++)
		{
			int item5 = _buf.ReadInt();
			OnDamageParamB.Add(item5);
		}
		int num6 = Math.Min(_buf.ReadSize(), _buf.Size);
		OnDamageParamC = new List<int>(num6);
		for (int n = 0; n < num6; n++)
		{
			int item6 = _buf.ReadInt();
			OnDamageParamC.Add(item6);
		}
		int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
		OnDamageParamD = new List<int>(num7);
		for (int num8 = 0; num8 < num7; num8++)
		{
			int item7 = _buf.ReadInt();
			OnDamageParamD.Add(item7);
		}
		int num9 = Math.Min(_buf.ReadSize(), _buf.Size);
		OnAddPassiveGroupParamA = new List<int>(num9);
		for (int num10 = 0; num10 < num9; num10++)
		{
			int item8 = _buf.ReadInt();
			OnAddPassiveGroupParamA.Add(item8);
		}
		int num11 = Math.Min(_buf.ReadSize(), _buf.Size);
		OnAddPassiveGroupParamB = new List<int>(num11);
		for (int num12 = 0; num12 < num11; num12++)
		{
			int item9 = _buf.ReadInt();
			OnAddPassiveGroupParamB.Add(item9);
		}
		int num13 = Math.Min(_buf.ReadSize(), _buf.Size);
		OnAddPassiveParamA = new List<int>(num13);
		for (int num14 = 0; num14 < num13; num14++)
		{
			int item10 = _buf.ReadInt();
			OnAddPassiveParamA.Add(item10);
		}
		int num15 = Math.Min(_buf.ReadSize(), _buf.Size);
		OnAddPassiveParamB = new List<int>(num15);
		for (int num16 = 0; num16 < num15; num16++)
		{
			int item11 = _buf.ReadInt();
			OnAddPassiveParamB.Add(item11);
		}
		int num17 = Math.Min(_buf.ReadSize(), _buf.Size);
		OnUpdateParamA = new List<int>(num17);
		for (int num18 = 0; num18 < num17; num18++)
		{
			int item12 = _buf.ReadInt();
			OnUpdateParamA.Add(item12);
		}
		int num19 = Math.Min(_buf.ReadSize(), _buf.Size);
		OnUpdateParamB = new List<int>(num19);
		for (int num20 = 0; num20 < num19; num20++)
		{
			int item13 = _buf.ReadInt();
			OnUpdateParamB.Add(item13);
		}
		int num21 = Math.Min(_buf.ReadSize(), _buf.Size);
		OnUpdateParamC = new List<string>(num21);
		for (int num22 = 0; num22 < num21; num22++)
		{
			string item14 = _buf.ReadString();
			OnUpdateParamC.Add(item14);
		}
		OnCheckRange = _buf.ReadInt();
		int num23 = Math.Min(_buf.ReadSize(), _buf.Size);
		OnCheckRangeParamA = new List<int>(num23);
		for (int num24 = 0; num24 < num23; num24++)
		{
			int item15 = _buf.ReadInt();
			OnCheckRangeParamA.Add(item15);
		}
		int num25 = Math.Min(_buf.ReadSize(), _buf.Size);
		OnCheckRangeParamB = new List<int>(num25);
		for (int num26 = 0; num26 < num25; num26++)
		{
			int item16 = _buf.ReadInt();
			OnCheckRangeParamB.Add(item16);
		}
		int num27 = Math.Min(_buf.ReadSize(), _buf.Size);
		OnCheckRangeParamC = new List<string>(num27);
		for (int num28 = 0; num28 < num27; num28++)
		{
			string item17 = _buf.ReadString();
			OnCheckRangeParamC.Add(item17);
		}
		int num29 = Math.Min(_buf.ReadSize(), _buf.Size);
		OnMoveParamA = new List<int>(num29);
		for (int num30 = 0; num30 < num29; num30++)
		{
			int item18 = _buf.ReadInt();
			OnMoveParamA.Add(item18);
		}
		int num31 = Math.Min(_buf.ReadSize(), _buf.Size);
		OnMoveParamB = new List<int>(num31);
		for (int num32 = 0; num32 < num31; num32++)
		{
			int item19 = _buf.ReadInt();
			OnMoveParamB.Add(item19);
		}
		SoundEffectFadein = _buf.ReadString();
	}

	public static SkillDamageCfg DeserializeSkillDamageCfg(ByteBuf _buf)
	{
		return new SkillDamageCfg(_buf);
	}

	public override int GetTypeId()
	{
		return -2136688217;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",damageTagList:" + StringUtil.CollectionToString(DamageTagList) + ",skillDamageGroup:" + SkillDamageGroup + ",effectIndex:" + EffectIndex + ",effectBindMode:" + StringUtil.CollectionToString(EffectBindMode) + ",hitEffect:" + HitEffect + ",socketNameIndex:" + SocketNameIndex + ",CreateCameraShake:" + CreateCameraShake + ",shakeScale:" + ShakeScale + ",damageRadius:" + DamageRadius + ",isOverrideFilterRadius:" + IsOverrideFilterRadius + ",filterType:" + FilterType + ",onHitAction:" + StringUtil.CollectionToString(OnHitAction) + ",onDamageParamA:" + StringUtil.CollectionToString(OnDamageParamA) + ",onDamageParamB:" + StringUtil.CollectionToString(OnDamageParamB) + ",onDamageParamC:" + StringUtil.CollectionToString(OnDamageParamC) + ",onDamageParamD:" + StringUtil.CollectionToString(OnDamageParamD) + ",OnAddPassiveGroupParamA:" + StringUtil.CollectionToString(OnAddPassiveGroupParamA) + ",OnAddPassiveGroupParamB:" + StringUtil.CollectionToString(OnAddPassiveGroupParamB) + ",OnAddPassiveParamA:" + StringUtil.CollectionToString(OnAddPassiveParamA) + ",OnAddPassiveParamB:" + StringUtil.CollectionToString(OnAddPassiveParamB) + ",onUpdateParamA:" + StringUtil.CollectionToString(OnUpdateParamA) + ",onUpdateParamB:" + StringUtil.CollectionToString(OnUpdateParamB) + ",onUpdateParamC:" + StringUtil.CollectionToString(OnUpdateParamC) + ",onCheckRange:" + OnCheckRange + ",onCheckRangeParamA:" + StringUtil.CollectionToString(OnCheckRangeParamA) + ",onCheckRangeParamB:" + StringUtil.CollectionToString(OnCheckRangeParamB) + ",onCheckRangeParamC:" + StringUtil.CollectionToString(OnCheckRangeParamC) + ",OnMoveParamA:" + StringUtil.CollectionToString(OnMoveParamA) + ",OnMoveParamB:" + StringUtil.CollectionToString(OnMoveParamB) + ",SoundEffectFadein:" + SoundEffectFadein + ",}";
	}
}
