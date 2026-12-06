using UnityEngine;

public class RepairLogic : BaseSkillLogic
{
	private DamageType _damageType;

	private AttributeType _baseAttribute = AttributeType.WeaponForce;

	private int _forcePercent = 100;

	private bool _needTimelineEvent;

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		_damageType = (DamageType)int.Parse(data.SkillParamDic.get_Item("repair_type").ToString());
		_needTimelineEvent = data.SkillParamDic.get_Item("need_timeline_event").ToString() == "1";
		_forcePercent = int.Parse(data.SkillParamDic.get_Item("force_percent").ToString());
		if (data.SkillParamDic.ContainsKey("base_attribute"))
		{
			_baseAttribute = (AttributeType)int.Parse(data.SkillParamDic.get_Item("base_attribute").ToString());
		}
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		BaseUnitCtrl target = inputData.Target;
		int key = ((!(_unit == null)) ? _unit.model.dynamicId : (-1));
		PreviewUnit previewUnit = data.PreviewUnits.get_Item(key);
		previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
		data.TryAddPreviewUnit(target);
		int num = 0;
		if (DamageHelper.IsDodge(previewUnit) || previewUnit.IsImmune)
		{
			num = 0;
		}
		else
		{
			int num2 = CalculateRepair(previewUnit);
			num = Mathf.FloorToInt(num2);
		}
		AddRepairPerform(data, target, _damageType, num, _needTimelineEvent);
		return PerformData.NextPerform[0];
	}

	private void AddRepairPerform(PerformData performData, BaseUnitCtrl target, DamageType damageType, int repairValue, bool needTimelineEvent)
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
		battleData.Attacker = _unit;
		battleData.Target = target;
		battleData.SetRepair(performData, repairValue);
		battleData.PreExcute();
		performData.AppendPerform(battleData);
		DamageCheck.CheckRepair(performData, target, addCheckPoint: false);
	}

	private int CalculateRepair(PreviewUnit previewAttacker)
	{
		float num = previewAttacker.AttributeDic.get_Item(_baseAttribute);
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
}
