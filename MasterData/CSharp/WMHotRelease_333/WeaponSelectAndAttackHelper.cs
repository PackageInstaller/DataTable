using System.Collections.Generic;
using UnityEngine;

public class WeaponSelectAndAttackHelper
{
	public static bool UseMainWeapon(BaseUnitCtrl attacker, BaseUnitCtrl target, DamageType damageType)
	{
		AttackWeaponType attackWeaponType = WeaponSelect(attacker, target, damageType);
		return attackWeaponType != AttackWeaponType.SecondWeapon;
	}

	public static AttackWeaponType WeaponSelect(BaseUnitCtrl attacker, BaseUnitCtrl target, DamageType damageType)
	{
		if (damageType != DamageType.AttackDamage && damageType != DamageType.AttackBackDamage)
		{
			return AttackWeaponType.MainWeapon;
		}
		bool attackBack = damageType == DamageType.AttackBackDamage;
		return WeaponSelect(attacker, target, attackBack);
	}

	public static AttackWeaponType WeaponSelect(BaseUnitModel attackModel, BaseUnitModel targetModel, bool attackBack)
	{
		bool flag = targetModel.ArmyTypes.Contains(ArmyType.Air);
		bool flag2 = targetModel.ArmyTypes.Contains(ArmyType.Sea);
		if (attackBack)
		{
			AttackWeaponType result = (flag ? attackModel.attackBackToAirType : ((!flag2) ? attackModel.attackBackToLandType : attackModel.attackBackToSeaType));
			return result;
		}
		AttackWeaponType result2;
		if (flag)
		{
			result2 = attackModel.attackToAirType;
		}
		else
		{
			result2 = ((!flag2) ? attackModel.attackToLandType : attackModel.attackToSeaType);
		}
		return result2;
	}

	public static AttackWeaponType WeaponSelect(BaseUnitCtrl attacker, BaseUnitCtrl target, bool attackBack)
	{
		BaseUnitModel model = attacker.model;
		BaseUnitModel model2 = target.model;
		return WeaponSelect(model, model2, attackBack);
	}

	public static bool CheckTargetIsValid(BaseUnitCtrl attacker, BaseUnitCtrl target, GridVector targetPos, bool attackBack)
	{
		AttackWeaponType attackWeaponType = WeaponSelect(attacker, target, attackBack);
		return CheckTargetIsValid(attacker, target, targetPos, attackWeaponType);
	}

	public static bool CheckTargetIsValid(BaseUnitCtrl attacker, BaseUnitCtrl target, GridVector targetPos, AttackWeaponType attackWeaponType)
	{
		if (attackWeaponType == AttackWeaponType.None)
		{
			return false;
		}
		BaseUnitModel model = attacker.model;
		if (attacker.UnitAI is ISPGMode iSPGMode)
		{
			if (iSPGMode == null || iSPGMode.GetSPGMode() == SelfPropelledArtilleryMode.Move)
			{
				return false;
			}
			return CheckTargetIsValidNormal(model, target, targetPos, attackWeaponType);
		}
		int num = ((attackWeaponType != AttackWeaponType.MainWeapon) ? model.weapon2TargetCount : model.weapon1TargetCount);
		if (num == 1)
		{
			return CheckTargetIsValidNormal(model, target, targetPos, attackWeaponType);
		}
		return true;
	}

	private static bool CheckTargetIsValidNormal(BaseUnitModel attackerModel, BaseUnitCtrl target, GridVector targetPos, AttackWeaponType attackWeaponType)
	{
		if (attackWeaponType == AttackWeaponType.MainWeapon)
		{
			return IsInMainWeaponRange(attackerModel, target.model.GetCurViewOccupyGrids(targetPos)) && !FindTargetHelper.IsAttackBlock(attackerModel, attackerModel.pos, targetPos, useMainWeapon: true);
		}
		return IsInSecondWeaponRange(attackerModel, target.model.GetCurViewOccupyGrids(targetPos)) && !FindTargetHelper.IsAttackBlock(attackerModel, attackerModel.pos, targetPos, useMainWeapon: false);
	}

	public static bool IsInMainWeaponRange(BaseUnitModel attacker, BaseUnitModel target)
	{
		List<GridVector> curViewOccupyGrids = target.GetCurViewOccupyGrids(target.pos);
		return IsInMainWeaponRange(attacker, curViewOccupyGrids);
	}

	public static bool IsInMainWeaponRange(BaseUnitModel attacker, List<GridVector> targetOccupyGrids)
	{
		for (int i = 0; i < targetOccupyGrids.Count; i++)
		{
			if (attacker.mainWeaponAttackPosOffset.ContainsGridVector(targetOccupyGrids.get_Item(i) - attacker.pos))
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsInSecondWeaponRange(BaseUnitModel attacker, List<GridVector> targetOccupyGrids)
	{
		for (int i = 0; i < targetOccupyGrids.Count; i++)
		{
			if (attacker.secondWeaponAttackPosOffset.ContainsGridVector(targetOccupyGrids.get_Item(i) - attacker.pos))
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsCanAttackEnemy(BaseUnitModel attacker, BaseUnitModel target, bool attackBack)
	{
		if (UnitForcesManager.Inst.IsEnemy(attacker.unitForce, target.unitForce))
		{
			AttackWeaponType attackWeaponType = WeaponSelect(attacker, target, attackBack);
			return attackWeaponType != AttackWeaponType.None;
		}
		return false;
	}

	public static bool IsAoeAttackBack(BaseUnitModel attacker, out int targetCount)
	{
		if ((int)attacker.weapon2TargetCount > 1)
		{
			targetCount = attacker.weapon2TargetCount;
			return true;
		}
		if ((int)attacker.weapon1TargetCount > 1)
		{
			targetCount = attacker.weapon1TargetCount;
			return true;
		}
		targetCount = 1;
		return false;
	}

	public static bool IsWeaponTarget(BaseUnitModel attacker, BaseUnitModel target, bool attackBack)
	{
		return WeaponSelect(attacker, target, attackBack) != AttackWeaponType.None;
	}

	public static int GetAttackComboCount(BaseUnitCtrl attacker, BaseUnitCtrl target, DamageType damageType)
	{
		AttackWeaponType attackWeaponType = WeaponSelect(attacker, target, damageType);
		return GetAttackComboCount(attacker.model, attackWeaponType);
	}

	public static int GetAttackComboCount(BaseUnitModel attacker, AttackWeaponType attackWeaponType)
	{
		return attackWeaponType switch
		{
			AttackWeaponType.None => 0, 
			AttackWeaponType.MainWeapon => (int)attacker.mainWeaponCombo, 
			_ => (int)attacker.secondWeaponCombo, 
		};
	}

	public static int GetAttackComboCountMax(BaseUnitModel attacker, AttackWeaponType attackWeaponType)
	{
		return attackWeaponType switch
		{
			AttackWeaponType.None => 0, 
			AttackWeaponType.MainWeapon => (int)attacker.mainWeaponComboMax, 
			_ => (int)attacker.secondWeaponComboMax, 
		};
	}

	public static int GetAddHitCount(BaseUnitModel attacker, BaseUnitModel target, bool attackBack)
	{
		if (target.isBlock)
		{
			return 0;
		}
		AttackWeaponType attackWeaponType = WeaponSelect(attacker, target, attackBack);
		if (attackWeaponType == AttackWeaponType.None)
		{
			return 0;
		}
		int attackComboCount = GetAttackComboCount(attacker, attackWeaponType);
		int attackComboCountMax = GetAttackComboCountMax(attacker, attackWeaponType);
		if (attackComboCountMax <= attackComboCount)
		{
			return 0;
		}
		int num = ((attackWeaponType != AttackWeaponType.MainWeapon) ? attacker.SecondFireCtrl : attacker.FireCtrl);
		int num2 = target.MotorValue;
		float num3 = (float)num * 1f / (float)num2;
		if (num3 < 1.25f)
		{
			return 0;
		}
		if (num3 < 1.5f)
		{
			return 1;
		}
		if (num3 < 2f)
		{
			return Mathf.CeilToInt((float)(attackComboCountMax - attackComboCount) / 2f);
		}
		return attackComboCountMax - attackComboCount;
	}

	public static int GetAddHitDamage(int baseTotalDamage, int addHitCount, int baseHitCount)
	{
		float num = float.Parse(LogicCache.DicDamageFormulaParam.get_Item("base_hit_damage_atten").get_Item("value"));
		float num2 = float.Parse(LogicCache.DicDamageFormulaParam.get_Item("hit_damage_atten").get_Item("value"));
		float num3 = float.Parse(LogicCache.DicDamageFormulaParam.get_Item("hit_damage_max_atten").get_Item("value"));
		int a = Mathf.FloorToInt((float)baseTotalDamage * (num - num2) / (float)baseHitCount + (float)baseTotalDamage * num2);
		return Mathf.Min(a, Mathf.FloorToInt((float)baseTotalDamage * num3 / (float)baseHitCount));
	}
}
