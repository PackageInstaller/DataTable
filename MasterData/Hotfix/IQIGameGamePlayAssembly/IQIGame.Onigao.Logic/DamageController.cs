using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public static class DamageController
{
	public static DamageResponse TakeDamageBySkill(Unit attacker, Unit defender, Skill skill, SkillCorrect correct, int hitFormula, int critFormula, int damageFormula, bool checkDead, EDamageFrom damageFrom = EDamageFrom.Skill)
	{
		EDamageType damageType = (EDamageType)(1 << skill.config.ElementType);
		return TakeDamage(attacker, defender, damageFrom, hitFormula, critFormula, damageFormula, damageType, skill, null, checkDead, correct.tempDamageModify, correct.tempDamageReduction);
	}

	private static DamageResponse TakeDamage(Unit attacker, Unit defender, EDamageFrom from, int hitFormula = 0, int critFormula = 0, int damageFormula = 0, EDamageType damageType = EDamageType.Default, Skill skill = null, BuffHandler buff = null, bool checkDead = true, int tempDamageModify = 0, int tempHurtModify = 0, int param1 = 0, int param2 = 0)
	{
		int configID = 0;
		if (buff != null)
		{
			configID = buff.buffID;
		}
		else if (skill != null)
		{
			configID = skill.skillID;
		}
		DamageDynamicInfo damageAdditionInfo = GetDamageAdditionInfo(attacker, defender, from, damageType, tempDamageModify, tempHurtModify);
		bool hit = true;
		if (hitFormula > 0)
		{
			hit = Formula.Calculate<bool>(hitFormula, attacker, defender, skill);
		}
		bool crit = false;
		if (critFormula > 0)
		{
			crit = Formula.Calculate<bool>(critFormula, attacker, defender, skill);
		}
		EBackstabType backstab = EBackstabType.Front;
		if (skill != null)
		{
			backstab = defender.CheckBackstab(attacker.pos - defender.pos);
		}
		LFloat damage = Formula.CalculateDamage<LFloat, int, int>(damageFormula, attacker, defender, skill, damageAdditionInfo, param1, param2);
		return TakeDamageWithoutFormula(attacker, defender, from, hit, crit, damage, damageType, configID, skill != null, checkDead, backstab);
	}

	public static DamageResponse TakeDamageWithoutFormula(Unit attacker, Unit defender, EDamageFrom damageFrom, bool hit, bool crit, LFloat damage, EDamageType damageType, int configID, bool isSkill, bool checkDead = true, EBackstabType backstab = EBackstabType.Front)
	{
		DamageResponse damageResponse = ClassPool.Get<DamageResponse>();
		damageResponse.attacker = attacker?.guid ?? 0;
		damageResponse.defender = defender.guid;
		damageResponse.configID = configID;
		damageResponse.isSkill = isSkill;
		damageResponse.damageFrom = damageFrom;
		damageResponse.damageType = damageType;
		damageResponse.dodge = !hit;
		damageResponse.backstab = backstab;
		CustomPropertyComponent component = defender.GetComponent<CustomPropertyComponent>(ETComponentType.CustomPropertyComponent);
		if ((damageFrom == EDamageFrom.Skill && component.GetProperty<int>(ECustomProperty.ForbidSkillDamage) > 0) || (damageFrom == EDamageFrom.Buff && component.GetProperty<int>(ECustomProperty.ForbidBuffDamage) > 0))
		{
			damageResponse.forbid = true;
			hit = false;
		}
		if (hit)
		{
			damageResponse.crit = crit;
			damageResponse.baseDamage = damage;
			LFloat one = LFloat.one;
			if (damageResponse.crit)
			{
				one += (attacker?.GetAttr()?.Get(EAttributeType.CritDamage) ?? LFloat.zero) / LFloat.tenThousand;
				one -= (defender.GetAttr()?.Get(EAttributeType.CritDamageResistance) ?? LFloat.zero) / LFloat.tenThousand;
			}
			LFloat lFloat = LFloat.one;
			if (defender.InWeaknessBreak())
			{
				lFloat = BattleConst.WeaknessDamageRate;
			}
			damageResponse.finalDamage = (damageResponse.baseDamage * one * lFloat).ToInt();
			Damage(attacker, defender, damageResponse, checkDead);
		}
		return damageResponse;
	}

	public static void RemoveHpWithoutDamage(Unit rUnit, int nValue)
	{
		rUnit.GetComponent<AttributeComponent>(ETComponentType.AttributeComponent).Add(EAttributeType.Hp, -nValue);
	}

	public static DamageResponse TakeDamageWithoutShield(Unit attacker, Unit defender, EDamageFrom damageFrom, EDamageType damageType, int value, Skill skill, bool checkDead)
	{
		DamageResponse damageResponse = ClassPool.Get<DamageResponse>();
		damageResponse.attacker = attacker.guid;
		damageResponse.defender = defender.guid;
		damageResponse.damageFrom = damageFrom;
		damageResponse.damageType = damageType;
		damageResponse.configID = skill?.skillID ?? 0;
		damageResponse.baseDamage = value.ToLFloat();
		damageResponse.finalDamage = damageResponse.baseDamage.ToInt();
		DamageWithoutShield(attacker, defender, damageResponse, checkDead);
		return damageResponse;
	}

	public static CureResponse TakeCure(Unit attacker, Unit defender, int cureFormula, int critFormula, int param, int configId)
	{
		LFloat baseCure = Formula.Calculate<LFloat, int>(cureFormula, attacker, defender, param);
		bool crit = critFormula > 0 && Formula.Calculate<bool, int>(critFormula, attacker, defender, param);
		return TakeCureWithoutFormula(attacker, defender, baseCure, crit, configId);
	}

	public static CureResponse TakeCureWithSkill(Unit attacker, Unit defender, int cureFormula, int critFormula, Skill skill)
	{
		LFloat baseCure = Formula.Calculate<LFloat>(cureFormula, attacker, defender, skill);
		bool crit = critFormula > 0 && Formula.Calculate<bool>(critFormula, attacker, defender, skill);
		return TakeCureWithoutFormula(attacker, defender, baseCure, crit, skill?.skillID ?? 0);
	}

	public static CureResponse TakeCureWithoutFormula(Unit attacker, Unit defender, LFloat baseCure, bool crit, int configId)
	{
		CureResponse cureResponse = ClassPool.Get<CureResponse>();
		cureResponse.attacker = attacker?.guid ?? 0;
		cureResponse.defender = defender.guid;
		cureResponse.crit = crit;
		cureResponse.configId = configId;
		cureResponse.baseCure = baseCure;
		LFloat one = LFloat.one;
		if (cureResponse.crit)
		{
			if (attacker != null)
			{
				one += (attacker.GetAttr()?.Get(EAttributeType.CritDamage) ?? LFloat.zero) / LFloat.tenThousand;
			}
			one -= (defender.GetAttr()?.Get(EAttributeType.CritDamageResistance) ?? LFloat.zero) / LFloat.tenThousand;
		}
		cureResponse.finalCure = (cureResponse.baseCure * one).ToInt();
		AttributeComponent component = defender.GetComponent<AttributeComponent>(ETComponentType.AttributeComponent);
		LFloat lFloat = component.Get(EAttributeType.MaxHp);
		int num = (cureResponse.realCure = Math.Clamp(max: (lFloat - component.Get(EAttributeType.Hp)).ToInt(), value: cureResponse.finalCure, min: 0));
		attacker?.AddStatCure(num);
		component.Add(EAttributeType.Hp, num);
		return cureResponse;
	}

	public static void TakeWeaknessHit(Unit attacker, Unit defender, EDamageType damageType, int value)
	{
		if (!defender.InWeaknessBreak() && (defender.weaknessType & damageType) != 0)
		{
			defender.weaknessPoint -= value;
			if (defender.weaknessPoint <= 0)
			{
				defender.WeaknessBreak(attacker, damageType);
			}
		}
	}

	private static void Damage(Unit attacker, Unit defender, DamageResponse damageResp, bool deadNow)
	{
		damageResp.finalDamage = Math.Max(1, damageResp.finalDamage);
		defender.battle.playCtrl.triggerCtrl.Broadcast(EBattleTriggerType.Battle_BeforeDamage, damageResp);
		int num = damageResp.finalDamage;
		BuffComponent component = defender.GetComponent<BuffComponent>(ETComponentType.BuffComponent);
		if (component != null)
		{
			num = component.shield.Damage(num);
			component.shield.ClearUselessShield();
		}
		AttributeComponent component2 = defender.GetComponent<AttributeComponent>(ETComponentType.AttributeComponent);
		num = Math.Min(component2.Get(EAttributeType.Hp).ToInt(), num);
		component2.Add(EAttributeType.Hp, -num);
		damageResp.realDamage = num;
		attacker?.AddStatDamage(num);
		defender.AddStatHurt(num);
		defender.battle.playCtrl.condCtrl.TryCheckCondition(EBattleCheckType.Damage, defender);
		CheckDead(attacker, defender, deadNow, damageResp);
	}

	private static void DamageWithoutShield(Unit attacker, Unit defender, DamageResponse damageResp, bool deadNow)
	{
		int val = Math.Max(1, damageResp.finalDamage);
		AttributeComponent component = defender.GetComponent<AttributeComponent>(ETComponentType.AttributeComponent);
		val = Math.Min(component.Get(EAttributeType.Hp).ToInt(), val);
		component.Add(EAttributeType.Hp, -val);
		damageResp.realDamage = val;
		attacker?.AddStatDamage(val);
		defender.AddStatHurt(val);
		defender.battle.playCtrl.condCtrl.TryCheckCondition(EBattleCheckType.Damage, defender);
		CheckDead(attacker, defender, deadNow, damageResp);
	}

	private static bool CheckDead(Unit attacker, Unit defender, bool deadNow, DamageResponse damageResp)
	{
		if (defender.CheckDead())
		{
			defender.battle.playCtrl.triggerCtrl.Broadcast(EBattleTriggerType.Battle_UnitDying, defender, attacker);
		}
		if (defender.CheckDead())
		{
			defender.AddComponent<DeadComponent>(ETComponentType.DeadComponent).Initialize(attacker, deadNow, damageResp);
			return true;
		}
		return false;
	}

	public static DamageDynamicInfo GetDamageAdditionInfo(Unit attacker, Unit defender, EDamageFrom damageFrom, EDamageType damageType, int tempDamageModify, int tempDamageReduction)
	{
		return new DamageDynamicInfo
		{
			attributeDamageAddition = GetUnitAttributeDamageAddition(attacker, defender, damageFrom, damageType),
			attributeDamageReduction = GetUnitAttributeDamageReduction(attacker, defender, damageFrom, damageType),
			damageAddition = GetUnitDamageAddition(attacker, defender, damageFrom, damageType) + tempDamageModify,
			damageReduction = GetUnitDamageReduction(attacker, defender, damageFrom, damageType) + tempDamageReduction
		};
	}

	private static int GetUnitAttributeDamageAddition(Unit attacker, Unit defender, EDamageFrom damageFrom, EDamageType damageType)
	{
		int num = 0;
		if (attacker != null)
		{
			AttributeProperty attr = attacker.GetAttr();
			if (attr != null)
			{
				int num2 = num;
				num = num2 + damageType switch
				{
					EDamageType.Physical => (int)attr.Get(EAttributeType.PhysicalDamage), 
					EDamageType.Magic => (int)attr.Get(EAttributeType.MagicDamage), 
					EDamageType.Fire => (int)attr.Get(EAttributeType.FireDamage), 
					EDamageType.Ice => (int)attr.Get(EAttributeType.IceDamage), 
					EDamageType.Electricity => (int)attr.Get(EAttributeType.ElectricityDamage), 
					_ => 0, 
				};
			}
		}
		return num;
	}

	private static int GetUnitAttributeDamageReduction(Unit attacker, Unit defender, EDamageFrom damageFrom, EDamageType damageType)
	{
		int num = 0;
		if (defender != null)
		{
			AttributeProperty attr = defender.GetAttr();
			if (attr != null)
			{
				int num2 = num;
				num = num2 + damageType switch
				{
					EDamageType.Physical => (int)attr.Get(EAttributeType.HitByPhysicalDamage), 
					EDamageType.Magic => (int)attr.Get(EAttributeType.HitByMagicDamage), 
					EDamageType.Fire => (int)attr.Get(EAttributeType.HitByFireDamage), 
					EDamageType.Ice => (int)attr.Get(EAttributeType.HitByIceDamage), 
					EDamageType.Electricity => (int)attr.Get(EAttributeType.HitByElectricityDamage), 
					_ => 0, 
				};
			}
		}
		return num;
	}

	private static int GetUnitDamageAddition(Unit attacker, Unit defender, EDamageFrom damageFrom, EDamageType damageType)
	{
		defender.GetAttr();
		int num = 0;
		return 0 + num;
	}

	private static int GetUnitDamageReduction(Unit attacker, Unit defender, EDamageFrom damageFrom, EDamageType damageType)
	{
		defender.GetAttr();
		int num = 0;
		return 0 + num;
	}
}
