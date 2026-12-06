using System.Collections.Generic;
using UnityEngine;

public class Skill10093 : ActiveSkillCtrl, ITrigger
{
	private int _addPercent;

	private int _duration;

	private SkillCounter _counter;

	private List<int> _targets = new List<int>();

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_addPercent = int.Parse(skill.skBase.SkillParameter[0]);
		_duration = int.Parse(skill.skBase.SkillParameter[1]);
		_counter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
	}

	public override void Start(PerformData data)
	{
		base.Start(data);
		BattleEventSystem.Inst.AddEventListener(15, OnUnitActEnd, this);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		base.GetSkillPerform(data, targets, dynamicParam, hitPos);
		TriggerParam battleData = BattleDataPool.Inst.GetBattleData<TriggerParam>();
		for (int i = 0; i < targets.Count; i++)
		{
			int num = Mathf.FloorToInt((float)(targets.get_Item(i).model.GetOrigin(AttributeType.MaxArmor) * _addPercent) * 0.01f);
			RawChangeAttributeCommand.CreateAndExcute(data, _unit.model.dynamicId, targets.get_Item(i), AttributeType.MaxArmor, num);
			RawPassiveRepairCommand.CreateAndExcute(data, _unit, targets.get_Item(i), num, onlyArmor: true);
			battleData.IntList.Add(targets.get_Item(i).model.dynamicId);
		}
		RawTriggerCommand.CreateAndExcute(data, _unit, TriggerFrom.ActiveSkill, SkillInfo.ID, 0, battleData, finishOnTrigger: false);
		_counter.RawChangeCount(data, isSet: true, _duration);
		if (SkillInfo.Lv == 4)
		{
			ChangeDecisiveBattleSkillPower(data);
		}
	}

	private void ChangeDecisiveBattleSkillPower(PerformData data)
	{
		List<BaseUnitCtrl> surroundingUnits = FindTargetHelper.GetSurroundingUnits(_unit, 1, GridRangeType.Sudoku);
		for (int i = 0; i < surroundingUnits.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = surroundingUnits.get_Item(i);
			List<ActiveSkillCtrl> list = new List<ActiveSkillCtrl>();
			foreach (KeyValuePair<int, ActiveSkillCtrl> item in baseUnitCtrl.skillCtrl.GetAllActiveSkill())
			{
				list.Add(item.Value);
			}
			if (baseUnitCtrl.model.ActiveSkill.Count >= 2)
			{
				SkillInfo skillInfo = baseUnitCtrl.model.ActiveSkill.get_Item(1);
				if (skillInfo.skBase.CDType != SkillCDType.CD)
				{
					ChargePowerData.RawChargePower(data, baseUnitCtrl, skillInfo.ID, 2);
				}
			}
		}
	}

	private void OnUnitActEnd(int eventId, IParam param)
	{
		BattleUnitActEndEvtParam battleUnitActEndEvtParam = param as BattleUnitActEndEvtParam;
		if (battleUnitActEndEvtParam.dynamicId != _unit.model.dynamicId || battleUnitActEndEvtParam.skillId == SkillInfo.ID || _counter.GetCounterTimes() == 0)
		{
			return;
		}
		_counter.RawChangeCount(battleUnitActEndEvtParam.PerformData, isSet: false, -1);
		if (_counter.GetCounterTimes() != 0)
		{
			return;
		}
		for (int i = 0; i < _targets.Count; i++)
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(_targets.get_Item(i), onlyAlive: true);
			if (!(unitCtrl == null))
			{
				int changeValue = Mathf.FloorToInt((float)(unitCtrl.model.GetOrigin(AttributeType.MaxArmor) * _addPercent) * 0.01f);
				RawRevertAttributeCommand.CreateAndExcute(battleUnitActEndEvtParam.PerformData, _unit.model.dynamicId, unitCtrl, AttributeType.MaxArmor, changeValue);
				if ((int)unitCtrl.model.MaxArmor < (int)unitCtrl.model.Armor)
				{
					RawSetAttributeCommand.CreateAndExcute(battleUnitActEndEvtParam.PerformData, _unit.model.dynamicId, unitCtrl, AttributeType.Armor, unitCtrl.model.MaxArmor);
				}
			}
		}
		TriggerParam battleData = BattleDataPool.Inst.GetBattleData<TriggerParam>();
		battleData.IntList.AddRange(_targets);
		RawTriggerCommand.CreateAndExcute(battleUnitActEndEvtParam.PerformData, _unit, TriggerFrom.ActiveSkill, SkillInfo.ID, 1, battleData, finishOnTrigger: false);
	}

	public override void Clear()
	{
		base.Clear();
		BattleEventSystem.Inst.RemoveEventListener(15, OnUnitActEnd, this);
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			_targets.AddRange(param.IntList);
		}
		else
		{
			_targets.Clear();
		}
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			_targets.Clear();
		}
		else
		{
			_targets.AddRange(param.IntList);
		}
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
	}
}
