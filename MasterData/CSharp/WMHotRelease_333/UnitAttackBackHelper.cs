public static class UnitAttackBackHelper
{
	public static bool CheckCanAttackBack(BaseUnitCtrl attacker, GridVector attackerPos, BaseUnitCtrl target)
	{
		if (!target.model.isBlock)
		{
			if (!CheckCanAttackBackForUI(attacker, attackerPos, target))
			{
				return false;
			}
			return !target.model.IsDead;
		}
		return false;
	}

	public static bool CheckCanAttackBackForUI(BaseUnitCtrl attacker, GridVector attackerPos, BaseUnitCtrl target)
	{
		AttackBackCheckParam attackBackCheckParam = new AttackBackCheckParam();
		attackBackCheckParam.Attacker = attacker;
		attackBackCheckParam.Target = target;
		BattleEventSystem.Inst.DispatchEvent(95, attackBackCheckParam);
		if (attackBackCheckParam.IsTrigger)
		{
			return true;
		}
		AttackWeaponType attackWeaponType = WeaponSelectAndAttackHelper.WeaponSelect(target, attacker, DamageType.AttackBackDamage);
		if (attackWeaponType == AttackWeaponType.None)
		{
			return false;
		}
		return WeaponSelectAndAttackHelper.CheckTargetIsValid(target, attacker, attackerPos, attackWeaponType);
	}
}
