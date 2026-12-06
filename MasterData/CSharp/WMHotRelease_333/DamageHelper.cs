public class DamageHelper
{
	public static bool CheckUnitBeAttacked(BeforeDamageParam param, BaseUnitCtrl unit)
	{
		int dynamicId = unit.model.dynamicId;
		if (param.Target.model.dynamicId == dynamicId)
		{
			return true;
		}
		return false;
	}

	public static bool CheckIsActiveDamage(DamageType type)
	{
		if (type == DamageType.AttackDamage || type == DamageType.SkillDamage)
		{
			return true;
		}
		return false;
	}

	public static bool CheckIsAttackDamage(DamageType type)
	{
		switch (type)
		{
		case DamageType.AttackDamage:
		case DamageType.SkillDamage:
		case DamageType.BeatBackDamage:
		case DamageType.AttackBackDamage:
		case DamageType.TransferDamage:
		case DamageType.Splash:
		case DamageType.Warning:
		case DamageType.TargetCombo:
			return true;
		default:
			return false;
		}
	}

	public static bool CheckIsChargeDamage(DamageType type)
	{
		if (type == DamageType.AttackDamage || type == DamageType.SkillDamage || type == DamageType.AttackBackDamage)
		{
			return true;
		}
		return false;
	}

	public static bool IsDodge(PreviewUnit previewAttacker)
	{
		return previewAttacker.BeDodge || (!previewAttacker.IgnoreDodge && previewAttacker.IsDodge);
	}

	public static void DispatchBattleEventOfFixedDamage(PerformData performData, BaseUnitCtrl attacker, UnitForces attackerUnitForces, BaseUnitCtrl target, int damageValue, GridVector hitPos)
	{
		AfterCalculateDamageParam eventParamData = BattleDataPool.Inst.GetEventParamData<AfterCalculateDamageParam>();
		eventParamData.Attacker = attacker;
		eventParamData.AttackerUnitForces = attackerUnitForces;
		eventParamData.Target = target;
		eventParamData.DamageType = DamageType.DotDamage;
		eventParamData.PerformData = performData;
		eventParamData.DamageValue = damageValue;
		BattleEventSystem.Inst.DispatchEvent(124, eventParamData);
		BattleDataPool.Inst.ClearEventParamData(eventParamData);
		OnAfterDamageEventParam eventParamData2 = BattleDataPool.Inst.GetEventParamData<OnAfterDamageEventParam>();
		eventParamData2.attacker = attacker;
		eventParamData2.target = target;
		eventParamData2.damageType = DamageType.DotDamage;
		eventParamData2.PerformData = performData;
		eventParamData2.hitPos = hitPos;
		BattleEventSystem.Inst.DispatchEvent(59, eventParamData2);
		BattleDataPool.Inst.ClearEventParamData(eventParamData2);
	}
}
