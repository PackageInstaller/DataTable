using System.Collections.Generic;
using UnityEngine;

public class Skill40210 : PassiveSkillCtrl
{
	private int _distance1;

	private int _distance2;

	private int _subPercent;

	private SkillEventListener _skillEventListener;

	private BuffHalo _buffHalo;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_distance1 = int.Parse(_skill.skBase.SkillParameter[0]);
		_distance2 = int.Parse(_skill.skBase.SkillParameter[1]);
		_subPercent = int.Parse(_skill.skBase.SkillParameter[2]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(3, OnUnitReachGrid, this);
		_skillEventListener.AddEventInfo(22, OnUnitLeave, this);
		_buffHalo = SkillComponentManager.Inst.GetComponent<BuffHalo>();
		_buffHalo.Init(unit, CheckEnterUnit, Enter, Leave);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 3);
		_skillEventListener.RawAddListener(performData, 22);
		_buffHalo.Excute(performData);
		AddGridBuff();
	}

	private bool CheckEnterUnit(BaseUnitCtrl target, GridVector targetPos)
	{
		if (!UnitForcesManager.Inst.IsEnemy(_unit.model.unitForce, target.model.unitForce) || !target.model.ArmyTypes.Contains(ArmyType.Land) || _unit.model.pos.ManhattanDistanceTo(targetPos) > _distance2)
		{
			return false;
		}
		return true;
	}

	private void Enter(PerformData performData, BaseUnitCtrl target)
	{
		int changeValue = Mathf.FloorToInt((float)(target.model.GetOrigin(AttributeType.WeaponForce) * _subPercent) * 0.01f);
		RawChangeAttributeCommand.CreateAndExcute(performData, _dynamicId, target, AttributeType.WeaponForce, changeValue);
		int changeValue2 = Mathf.FloorToInt((float)(target.model.GetOrigin(AttributeType.Defense) * _subPercent) * 0.01f);
		RawChangeAttributeCommand.CreateAndExcute(performData, _dynamicId, target, AttributeType.Defense, changeValue2);
	}

	private void Leave(PerformData performData, BaseUnitCtrl target)
	{
		int changeValue = Mathf.FloorToInt((float)(target.model.GetOrigin(AttributeType.WeaponForce) * _subPercent) * 0.01f);
		RawRevertAttributeCommand.CreateAndExcute(performData, _dynamicId, target, AttributeType.WeaponForce, changeValue);
		int changeValue2 = Mathf.FloorToInt((float)(target.model.GetOrigin(AttributeType.Defense) * _subPercent) * 0.01f);
		RawRevertAttributeCommand.CreateAndExcute(performData, _dynamicId, target, AttributeType.Defense, changeValue2);
	}

	private void OnUnitReachGrid(int eventId, IParam param)
	{
		BattleReachGridEvtParam battleReachGridEvtParam = param as BattleReachGridEvtParam;
		if (battleReachGridEvtParam.dynamicId == _dynamicId && battleReachGridEvtParam.isChangePos)
		{
			RawTriggerCommand.CreateAndExcute(battleReachGridEvtParam.PerformData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 0, null, finishOnTrigger: false);
		}
	}

	private void AddGridBuff()
	{
		List<GridVector> sudokuGrids = GridVectorHelper.GetSudokuGrids(_distance1, _unit.model.pos);
		for (int i = 0; i < sudokuGrids.Count; i++)
		{
			BuffGridMobilityCost.inst.AddData(sudokuGrids.get_Item(i), _unit.model, 3);
		}
	}

	private void OnUnitLeave(int eventId, IParam param)
	{
		BattleUnitLeaveEvtParam battleUnitLeaveEvtParam = param as BattleUnitLeaveEvtParam;
		if (battleUnitLeaveEvtParam.dynamicId == _dynamicId)
		{
			RawTriggerCommand.CreateAndExcute(battleUnitLeaveEvtParam.PerformData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 1, null, finishOnTrigger: false);
		}
	}

	public override void PreExcuteTrigger(int index, TriggerParam param)
	{
	}

	public override void RevertTrigger(int index, TriggerParam param)
	{
	}

	public override void ExcuteTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			AddGridBuff();
		}
		else
		{
			BuffGridMobilityCost.inst.RemoveData(_unit.model);
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		BuffGridMobilityCost.inst.RemoveData(_unit.model);
		_skillEventListener.RawRemoveListener(performData, 3);
		_skillEventListener.RawRemoveListener(performData, 22);
		_buffHalo.Disable(performData);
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

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_buffHalo.Clear();
		_buffHalo = null;
	}
}
