using System.Collections.Generic;
using UnityEngine;

public class Skill40046Buff : PassiveSkillCtrl
{
	private int _distance;

	private int _firstPercent;

	private int _secondPercent;

	private bool _haveBuff;

	private BuffHalo _buffHalo;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_distance = int.Parse(_skill.skBase.SkillParameter[0]);
		_firstPercent = int.Parse(_skill.skBase.SkillParameter[1]);
		_secondPercent = int.Parse(_skill.skBase.SkillParameter[2]);
		_buffHalo = SkillComponentManager.Inst.GetComponent<BuffHalo>();
		_buffHalo.Init(unit, CheckEnterUnit, Enter, Leave);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(15, OnUnitActEnd, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_buffHalo.Excute(performData);
		_skillEventListener.RawAddListener(performData, 15);
		List<GridVector> rangeGrids = GridVectorHelper.GetRangeGrids(_distance, _unit.model.pos);
		bool flag = true;
		for (int i = 0; i < rangeGrids.Count; i++)
		{
			GridVector pos = rangeGrids.get_Item(i);
			MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(pos);
			if (byPos != null && byPos.hasUnit && byPos.curUnit.dynamicId != _unit.model.dynamicId && !byPos.curUnit.IsEnemyForce(_unit.model.unitForce))
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			int changeVal = Mathf.FloorToInt((float)(_unit.model.GetOrigin(AttributeType.Destroy) * _firstPercent) * 0.01f);
			SetUnitAttribute.ChangeAttribute(_unit, AttributeType.Destroy, changeVal, _unit.model.dynamicId);
			_haveBuff = true;
		}
	}

	private bool CheckEnterUnit(BaseUnitCtrl target, GridVector targetPos)
	{
		if (!UnitForcesManager.Inst.IsFriend(_unit.model.unitForce, target.model.unitForce) || _unit.model.pos.ManhattanDistanceTo(targetPos) > _distance)
		{
			return false;
		}
		return true;
	}

	private void Enter(PerformData performData, BaseUnitCtrl target)
	{
		if (_haveBuff)
		{
			_haveBuff = false;
			int changeValue = Mathf.FloorToInt((float)(_unit.model.GetOrigin(AttributeType.Destroy) * _firstPercent) * 0.01f);
			RawRevertAttributeCommand.CreateAndExcute(performData, _dynamicId, _unit, AttributeType.Destroy, changeValue);
			RawTriggerCommand.CreateAndExcute(performData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 0, null, finishOnTrigger: false);
		}
	}

	private void Leave(PerformData performData, BaseUnitCtrl target)
	{
		if (_buffHalo.TargetsInHaloId.Count == 0)
		{
			_haveBuff = true;
			int changeValue = Mathf.FloorToInt((float)(_unit.model.GetOrigin(AttributeType.Destroy) * _firstPercent) * 0.01f);
			RawChangeAttributeCommand.CreateAndExcute(performData, _dynamicId, _unit, AttributeType.Destroy, changeValue);
			RawTriggerCommand.CreateAndExcute(performData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 1, null, finishOnTrigger: false);
		}
	}

	private void OnUnitActEnd(int id, IParam param)
	{
		BattleUnitActEndEvtParam battleUnitActEndEvtParam = param as BattleUnitActEndEvtParam;
		if (battleUnitActEndEvtParam.dynamicId == _dynamicId)
		{
			int value = Mathf.FloorToInt((float)((int)_unit.model.MaxArmor * _secondPercent) * 0.01f);
			RawPassiveRepairCommand.CreateAndExcute(battleUnitActEndEvtParam.PerformData, _unit, _unit, value, onlyArmor: true);
		}
	}

	public override void PreExcuteTrigger(int index, TriggerParam param)
	{
		switch (index)
		{
		}
	}

	public override void RevertTrigger(int index, TriggerParam param)
	{
		switch (index)
		{
		case 0:
			_haveBuff = true;
			break;
		case 1:
			_haveBuff = false;
			break;
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		_buffHalo.Disable(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		_buffHalo.Excute(performData);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_buffHalo.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 15);
	}

	public override void Clear()
	{
		base.Clear();
		_buffHalo.Clear();
		_skillEventListener.Clear();
	}
}
