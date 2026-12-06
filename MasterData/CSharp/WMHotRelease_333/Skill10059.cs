using System.Collections.Generic;
using UnityEngine;

public class Skill10059 : ActiveSkillCtrl
{
	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		BattleEventSystem.Inst.AddEventListener(85, OnAfterActedAddBuff, this);
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId != _unit.model.dynamicId || battleUnitActEndAddBuff.Type != PerformProcessType.Skill)
		{
			return;
		}
		SkillCheckParam skillCheckParam = battleUnitActEndAddBuff.CheckParm as SkillCheckParam;
		if (skillCheckParam.SkillInfo.ID == SkillInfo.ID)
		{
			for (int i = 0; i < skillCheckParam.SkillTargets.Count; i++)
			{
				BaseUnitCtrl unit = skillCheckParam.SkillTargets.get_Item(i);
				RemoveStatus(battleUnitActEndAddBuff.PerformData, unit, 1);
			}
		}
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

	public override void Clear()
	{
		base.Clear();
		BattleEventSystem.Inst.RemoveEventListener(85, OnAfterActedAddBuff, this);
	}
}
