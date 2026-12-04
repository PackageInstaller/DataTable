using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;
using cfg.common;

namespace cfg.AI;

public sealed class MonsterProperty : BeanBase
{
	public readonly int Id;

	public readonly int Health;

	public readonly int Armor;

	public readonly int Shield;

	public readonly int LeftArmHealth;

	public readonly int RightArmHealth;

	public readonly int LeftLegHealth;

	public readonly int RightLegHealth;

	public readonly int ExtraHealth;

	public readonly int HeadHealth;

	public readonly List<int> HealthThresholds;

	public readonly Dictionary<int, int> DestructionProbabilities;

	public readonly int CollapseHealthThreshold;

	public readonly Dictionary<WeaknessType, float> WeaknessMap;

	public readonly Dictionary<ResistanceType, float> ResistanceMap;

	public readonly AI_Movement Movement;

	public readonly AI_Movement LeftArmMovement;

	public readonly AI_Movement RightArmMovement;

	public readonly AI_Movement NoneArmMovement;

	public readonly AI_Movement LegMovement;

	public readonly AI_Movement ExtraMovement;

	public readonly AI_Movement HeadMovement;

	public readonly AI_Rotation Rotation;

	public readonly float MainSkillCooldown;

	public readonly float CombatDistanceA;

	public readonly float CombatDistanceB;

	public readonly float ChaseDistance;

	public readonly float DisengagementDistance;

	public readonly float BaseThreatValue;

	public readonly float RefreshThreatTargetThrshold;

	public readonly int CombatShootRange;

	public readonly int ForceLerp;

	public const int __ID__ = 11558377;

	public MonsterProperty(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Health = _buf.ReadInt();
		Armor = _buf.ReadInt();
		Shield = _buf.ReadInt();
		LeftArmHealth = _buf.ReadInt();
		RightArmHealth = _buf.ReadInt();
		LeftLegHealth = _buf.ReadInt();
		RightLegHealth = _buf.ReadInt();
		ExtraHealth = _buf.ReadInt();
		HeadHealth = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		HealthThresholds = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			HealthThresholds.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		DestructionProbabilities = new Dictionary<int, int>(num2 * 3 / 2);
		for (int j = 0; j < num2; j++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			DestructionProbabilities.Add(key, value);
		}
		CollapseHealthThreshold = _buf.ReadInt();
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		WeaknessMap = new Dictionary<WeaknessType, float>(num3 * 3 / 2);
		for (int k = 0; k < num3; k++)
		{
			WeaknessType key2 = (WeaknessType)_buf.ReadInt();
			float value2 = _buf.ReadFloat();
			WeaknessMap.Add(key2, value2);
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		ResistanceMap = new Dictionary<ResistanceType, float>(num4 * 3 / 2);
		for (int l = 0; l < num4; l++)
		{
			ResistanceType key3 = (ResistanceType)_buf.ReadInt();
			float value3 = _buf.ReadFloat();
			ResistanceMap.Add(key3, value3);
		}
		Movement = AI_Movement.DeserializeAI_Movement(_buf);
		LeftArmMovement = AI_Movement.DeserializeAI_Movement(_buf);
		RightArmMovement = AI_Movement.DeserializeAI_Movement(_buf);
		NoneArmMovement = AI_Movement.DeserializeAI_Movement(_buf);
		LegMovement = AI_Movement.DeserializeAI_Movement(_buf);
		ExtraMovement = AI_Movement.DeserializeAI_Movement(_buf);
		HeadMovement = AI_Movement.DeserializeAI_Movement(_buf);
		Rotation = AI_Rotation.DeserializeAI_Rotation(_buf);
		MainSkillCooldown = _buf.ReadFloat();
		CombatDistanceA = _buf.ReadFloat();
		CombatDistanceB = _buf.ReadFloat();
		ChaseDistance = _buf.ReadFloat();
		DisengagementDistance = _buf.ReadFloat();
		BaseThreatValue = _buf.ReadFloat();
		RefreshThreatTargetThrshold = _buf.ReadFloat();
		CombatShootRange = _buf.ReadInt();
		ForceLerp = _buf.ReadInt();
	}

	public static MonsterProperty DeserializeMonsterProperty(ByteBuf _buf)
	{
		return new MonsterProperty(_buf);
	}

	public override int GetTypeId()
	{
		return 11558377;
	}

	public void ResolveRef(Tables tables)
	{
		Movement?.ResolveRef(tables);
		LeftArmMovement?.ResolveRef(tables);
		RightArmMovement?.ResolveRef(tables);
		NoneArmMovement?.ResolveRef(tables);
		LegMovement?.ResolveRef(tables);
		ExtraMovement?.ResolveRef(tables);
		HeadMovement?.ResolveRef(tables);
		Rotation?.ResolveRef(tables);
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",health:" + Health + ",armor:" + Armor + ",shield:" + Shield + ",leftArmHealth:" + LeftArmHealth + ",rightArmHealth:" + RightArmHealth + ",leftLegHealth:" + LeftLegHealth + ",RightLegHealth:" + RightLegHealth + ",ExtraHealth:" + ExtraHealth + ",HeadHealth:" + HeadHealth + ",HealthThresholds:" + StringUtil.CollectionToString(HealthThresholds) + ",DestructionProbabilities:" + StringUtil.CollectionToString(DestructionProbabilities) + ",CollapseHealthThreshold:" + CollapseHealthThreshold + ",weaknessMap:" + StringUtil.CollectionToString(WeaknessMap) + ",resistanceMap:" + StringUtil.CollectionToString(ResistanceMap) + ",movement:" + Movement?.ToString() + ",leftArmMovement:" + LeftArmMovement?.ToString() + ",RightArmMovement:" + RightArmMovement?.ToString() + ",NoneArmMovement:" + NoneArmMovement?.ToString() + ",LegMovement:" + LegMovement?.ToString() + ",ExtraMovement:" + ExtraMovement?.ToString() + ",HeadMovement:" + HeadMovement?.ToString() + ",rotation:" + Rotation?.ToString() + ",mainSkillCooldown:" + MainSkillCooldown + ",combatDistanceA:" + CombatDistanceA + ",combatDistanceB:" + CombatDistanceB + ",chaseDistance:" + ChaseDistance + ",DisengagementDistance:" + DisengagementDistance + ",baseThreatValue:" + BaseThreatValue + ",refreshThreatTargetThrshold:" + RefreshThreatTargetThrshold + ",combatShootRange:" + CombatShootRange + ",ForceLerp:" + ForceLerp + ",}";
	}
}
