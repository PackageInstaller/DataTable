using System.Collections.Generic;
using UnityEngine;

public static class PerformDataTool
{
	public static DamagePerformData GetLastDamage(PerformData performParam, BaseUnitCtrl unit)
	{
		DamagePerformData damagePerformData = null;
		IReadOnlyList<BattlePerformData> performList = performParam.GetPerformList();
		for (int num = performList.Count - 1; num >= 0; num--)
		{
			BattlePerformData battlePerformData = performList.get_Item(num);
			if (battlePerformData.DataType == PerformDataType.CheckPoint)
			{
				break;
			}
			if (battlePerformData.DataType == PerformDataType.Damage)
			{
				DamagePerformData damagePerformData2 = battlePerformData as DamagePerformData;
				if (damagePerformData2.Target.model.dynamicId == unit.model.dynamicId)
				{
					damagePerformData = damagePerformData2;
				}
				if (EditorDebug.NeedShowLog() && damagePerformData != null)
				{
					Debug.Log(string.Concat("<color=#FFFFFF>", unit.model.NumberBasic, "伤害:", damagePerformData.DamageValue, "；剩余血量：", damagePerformData.Target.model.Hp, "</color>"));
					break;
				}
			}
		}
		return damagePerformData;
	}

	public static RepairPerformData GetLastRepair(PerformData performParam, BaseUnitCtrl unit)
	{
		RepairPerformData result = null;
		IReadOnlyList<BattlePerformData> performList = performParam.GetPerformList();
		for (int num = performList.Count - 1; num >= 0; num--)
		{
			BattlePerformData battlePerformData = performList.get_Item(num);
			if (battlePerformData.DataType == PerformDataType.CheckPoint)
			{
				break;
			}
			if (battlePerformData.DataType == PerformDataType.Repair)
			{
				RepairPerformData repairPerformData = battlePerformData as RepairPerformData;
				if (repairPerformData.Target.model.dynamicId == unit.model.dynamicId)
				{
					result = repairPerformData;
					break;
				}
			}
		}
		return result;
	}

	public static bool IsTriggerAttackBack(PerformData performParam, BaseUnitCtrl attacker, BaseUnitCtrl target)
	{
		if (MapCtrl.inst.mapData.battleMode == BattleMode.AdvancedWars)
		{
			return false;
		}
		if (!performParam.CanAttackBack)
		{
			return false;
		}
		if (target.model.AttackDisabled)
		{
			return false;
		}
		if ((int)attacker.model.Armor + (int)attacker.model.Hp <= 0 || (int)target.model.Armor + (int)target.model.Hp <= 0)
		{
			return false;
		}
		if (!target.UnitAI.CheckCanAttackBack())
		{
			return false;
		}
		GridVector pos = attacker.model.pos;
		bool flag = UnitAttackBackHelper.CheckCanAttackBack(attacker, pos, target);
		if (flag)
		{
			ProcessInterruptCheckParam processInterruptCheckParam = new ProcessInterruptCheckParam();
			processInterruptCheckParam.Attacker = attacker;
			processInterruptCheckParam.Target = target;
			processInterruptCheckParam.Type = PerformProcessType.AttackBack;
			processInterruptCheckParam.PerformData = performParam;
			BattleEventSystem.Inst.DispatchEvent(52, processInterruptCheckParam);
			if (processInterruptCheckParam.IsInterrupt)
			{
				flag = false;
			}
		}
		return flag;
	}
}
