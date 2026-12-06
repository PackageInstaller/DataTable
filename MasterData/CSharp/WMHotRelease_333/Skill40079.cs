using System.Collections.Generic;
using UnityEngine;

public class Skill40079 : PassiveSkillCtrl
{
	private int _count = 1;

	private int _percent = 75;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_count = int.Parse(_skill.skBase.SkillParameter[0]);
		_percent = int.Parse(_skill.skBase.SkillParameter[1]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(50, OnAfterPerformCheck, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 50);
	}

	private void OnAfterPerformCheck(int id, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.ProcessAttacker.model.dynamicId == _unit.model.dynamicId && performCheckParam.Type == PerformProcessType.Reapir && performCheckParam.CheckParm is RepairCheckParam repairCheckParam && repairCheckParam.Attacker.model.dynamicId == _unit.model.dynamicId)
		{
			int num = RandomStatus(repairCheckParam.Target, performCheckParam.PerformData);
			int value = Mathf.FloorToInt((float)((int)_unit.model.MaxHp * num * _percent) * 0.01f);
			RawPassiveRepairCommand.CreateAndExcute(performCheckParam.PerformData, _unit, _unit, value, onlyArmor: false);
		}
	}

	private int RandomStatus(BaseUnitCtrl target, PerformData performData)
	{
		List<BaseSkillStatus> canDisperseStatus = target.BuffContainer.GetCanDisperseStatus(isPositive: false);
		if (canDisperseStatus == null || canDisperseStatus.Count == 0)
		{
			return 0;
		}
		int count = canDisperseStatus.Count;
		if (count <= _count)
		{
			for (int i = 0; i < count; i++)
			{
				RawRemoveBuffCommand.CreateAndExcute(performData, target, null, canDisperseStatus.get_Item(i).StatusId);
			}
			return count;
		}
		for (int j = 0; j < _count; j++)
		{
			ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(performData);
			int randomInt = probabilityTriggerData.GetRandomInt(0, canDisperseStatus.Count);
			RawRemoveBuffCommand.CreateAndExcute(performData, target, null, canDisperseStatus.get_Item(randomInt).StatusId);
			canDisperseStatus.RemoveAt(randomInt);
		}
		return _count;
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 50);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
