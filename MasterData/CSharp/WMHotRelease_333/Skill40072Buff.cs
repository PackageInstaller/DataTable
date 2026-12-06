using System.Collections.Generic;
using UnityEngine;

public class Skill40072Buff : PassiveSkillCtrl
{
	private int _count;

	private int _addDurtion;

	private int _percent;

	private List<BaseSkillStatus> _positiveStatus = new List<BaseSkillStatus>();

	private SkillEventListener _skillEventListener;

	private BuffRoundDuration _buffRoundDuration;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_count = int.Parse(_skill.skBase.SkillParameter[0]);
		_addDurtion = int.Parse(_skill.skBase.SkillParameter[1]);
		_percent = int.Parse(_skill.skBase.SkillParameter[2]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(50, OnAfterPerformCheck, this);
		_skillEventListener.AddEventInfo(47, OnProcessEnd, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 50);
		_skillEventListener.RawAddListener(performData, 47);
	}

	private void OnAfterPerformCheck(int id, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.ProcessAttacker.model.dynamicId == _unit.model.dynamicId && performCheckParam.Type == PerformProcessType.Reapir)
		{
			int value = Mathf.FloorToInt((float)((int)_unit.model.MaxHp * _percent) * 0.01f);
			RawPassiveRepairCommand.CreateAndExcute(performCheckParam.PerformData, _unit, _unit, value, onlyArmor: false);
		}
	}

	private void OnProcessEnd(int eventId, IParam param)
	{
		BattleProcessEndParam battleProcessEndParam = param as BattleProcessEndParam;
		if (battleProcessEndParam.Actor.model.dynamicId != _unit.model.dynamicId || battleProcessEndParam.Type != PerformProcessType.Reapir)
		{
			return;
		}
		List<BaseUnitCtrl> processTargets = battleProcessEndParam.ProcessTargets;
		for (int i = 0; i < processTargets.Count; i++)
		{
			_positiveStatus.Clear();
			BaseUnitCtrl baseUnitCtrl = processTargets.get_Item(i);
			List<BaseSkillStatus> allStatus = baseUnitCtrl.BuffContainer.GetAllStatus();
			for (int j = 0; j < allStatus.Count; j++)
			{
				_buffRoundDuration = allStatus.get_Item(j).GetDurationCtrl();
				if (allStatus.get_Item(j).GetIsPositive() && _buffRoundDuration != null && _buffRoundDuration.GetHasDuration())
				{
					_positiveStatus.Add(allStatus.get_Item(j));
				}
			}
			if (_positiveStatus.Count == 0)
			{
				continue;
			}
			if (_positiveStatus.Count <= _count)
			{
				for (int k = 0; k < _positiveStatus.Count; k++)
				{
					TriggerParam battleData = BattleDataPool.Inst.GetBattleData<TriggerParam>();
					battleData.IntValue = baseUnitCtrl.model.dynamicId;
					battleData.IntList.Add(_positiveStatus.get_Item(k).StatusId);
					RawTriggerCommand.CreateAndExcute(battleProcessEndParam.PerformData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 0, battleData, finishOnTrigger: false);
				}
				continue;
			}
			for (int l = 0; l < _count; l++)
			{
				ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(battleProcessEndParam.PerformData);
				int randomInt = probabilityTriggerData.GetRandomInt(0, _positiveStatus.Count);
				TriggerParam battleData2 = BattleDataPool.Inst.GetBattleData<TriggerParam>();
				battleData2.IntValue = baseUnitCtrl.model.dynamicId;
				battleData2.IntList.Add(_positiveStatus.get_Item(randomInt).StatusId);
				RawTriggerCommand.CreateAndExcute(battleProcessEndParam.PerformData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 0, battleData2, finishOnTrigger: false);
				_positiveStatus.RemoveAt(randomInt);
			}
		}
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
		_skillEventListener.RawRemoveListener(performData, 47);
	}

	public override void Clear()
	{
		base.Clear();
		_positiveStatus.Clear();
		_skillEventListener.Clear();
	}

	public override void PreExcuteTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(param.IntValue);
			BaseSkillStatus status = unitCtrl.BuffContainer.GetStatus(param.IntList.get_Item(0));
			status.AddDuration(_addDurtion);
		}
	}

	public override void RevertTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(param.IntValue);
			BaseSkillStatus status = unitCtrl.BuffContainer.GetStatus(param.IntList.get_Item(0));
			status.AddDuration(-_addDurtion);
		}
	}
}
