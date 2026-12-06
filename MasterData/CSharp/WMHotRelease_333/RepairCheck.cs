using System.Collections.Generic;
using UnityEngine;

public static class RepairCheck
{
	public static void GetRepairData(PerformData performData, BaseUnitCtrl attacker, BaseUnitCtrl target, DamageType type, RepairCalc calculateType)
	{
		if (CanBeRepairByBuff(target.model))
		{
			string timelineName = "Attack_1";
			RawPlayTimeLineCommand.CreateAndExcute(performData, attacker, target, timelineName, type);
			performData.TryAddPreviewUnit(attacker);
			performData.TryAddPreviewUnit(target);
			GetRepairParam(performData, attacker, target, type, 0);
			CreateRepairPerform(performData, attacker, target, type, needTimelineEvent: true, calculateType);
			RawTimeLineFinishCommand.CreateAndExcute(performData, attacker.model.dynamicId, needWaitFinish: true);
		}
	}

	public static void GetRepairData(PerformData performData, BaseUnitCtrl attacker, BaseUnitCtrl target, DamageType type, int forcePercent, RepairCalc calculateType)
	{
		if (CanBeRepairByBuff(target.model))
		{
			PreviewUnit previewUnit = performData.TryAddPreviewUnit(attacker);
			previewUnit.SetAttribute(AttributeType.ForcePercent, forcePercent);
			performData.TryAddPreviewUnit(target);
			GetRepairParam(performData, attacker, target, type, 0);
			CreateRepairPerform(performData, attacker, target, type, needTimelineEvent: true, calculateType);
		}
	}

	public static void GetRepairFieldData(PerformData performData, BaseUnitCtrl attacker, List<BaseUnitCtrl> targets, DamageType type, int forcePercent, RepairCalc calculateType)
	{
		PreviewUnit previewUnit = performData.TryAddPreviewUnit(attacker);
		for (int i = 0; i < targets.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = targets.get_Item(i);
			if (CanBeRepairByBuff(baseUnitCtrl.model))
			{
				previewUnit.RefreshAttribute(attacker);
				previewUnit.SetAttribute(AttributeType.ForcePercent, forcePercent);
				performData.TryAddPreviewUnit(baseUnitCtrl);
				GetRepairParam(performData, attacker, baseUnitCtrl, type, 0);
				CreateRepairPerform(performData, attacker, baseUnitCtrl, type, i == 0, calculateType);
			}
		}
	}

	public static void GetRepairDataWithValue(PerformData performData, BaseUnitCtrl attacker, BaseUnitCtrl target, DamageType type, int repairValue, bool needTimelineEvent)
	{
		if (!CanBeRepairByBuff(target.model))
		{
			return;
		}
		int num = ((!(attacker == null)) ? attacker.model.dynamicId : (-1));
		PreviewUnit previewUnit;
		if (num == -1)
		{
			if (!performData.PreviewUnits.ContainsKey(-1))
			{
				previewUnit = new PreviewUnit();
				performData.PreviewUnits.Add(num, previewUnit);
			}
			else
			{
				performData.PreviewUnits.get_Item(-1).ClearRepairAttribute();
				previewUnit = performData.PreviewUnits.get_Item(-1);
			}
		}
		else
		{
			performData.TryAddPreviewUnit(attacker);
			previewUnit = performData.PreviewUnits.get_Item(num);
			previewUnit.RefreshAttribute(attacker);
		}
		performData.TryAddPreviewUnit(target);
		GetRepairParam(performData, attacker, target, type, 0);
		CreateRepairPerformWithValue(performData, attacker, target, type, repairValue, needTimelineEvent, previewUnit);
	}

	private static void CreateRepairPerform(PerformData performData, BaseUnitCtrl attacker, BaseUnitCtrl target, DamageType damageType, bool needTimelineEvent, RepairCalc calculateType)
	{
		int key = ((!(attacker == null)) ? attacker.model.dynamicId : (-1));
		PreviewUnit previewUnit = performData.PreviewUnits.get_Item(key);
		performData.TryAddPreviewUnit(target);
		int num = 0;
		if (DamageHelper.IsDodge(previewUnit) || previewUnit.IsImmune)
		{
			num = 0;
		}
		else
		{
			int num2 = CalculateRepair(previewUnit, calculateType);
			num = Mathf.FloorToInt(num2);
		}
		AddRepairPerform(performData, attacker, target, damageType, num, needTimelineEvent);
	}

	private static void CreateRepairPerformWithValue(PerformData performData, BaseUnitCtrl attacker, BaseUnitCtrl target, DamageType damageType, int repairValue, bool needTimelineEvent, PreviewUnit previewAttacker)
	{
		performData.TryAddPreviewUnit(target);
		int num = repairValue;
		num = ((!DamageHelper.IsDodge(previewAttacker) && !previewAttacker.IsImmune) ? ((previewAttacker.SetRepairValue == 0) ? Mathf.FloorToInt((float)num * (1f + (float)previewAttacker.RepairChangePercent * 0.01f) + (float)previewAttacker.RepairChangeValue) : previewAttacker.SetRepairValue) : 0);
		AddRepairPerform(performData, attacker, target, damageType, num, needTimelineEvent);
	}

	private static void AddRepairPerform(PerformData performData, BaseUnitCtrl attacker, BaseUnitCtrl target, DamageType damageType, int repairValue, bool needTimelineEvent)
	{
		if (target.model.IsPerDamageOne)
		{
			repairValue = 1;
		}
		RepairPerformData battleData = BattleDataPool.Inst.GetBattleData<RepairPerformData>();
		battleData.DataType = PerformDataType.Repair;
		if (needTimelineEvent)
		{
			battleData.TimelineEvent = "damage";
		}
		battleData.OnlyArmor = damageType == DamageType.RecoverArmor;
		battleData.Attacker = attacker;
		battleData.Target = target;
		battleData.SetRepair(performData, repairValue);
		battleData.PreExcute();
		performData.AppendPerform(battleData);
		DamageCheck.CheckRepair(performData, target, addCheckPoint: false);
	}

	private static int CalculateRepair(PreviewUnit previewAttacker, RepairCalc calculateType)
	{
		float num = ((calculateType != RepairCalc.MaxHp) ? previewAttacker.AttributeDic.get_Item(AttributeType.WeaponForce) : previewAttacker.AttributeDic.get_Item(AttributeType.MaxHp));
		float num2 = previewAttacker.AttributeDic.get_Item(AttributeType.ForcePercent);
		if (previewAttacker.IsImmune)
		{
			return 0;
		}
		if (previewAttacker.SetRepairValue != 0)
		{
			return previewAttacker.SetRepairValue;
		}
		return Mathf.FloorToInt(num * num2 * 0.01f * (1f + (float)previewAttacker.RepairChangePercent * 0.01f) + (float)previewAttacker.RepairChangeValue);
	}

	private static void GetRepairParam(PerformData performData, BaseUnitCtrl attacker, BaseUnitCtrl target, DamageType type, int skillId)
	{
		RepairValueCheckParam eventParamData = BattleDataPool.Inst.GetEventParamData<RepairValueCheckParam>();
		eventParamData.Type = type;
		eventParamData.SkillId = skillId;
		eventParamData.Attacker = attacker;
		eventParamData.Target = target;
		eventParamData.PerformData = performData;
		BattleEventSystem.Inst.DispatchEvent(51, eventParamData);
		BattleDataPool.Inst.ClearEventParamData(eventParamData);
	}

	public static bool CanRepairByAttack(BaseUnitModel attacker, BaseUnitModel target)
	{
		if (!UnitForcesManager.Inst.IsFriend(attacker.unitForce, target.unitForce) || target.isBlock || target.IsSummoned)
		{
			return false;
		}
		return WeaponSelectAndAttackHelper.IsWeaponTarget(attacker, target, attackBack: false);
	}

	public static bool CanBeRepairByBuff(BaseUnitModel target)
	{
		if (target.isBlock || target.IsSummoned)
		{
			return false;
		}
		return true;
	}
}
