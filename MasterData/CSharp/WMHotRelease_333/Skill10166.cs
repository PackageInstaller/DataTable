using System.Collections.Generic;
using UnityEngine;

public class Skill10166 : ActiveSkillCtrl
{
	private int _disperseCount = 1;

	private int _recoverPercent = 20;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_recoverPercent = int.Parse(skill.skBase.SkillParameter[0]);
		_disperseCount = int.Parse(skill.skBase.SkillParameter[1]);
		BattleEventSystem.Inst.AddEventListener(85, OnAfterActedAddBuff, this);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		base.GetSkillPerform(data, targets, dynamicParam, hitPos);
		foreach (BaseUnitCtrl target in targets)
		{
			if (!(target == null) && !target.model.isBlock && !target.model.IsDead)
			{
				int repairValue = Mathf.FloorToInt((float)((int)target.model.MaxHp * _recoverPercent) * 0.01f);
				RepairCheck.GetRepairDataWithValue(data, _unit, target, DamageType.RecoverHp, repairValue, needTimelineEvent: false);
			}
		}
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
				RemoveStatus(battleUnitActEndAddBuff.PerformData, unit, _disperseCount);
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
