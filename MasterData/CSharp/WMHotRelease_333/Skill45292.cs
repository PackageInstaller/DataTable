using System.Collections.Generic;
using UnityEngine;

public class Skill45292 : PassiveSkillCtrl
{
	private int _distance = 2;

	private int _addMove;

	private int _repairPercentOfDmg = 20;

	private int _buffCount;

	private BuffHalo _buffHalo;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_distance = int.Parse(_skill.skBase.SkillParameter[0]);
		_addMove = int.Parse(_skill.skBase.SkillParameter[1]);
		_repairPercentOfDmg = int.Parse(_skill.skBase.SkillParameter[1]);
		_buffCount = int.Parse(_skill.skBase.SkillParameter[1]);
		_buffHalo = SkillComponentManager.Inst.GetComponent<BuffHalo>();
		_buffHalo.Init(unit, CheckEnterUnit, Enter, Leave);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_buffHalo.Excute(performData);
		_skillEventListener.RawAddListener(performData, 85);
	}

	private bool CheckEnterUnit(BaseUnitCtrl target, GridVector targetPos)
	{
		if (!UnitForcesManager.Inst.IsEnemy(_unit.model.unitForce, target.model.unitForce) || target.model.ArmySoldier != ArmySoldier.LandTanks || target.model.ArmySpecify != ArmySpecify.Medium || _unit.model.pos.ManhattanDistanceTo(targetPos) > _distance)
		{
			return false;
		}
		return true;
	}

	private void Enter(PerformData performData, BaseUnitCtrl target)
	{
		RawChangeAttributeCommand.CreateAndExcute(performData, _dynamicId, target, AttributeType.MoveValue, _addMove);
	}

	private void Leave(PerformData performData, BaseUnitCtrl target)
	{
		RawRevertAttributeCommand.CreateAndExcute(performData, _dynamicId, target, AttributeType.MoveValue, _addMove);
	}

	private void OnAfterActedAddBuff(int eventId, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId == _dynamicId)
		{
			ReqairTarget(_unit, battleUnitActEndAddBuff.PerformData);
		}
	}

	private void ReqairTarget(BaseUnitCtrl target, PerformData data)
	{
		if (!string.IsNullOrEmpty(_skill.skBase.skillPerform) && target.model.dynamicId == _dynamicId)
		{
			RawOnlyPerformCommand.CreateAndExcute(data, _unit, _skill.skBase.skillPerform, needInterceptPerform: false);
		}
		int value = Mathf.FloorToInt((float)((int)target.model.MaxArmor * _repairPercentOfDmg) * 0.01f);
		if ((int)target.model.Armor <= 0)
		{
			RawPassiveRepairCommand.CreateAndExcute(data, _unit, target, value, onlyArmor: true);
			if (target.model.dynamicId == _unit.model.dynamicId)
			{
				RawTriggerCommand.CreateAndExcute(data, _unit, TriggerFrom.PassiveSkill, _skill.ID, 0, null, finishOnTrigger: false);
			}
		}
		else
		{
			RawPassiveRepairCommand.CreateAndExcute(data, _unit, target, value, onlyArmor: true);
		}
		List<BaseSkillStatus> canDisperseStatus = target.BuffContainer.GetCanDisperseStatus(isPositive: false);
		if (canDisperseStatus == null || canDisperseStatus.Count == 0)
		{
			return;
		}
		int count = canDisperseStatus.Count;
		if (count <= _buffCount)
		{
			for (int i = 0; i < count; i++)
			{
				RawRemoveBuffCommand.CreateAndExcute(data, target, null, canDisperseStatus.get_Item(i).StatusId);
			}
			return;
		}
		for (int j = 0; j < _buffCount; j++)
		{
			ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(data);
			int randomInt = probabilityTriggerData.GetRandomInt(0, canDisperseStatus.Count);
			RawRemoveBuffCommand.CreateAndExcute(data, target, null, canDisperseStatus.get_Item(randomInt).StatusId);
			canDisperseStatus.RemoveAt(randomInt);
		}
	}

	private void RefreshHalo(PerformData performData)
	{
		_buffHalo.Disable(performData);
		_buffHalo.Excute(performData);
	}

	public override void OnPause(PerformData performData)
	{
		_buffHalo.Disable(performData);
		_skillEventListener.Pause(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_buffHalo.Excute(performData);
		_skillEventListener.Continue(performData);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_buffHalo.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 85);
	}

	public override void Clear()
	{
		base.Clear();
		_buffHalo.Clear();
		_skillEventListener.Clear();
	}
}
