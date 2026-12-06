using System.Collections.Generic;
using UnityEngine;

public class Skill10039 : ActiveSkillCtrl
{
	private int _removeCount = 1;

	private int _selfRecover = 75;

	private int _friendRecover = 15;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_selfRecover = int.Parse(skill.skBase.SkillParameter[0]);
		_removeCount = int.Parse(skill.skBase.SkillParameter[1]);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		BaseUnitCtrl target = ((targets == null || targets.Count <= 0) ? null : targets.get_Item(0));
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, target, SkillInfo.skBase.skillPerform, DamageType.SkillRecover);
		if (SkillInfo.Lv == 4)
		{
			bool needTimelineEvent = true;
			for (int i = 0; i < targets.Count; i++)
			{
				BaseUnitCtrl baseUnitCtrl = targets.get_Item(i);
				if (baseUnitCtrl.model.dynamicId == _unit.model.dynamicId)
				{
					int repairValue = Mathf.FloorToInt((float)((int)_unit.model.MaxArmor * _selfRecover) * 0.01f);
					RepairCheck.GetRepairDataWithValue(data, _unit, _unit, DamageType.RecoverArmor, repairValue, needTimelineEvent);
					RemoveStatus(data, _unit, _removeCount);
					needTimelineEvent = false;
				}
				else
				{
					int repairValue2 = Mathf.FloorToInt((float)((int)baseUnitCtrl.model.MaxArmor * _friendRecover) * 0.01f);
					RepairCheck.GetRepairDataWithValue(data, _unit, baseUnitCtrl, DamageType.RecoverArmor, repairValue2, needTimelineEvent);
					RemoveStatus(data, baseUnitCtrl, 1);
					needTimelineEvent = false;
				}
			}
		}
		else
		{
			int repairValue3 = Mathf.FloorToInt((float)((int)_unit.model.MaxArmor * _selfRecover) * 0.01f);
			RepairCheck.GetRepairDataWithValue(data, _unit, _unit, DamageType.RecoverArmor, repairValue3, needTimelineEvent: true);
			RemoveStatus(data, _unit, _removeCount);
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	private void RemoveStatus(PerformData data, BaseUnitCtrl unit, int count)
	{
		List<BaseSkillStatus> canDisperseStatus = unit.BuffContainer.GetCanDisperseStatus(isPositive: false);
		if (canDisperseStatus.Count == 0)
		{
			return;
		}
		if (canDisperseStatus.Count <= count)
		{
			for (int i = 0; i < canDisperseStatus.Count; i++)
			{
				RawRemoveBuffCommand.CreateAndExcute(data, unit, null, canDisperseStatus.get_Item(i).StatusId);
			}
			return;
		}
		int num = Mathf.Min(count, canDisperseStatus.Count);
		for (int j = 0; j < num; j++)
		{
			ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(data);
			int randomInt = probabilityTriggerData.GetRandomInt(0, canDisperseStatus.Count);
			RawRemoveBuffCommand.CreateAndExcute(data, unit, null, canDisperseStatus.get_Item(randomInt).StatusId);
			canDisperseStatus.RemoveAt(randomInt);
		}
	}
}
