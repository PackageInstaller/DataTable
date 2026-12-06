using System.Collections.Generic;
using UnityEngine;

public class Skill45283 : PassiveSkillCtrl
{
	private int _range = 2;

	private int _changeForcePercent = 15;

	private List<int> _targetCardIdList = new List<int>();

	private int _addMoveValue = 1;

	private int _addForcePercent = 30;

	private BuffHalo _buffHalo;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_range = int.Parse(_skill.skBase.SkillParameter[0]);
		_changeForcePercent = int.Parse(_skill.skBase.SkillParameter[1]);
		List<string> list = new List<string>(_skill.skBase.SkillParameter[2].Split(','));
		foreach (string item in list)
		{
			_targetCardIdList.Add(int.Parse(item));
		}
		_addMoveValue = int.Parse(_skill.skBase.SkillParameter[3]);
		_addForcePercent = int.Parse(_skill.skBase.SkillParameter[4]);
		_unit.BuffContainer.AddPassiveTag(BuffTag.PreventControlTag);
		_buffHalo = SkillComponentManager.Inst.GetComponent<BuffHalo>();
		_buffHalo.Init(unit, CheckEnterUnit, Enter, Leave);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_buffHalo.Excute(performData);
	}

	public override void OnPause(PerformData performData)
	{
		_unit.BuffContainer.RemovePassiveTag(BuffTag.PreventControlTag);
		_buffHalo.Disable(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_unit.BuffContainer.AddPassiveTag(BuffTag.PreventControlTag);
		_buffHalo.Excute(performData);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_buffHalo.Disable(performData);
	}

	public override void Clear()
	{
		base.Clear();
		_buffHalo.Clear();
	}

	private bool CheckEnterUnit(BaseUnitCtrl target, GridVector targetPos)
	{
		return _unit.model.pos.ManhattanDistanceTo(targetPos) <= _range;
	}

	private void Enter(PerformData performData, BaseUnitCtrl target)
	{
		if (_unit.model.IsEnemyForce(target.model))
		{
			int num = Mathf.FloorToInt((float)(target.model.GetOrigin(AttributeType.WeaponForce) * _changeForcePercent) * 0.01f);
			RawChangeAttributeCommand.CreateAndExcute(performData, _dynamicId, target, AttributeType.WeaponForce, -num);
			return;
		}
		int changeValue;
		if (_targetCardIdList.Contains(target.model.cardId))
		{
			RawChangeAttributeCommand.CreateAndExcute(performData, _dynamicId, target, AttributeType.MoveValue, _addMoveValue);
			changeValue = Mathf.FloorToInt((float)(target.model.GetOrigin(AttributeType.WeaponForce) * _addForcePercent) * 0.01f);
		}
		else
		{
			changeValue = Mathf.FloorToInt((float)(target.model.GetOrigin(AttributeType.WeaponForce) * _changeForcePercent) * 0.01f);
		}
		RawChangeAttributeCommand.CreateAndExcute(performData, _dynamicId, target, AttributeType.WeaponForce, changeValue);
	}

	private void Leave(PerformData performData, BaseUnitCtrl target)
	{
		if (_unit.model.IsEnemyForce(target.model))
		{
			int num = Mathf.FloorToInt((float)(target.model.GetOrigin(AttributeType.WeaponForce) * _changeForcePercent) * 0.01f);
			RawRevertAttributeCommand.CreateAndExcute(performData, _dynamicId, target, AttributeType.WeaponForce, -num);
			return;
		}
		int changeValue;
		if (_targetCardIdList.Contains(target.model.cardId))
		{
			RawRevertAttributeCommand.CreateAndExcute(performData, _dynamicId, target, AttributeType.MoveValue, _addMoveValue);
			changeValue = Mathf.FloorToInt((float)(target.model.GetOrigin(AttributeType.WeaponForce) * _addForcePercent) * 0.01f);
		}
		else
		{
			changeValue = Mathf.FloorToInt((float)(target.model.GetOrigin(AttributeType.WeaponForce) * _changeForcePercent) * 0.01f);
		}
		RawRevertAttributeCommand.CreateAndExcute(performData, _dynamicId, target, AttributeType.WeaponForce, changeValue);
	}
}
