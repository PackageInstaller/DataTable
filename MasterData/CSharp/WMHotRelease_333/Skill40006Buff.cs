using System.Collections.Generic;
using UnityEngine;

public class Skill40006Buff : PassiveSkillCtrl
{
	private int _addPercent;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_addPercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(8, OnUnitEntry, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 8);
		Dictionary<int, BaseUnitCtrl> dicUnits = UnitManager.Inst.DicUnits;
		foreach (KeyValuePair<int, BaseUnitCtrl> item in dicUnits)
		{
			AddAttribute(performData, item.Value);
		}
		if (GameCtrl.inst.MapInfo.climate == Climate.Tropic)
		{
			RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		}
	}

	private void OnUnitEntry(int id, IParam param)
	{
		BattleRoleEnterEvtParam battleRoleEnterEvtParam = param as BattleRoleEnterEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleRoleEnterEvtParam.DynamicId);
		AddAttribute(battleRoleEnterEvtParam.PerformData, unitCtrl);
	}

	private void AddAttribute(PerformData performData, BaseUnitCtrl target)
	{
		if (!UnitForcesManager.Inst.IsEnemy(_unit.model.unitForce, target.model.unitForce) && target.model.ArmyTypes.Contains(ArmyType.Land))
		{
			int changeValue = Mathf.FloorToInt((float)(target.model.GetOrigin(AttributeType.WeaponForce) * _addPercent) * 0.01f);
			RawChangeAttributeCommand.CreateAndExcute(performData, _unit.model.dynamicId, target, AttributeType.WeaponForce, changeValue);
		}
	}

	private void RevertAttribute(PerformData performData, BaseUnitCtrl target)
	{
		if (!UnitForcesManager.Inst.IsEnemy(_unit.model.unitForce, target.model.unitForce) && target.model.ArmyTypes.Contains(ArmyType.Land))
		{
			int changeValue = Mathf.FloorToInt((float)(target.model.GetOrigin(AttributeType.WeaponForce) * _addPercent) * 0.01f);
			RawRevertAttributeCommand.CreateAndExcute(performData, _unit.model.dynamicId, target, AttributeType.WeaponForce, changeValue);
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 8);
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		Dictionary<int, BaseUnitCtrl> dicUnits = UnitManager.Inst.DicUnits;
		foreach (KeyValuePair<int, BaseUnitCtrl> item in dicUnits)
		{
			RevertAttribute(performData, item.Value);
		}
		if (GameCtrl.inst.MapInfo.climate == Climate.Tropic)
		{
			RawRemoveBuffCommand.CreateAndExcute(performData, _unit, null, _skill.skBase.BuffData.get_Item(0).Id);
		}
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		Dictionary<int, BaseUnitCtrl> dicUnits = UnitManager.Inst.DicUnits;
		foreach (KeyValuePair<int, BaseUnitCtrl> item in dicUnits)
		{
			AddAttribute(performData, item.Value);
		}
		if (GameCtrl.inst.MapInfo.climate == Climate.Tropic)
		{
			RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		}
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
