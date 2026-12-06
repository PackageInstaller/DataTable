using System.Collections.Generic;
using UnityEngine;

public class Skill40073Buff : PassiveSkillCtrl
{
	private int _clearCount;

	private int _percent;

	private List<BaseUnitCtrl> _targets = new List<BaseUnitCtrl>();

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_clearCount = int.Parse(_skill.skBase.SkillParameter[0]);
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
		if (performCheckParam.ProcessAttacker.model.dynamicId != _unit.model.dynamicId || performCheckParam.Type != PerformProcessType.Skill || !(performCheckParam.CheckParm is SkillCheckParam skillCheckParam) || skillCheckParam.SkillInfo.skBase.IsGrids)
		{
			return;
		}
		_targets.Clear();
		for (int i = 0; i < skillCheckParam.SkillTargets.Count; i++)
		{
			BaseUnitCtrl item = skillCheckParam.SkillTargets.get_Item(i);
			if (!_unit.model.IsEnemyForce(_unit.model.unitForce))
			{
				_targets.Add(item);
			}
		}
		int num = 0;
		for (int j = 0; j < _targets.Count; j++)
		{
			num += RandomStatus(_targets.get_Item(j), performCheckParam.PerformData);
		}
		if (num > 0)
		{
			int value = Mathf.RoundToInt((float)((int)_unit.model.MaxHp * num * _percent) * 0.01f);
			RawPassiveRepairCommand.CreateAndExcute(performCheckParam.PerformData, _unit, _unit, value, onlyArmor: false);
		}
	}

	private int RandomStatus(BaseUnitCtrl target, PerformData data)
	{
		List<BaseSkillStatus> canDisperseStatus = target.BuffContainer.GetCanDisperseStatus(isPositive: false);
		if (canDisperseStatus == null || canDisperseStatus.Count == 0)
		{
			return 0;
		}
		int count = canDisperseStatus.Count;
		if (count <= _clearCount)
		{
			for (int i = 0; i < count; i++)
			{
				RawRemoveBuffCommand.CreateAndExcute(data, target, null, canDisperseStatus.get_Item(i).StatusId);
			}
			return count;
		}
		for (int j = 0; j < _clearCount; j++)
		{
			ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(data);
			int randomInt = probabilityTriggerData.GetRandomInt(0, canDisperseStatus.Count);
			RawRemoveBuffCommand.CreateAndExcute(data, target, null, canDisperseStatus.get_Item(randomInt).StatusId);
			canDisperseStatus.RemoveAt(randomInt);
		}
		return _clearCount;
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
		_targets.Clear();
		_skillEventListener.Clear();
	}
}
