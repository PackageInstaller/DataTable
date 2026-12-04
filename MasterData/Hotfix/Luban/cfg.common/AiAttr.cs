using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class AiAttr : BeanBase
{
	public readonly int Id;

	public readonly int MaxHealth;

	public readonly int MaxArmor;

	public readonly int ClipAmmoCountRate;

	public readonly int ReloadSpeedRate;

	public readonly int WeaponArmorDamageRate;

	public readonly int WeaponWeaknessDamageRate;

	public readonly int ViewAngle;

	public readonly int EmergencyThreshold;

	public readonly int ReactionTime;

	public readonly int FiringInterval;

	public readonly int AttackDelay;

	public readonly int Aggression;

	public readonly int SkillRate;

	public readonly int SkillDelay;

	public readonly int DistanceA;

	public readonly int DistanceB;

	public readonly int HpA;

	public readonly int HpB;

	public readonly int AttackedBonus;

	public readonly int CurrentTargetBonus;

	public readonly int SwitchProbability;

	public readonly int HatredAttenuationBonus;

	public readonly int ViewRange;

	public readonly int ShootRange;

	public readonly List<int> CombatShootRange;

	public readonly int InitMainLine;

	public readonly Dictionary<int, int> InitMainLineModeMap;

	public readonly int TimeMainLine;

	public readonly int OccupiedLine;

	public readonly Dictionary<int, int> OccupiedLineModeMap;

	public readonly int DragonProbability;

	public readonly int HpProbability;

	public readonly int HpCooldown;

	public readonly int AcrossTurretMinHp;

	public readonly int AcrossTurretAddDis;

	public readonly int StepSenseRange;

	public readonly int FireSenseRange;

	public readonly int SneakAttacGgain;

	public readonly int TimidRate;

	public readonly int CustodyConservativeRate;

	public readonly int PutDeath;

	public readonly int JobIntensity;

	public readonly int VisibilityWeight;

	public readonly int SpecialPriorityRate;

	public readonly int BlindShopRate;

	public readonly List<int> ColdShopTimeRange;

	public readonly int HighPlatformRouteRate;

	public readonly Dictionary<int, int> HighPlatformRouteRateModeMap;

	public readonly int IntervalTime;

	public readonly int TargetMoving;

	public readonly Dictionary<int, int> SteeringSpeed;

	public readonly int JumpProbability;

	public readonly int GallopProbability;

	public readonly List<int> AimOffsetRadius;

	public const int __ID__ = -571113540;

	public AiAttr(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		MaxHealth = _buf.ReadInt();
		MaxArmor = _buf.ReadInt();
		ClipAmmoCountRate = _buf.ReadInt();
		ReloadSpeedRate = _buf.ReadInt();
		WeaponArmorDamageRate = _buf.ReadInt();
		WeaponWeaknessDamageRate = _buf.ReadInt();
		ViewAngle = _buf.ReadInt();
		EmergencyThreshold = _buf.ReadInt();
		ReactionTime = _buf.ReadInt();
		FiringInterval = _buf.ReadInt();
		AttackDelay = _buf.ReadInt();
		Aggression = _buf.ReadInt();
		SkillRate = _buf.ReadInt();
		SkillDelay = _buf.ReadInt();
		DistanceA = _buf.ReadInt();
		DistanceB = _buf.ReadInt();
		HpA = _buf.ReadInt();
		HpB = _buf.ReadInt();
		AttackedBonus = _buf.ReadInt();
		CurrentTargetBonus = _buf.ReadInt();
		SwitchProbability = _buf.ReadInt();
		HatredAttenuationBonus = _buf.ReadInt();
		ViewRange = _buf.ReadInt();
		ShootRange = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		CombatShootRange = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			CombatShootRange.Add(item);
		}
		InitMainLine = _buf.ReadInt();
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		InitMainLineModeMap = new Dictionary<int, int>(num2 * 3 / 2);
		for (int j = 0; j < num2; j++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			InitMainLineModeMap.Add(key, value);
		}
		TimeMainLine = _buf.ReadInt();
		OccupiedLine = _buf.ReadInt();
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		OccupiedLineModeMap = new Dictionary<int, int>(num3 * 3 / 2);
		for (int k = 0; k < num3; k++)
		{
			int key2 = _buf.ReadInt();
			int value2 = _buf.ReadInt();
			OccupiedLineModeMap.Add(key2, value2);
		}
		DragonProbability = _buf.ReadInt();
		HpProbability = _buf.ReadInt();
		HpCooldown = _buf.ReadInt();
		AcrossTurretMinHp = _buf.ReadInt();
		AcrossTurretAddDis = _buf.ReadInt();
		StepSenseRange = _buf.ReadInt();
		FireSenseRange = _buf.ReadInt();
		SneakAttacGgain = _buf.ReadInt();
		TimidRate = _buf.ReadInt();
		CustodyConservativeRate = _buf.ReadInt();
		PutDeath = _buf.ReadInt();
		JobIntensity = _buf.ReadInt();
		VisibilityWeight = _buf.ReadInt();
		SpecialPriorityRate = _buf.ReadInt();
		BlindShopRate = _buf.ReadInt();
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		ColdShopTimeRange = new List<int>(num4);
		for (int l = 0; l < num4; l++)
		{
			int item2 = _buf.ReadInt();
			ColdShopTimeRange.Add(item2);
		}
		HighPlatformRouteRate = _buf.ReadInt();
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		HighPlatformRouteRateModeMap = new Dictionary<int, int>(num5 * 3 / 2);
		for (int m = 0; m < num5; m++)
		{
			int key3 = _buf.ReadInt();
			int value3 = _buf.ReadInt();
			HighPlatformRouteRateModeMap.Add(key3, value3);
		}
		IntervalTime = _buf.ReadInt();
		TargetMoving = _buf.ReadInt();
		int num6 = Math.Min(_buf.ReadSize(), _buf.Size);
		SteeringSpeed = new Dictionary<int, int>(num6 * 3 / 2);
		for (int n = 0; n < num6; n++)
		{
			int key4 = _buf.ReadInt();
			int value4 = _buf.ReadInt();
			SteeringSpeed.Add(key4, value4);
		}
		JumpProbability = _buf.ReadInt();
		GallopProbability = _buf.ReadInt();
		int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
		AimOffsetRadius = new List<int>(num7);
		for (int num8 = 0; num8 < num7; num8++)
		{
			int item3 = _buf.ReadInt();
			AimOffsetRadius.Add(item3);
		}
	}

	public static AiAttr DeserializeAiAttr(ByteBuf _buf)
	{
		return new AiAttr(_buf);
	}

	public override int GetTypeId()
	{
		return -571113540;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",maxHealth:" + MaxHealth + ",maxArmor:" + MaxArmor + ",ClipAmmoCountRate:" + ClipAmmoCountRate + ",ReloadSpeedRate:" + ReloadSpeedRate + ",WeaponArmorDamageRate:" + WeaponArmorDamageRate + ",WeaponWeaknessDamageRate:" + WeaponWeaknessDamageRate + ",ViewAngle:" + ViewAngle + ",emergencyThreshold:" + EmergencyThreshold + ",ReactionTime:" + ReactionTime + ",FiringInterval:" + FiringInterval + ",AttackDelay:" + AttackDelay + ",Aggression:" + Aggression + ",SkillRate:" + SkillRate + ",SkillDelay:" + SkillDelay + ",distanceA:" + DistanceA + ",distanceB:" + DistanceB + ",hpA:" + HpA + ",hpB:" + HpB + ",attackedBonus:" + AttackedBonus + ",currentTargetBonus:" + CurrentTargetBonus + ",switchProbability:" + SwitchProbability + ",HatredAttenuationBonus:" + HatredAttenuationBonus + ",ViewRange:" + ViewRange + ",ShootRange:" + ShootRange + ",CombatShootRange:" + StringUtil.CollectionToString(CombatShootRange) + ",InitMainLine:" + InitMainLine + ",InitMainLineModeMap:" + StringUtil.CollectionToString(InitMainLineModeMap) + ",TimeMainLine:" + TimeMainLine + ",OccupiedLine:" + OccupiedLine + ",OccupiedLineModeMap:" + StringUtil.CollectionToString(OccupiedLineModeMap) + ",DragonProbability:" + DragonProbability + ",hpProbability:" + HpProbability + ",hpCooldown:" + HpCooldown + ",AcrossTurretMinHp:" + AcrossTurretMinHp + ",AcrossTurretAddDis:" + AcrossTurretAddDis + ",stepSenseRange:" + StepSenseRange + ",fireSenseRange:" + FireSenseRange + ",sneakAttacGgain:" + SneakAttacGgain + ",timidRate:" + TimidRate + ",custodyConservativeRate:" + CustodyConservativeRate + ",putDeath:" + PutDeath + ",jobIntensity:" + JobIntensity + ",visibilityWeight:" + VisibilityWeight + ",specialPriorityRate:" + SpecialPriorityRate + ",blindShopRate:" + BlindShopRate + ",ColdShopTimeRange:" + StringUtil.CollectionToString(ColdShopTimeRange) + ",highPlatformRouteRate:" + HighPlatformRouteRate + ",highPlatformRouteRateModeMap:" + StringUtil.CollectionToString(HighPlatformRouteRateModeMap) + ",intervalTime:" + IntervalTime + ",targetMoving:" + TargetMoving + ",steeringSpeed:" + StringUtil.CollectionToString(SteeringSpeed) + ",jumpProbability:" + JumpProbability + ",gallopProbability:" + GallopProbability + ",AimOffsetRadius:" + StringUtil.CollectionToString(AimOffsetRadius) + ",}";
	}
}
