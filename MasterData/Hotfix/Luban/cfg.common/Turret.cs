using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;
using UnityEngine;

namespace cfg.common;

public sealed class Turret : BeanBase
{
	public readonly int Id;

	public readonly string Name;

	public readonly string Desc;

	public readonly string PrefabPath;

	public readonly string AnimationConfigPath;

	public readonly Vector3 Scale;

	public readonly int HudDisplay;

	public readonly int Health;

	public readonly int Armor;

	public readonly float BaseThreatValue;

	public readonly List<int> TalentSkillGroupID;

	public readonly int InvincibleBuffId;

	public readonly float AttackRange;

	public readonly float ShowAttackRange;

	public readonly float AttackLimitHeight;

	public readonly int AttackBD;

	public readonly int AttackEffectIndex;

	public readonly int HitConfigID;

	public readonly List<int> HealthThreshold;

	public readonly List<int> HealthThresholdScore;

	public readonly int GuideID;

	public const int __ID__ = -14620045;

	public Turret(ByteBuf _buf)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		Id = _buf.ReadInt();
		Name = _buf.ReadString();
		Desc = _buf.ReadString();
		PrefabPath = _buf.ReadString();
		AnimationConfigPath = _buf.ReadString();
		Scale = ExternalTypeUtil.NewVector3(vec3.Deserializevec3(_buf));
		HudDisplay = _buf.ReadInt();
		Health = _buf.ReadInt();
		Armor = _buf.ReadInt();
		BaseThreatValue = _buf.ReadFloat();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		TalentSkillGroupID = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			TalentSkillGroupID.Add(item);
		}
		InvincibleBuffId = _buf.ReadInt();
		AttackRange = _buf.ReadFloat();
		ShowAttackRange = _buf.ReadFloat();
		AttackLimitHeight = _buf.ReadFloat();
		AttackBD = _buf.ReadInt();
		AttackEffectIndex = _buf.ReadInt();
		HitConfigID = _buf.ReadInt();
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		HealthThreshold = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			HealthThreshold.Add(item2);
		}
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		HealthThresholdScore = new List<int>(num3);
		for (int k = 0; k < num3; k++)
		{
			int item3 = _buf.ReadInt();
			HealthThresholdScore.Add(item3);
		}
		GuideID = _buf.ReadInt();
	}

	public static Turret DeserializeTurret(ByteBuf _buf)
	{
		return new Turret(_buf);
	}

	public override int GetTypeId()
	{
		return -14620045;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return "{ id:" + Id + ",name:" + Name + ",desc:" + Desc + ",prefabPath:" + PrefabPath + ",AnimationConfigPath:" + AnimationConfigPath + ",scale:" + ((object)Scale/*cast due to constrained. prefix*/).ToString() + ",HudDisplay:" + HudDisplay + ",health:" + Health + ",armor:" + Armor + ",baseThreatValue:" + BaseThreatValue + ",talentSkillGroupID:" + StringUtil.CollectionToString(TalentSkillGroupID) + ",InvincibleBuffId:" + InvincibleBuffId + ",AttackRange:" + AttackRange + ",ShowAttackRange:" + ShowAttackRange + ",AttackLimitHeight:" + AttackLimitHeight + ",AttackBD:" + AttackBD + ",AttackEffectIndex:" + AttackEffectIndex + ",HitConfigID:" + HitConfigID + ",healthThreshold:" + StringUtil.CollectionToString(HealthThreshold) + ",healthThresholdScore:" + StringUtil.CollectionToString(HealthThresholdScore) + ",guideID:" + GuideID + ",}";
	}
}
